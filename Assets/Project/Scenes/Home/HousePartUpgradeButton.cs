using System;
using DG.Tweening;
using NTGH.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Compact icon-only Neon 90s upgrade arrow button anchored over a house part (Awning, Door, Wall)
/// during Home House Upgrade Mode.
/// - Displays an upward upgrade arrow with a gentle bob animation when upgradeable.
/// - Remains clickable at max level so clicking opens the "Coming Soon" notice popup.
/// - Shows the gold price of the next level in a tag under the arrow (built at runtime if not wired).
/// </summary>
[DisallowMultipleComponent]
public class HousePartUpgradeButton : MonoBehaviour
{
    [Header("Target House Part")]
    [SerializeField] private HomeHouseTheme.Part m_part = HomeHouseTheme.Part.Awning;

    [Header("UI References")]
    [SerializeField] private Button m_button;
    [SerializeField] private NeonButtonStyle m_neonStyle;
    [SerializeField] private CanvasGroup m_canvasGroup;
    [SerializeField] private Image m_arrowIcon;
    [SerializeField] private GameObject m_priceTag;
    [SerializeField] private TextMeshProUGUI m_priceLabel;

    [Header("Idle Bob Animation")]
    [SerializeField] private float m_bobDistance = 5f;
    [SerializeField] private float m_bobDuration = 0.65f;

    private Action<HomeHouseTheme.Part> m_onClicked;
    private Sequence m_showHideSeq;
    private Tween m_feedbackTween;
    private Tween m_bobTween;
    private RectTransform m_rectTransform;
    private Vector2 m_baseAnchoredPos;
    private Vector2 m_arrowBasePos;
    private bool m_hasCapturedPos;
    private bool m_hasCapturedArrowPos;

    // Neon 90s palettes for upgrade arrow button states
    private static readonly Color ColAffordFill = new Color(0.05f, 0.16f, 0.22f, 0.92f);
    private static readonly Color ColAffordOuter = new Color(0.16f, 0.92f, 0.88f, 1f);
    private static readonly Color ColAffordInner = new Color(1.00f, 0.80f, 0.30f, 1f);
    private static readonly Color ColAffordArrow = new Color(1.00f, 0.92f, 0.45f, 1f);

    private static readonly Color ColLockedFill = new Color(0.20f, 0.06f, 0.10f, 0.92f);
    private static readonly Color ColLockedOuter = new Color(1.00f, 0.32f, 0.44f, 1f);
    private static readonly Color ColLockedInner = new Color(1.00f, 0.68f, 0.30f, 0.90f);
    private static readonly Color ColLockedArrow = new Color(1.00f, 0.60f, 0.64f, 1f);

    private static readonly Color ColMaxFill = new Color(0.06f, 0.16f, 0.13f, 0.88f);
    private static readonly Color ColMaxOuter = new Color(0.24f, 0.90f, 0.56f, 0.92f);
    private static readonly Color ColMaxInner = new Color(1.00f, 0.82f, 0.35f, 0.85f);
    private static readonly Color ColMaxArrow = new Color(0.52f, 1.00f, 0.76f, 0.95f);

    private static readonly Color ColPriceAfford = new Color(1.00f, 0.86f, 0.36f, 1f);
    private static readonly Color ColPriceLocked = new Color(1.00f, 0.52f, 0.58f, 1f);
    private static readonly Color ColPriceAd = new Color(1.00f, 0.62f, 0.84f, 1f);

    public HomeHouseTheme.Part Part => m_part;

    private void Awake()
    {
        m_rectTransform = GetComponent<RectTransform>();
        if (m_button == null)
            m_button = GetComponent<Button>();
        if (m_neonStyle == null)
            m_neonStyle = GetComponent<NeonButtonStyle>();
        if (m_canvasGroup == null)
            m_canvasGroup = GetComponent<CanvasGroup>();

        CaptureBasePosition();
        CaptureArrowBasePosition();

        if (m_button != null)
            m_button.onClick.AddListener(HandleClicked);
    }

    private void OnDisable()
    {
        StopArrowBob();
    }

    private void OnDestroy()
    {
        KillTweens();
        if (m_button != null)
            m_button.onClick.RemoveListener(HandleClicked);
    }

    public void Bind(Action<HomeHouseTheme.Part> onClicked)
    {
        m_onClicked = onClicked;
    }

