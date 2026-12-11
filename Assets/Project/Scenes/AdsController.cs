using System;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;

public class AdsController : MonoBehaviour
{
    public static AdsController instance;

    /// <summary>Raised on the main thread whenever IsRewardedReady or IsRewardedLoading changes.</summary>
    public static event Action RewardedAvailabilityChanged;

    /// <summary>True when a rewarded ad is loaded and can be shown right now.</summary>
    public static bool IsRewardedReady => instance != null && instance.checkReward();

    /// <summary>
    /// True while a rewarded ad is loading for the first time or right after one was shown.
    /// False during the background retries that follow a failed load, so buttons do not flicker.
    /// </summary>
    public static bool IsRewardedLoading => instance != null && instance.m_rewardLoading && instance.m_rewardRetryAttempt == 0;

    /// <summary>
    /// AdMob error code of the last failed rewarded load (0 internal, 1 invalid request, 2 network, 3 no fill),
    /// or null when no load has failed since the last success. Shown on the "ads unavailable" cover so a store
    /// build can be diagnosed without logcat.
    /// </summary>
    public static int? LastRewardedErrorCode { get; private set; }

    private bool m_lastRewardedReady;
    private bool m_lastRewardedLoading;

    private const string TestBannerAndroid = "ca-app-pub-3940256099942544/6300978111";
    private const string TestBannerIOS = "ca-app-pub-3940256099942544/2934735716";
    private const string TestRewardAndroid = "ca-app-pub-3940256099942544/5224354917";
    private const string TestRewardIOS = "ca-app-pub-3940256099942544/1712485313";
    private const string TestInterstitialAndroid = "ca-app-pub-3940256099942544/1033173712";
    private const string TestInterstitialIOS = "ca-app-pub-3940256099942544/4411468910";
    private const string TestOpenAppAndroid = "ca-app-pub-3940256099942544/3419835294";
    private const string TestOpenAppIOS = "ca-app-pub-3940256099942544/5662855259";

    private RewardedAd rewardedAd;
    private BannerView bannerView;
    private InterstitialAd interstitialAd;

    private string adReward;
    private string adOpenApp;
    private string adBanner;
    private string adInterstitial;

    [Header("Test Ad Unit IDs (Editor / TEST)")]
    [SerializeField] private string adRewardTestAndroid = TestRewardAndroid;
    [SerializeField] private string adRewardTestIOS = TestRewardIOS;
    [SerializeField] private string adOpenAppTestAndroid = TestOpenAppAndroid;
    [SerializeField] private string adOpenAppTestIOS = TestOpenAppIOS;
    [SerializeField] private string adBannerTestAndroid = TestBannerAndroid;
    [SerializeField] private string adBannerTestIOS = TestBannerIOS;
    [SerializeField] private string adInterstitialTestAndroid = TestInterstitialAndroid;
    [SerializeField] private string adInterstitialTestIOS = TestInterstitialIOS;

    [Header("Production Ad Unit IDs (Build)")]
    [SerializeField] private string adRewardAndroid;
    [SerializeField] private string adRewardIOS;
    [SerializeField] private string adOpenAppAndroid;
    [SerializeField] private string adOpenAppIOS;
    [SerializeField] private string adBannerAndroid;
    [SerializeField] private string adBannerIOS;
    [SerializeField] private string adInterstitialAndroid;
    [SerializeField] private string adInterstitialIOS;

    private readonly Queue<Action> m_mainThreadActions = new Queue<Action>();
    private readonly object m_queueLock = new object();

    private bool m_initialized;
    private bool m_bannerLoaded;
    private bool m_bannerShouldBeVisible;

    private Action m_rewardCallback;
    private Action m_rewardClosedOrFailedCallback;
    private volatile bool m_rewardEarned;

    private Action m_interstitialClosedCallback;

    // Load state and retry backoff: a failed load (no network, no fill) used to leave the ad
    // unloaded for the whole session, so every "watch ad" button fell back to a simulated reward.
    private const float MaxRetryDelaySeconds = 60f;
    private bool m_rewardLoading;
    // Bumped on every load so a result arriving for a superseded request is discarded.
    private int m_rewardLoadId;
    private int m_rewardRetryAttempt;
    private Coroutine m_rewardRetryRoutine;
    private bool m_interstitialLoading;
    private int m_interstitialLoadId;
    private int m_interstitialRetryAttempt;
    private Coroutine m_interstitialRetryRoutine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInitialize()
    {
        EnsureInstance();
    }

