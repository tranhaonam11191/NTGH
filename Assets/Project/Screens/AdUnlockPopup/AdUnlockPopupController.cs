using System;
using System.Collections.Generic;
using DG.Tweening;
using SS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>What an <see cref="AdUnlockPopupController"/> unlocks and how it records each rewarded ad.</summary>
    public sealed class AdUnlockRequest
    {
        public string ItemName;
        public string Subtitle;
        public Sprite Preview;
        public int AdsRequired = 1;
        /// <summary>Ads already watched for this item (saved progress).</summary>
        public Func<int> GetProgress;
        /// <summary>Records one finished ad. Returns true when that ad unlocked the item.</summary>
        public Func<bool> RecordWatch;
        /// <summary>Runs after each recorded ad; the argument is true when the item just unlocked.</summary>
        public Action<bool> OnWatched;
    }

    /// <summary>
    /// SS.UI popup for items that take several rewarded ads (2-3) to unlock: shows the item, one slot per ad
    /// (watched / next / pending) and a watch button. Progress is saved by the caller after every ad.
    /// The prefab is only a root with this component: the layout is built in code on first Setup.
    /// </summary>
    [DisallowMultipleComponent]
    public class AdUnlockPopupController : MonoBehaviour, IKeyBack
    {
        public const string ScreenResourceName = "AdUnlockPopup";

        [Header("Assets")]
        [SerializeField] private TMP_FontAsset m_font;
        [SerializeField] private Sprite m_spriteAd;
        [SerializeField] private Sprite m_spriteCheck;
        [SerializeField] private Sprite m_spriteLock;

        private static readonly Color ColPanelFill = new Color(0.06f, 0.07f, 0.10f, 0.98f);
        private static readonly Color ColBronze = new Color(0.84f, 0.66f, 0.34f, 1f);
        private static readonly Color ColJade = new Color(0.18f, 0.90f, 0.72f, 1f);
        private static readonly Color ColMagenta = new Color(1.00f, 0.24f, 0.58f, 1f);
        private static readonly Color ColCream = new Color(1.00f, 0.96f, 0.86f, 1f);
        private static readonly Color ColMuted = new Color(0.70f, 0.75f, 0.82f, 1f);
        private static readonly Color ColGold = new Color(1.00f, 0.82f, 0.36f, 1f);
        private static readonly Color ColSlotDone = new Color(0.08f, 0.36f, 0.30f, 1f);
        private static readonly Color ColSlotNext = new Color(0.36f, 0.07f, 0.24f, 1f);
        private static readonly Color ColSlotPending = new Color(0.12f, 0.13f, 0.17f, 1f);
        private static readonly Color ColLinkDone = new Color(0.18f, 0.90f, 0.72f, 0.95f);
        private static readonly Color ColLinkPending = new Color(0.30f, 0.32f, 0.38f, 0.9f);

        private const float SlotSize = 112f;
        private const float SlotGap = 46f;

        private class AdSlot
        {
            public RectTransform Root;
            public Image Background;
            public Image Rim;
            public Image Icon;
            public TextMeshProUGUI Number;
        }

        private bool m_built;
        private bool m_isClosing;
        private bool m_waitingForAd;
        private bool m_unlocked;
        private AdUnlockRequest m_request;

        private RectTransform m_panel;
        private TextMeshProUGUI m_titleText;
        private Image m_previewImage;
        private Image m_previewLock;
        private TextMeshProUGUI m_itemNameText;
        private TextMeshProUGUI m_subtitleText;
        private RectTransform m_slotRow;
        private TextMeshProUGUI m_counterText;
        private TextMeshProUGUI m_remainingText;
        private TextMeshProUGUI m_savedHintText;
        private Button m_watchButton;
        private Image m_watchButtonImage;
        private TextMeshProUGUI m_watchLabel;
        private Button m_closeButton;
        private CanvasGroup m_toastGroup;
        private TextMeshProUGUI m_toastText;

        private readonly List<AdSlot> m_slots = new List<AdSlot>();
        private readonly List<Image> m_links = new List<Image>();
        private Tween m_pulseTween;
        private Tween m_autoCloseTween;
        private Sequence m_toastSequence;
        private readonly List<Tween> m_feedbackTweens = new List<Tween>();

        /// <summary>True when the popup prefab is set up (Resources/Screens/AdUnlockPopup).</summary>
        public static bool IsAvailable => Resources.Load<ScreenReference>("Screens/" + ScreenResourceName) != null;

        /// <summary>
        /// Opens the popup for <paramref name="request"/>. Returns false (and opens nothing) when the
        /// popup resource is missing, so the caller can fall back to a direct ad.
        /// </summary>
        public static bool Open(AdUnlockRequest request, Canvas callerCanvas = null)
        {
            if (request == null || !IsAvailable)
                return false;

            NeonPopupBase.EnsureSSCanvasAbove(callerCanvas);
            Core.Add<AdUnlockPopupController>(
                ScreenResourceName,
                showAnimation: "ScaleShow",
                hideAnimation: "ScaleHide",
                useExistingScreen: true,
                onScreenLoad: popup => popup.Setup(request),
                hasShield: true,
                shieldAlpha: 0.78f,
                hideTopScreen: false);
            return true;
        }

        /// <summary>
        /// Unlock flow shared by outfits and house upgrades: a one-ad item plays the ad right away,
        /// an item that takes 2+ ads opens this popup to show the progress.
        /// </summary>
        public static void WatchOrOpen(AdUnlockRequest request, Canvas callerCanvas, Action<string> showToast)
        {
            if (request == null)
                return;

            if (request.AdsRequired > 1 && Open(request, callerCanvas))
                return;

            if (!AdsController.IsRewardedReady)
            {
                showToast?.Invoke(Localizes.GetString(LocalizedKey.TEXT_AD_NOT_READY));
                return;
            }

            AdsController.EnsureInstance().ShowRewardedAd(() =>
            {
                bool unlockedNow = request.RecordWatch != null && request.RecordWatch();
                request.OnWatched?.Invoke(unlockedNow);
            });
        }

        private void OnEnable()
        {
            m_isClosing = false;
            AdsController.RewardedAvailabilityChanged += RefreshWatchButton;
        }

        private void OnDisable()
        {
            AdsController.RewardedAvailabilityChanged -= RefreshWatchButton;
            KillTweens();
        }

        private void OnDestroy()
        {
            KillTweens();
            if (m_watchButton != null) m_watchButton.onClick.RemoveListener(OnClickWatch);
            if (m_closeButton != null) m_closeButton.onClick.RemoveListener(OnClickClose);
        }

        public void Setup(AdUnlockRequest request)
        {
            m_request = request;
            m_isClosing = false;
            m_waitingForAd = false;
            m_unlocked = false;
            KillTweens();
            BuildIfNeeded();

            m_titleText.text = Localizes.GetString(LocalizedKey.TITLE_AD_UNLOCK);
            m_itemNameText.text = request.ItemName ?? string.Empty;
            m_subtitleText.text = request.Subtitle ?? string.Empty;
            m_previewImage.sprite = request.Preview;
            m_previewImage.enabled = request.Preview != null;
            m_previewImage.color = new Color(0.55f, 0.57f, 0.63f, 1f);
            m_previewLock.gameObject.SetActive(true);
            if (m_toastGroup != null) m_toastGroup.alpha = 0f;

            BuildSlots(Mathf.Max(1, request.AdsRequired));
            RefreshProgress(animateIndex: -1);
        }

        public void OnKeyBack()
        {
            OnClickClose();
        }

        private void OnClickClose()
        {
            if (m_isClosing)
                return;

            m_isClosing = true;
            KillTweens();
            Core.Close(this);
        }

        private void OnClickWatch()
        {
            if (m_isClosing || m_unlocked || m_waitingForAd || m_request == null)
                return;

            if (!AdsController.IsRewardedReady)
            {
                RefreshWatchButton();
                ShowToast(Localizes.GetString(LocalizedKey.TEXT_AD_NOT_READY));
                return;
            }

            m_waitingForAd = true;
            RefreshWatchButton();
            AdsController.EnsureInstance().ShowRewardedAd(HandleAdRewarded, HandleAdClosedOrFailed);
        }

        private void HandleAdClosedOrFailed()
        {
            if (this == null)
                return;

            m_waitingForAd = false;
            RefreshWatchButton();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && m_waitingForAd)
            {
                m_waitingForAd = false;
                RefreshWatchButton();
            }
        }

        private void HandleAdRewarded()
        {
            m_waitingForAd = false;
            if (this == null || m_request == null || m_unlocked)
                return;

            int before = CurrentProgress();
            bool unlockedNow = m_request.RecordWatch != null && m_request.RecordWatch();
            m_request.OnWatched?.Invoke(unlockedNow);

            if (unlockedNow)
            {
                m_unlocked = true;
                RefreshProgress(animateIndex: Mathf.Clamp(before, 0, m_slots.Count - 1));
                PlayUnlockedFeedback();
                m_autoCloseTween = DOVirtual.DelayedCall(1.1f, OnClickClose).SetUpdate(true);
                return;
            }

            RefreshProgress(animateIndex: Mathf.Clamp(CurrentProgress() - 1, 0, m_slots.Count - 1));
        }

        private int CurrentProgress()
        {
            int watched = m_request != null && m_request.GetProgress != null ? m_request.GetProgress() : 0;
            return Mathf.Clamp(watched, 0, m_slots.Count);
        }

        private void RefreshProgress(int animateIndex)
        {
            int total = m_slots.Count;
            int watched = m_unlocked ? total : CurrentProgress();

            for (int i = 0; i < total; i++)
            {
                AdSlot slot = m_slots[i];
                bool done = i < watched;
                bool next = !m_unlocked && i == watched;

                slot.Background.color = done ? ColSlotDone : next ? ColSlotNext : ColSlotPending;
                slot.Rim.color = done ? ColJade : next ? ColMagenta : new Color(ColBronze.r, ColBronze.g, ColBronze.b, 0.45f);
                slot.Icon.sprite = done ? m_spriteCheck : m_spriteAd;
                slot.Icon.enabled = slot.Icon.sprite != null;
                slot.Icon.color = done ? ColCream : next ? ColCream : new Color(1f, 1f, 1f, 0.35f);
                slot.Number.text = (i + 1).ToString();
                slot.Number.color = done ? ColJade : next ? ColCream : ColMuted;
                slot.Root.localScale = Vector3.one;

                if (i < m_links.Count)
                    m_links[i].color = i < watched - 1 || (m_unlocked && i < total - 1) ? ColLinkDone : ColLinkPending;
            }

            m_counterText.text = $"{watched}/{total}";
            m_counterText.color = m_unlocked ? ColJade : ColGold;

            int remaining = Mathf.Max(0, total - watched);
            m_remainingText.text = m_unlocked
                ? Localizes.GetString(LocalizedKey.TEXT_AD_UNLOCK_DONE)
                : Localizes.Format(LocalizedKey.TEXT_AD_UNLOCK_REMAINING_FORMAT, $"<color=#FFD15C>{remaining}</color>");
            m_remainingText.color = m_unlocked ? ColJade : ColCream;
            m_savedHintText.gameObject.SetActive(!m_unlocked);

            StartPulse(m_unlocked ? -1 : watched);

            if (animateIndex >= 0 && animateIndex < total)
            {
                RectTransform rt = m_slots[animateIndex].Root;
                rt.localScale = Vector3.one * 0.6f;
                m_feedbackTweens.Add(rt.DOScale(1f, 0.38f).SetEase(Ease.OutBack).SetUpdate(true));
            }

            RefreshWatchButton();
        }

        private void RefreshWatchButton()
        {
            if (m_watchButton == null || m_request == null)
                return;

            bool ready = AdsController.IsRewardedReady;
            bool loading = m_waitingForAd || (!ready && AdsController.IsRewardedLoading);
            int total = m_slots.Count;
            int watched = m_unlocked ? total : CurrentProgress();

            if (m_unlocked)
                m_watchLabel.text = Localizes.GetString(LocalizedKey.TEXT_AD_UNLOCK_DONE);
            else if (loading)
                m_watchLabel.text = Localizes.GetString(LocalizedKey.BUTTON_AD_LOADING);
            else
                m_watchLabel.text = Localizes.Format(LocalizedKey.BUTTON_WATCH_AD_PROGRESS_FORMAT, watched + 1, total);

            bool interactable = !m_unlocked && !m_waitingForAd && ready;
            m_watchButton.interactable = interactable;
            RewardedAdButtonState.Apply(m_watchButton, !m_unlocked && !loading && !ready);
            NeonButtonPreset preset = m_unlocked ? NeonButtonPreset.ConfirmJade : NeonButtonPreset.AdViolet;
            if (!UIKitSkinSO.ApplyButtonSkin(m_watchButtonImage, preset))
                m_watchButtonImage.color = m_unlocked ? new Color(0.07f, 0.30f, 0.22f, 1f) : new Color(0.36f, 0.08f, 0.26f, 1f);
        }

        private void PlayUnlockedFeedback()
        {
            m_previewLock.gameObject.SetActive(false);
            m_feedbackTweens.Add(m_previewImage.DOColor(Color.white, 0.3f).SetUpdate(true));
            RectTransform previewRt = m_previewImage.rectTransform;
            previewRt.localScale = Vector3.one;
            m_feedbackTweens.Add(previewRt.DOPunchScale(Vector3.one * 0.14f, 0.45f, 6, 0.6f).SetUpdate(true));
            m_titleText.text = Localizes.GetString(LocalizedKey.TEXT_AD_UNLOCK_DONE);
        }

        private void StartPulse(int index)
        {
            m_pulseTween?.Kill();
            m_pulseTween = null;
            if (index < 0 || index >= m_slots.Count)
                return;

            RectTransform rt = m_slots[index].Root;
            rt.localScale = Vector3.one;
            m_pulseTween = rt.DOScale(1.1f, 0.55f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
        }

        private void ShowToast(string message)
        {
            if (m_toastGroup == null)
                return;

            m_toastText.text = message;
            m_toastSequence?.Kill();
            m_toastGroup.alpha = 0f;
            m_toastSequence = DOTween.Sequence()
                .SetUpdate(true)
                .Append(m_toastGroup.DOFade(1f, 0.16f))
                .AppendInterval(1.3f)
                .Append(m_toastGroup.DOFade(0f, 0.25f));
        }

        private void KillTweens()
        {
            m_pulseTween?.Kill();
            m_pulseTween = null;
            m_autoCloseTween?.Kill();
            m_autoCloseTween = null;
            m_toastSequence?.Kill();
            m_toastSequence = null;
            for (int i = 0; i < m_feedbackTweens.Count; i++)
                m_feedbackTweens[i]?.Kill();
            m_feedbackTweens.Clear();
        }

        // ---------- Layout (built once, in code) ----------

        private void BuildIfNeeded()
        {
            if (m_built)
                return;
            m_built = true;

            RectTransform root = (RectTransform)transform;
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            UIKitSkinSO kit = UIKitSkinSO.Instance;

            // Panel
            m_panel = NewRect("Panel", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(740f, 1000f));
            Image panelImage = AddImage(m_panel, kit != null ? kit.Panel : null, ColPanelFill);
            if (kit != null && kit.Panel != null) panelImage.color = Color.white;
            panelImage.raycastTarget = true;

            // Header plate + title
            RectTransform header = NewRect("Header", m_panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -6f), new Vector2(600f, 104f));
            Sprite headerSprite = kit != null ? kit.GetHeader(PopupHeaderTone.Amber) : null;
            Image headerImage = AddImage(header, headerSprite, headerSprite != null ? Color.white : new Color(0.30f, 0.20f, 0.06f, 1f));
            headerImage.raycastTarget = false;
            m_titleText = AddText(NewStretch("Title", header, new Vector2(24f, 8f), new Vector2(-24f, -8f)), 40f, ColCream, FontStyles.Bold);

            // Close button
            RectTransform closeRt = NewRect("BtnClose", m_panel, new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(-34f, -34f), new Vector2(82f, 82f));
            Image closeImage = AddImage(closeRt, null, new Color(0.20f, 0.07f, 0.10f, 1f));
            UIKitSkinSO.ApplyButtonSkin(closeImage, NeonButtonPreset.NeutralSlate);
            m_closeButton = closeRt.gameObject.AddComponent<Button>();
            m_closeButton.targetGraphic = closeImage;
            m_closeButton.onClick.AddListener(OnClickClose);
            AddText(NewStretch("X", closeRt, Vector2.zero, Vector2.zero), 40f, ColCream, FontStyles.Bold).text = "X";

            // Preview frame
            RectTransform frame = NewRect("PreviewFrame", m_panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(320f, 320f));
            AddImage(frame, null, ColBronze).raycastTarget = false;
            RectTransform frameInner = NewStretch("Inner", frame, new Vector2(5f, 5f), new Vector2(-5f, -5f));
            AddImage(frameInner, null, new Color(0.10f, 0.08f, 0.13f, 1f)).raycastTarget = false;
            m_previewImage = AddImage(NewStretch("Preview", frameInner, new Vector2(10f, 10f), new Vector2(-10f, -10f)), null, Color.white);
            m_previewImage.preserveAspect = true;
            m_previewImage.raycastTarget = false;
            RectTransform lockRt = NewRect("Lock", frame, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-30f, 30f), new Vector2(72f, 72f));
            AddImage(lockRt, null, ColMagenta).raycastTarget = false;
            Image lockIcon = AddImage(NewStretch("Icon", lockRt, new Vector2(14f, 14f), new Vector2(-14f, -14f)), m_spriteLock, ColCream);
            lockIcon.preserveAspect = true;
            lockIcon.raycastTarget = false;
            m_previewLock = lockRt.GetComponent<Image>();

            // Item name + subtitle
            m_itemNameText = AddText(NewRect("ItemName", m_panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -446f), new Vector2(660f, 56f)), 40f, ColCream, FontStyles.Bold);
            m_subtitleText = AddText(NewRect("Subtitle", m_panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -502f), new Vector2(660f, 40f)), 26f, ColGold, FontStyles.Normal);

            // Ad slots row + counter
            m_slotRow = NewRect("AdSlots", m_panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -556f), new Vector2(660f, SlotSize + 10f));
            m_counterText = AddText(NewRect("Counter", m_panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -684f), new Vector2(300f, 44f)), 34f, ColGold, FontStyles.Bold);

            // Messages
            m_remainingText = AddText(NewRect("Remaining", m_panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -734f), new Vector2(660f, 48f)), 30f, ColCream, FontStyles.Bold);
            m_savedHintText = AddText(NewRect("SavedHint", m_panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -784f), new Vector2(660f, 40f)), 22f, ColMuted, FontStyles.Italic);
            m_savedHintText.text = Localizes.GetString(LocalizedKey.TEXT_AD_UNLOCK_SAVED);

            // Watch button
            RectTransform watchRt = NewRect("BtnWatchAd", m_panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 44f), new Vector2(480f, 112f));
            m_watchButtonImage = AddImage(watchRt, null, new Color(0.36f, 0.08f, 0.26f, 1f));
            m_watchButton = watchRt.gameObject.AddComponent<Button>();
            m_watchButton.targetGraphic = m_watchButtonImage;
            m_watchButton.onClick.AddListener(OnClickWatch);
            Image adIcon = AddImage(NewRect("Icon", watchRt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34f, 0f), new Vector2(60f, 60f)), m_spriteAd, Color.white);
            adIcon.preserveAspect = true;
            adIcon.raycastTarget = false;
            adIcon.enabled = m_spriteAd != null;
            m_watchLabel = AddText(NewStretch("Label", watchRt, new Vector2(104f, 6f), new Vector2(-24f, -6f)), 36f,
                kit != null ? kit.ButtonLabelColor : ColCream, FontStyles.Bold);

            // Toast
            RectTransform toastRt = NewRect("Toast", m_panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(620f, 70f));
            AddImage(toastRt, null, new Color(0.03f, 0.04f, 0.06f, 0.94f)).raycastTarget = false;
            m_toastGroup = toastRt.gameObject.AddComponent<CanvasGroup>();
            m_toastGroup.alpha = 0f;
            m_toastGroup.blocksRaycasts = false;
            m_toastText = AddText(NewStretch("Text", toastRt, new Vector2(16f, 4f), new Vector2(-16f, -4f)), 26f, ColCream, FontStyles.Bold);
        }

        private void BuildSlots(int count)
        {
            for (int i = 0; i < m_slots.Count; i++)
                Destroy(m_slots[i].Root.gameObject);
            for (int i = 0; i < m_links.Count; i++)
                Destroy(m_links[i].gameObject);
            m_slots.Clear();
            m_links.Clear();

            float width = count * SlotSize + (count - 1) * SlotGap;
            float startX = -width * 0.5f + SlotSize * 0.5f;

            // Links first so the slots draw over them.
            for (int i = 0; i < count - 1; i++)
            {
                float x = startX + i * (SlotSize + SlotGap) + (SlotSize + SlotGap) * 0.5f;
                RectTransform linkRt = NewRect("Link" + i, m_slotRow, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 0f), new Vector2(SlotGap + 12f, 10f));
                Image link = AddImage(linkRt, null, ColLinkPending);
                link.raycastTarget = false;
                m_links.Add(link);
            }

            for (int i = 0; i < count; i++)
            {
                float x = startX + i * (SlotSize + SlotGap);
                RectTransform slotRt = NewRect("Slot" + (i + 1), m_slotRow, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 0f), new Vector2(SlotSize, SlotSize));
                Image rim = AddImage(slotRt, null, ColBronze);
                rim.raycastTarget = false;
                Image bg = AddImage(NewStretch("Fill", slotRt, new Vector2(5f, 5f), new Vector2(-5f, -5f)), null, ColSlotPending);
                bg.raycastTarget = false;
                Image icon = AddImage(NewRect("Icon", slotRt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 8f), new Vector2(56f, 56f)), m_spriteAd, Color.white);
                icon.preserveAspect = true;
                icon.raycastTarget = false;
                TextMeshProUGUI number = AddText(NewRect("Number", slotRt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 6f), new Vector2(SlotSize, 30f)), 22f, ColMuted, FontStyles.Bold);

                m_slots.Add(new AdSlot { Root = slotRt, Background = bg, Rim = rim, Icon = icon, Number = number });
            }
        }

        private static RectTransform NewRect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 anchoredPos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            return rt;
        }

        private static RectTransform NewStretch(string name, Transform parent, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        private static Image AddImage(RectTransform rt, Sprite sprite, Color color)
        {
            var image = rt.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            if (sprite != null && sprite.border != Vector4.zero)
                image.type = Image.Type.Sliced;
            image.color = color;
            return image;
        }

        private TextMeshProUGUI AddText(RectTransform rt, float size, Color color, FontStyles style)
        {
            var text = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (m_font != null) text.font = m_font;
            text.fontSize = size;
            text.enableAutoSizing = true;
            text.fontSizeMin = Mathf.Max(14f, size * 0.55f);
            text.fontSizeMax = size;
            text.color = color;
            text.fontStyle = style;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }
    }
}