    public void Refresh(HomeHouseTheme houseTheme, int playerGold)
    {
        if (houseTheme == null)
            return;

        HomeHouseTheme.Level currentLevel = houseTheme.GetPartLevel(m_part);
        bool isMax = currentLevel >= HomeHouseTheme.Level.Renovated;

        // Keep button interactable even at max level so clicking shows the "Coming Soon" dialog.
        if (m_button != null)
            m_button.interactable = true;

        if (isMax)
        {
            if (m_neonStyle != null)
            {
                m_neonStyle.SetPalette(ColMaxFill, ColMaxOuter, ColMaxInner, ColMaxArrow, Color.white);
            }
            else if (m_arrowIcon != null)
            {
                m_arrowIcon.color = ColMaxArrow;
            }

            StopArrowBob();
            SetPrice(null, ColPriceAfford);
        }
        else
        {
            HomeHouseTheme.Level nextLevel = (HomeHouseTheme.Level)((int)currentLevel + 1);
            HomeHouseTheme.HouseItemSpec spec = HomeHouseTheme.GetItemSpec(m_part, nextLevel);
            bool alreadyUnlocked = houseTheme.IsPartLevelUnlocked(m_part, nextLevel);
            bool byAd = spec.UnlockMethod == CustomizeUnlockMethod.WatchAd;
            // A rewarded-ad upgrade is always reachable, so it keeps the "can upgrade" palette.
            bool canAfford = alreadyUnlocked || byAd || playerGold >= spec.PriceGold;

            // An already-bought level is applied for free, so it has no price to show.
            // An ad upgrade shows its ad progress (e.g. "QC 1/3") instead of a price.
            string tag = alreadyUnlocked ? null
                : byAd ? Localizes.Format(LocalizedKey.LABEL_AD_PROGRESS_FORMAT, houseTheme.GetAdProgress(m_part, nextLevel), spec.AdsRequired)
                : $"{spec.PriceGold:N0}$";
            SetPrice(tag, byAd ? ColPriceAd : canAfford ? ColPriceAfford : ColPriceLocked);

            if (m_neonStyle != null)
            {
                if (canAfford)
                    m_neonStyle.SetPalette(ColAffordFill, ColAffordOuter, ColAffordInner, ColAffordArrow, Color.white);
                else
                    m_neonStyle.SetPalette(ColLockedFill, ColLockedOuter, ColLockedInner, ColLockedArrow, Color.white);
            }
            else if (m_arrowIcon != null)
            {
                m_arrowIcon.color = canAfford ? ColAffordArrow : ColLockedArrow;
            }

            if (gameObject.activeInHierarchy)
                StartArrowBob();
        }
    }

    public void ShowAnimated(float delay = 0f)
    {
        CaptureBasePosition();
        CaptureArrowBasePosition();
        KillTweens();
        gameObject.SetActive(true);

        if (m_rectTransform != null)
            m_rectTransform.anchoredPosition = m_baseAnchoredPos;

        transform.localScale = Vector3.one * 0.55f;
        if (m_canvasGroup != null)
        {
            m_canvasGroup.alpha = 0f;
            m_canvasGroup.blocksRaycasts = true;
        }

        m_showHideSeq = DOTween.Sequence().SetUpdate(true);
        if (delay > 0f)
            m_showHideSeq.AppendInterval(delay);

        m_showHideSeq.Append(transform.DOScale(Vector3.one, 0.28f).SetEase(Ease.OutBack));
        if (m_canvasGroup != null)
            m_showHideSeq.Join(m_canvasGroup.DOFade(1f, 0.20f).SetEase(Ease.OutQuad));

        m_showHideSeq.OnComplete(StartArrowBob);
    }

    public void HideAnimated()
    {
        if (!gameObject.activeSelf)
            return;

        KillTweens();
        if (m_canvasGroup != null)
            m_canvasGroup.blocksRaycasts = false;

        m_showHideSeq = DOTween.Sequence().SetUpdate(true);
        m_showHideSeq.Append(transform.DOScale(Vector3.one * 0.55f, 0.20f).SetEase(Ease.InBack));
        if (m_canvasGroup != null)
            m_showHideSeq.Join(m_canvasGroup.DOFade(0f, 0.16f).SetEase(Ease.InQuad));

        m_showHideSeq.OnComplete(() =>
        {
            transform.localScale = Vector3.one;
            gameObject.SetActive(false);
        });
    }

    public void HideImmediate()
    {
        KillTweens();
        transform.localScale = Vector3.one;
        if (m_canvasGroup != null)
        {
            m_canvasGroup.alpha = 0f;
            m_canvasGroup.blocksRaycasts = false;
        }
        gameObject.SetActive(false);
    }

    public void PlayUpgradePunch()
    {
        m_feedbackTween?.Kill();
        transform.localScale = Vector3.one;
        m_feedbackTween = transform.DOPunchScale(Vector3.one * 0.18f, 0.28f, 6, 0.6f).SetUpdate(true);
    }