    public static AdsController EnsureInstance()
    {
        if (instance != null)
        {
            return instance;
        }

        var existing = FindFirstObjectByType<AdsController>();
        if (existing != null)
        {
            instance = existing;
            return instance;
        }

        var go = new GameObject(nameof(AdsController));
        instance = go.AddComponent<AdsController>();
        DontDestroyOnLoad(go);
        return instance;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            // The auto-created instance (BeforeSceneLoad) has no serialized ad unit IDs.
            // Hand the real IDs configured on this scene instance over before destroying it.
            instance.AdoptAdUnitIdsFrom(this);
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        ResolveAdUnitIds();
    }

    private void Start()
    {
        if (m_initialized)
        {
            return;
        }

        Debug.Log("[AdsController] Initializing Google Mobile Ads...");
        MobileAds.Initialize(_ =>
        {
            EnqueueMainThread(() =>
            {
                m_initialized = true;
                Debug.Log("[AdsController] Mobile Ads initialized.");
                CreateAndLoadRewardedAd();
                CreateAndLoadInterstitial();

                if (m_bannerShouldBeVisible)
                {
                    ShowBanner();
                }
            });
        });
    }

    private void Update()
    {
        while (true)
        {
            Action action;
            lock (m_queueLock)
            {
                if (m_mainThreadActions.Count == 0)
                {
                    break;
                }

                action = m_mainThreadActions.Dequeue();
            }

            try
            {
                action?.Invoke();
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            DestroyBanner();
            DestroyRewardedAd();
            DestroyInterstitial();
            instance = null;
        }
    }

    private void ResolveAdUnitIds()
    {
#if UNITY_EDITOR || TEST
        bool useTestIds = true;
#else
        bool useTestIds = false;
#endif

#if UNITY_IOS
        string testReward = string.IsNullOrWhiteSpace(adRewardTestIOS) ? TestRewardIOS : adRewardTestIOS;
        string testOpenApp = string.IsNullOrWhiteSpace(adOpenAppTestIOS) ? TestOpenAppIOS : adOpenAppTestIOS;
        string testBanner = string.IsNullOrWhiteSpace(adBannerTestIOS) ? TestBannerIOS : adBannerTestIOS;
        string testInterstitial = string.IsNullOrWhiteSpace(adInterstitialTestIOS) ? TestInterstitialIOS : adInterstitialTestIOS;

        adReward = useTestIds ? testReward : adRewardIOS;
        adOpenApp = useTestIds ? testOpenApp : adOpenAppIOS;
        adBanner = useTestIds ? testBanner : adBannerIOS;
        adInterstitial = useTestIds ? testInterstitial : adInterstitialIOS;
#else
        string testReward = string.IsNullOrWhiteSpace(adRewardTestAndroid) ? TestRewardAndroid : adRewardTestAndroid;
        string testOpenApp = string.IsNullOrWhiteSpace(adOpenAppTestAndroid) ? TestOpenAppAndroid : adOpenAppTestAndroid;
        string testBanner = string.IsNullOrWhiteSpace(adBannerTestAndroid) ? TestBannerAndroid : adBannerTestAndroid;
        string testInterstitial = string.IsNullOrWhiteSpace(adInterstitialTestAndroid) ? TestInterstitialAndroid : adInterstitialTestAndroid;

        adReward = useTestIds ? testReward : adRewardAndroid;
        adOpenApp = useTestIds ? testOpenApp : adOpenAppAndroid;
        adBanner = useTestIds ? testBanner : adBannerAndroid;
        adInterstitial = useTestIds ? testInterstitial : adInterstitialAndroid;
#endif

        // A release build never falls back to Google's test ads: a format without a production ID stays off.
        Debug.Log($"[AdsController] Resolved Ad Unit IDs (testMode={useTestIds}, reward={adReward}, banner={adBanner}, interstitial={adInterstitial})");
    }

    private void AdoptAdUnitIdsFrom(AdsController source)
    {
        if (source == null) return;

        bool changed = false;
        changed |= AdoptId(ref adRewardTestAndroid, source.adRewardTestAndroid);
        changed |= AdoptId(ref adRewardTestIOS, source.adRewardTestIOS);
        changed |= AdoptId(ref adOpenAppTestAndroid, source.adOpenAppTestAndroid);
        changed |= AdoptId(ref adOpenAppTestIOS, source.adOpenAppTestIOS);
        changed |= AdoptId(ref adBannerTestAndroid, source.adBannerTestAndroid);
        changed |= AdoptId(ref adBannerTestIOS, source.adBannerTestIOS);
        changed |= AdoptId(ref adInterstitialTestAndroid, source.adInterstitialTestAndroid);
        changed |= AdoptId(ref adInterstitialTestIOS, source.adInterstitialTestIOS);

        changed |= AdoptId(ref adRewardAndroid, source.adRewardAndroid);
        changed |= AdoptId(ref adRewardIOS, source.adRewardIOS);
        changed |= AdoptId(ref adOpenAppAndroid, source.adOpenAppAndroid);
        changed |= AdoptId(ref adOpenAppIOS, source.adOpenAppIOS);
        changed |= AdoptId(ref adBannerAndroid, source.adBannerAndroid);
        changed |= AdoptId(ref adBannerIOS, source.adBannerIOS);
        changed |= AdoptId(ref adInterstitialAndroid, source.adInterstitialAndroid);
        changed |= AdoptId(ref adInterstitialIOS, source.adInterstitialIOS);
        if (!changed) return;

        string oldReward = adReward;
        string oldBanner = adBanner;
        string oldInterstitial = adInterstitial;
        ResolveAdUnitIds();

        // Ads may already have been requested with fallback IDs; reload with the real ones.
        if (!m_initialized) return;
        if (oldReward != adReward) CreateAndLoadRewardedAd();
        if (oldInterstitial != adInterstitial) CreateAndLoadInterstitial();
        if (oldBanner != adBanner && bannerView != null)
        {
            bool visible = m_bannerShouldBeVisible;
            DestroyBanner();
            if (visible) ShowBanner();
        }
    }

    private static bool AdoptId(ref string target, string value)
    {
        if (string.IsNullOrWhiteSpace(value) || target == value) return false;
        target = value;
        return true;
    }

    private void EnqueueMainThread(Action action)
    {
        if (action == null) return;
        lock (m_queueLock)
        {
            m_mainThreadActions.Enqueue(action);
        }
    }

    #region BANNER

    public static bool IsBannerUnlocked()
    {
        if (SOManager.instance != null)
        {
            return SOManager.instance.CurrentLevelNumber > 3;
        }

        User.EnsureLoaded();
        return User.data != null && (User.data.level + 1) > 3;
    }

    public void RequestBanner()
    {
        ShowBanner();
    }

    public void ShowBanner()
    {
        if (!IsBannerUnlocked())
        {
            HideBanner();
            return;
        }

        m_bannerShouldBeVisible = true;
        if (!m_initialized)
        {
            return;
        }

        if (bannerView == null)
        {
            if (string.IsNullOrWhiteSpace(adBanner)) return;

            m_bannerLoaded = false;
            bannerView = new BannerView(adBanner, AdSize.Banner, AdPosition.Bottom);
            bannerView.OnBannerAdLoaded += HandleOnAdLoaded;
            bannerView.OnBannerAdLoadFailed += HandleOnAdFailedToLoad;
            bannerView.OnAdFullScreenContentOpened += HandleOnAdOpened;
            bannerView.OnAdFullScreenContentClosed += HandleOnAdClosed;

            AdRequest request = new AdRequest();
            bannerView.LoadAd(request);
            return;
        }

        if (m_bannerLoaded)
        {
            bannerView.Show();
        }
    }

    public void HideBanner()
    {
        m_bannerShouldBeVisible = false;
        if (bannerView != null)
        {
            bannerView.Hide();
        }
    }

    public void DestroyBanner()
    {
        m_bannerShouldBeVisible = false;
        m_bannerLoaded = false;
        if (bannerView != null)
        {
            bannerView.OnBannerAdLoaded -= HandleOnAdLoaded;
            bannerView.OnBannerAdLoadFailed -= HandleOnAdFailedToLoad;
            bannerView.OnAdFullScreenContentOpened -= HandleOnAdOpened;
            bannerView.OnAdFullScreenContentClosed -= HandleOnAdClosed;
            bannerView.Destroy();
            bannerView = null;
        }
    }

    public void HandleOnAdLoaded()
    {
        EnqueueMainThread(() =>
        {
            m_bannerLoaded = true;
            if (bannerView == null) return;

            if (m_bannerShouldBeVisible)
                bannerView.Show();
            else
                bannerView.Hide();
        });
    }

    public void HandleOnAdFailedToLoad(LoadAdError error)
    {
        EnqueueMainThread(() =>
        {
            m_bannerLoaded = false;
            Debug.LogWarning("[AdsController] Banner failed to load: " + error?.GetMessage());
        });
    }

    public void HandleOnAdOpened()
    {
        Debug.Log("[AdsController] Banner opened");
    }

    public void HandleOnAdClosed()
    {
        Debug.Log("[AdsController] Banner closed");
    }

    #endregion

    #region REWARD

    public void CreateAndLoadRewardedAd()
    {
        DestroyRewardedAd();
        StopRetry(ref m_rewardRetryRoutine);
        if (string.IsNullOrWhiteSpace(adReward))
        {
            Debug.LogWarning("[AdsController] No production rewarded ad unit ID: rewarded ads are off.");
            NotifyRewardedAvailability();
            return;
        }

        m_rewardLoading = true;

        int loadId = ++m_rewardLoadId;
        RewardedAd.Load(adReward, new AdRequest(), (ad, error) =>
            EnqueueMainThread(() => HandleRewardedAdLoadResult(loadId, ad, error)));
        NotifyRewardedAvailability();
    }

    private void NotifyRewardedAvailability()
    {
        bool ready = checkReward();
        bool loading = IsRewardedLoading;
        if (ready == m_lastRewardedReady && loading == m_lastRewardedLoading) return;
        m_lastRewardedReady = ready;
        m_lastRewardedLoading = loading;
        RewardedAvailabilityChanged?.Invoke();
    }

    private void DestroyRewardedAd()
    {
        if (rewardedAd == null) return;

        rewardedAd.OnAdFullScreenContentOpened -= HandleRewardedAdOpening;
        rewardedAd.OnAdFullScreenContentFailed -= HandleRewardedAdFailedToShow;
        rewardedAd.OnAdFullScreenContentClosed -= HandleRewardedAdClosed;
        rewardedAd.Destroy();
        rewardedAd = null;
    }

    private void HandleRewardedAdLoadResult(int loadId, RewardedAd ad, LoadAdError error)
    {
        if (loadId != m_rewardLoadId)
        {
            ad?.Destroy();
            return;
        }

        m_rewardLoading = false;
        if (error != null || ad == null)
        {
            LastRewardedErrorCode = error?.GetCode();
            float delay = NextRetryDelay(ref m_rewardRetryAttempt);
            Debug.LogWarning($"[AdsController] Rewarded ad failed to load (code {error?.GetCode()}): {error?.GetMessage()}. Retrying in {delay:0}s.");
            StopRetry(ref m_rewardRetryRoutine);
            m_rewardRetryRoutine = StartCoroutine(RetryAfter(delay, CreateAndLoadRewardedAd));
            NotifyRewardedAvailability();
            return;
        }

        rewardedAd = ad;
        rewardedAd.OnAdFullScreenContentOpened += HandleRewardedAdOpening;
        rewardedAd.OnAdFullScreenContentFailed += HandleRewardedAdFailedToShow;
        rewardedAd.OnAdFullScreenContentClosed += HandleRewardedAdClosed;
        m_rewardRetryAttempt = 0;
        LastRewardedErrorCode = null;
        Debug.Log("[AdsController] Rewarded ad loaded");
        NotifyRewardedAvailability();
    }

    public void HandleRewardedAdOpening()
    {
        Debug.Log("[AdsController] Rewarded ad opening");
    }

    public void HandleRewardedAdFailedToShow(AdError error)
    {
        EnqueueMainThread(() =>
        {
            Debug.LogWarning("[AdsController] Rewarded ad failed to show: " + error?.GetMessage());
            var closedCb = m_rewardClosedOrFailedCallback;
            m_rewardCallback = null;
            m_rewardClosedOrFailedCallback = null;
            m_rewardEarned = false;
            CreateAndLoadRewardedAd();
            closedCb?.Invoke();
        });
    }

    public void HandleRewardedAdClosed()
    {
        EnqueueMainThread(() =>
        {
            Debug.Log("[AdsController] Rewarded ad closed");
            var closedCb = m_rewardClosedOrFailedCallback;
            if (!m_rewardEarned)
            {
                m_rewardCallback = null;
            }
            m_rewardClosedOrFailedCallback = null;
            m_rewardEarned = false;
            CreateAndLoadRewardedAd();
            closedCb?.Invoke();
        });
    }

    public void HandleUserEarnedReward(Reward reward)
    {
        // Mark immediately before queueing: GoogleMobileAds' Editor placeholder ad can fire closed
        // right before OnUserEarnedReward in the same click handler, so HandleRewardedAdClosed
        // runs first in the main-thread queue and must see m_rewardEarned == true.
        m_rewardEarned = true;
        EnqueueMainThread(() =>
        {
            var cb = m_rewardCallback;
            m_rewardCallback = null;
            cb?.Invoke();
        });
    }

    public bool checkReward() => rewardedAd != null && rewardedAd.CanShowAd();

    public void UserChoseToWatchAd(callback onRewarded)
    {
        ShowRewardedAd(onRewarded != null ? new Action(onRewarded.Invoke) : null);
    }

    public bool ShowRewardedAd(Action onRewarded, Action onClosedOrFailed = null)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            m_rewardEarned = false;
            m_rewardCallback = onRewarded;
            m_rewardClosedOrFailedCallback = onClosedOrFailed;
            ShowAdOnTop(() => rewardedAd.Show(HandleUserEarnedReward), rewarded: true);
            return true;
        }

