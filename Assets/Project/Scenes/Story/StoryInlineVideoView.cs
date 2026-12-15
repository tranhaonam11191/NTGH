using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Full-screen overlay inside the Story screen that plays a short cutscene VideoClip
/// (ConversationData.videoClip) on a RawImage through a runtime RenderTexture.
/// Tap anywhere to skip. Always stops the player and releases the RenderTexture on disable.
/// </summary>
[DisallowMultipleComponent]
public class StoryInlineVideoView : MonoBehaviour
{
    public const string ObjectName = "InlineVideoOverlay";

    [SerializeField] CanvasGroup m_CanvasGroup;
    [SerializeField] RawImage m_RawImage;
    [SerializeField] AspectRatioFitter m_AspectFitter;
    [SerializeField] VideoPlayer m_VideoPlayer;
    [SerializeField] Button m_TapButton;
    [SerializeField] TextMeshProUGUI m_SkipHint;
    [SerializeField, Min(0f)] float m_FadeDuration = 0.25f;
    [SerializeField, Min(0f)] float m_MinSecondsBeforeSkip = 0.35f;
    [SerializeField, Min(1f)] float m_PrepareTimeoutSeconds = 6f;

    RenderTexture m_RenderTexture;
    Coroutine m_Routine;
    Action m_OnFinished;
    bool m_Finished = true;
    bool m_SkipRequested;
    float m_PlayStartedAt;

    public bool IsPlaying => !m_Finished;

    void Awake()
    {
        if (m_TapButton != null) m_TapButton.onClick.AddListener(RequestSkip);
        HideImmediate();
    }

    void OnDestroy()
    {
        if (m_TapButton != null) m_TapButton.onClick.RemoveListener(RequestSkip);
        StopAndRelease();
    }

    void OnDisable()
    {
        StopAndRelease();
    }

    public void Play(VideoClip clip, Action onFinished)
    {
        StopAndRelease();

        if (clip == null || m_VideoPlayer == null || m_RawImage == null)
        {
            onFinished?.Invoke();
            return;
        }

        m_OnFinished = onFinished;
        m_Finished = false;
        m_SkipRequested = false;
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        m_Routine = StartCoroutine(PlayRoutine(clip));
    }

    public void RequestSkip()
    {
        if (m_Finished) return;
        if (Time.unscaledTime - m_PlayStartedAt < m_MinSecondsBeforeSkip) return;
        m_SkipRequested = true;
    }

    IEnumerator PlayRoutine(VideoClip clip)
    {
        m_PlayStartedAt = Time.unscaledTime;

        m_VideoPlayer.Stop();
        m_VideoPlayer.playOnAwake = false;
        m_VideoPlayer.isLooping = false;
        m_VideoPlayer.source = VideoSource.VideoClip;
        m_VideoPlayer.clip = clip;
        m_VideoPlayer.renderMode = VideoRenderMode.RenderTexture;
        m_VideoPlayer.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
        m_VideoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;

        int width = clip.width > 0 ? (int)clip.width : 720;
        int height = clip.height > 0 ? (int)clip.height : 1600;
        m_RenderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
        {
            name = "StoryInlineVideo_RT"
        };
        m_RenderTexture.Create();
        m_VideoPlayer.targetTexture = m_RenderTexture;
        m_RawImage.texture = m_RenderTexture;
        if (m_AspectFitter != null) m_AspectFitter.aspectRatio = (float)width / height;

        SetAlpha(1f);
        SetRawImageAlpha(0f);
        if (m_SkipHint != null) m_SkipHint.gameObject.SetActive(false);

        m_VideoPlayer.Prepare();
        float prepareStart = Time.unscaledTime;
        while (!m_VideoPlayer.isPrepared)
        {
            if (m_SkipRequested || Time.unscaledTime - prepareStart > m_PrepareTimeoutSeconds) break;
            yield return null;
        }

        if (m_VideoPlayer.isPrepared && !m_SkipRequested)
        {
            m_VideoPlayer.Play();
            if (m_SkipHint != null) m_SkipHint.gameObject.SetActive(true);

            for (float t = 0f; t < m_FadeDuration && !m_SkipRequested; t += Time.unscaledDeltaTime)
            {
                SetRawImageAlpha(t / m_FadeDuration);
                yield return null;
            }
            SetRawImageAlpha(1f);

            double length = clip.length;
            float playStart = Time.unscaledTime;
            // Wait until the clip ends (frame/time check) or the user taps to skip.
            while (!m_SkipRequested)
            {
                bool reachedEnd = !m_VideoPlayer.isPlaying && m_VideoPlayer.frame > 0;
                if (length > 0d && m_VideoPlayer.time >= length - 0.05d) reachedEnd = true;
                if (length > 0d && Time.unscaledTime - playStart > length + 2f) reachedEnd = true;
                if (reachedEnd) break;
                yield return null;
            }
        }

        if (m_SkipHint != null) m_SkipHint.gameObject.SetActive(false);
        for (float t = 0f; t < m_FadeDuration; t += Time.unscaledDeltaTime)
        {
            SetAlpha(1f - t / m_FadeDuration);
            yield return null;
        }

        m_Routine = null;
        Finish();
    }

    void Finish()
    {
        if (m_Finished) return;
        m_Finished = true;
        var callback = m_OnFinished;
        m_OnFinished = null;
        ReleaseVideo();
        HideImmediate();
        callback?.Invoke();
    }