    public void PlayErrorShake()
    {
        CaptureBasePosition();
        m_feedbackTween?.Kill();
        if (m_rectTransform != null)
        {
            m_rectTransform.anchoredPosition = m_baseAnchoredPos;
            m_feedbackTween = m_rectTransform
                .DOShakeAnchorPos(0.30f, new Vector2(12f, 0f), 18, 0f, false, true)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    if (m_rectTransform != null)
                        m_rectTransform.anchoredPosition = m_baseAnchoredPos;
                });
        }
    }

    private void StartArrowBob()
    {
        if (m_arrowIcon == null || !Application.isPlaying || !gameObject.activeInHierarchy)
            return;

        CaptureArrowBasePosition();
        m_bobTween?.Kill();
        RectTransform arrowRt = m_arrowIcon.rectTransform;
        arrowRt.anchoredPosition = m_arrowBasePos - new Vector2(0f, m_bobDistance * 0.5f);
        m_bobTween = arrowRt
            .DOAnchorPosY(m_arrowBasePos.y + m_bobDistance * 0.5f, m_bobDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void StopArrowBob()
    {
        m_bobTween?.Kill();
        m_bobTween = null;

        if (m_arrowIcon != null && m_hasCapturedArrowPos)
            m_arrowIcon.rectTransform.anchoredPosition = m_arrowBasePos;
    }

    private void SetPrice(string text, Color color)
    {
        bool show = !string.IsNullOrEmpty(text);
        if (show)
            EnsurePriceTag();

        if (m_priceTag != null)
            m_priceTag.SetActive(show);

        if (show && m_priceLabel != null)
        {
            m_priceLabel.text = text;
            m_priceLabel.color = color;
        }
    }

    private void EnsurePriceTag()
    {
        if (m_priceTag != null && m_priceLabel != null)
            return;

        var tagGo = new GameObject("PriceTag", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var tagRt = (RectTransform)tagGo.transform;
        tagRt.SetParent(transform, false);
        tagRt.anchorMin = new Vector2(0.5f, 0f);
        tagRt.anchorMax = new Vector2(0.5f, 0f);
        tagRt.pivot = new Vector2(0.5f, 1f);
        tagRt.anchoredPosition = new Vector2(0f, -6f);
        tagRt.sizeDelta = new Vector2(150f, 46f);

        var bg = tagGo.GetComponent<Image>();
        Image frameSource = m_neonStyle != null ? m_neonStyle.FillImage : null;
        if (frameSource != null && frameSource.sprite != null)
        {
            bg.sprite = frameSource.sprite;
            bg.type = Image.Type.Sliced;
        }
        bg.color = new Color(0.04f, 0.06f, 0.09f, 0.92f);
        bg.raycastTarget = false;

        var labelGo = new GameObject("Price", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        var labelRt = (RectTransform)labelGo.transform;
        labelRt.SetParent(tagRt, false);
        labelRt.anchorMin = Vector2.zero;
        labelRt.anchorMax = Vector2.one;
        labelRt.offsetMin = new Vector2(8f, 2f);
        labelRt.offsetMax = new Vector2(-8f, -2f);

        var label = labelGo.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI fontSource = GetComponentInParent<Canvas>()?.GetComponentInChildren<TextMeshProUGUI>(true);
        if (fontSource != null && fontSource.font != null)
            label.font = fontSource.font;
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = FontStyles.Bold;
        label.enableAutoSizing = true;
        label.fontSizeMin = 16f;
        label.fontSizeMax = 30f;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;

        m_priceTag = tagGo;
        m_priceLabel = label;
    }

    private void HandleClicked()
    {
        m_onClicked?.Invoke(m_part);
    }

    private void CaptureBasePosition()
    {
        if (m_hasCapturedPos || m_rectTransform == null)
            return;

        m_baseAnchoredPos = m_rectTransform.anchoredPosition;
        m_hasCapturedPos = true;
    }

    private void CaptureArrowBasePosition()
    {
        if (m_hasCapturedArrowPos || m_arrowIcon == null)
            return;

        m_arrowBasePos = m_arrowIcon.rectTransform.anchoredPosition;
        m_hasCapturedArrowPos = true;
    }

    private void KillTweens()
    {
        m_showHideSeq?.Kill();
        m_showHideSeq = null;

        m_feedbackTween?.Kill();
        m_feedbackTween = null;

        StopArrowBob();
    }

    public void ConfigureReferences(
        HomeHouseTheme.Part part,
        Button button,
        NeonButtonStyle neonStyle,
        CanvasGroup canvasGroup,
        Image arrowIcon)
    {
        m_part = part;
        m_button = button;
        m_neonStyle = neonStyle;
        m_canvasGroup = canvasGroup;
        m_arrowIcon = arrowIcon;
    }
}