        // Not ready: start a fresh load now instead of waiting for the backoff timer.
        if (m_initialized && !m_rewardLoading)
        {
            CreateAndLoadRewardedAd();
        }

        onClosedOrFailed?.Invoke();
        return false;
    }

    #endregion

    #region INTERSTITIAL

    public void CreateAndLoadInterstitial()
    {
        DestroyInterstitial();
        StopRetry(ref m_interstitialRetryRoutine);
        if (string.IsNullOrWhiteSpace(adInterstitial))
        {
            Debug.LogWarning("[AdsController] No production interstitial ad unit ID: interstitials are off.");
            return;
        }

        m_interstitialLoading = true;

        int loadId = ++m_interstitialLoadId;
        InterstitialAd.Load(adInterstitial, new AdRequest(), (ad, error) =>
            EnqueueMainThread(() => HandleInterstitialLoadResult(loadId, ad, error)));
    }

    private void DestroyInterstitial()
    {
        if (interstitialAd == null) return;

        interstitialAd.OnAdFullScreenContentOpened -= HandleInterstitialOpening;
        interstitialAd.OnAdFullScreenContentFailed -= HandleInterstitialFailedToShow;
        interstitialAd.OnAdFullScreenContentClosed -= HandleInterstitialClosed;
        interstitialAd.Destroy();
        interstitialAd = null;
    }

    public bool IsInterstitialReady() => interstitialAd != null && interstitialAd.CanShowAd();

    public void ShowInterstitial(Action onComplete = null)
    {
        if (IsInterstitialReady())
        {
            m_interstitialClosedCallback = onComplete;
            ShowAdOnTop(interstitialAd.Show);
            return;
        }

        if (m_initialized && !m_interstitialLoading)
        {
            CreateAndLoadInterstitial();
        }

        onComplete?.Invoke();
    }

    private void HandleInterstitialLoadResult(int loadId, InterstitialAd ad, LoadAdError error)
    {
        if (loadId != m_interstitialLoadId)
        {
            ad?.Destroy();
            return;
        }

        m_interstitialLoading = false;
        if (error != null || ad == null)
        {
            float delay = NextRetryDelay(ref m_interstitialRetryAttempt);
            Debug.LogWarning($"[AdsController] Interstitial ad failed to load (code {error?.GetCode()}): {error?.GetMessage()}. Retrying in {delay:0}s.");
            StopRetry(ref m_interstitialRetryRoutine);
            m_interstitialRetryRoutine = StartCoroutine(RetryAfter(delay, CreateAndLoadInterstitial));
            return;
        }

        interstitialAd = ad;
        interstitialAd.OnAdFullScreenContentOpened += HandleInterstitialOpening;
        interstitialAd.OnAdFullScreenContentFailed += HandleInterstitialFailedToShow;
        interstitialAd.OnAdFullScreenContentClosed += HandleInterstitialClosed;
        m_interstitialRetryAttempt = 0;
        Debug.Log("[AdsController] Interstitial ad loaded");
    }

    private void HandleInterstitialOpening()
    {
        Debug.Log("[AdsController] Interstitial ad opening");
    }

    private void HandleInterstitialFailedToShow(AdError error)
    {
        EnqueueMainThread(() =>
        {
            Debug.LogWarning("[AdsController] Interstitial ad failed to show: " + error?.GetMessage());
            var cb = m_interstitialClosedCallback;
            m_interstitialClosedCallback = null;
            CreateAndLoadInterstitial();
            cb?.Invoke();
        });
    }

    private void HandleInterstitialClosed()
    {
        EnqueueMainThread(() =>
        {
            Debug.Log("[AdsController] Interstitial ad closed");
            var cb = m_interstitialClosedCallback;
            m_interstitialClosedCallback = null;
            CreateAndLoadInterstitial();
            cb?.Invoke();
        });
    }

    #endregion

    #region HELPERS

    private static float NextRetryDelay(ref int attempt)
    {
        attempt++;
        // 2s, 4s, 8s, ... capped at MaxRetryDelaySeconds.
        return Mathf.Min(MaxRetryDelaySeconds, Mathf.Pow(2f, Mathf.Min(attempt, 6)));
    }

    private void StopRetry(ref Coroutine routine)
    {
        if (routine == null) return;
        StopCoroutine(routine);
        routine = null;
    }

    private static System.Collections.IEnumerator RetryAfter(float delay, Action action)
    {
        // Realtime: gameplay may pause Time.timeScale while a popup is open.
        yield return new WaitForSecondsRealtime(delay);
        action?.Invoke();
    }

    private void ShowAdOnTop(Action show, bool rewarded = false)
    {
#if UNITY_EDITOR
        // The Editor shows GoogleMobileAds' dummy ad prefab as a Canvas with sortingOrder 0,
        // so the game's popups (sortingOrder 10+) cover it and the ad looks like it never played.
        var before = new HashSet<Canvas>(FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));
        show();
        foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (canvas == null || before.Contains(canvas) || !canvas.isRootCanvas) continue;
            canvas.overrideSorting = true;
            canvas.sortingOrder = short.MaxValue;
            if (rewarded) RelabelPlaceholderAsRewarded(canvas);
        }