    /// <summary>Stops playback without invoking the finish callback (used when the screen closes).</summary>
    public void StopAndRelease()
    {
        if (m_Routine != null)
        {
            StopCoroutine(m_Routine);
            m_Routine = null;
        }

        m_OnFinished = null;
        m_Finished = true;
        ReleaseVideo();
        HideImmediate();
    }

    void ReleaseVideo()
    {
        if (m_VideoPlayer != null)
        {
            if (m_VideoPlayer.isPlaying || m_VideoPlayer.isPrepared) m_VideoPlayer.Stop();
            if (m_VideoPlayer.targetTexture == m_RenderTexture) m_VideoPlayer.targetTexture = null;
            m_VideoPlayer.clip = null;
        }

        if (m_RawImage != null && m_RawImage.texture == m_RenderTexture) m_RawImage.texture = null;

        if (m_RenderTexture != null)
        {
            m_RenderTexture.Release();
            Destroy(m_RenderTexture);
            m_RenderTexture = null;
        }
    }

    void HideImmediate()
    {
        SetAlpha(0f);
        if (m_CanvasGroup != null)
        {
            m_CanvasGroup.blocksRaycasts = false;
            m_CanvasGroup.interactable = false;
        }
        if (m_SkipHint != null) m_SkipHint.gameObject.SetActive(false);
    }

    void SetAlpha(float alpha)
    {
        if (m_CanvasGroup == null) return;
        m_CanvasGroup.alpha = alpha;
        bool visible = alpha > 0.001f;
        m_CanvasGroup.blocksRaycasts = visible;
        m_CanvasGroup.interactable = visible;
    }

    void SetRawImageAlpha(float alpha)
    {
        if (m_RawImage == null) return;
        var c = m_RawImage.color;
        c.a = Mathf.Clamp01(alpha);
        m_RawImage.color = c;
    }

    /// <summary>
    /// Builds the overlay hierarchy (black backdrop + RawImage + VideoPlayer + tap button + skip hint)
    /// under <paramref name="parent"/>. Used by the editor builder (NTGH > UI > Story Inline Video Overlay)
    /// and as a runtime fallback when Story.prefab has not been rebuilt yet.
    /// </summary>
    public static StoryInlineVideoView Build(Transform parent, TMP_FontAsset font = null)
    {
        // Default TMP font has no Vietnamese glyphs: reuse the Story screen's font when none is given.
        if (font == null && parent != null)
        {
            var existingText = parent.GetComponentInChildren<TMP_Text>(true);
            if (existingText != null) font = existingText.font;
        }

        var root = new GameObject(ObjectName, typeof(RectTransform), typeof(CanvasGroup), typeof(Image), typeof(Button));
        root.layer = parent != null ? parent.gameObject.layer : 5;
        var rootRect = (RectTransform)root.transform;
        rootRect.SetParent(parent, false);
        Stretch(rootRect);

        var backdrop = root.GetComponent<Image>();
        backdrop.color = Color.black;
        backdrop.raycastTarget = true;

        var button = root.GetComponent<Button>();
        button.transition = Selectable.Transition.None;

        var videoGo = new GameObject("VideoRawImage", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter), typeof(VideoPlayer));
        videoGo.layer = root.layer;
        var videoRect = (RectTransform)videoGo.transform;
        videoRect.SetParent(rootRect, false);
        Stretch(videoRect);

        var rawImage = videoGo.GetComponent<RawImage>();
        rawImage.raycastTarget = false;
        rawImage.color = new Color(1f, 1f, 1f, 0f);

        var fitter = videoGo.GetComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fitter.aspectRatio = 720f / 1600f;

        var player = videoGo.GetComponent<VideoPlayer>();
        player.playOnAwake = false;
        player.isLooping = false;
        player.renderMode = VideoRenderMode.RenderTexture;
        player.waitForFirstFrame = true;
        player.skipOnDrop = true;

        var hintGo = new GameObject("SkipHint", typeof(RectTransform), typeof(TextMeshProUGUI));
        hintGo.layer = root.layer;
        var hintRect = (RectTransform)hintGo.transform;
        hintRect.SetParent(rootRect, false);
        hintRect.anchorMin = new Vector2(1f, 0f);
        hintRect.anchorMax = new Vector2(1f, 0f);
        hintRect.pivot = new Vector2(1f, 0f);
        hintRect.anchoredPosition = new Vector2(-36f, 48f);
        hintRect.sizeDelta = new Vector2(320f, 60f);
        var hint = hintGo.GetComponent<TextMeshProUGUI>();
        if (font != null) hint.font = font;
        hint.text = UITexts.TapToSkip.Get();
        hint.fontSize = 28f;
        hint.alignment = TextAlignmentOptions.BottomRight;
        hint.color = new Color(1f, 1f, 1f, 0.65f);
        hint.raycastTarget = false;

        var view = root.AddComponent<StoryInlineVideoView>();
        view.m_CanvasGroup = root.GetComponent<CanvasGroup>();
        view.m_RawImage = rawImage;
        view.m_AspectFitter = fitter;
        view.m_VideoPlayer = player;
        view.m_TapButton = button;
        view.m_SkipHint = hint;
        if (Application.isPlaying) button.onClick.AddListener(view.RequestSkip);
        view.HideImmediate();
        return view;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
    }
}