#else
        show();
#endif
    }

#if UNITY_EDITOR
    /// <summary>
    /// GoogleMobileAds' Editor placeholder uses one picture for every full-screen format, and it reads
    /// "interstitial test ad". Cover that line so a rewarded ad does not look like the wrong format.
    /// </summary>
    private static void RelabelPlaceholderAsRewarded(Canvas placeholder)
    {
        foreach (var image in placeholder.GetComponentsInChildren<UnityEngine.UI.Image>(true))
        {
            if (image.name != "Ad") continue;

            var cover = new GameObject("RewardedLabel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            var coverRt = (RectTransform)cover.transform;
            coverRt.SetParent(image.transform, false);
            // The caption's place in the 768x1024 picture.
            coverRt.anchorMin = new Vector2(0.1f, 0.23f);
            coverRt.anchorMax = new Vector2(0.9f, 0.345f);
            coverRt.offsetMin = Vector2.zero;
            coverRt.offsetMax = Vector2.zero;
            cover.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            var label = new GameObject("Text", typeof(RectTransform));
            var labelRt = (RectTransform)label.transform;
            labelRt.SetParent(coverRt, false);
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            var text = label.AddComponent<TMPro.TextMeshProUGUI>();
            text.text = "This is a rewarded test ad\nfrom Google AdMob.";
            text.color = new Color(0.13f, 0.13f, 0.14f);
            text.alignment = TMPro.TextAlignmentOptions.Center;
            text.enableAutoSizing = true;
            text.fontSizeMin = 10f;
            text.fontSizeMax = 72f;
            text.raycastTarget = false;
        }
    }
#endif

    #endregion
}
