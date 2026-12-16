using DG.Tweening;
using NTGH.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NTGH.Teammates
{
    /// <summary>
    /// Reusable UI view for a Teammate Card.
    /// Separates the reusable card frame/theme (Attack = red, Support = blue) from the character portrait,
    /// so a single card frame design can render any teammate character in both Battle HUD and Home Shop.
    /// </summary>
    public class TeammateCardView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Image m_cardBackground;
        [SerializeField] private Image m_cardBorder;
        [SerializeField] private Image m_portraitImage;
        [SerializeField] private AspectRatioFitter m_portraitFitter;
        [SerializeField] private TextMeshProUGUI m_txtName;
        [SerializeField] private TextMeshProUGUI m_txtStat;
        [SerializeField] private Image m_typeBadgeBg;
        [SerializeField] private TextMeshProUGUI m_txtTypeBadge;
        [SerializeField] private Image m_miniBarFill;
        [SerializeField] private GameObject m_emptyIndicator;
        [SerializeField] private GameObject m_badgeNew;
        [SerializeField] private bool m_openDetailOnClick = true;

        [Header("Collectible Card Layers (optional)")]
        [Tooltip("Name strip at the bottom; gets the theme's nameplate sprite.")]
        [SerializeField] private Image m_nameplate;
        [Tooltip("RA TRẬN tag shown while the card is in the squad.")]
        [SerializeField] private GameObject m_deployedTag;
        [Tooltip("Pill behind the stat text; hidden with the stat on empty slots.")]
        [SerializeField] private GameObject m_statPill;

        private static readonly Color ColAttackBg = new Color(0.32f, 0.06f, 0.08f, 0.96f);
        private static readonly Color ColManaBorder = new Color(0.247f, 0.722f, 1f, 1f); // #3FB8FF
        private static readonly Color ColManaBg = new Color(0.03f, 0.10f, 0.26f, 0.96f);
        private static readonly Color ColSupportBg = new Color(0.05f, 0.16f, 0.28f, 0.96f);
        private static readonly Color ColHealBg = new Color(0.04f, 0.22f, 0.12f, 0.96f);
        private static readonly Color ColEmptyBg = new Color(0.06f, 0.07f, 0.10f, 0.65f);
        private static readonly Color ColAttackBorder = new Color(0.92f, 0.26f, 0.24f, 1f);
        private static readonly Color ColSupportBorder = new Color(0.20f, 0.72f, 0.96f, 1f);
        private static readonly Color ColHealBorder = new Color(0.18f, 0.90f, 0.54f, 1f);
        private static readonly Color ColEmptyBorder = new Color(0.38f, 0.42f, 0.48f, 0.55f);
        private static readonly Color ColNewBadgeBg = new Color(0.96f, 0.22f, 0.28f, 1f);
        private static readonly Color ColNewBadgeText = new Color(1f, 0.96f, 0.72f, 1f);

        public CharacterData CurrentCard { get; private set; }
        public TeammateCardThemeSO CurrentTheme { get; private set; }
        /// <summary>The NEW badge while it is shown on this card, otherwise null.</summary>
        public RectTransform NewBadgeRect =>
            m_showingNewBadge && m_badgeNew != null ? m_badgeNew.transform as RectTransform : null;

        public bool OpenDetailOnClick
        {
            get => m_openDetailOnClick;
            set
            {
                m_openDetailOnClick = value;
                UpdateInfoButtonVisibility();
            }
        }

        /// <summary>
        /// Lets taps through to the button or tile behind the card. Needed when a parent handles the click:
        /// this view is an IPointerClickHandler itself, so it would swallow the tap even with
        /// <see cref="OpenDetailOnClick"/> off.
        /// </summary>
        public void PassClicksToParent()
        {
            var group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
        }

        private Color m_baseBgColor = ColEmptyBg;
        private Color m_baseBorderColor = ColEmptyBorder;
        private Color m_baseBadgeColor = ColEmptyBorder;
        private Color m_basePortraitColor = Color.white;
        private Vector3 m_baseScale = Vector3.one;
        private bool m_baseScaleCached;
        private Sequence m_highlightSeq;
        private bool m_pendingSeenCheck;
        private bool m_showingNewBadge;
        private float m_portraitAreaBottomDefault = -1f;
        private bool m_artOnlyPosterMode;
        private Image m_posterEchoImage;
        private Button m_infoButton;
        private static Sprite s_infoCircleSprite;

        private void Awake()
        {
            if (m_openDetailOnClick && m_cardBackground != null)
            {
                m_cardBackground.raycastTarget = true;
            }

            if (m_badgeNew == null)
            {
                var found = transform.Find("BadgeNew");
                if (found != null) m_badgeNew = found.gameObject;
            }

            if (m_badgeNew != null)
            {
                m_badgeNew.SetActive(false);
            }
        }

        private void OnEnable()
        {
            Localizes.OnLanguageChanged += RefreshLocalizedTexts;
            if (m_pendingSeenCheck && CurrentCard != null)
            {
                EvaluateFirstSeenBadge(CurrentCard);
            }
        }

        private void OnDisable()
        {
            Localizes.OnLanguageChanged -= RefreshLocalizedTexts;
            // Once hidden after being shown, subsequent appearances are no longer the first time.
            if (m_showingNewBadge)
            {
                SetNewBadgeVisible(false);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!m_openDetailOnClick || CurrentCard == null) return;
            if (eventData != null && eventData.dragging) return;

            if (SOManager.instance != null)
            {
                SOManager.instance.PlayAudio("Click2");
            }

            CardDetailScreenController.Open(CurrentCard, CurrentTheme, GetComponentInParent<Canvas>());
        }

        // Empty-slot label: a template read again on a language change; m_emptyLabelText is a fixed caller string.
        private ContentText m_emptyLabel;
        private object[] m_emptyLabelArgs;
        private string m_emptyLabelText;

        /// <summary>Shows <paramref name="card"/>, or an empty slot labelled <paramref name="emptyLabel"/> (default "TRỐNG").</summary>
        public void Bind(CharacterData card, TeammateCardThemeSO theme = null, string emptyLabel = null)
        {
            m_emptyLabel = null;
            m_emptyLabelArgs = null;
            m_emptyLabelText = emptyLabel;
            BindInternal(card, theme);
        }

        /// <summary>As <see cref="Bind(CharacterData, TeammateCardThemeSO, string)"/>, with a localized empty-slot label.</summary>
        public void Bind(CharacterData card, TeammateCardThemeSO theme, ContentText emptyLabel, params object[] args)
        {
            m_emptyLabel = emptyLabel;
            m_emptyLabelArgs = args;
            m_emptyLabelText = null;
            BindInternal(card, theme);
        }

        private string EmptyLabel
        {
            get
            {
                if (!string.IsNullOrEmpty(m_emptyLabelText)) return m_emptyLabelText;
                ContentText label = m_emptyLabel ?? UITexts.CardEmpty;
                return m_emptyLabelArgs != null && m_emptyLabelArgs.Length > 0 ? label.Format(m_emptyLabelArgs) : label.Get();
            }
        }

        /// <summary>Rewrites the texts in the current language (name, stat line, type badge or empty label).</summary>
        private void RefreshLocalizedTexts()
        {
            if (CurrentCard == null)
            {
                if (m_txtName != null) m_txtName.text = EmptyLabel;
                return;
            }

            if (m_txtName != null) m_txtName.text = CurrentCard.DisplayName;
            if (m_txtStat != null) m_txtStat.text = CurrentCard.GetStatShortText();
            if (m_txtTypeBadge != null) m_txtTypeBadge.text = GetTypeLabel(CurrentTheme, CurrentCard.CardType);
        }

        private static string GetTypeLabel(TeammateCardThemeSO theme, TeammateCardType type)
        {
            return theme != null && !string.IsNullOrEmpty(theme.TypeLabel) ? theme.TypeLabel : GetFallbackTypeLabel(type);
        }

        private void BindInternal(CharacterData card, TeammateCardThemeSO theme)
        {
            KillHighlightTween(restoreVisuals: false);
            CacheBaseScale();
            CurrentCard = card;
            CurrentTheme = theme;

            if (card == null)
            {
                ApplyEmptyState(EmptyLabel);
                return;
            }

            if (m_emptyIndicator != null) m_emptyIndicator.SetActive(false);

            Color fallbackBorder = GetFallbackTypeColor(card.CardType);

            if (m_cardBackground != null)
            {
                if (theme != null && theme.CardBackgroundSprite != null)
                {
                    m_cardBackground.sprite = theme.CardBackgroundSprite;
                    m_cardBackground.type = Image.Type.Simple;
                    m_cardBackground.color = theme.BackgroundTint;
                }
                else
                {
                    m_cardBackground.color = GetFallbackBgColor(card.CardType);
                }
            }

            if (m_cardBorder != null)
            {
                if (theme != null && theme.CardBorderSprite != null)
                {
                    m_cardBorder.sprite = theme.CardBorderSprite;
                    m_cardBorder.type = theme.CardBorderSprite.border.sqrMagnitude > 0f
                        ? Image.Type.Sliced
                        : Image.Type.Simple;
                }
                m_cardBorder.color = theme != null ? theme.BorderTint : fallbackBorder;
            }

            if (m_nameplate != null)
            {
                bool hasNameplate = theme != null && theme.NameplateSprite != null;
                m_nameplate.enabled = hasNameplate;
                if (hasNameplate)
                {
                    m_nameplate.sprite = theme.NameplateSprite;
                    m_nameplate.type = theme.NameplateSprite.border.sqrMagnitude > 0f
                        ? Image.Type.Sliced
                        : Image.Type.Simple;
                    m_nameplate.color = Color.white;
                }
            }

            if (m_portraitImage != null)
            {
                m_portraitImage.enabled = card.Avatar != null;
                m_portraitImage.sprite = card.Avatar;
                m_portraitImage.color = Color.white;
                if (m_portraitFitter != null && card.Avatar != null)
                {
                    m_portraitFitter.aspectRatio = card.Avatar.rect.width / card.Avatar.rect.height;
                }
            }

            if (m_txtName != null)
            {
                m_txtName.text = card.DisplayName;
                m_txtName.color = Color.white;
            }

            if (m_txtStat != null)
            {
                m_txtStat.gameObject.SetActive(true);
                m_txtStat.text = card.GetStatShortText();
            }
            if (m_statPill != null) m_statPill.SetActive(true);

            bool hasBadgeIcon = theme != null && theme.TypeBadgeSprite != null;

            if (m_typeBadgeBg != null)
            {
                m_typeBadgeBg.gameObject.SetActive(true);
                if (hasBadgeIcon)
                {
                    // The bronze badge sprite already carries the type color and icon.
                    m_typeBadgeBg.sprite = theme.TypeBadgeSprite;
                    m_typeBadgeBg.type = Image.Type.Simple;
                    m_typeBadgeBg.preserveAspect = true;
                    m_typeBadgeBg.color = Color.white;
                }
                else
                {
                    m_typeBadgeBg.color = theme != null ? theme.BadgeColor : fallbackBorder;
                }
            }

            if (m_txtTypeBadge != null)
            {
                m_txtTypeBadge.gameObject.SetActive(!hasBadgeIcon);
                m_txtTypeBadge.text = GetTypeLabel(theme, card.CardType);
            }

            if (m_miniBarFill != null)
            {
                m_miniBarFill.enabled = true;
                m_miniBarFill.fillAmount = 1f;
                m_miniBarFill.color = theme != null ? theme.BarFillColor : fallbackBorder;
            }

            CacheBaseColors();
            ApplyArtOnlyVisuals();
            UpdateInfoButtonVisibility();
            EvaluateFirstSeenBadge(card);
        }

        /// <summary>
        /// When enabled, shows pure character poster artwork with zero text clutter (no nameplate,
        /// stat pill, or type badge text) while keeping a compact 'i' info button and deployed indicator.
        /// </summary>
        public void SetArtOnlyPosterMode(bool artOnly)
        {
            m_artOnlyPosterMode = artOnly;
            ApplyArtOnlyVisuals();
            UpdateInfoButtonVisibility();
        }

        private void UpdateInfoButtonVisibility()
        {
            bool showInfo = m_artOnlyPosterMode && m_openDetailOnClick && CurrentCard != null;
            if (!showInfo)
            {
                if (m_infoButton != null) m_infoButton.gameObject.SetActive(false);
                return;
            }

            EnsureInfoButton();
            if (m_infoButton != null)
            {
                m_infoButton.gameObject.SetActive(true);
                m_infoButton.transform.SetAsLastSibling();
            }
        }

        private void EnsureInfoButton()
        {
            if (m_infoButton != null) return;

            if (s_infoCircleSprite == null)
            {
                const int sz = 48;
                var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear
                };
                var pixels = new Color32[sz * sz];
                float half = (sz - 1) * 0.5f;
                float r = half - 1f;
                for (int y = 0; y < sz; y++)
                {
                    for (int x = 0; x < sz; x++)
                    {
                        float d = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half));
                        float a = Mathf.Clamp01(r - d + 0.5f);
                        pixels[y * sz + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                    }
                }
                tex.SetPixels32(pixels);
                tex.Apply(false, true);
                s_infoCircleSprite = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 100f);
            }

            var btnGo = new GameObject("BtnCardInfo", typeof(RectTransform));
            var btnRt = btnGo.GetComponent<RectTransform>();
            btnRt.SetParent(transform, false);
            btnRt.anchorMin = new Vector2(1f, 0f);
            btnRt.anchorMax = new Vector2(1f, 0f);
            btnRt.pivot = new Vector2(1f, 0f);
            btnRt.anchoredPosition = new Vector2(-8f, 8f);
            btnRt.sizeDelta = new Vector2(34f, 34f);

            var ringImg = btnGo.AddComponent<Image>();
            ringImg.sprite = s_infoCircleSprite;
            ringImg.color = new Color(0.95f, 0.80f, 0.42f, 0.95f);

            var innerGo = new GameObject("Inner", typeof(RectTransform));
            var innerRt = innerGo.GetComponent<RectTransform>();
            innerRt.SetParent(btnRt, false);
            innerRt.anchorMin = Vector2.zero;
            innerRt.anchorMax = Vector2.one;
            innerRt.offsetMin = new Vector2(2f, 2f);
            innerRt.offsetMax = new Vector2(-2f, -2f);
            var bgImg = innerGo.AddComponent<Image>();
            bgImg.sprite = s_infoCircleSprite;
            bgImg.color = new Color(0.08f, 0.09f, 0.14f, 0.92f);
            bgImg.raycastTarget = false;

            var txtGo = new GameObject("Label", typeof(RectTransform));
            var txtRt = txtGo.GetComponent<RectTransform>();
            txtRt.SetParent(innerRt, false);
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = Vector2.zero;
            txtRt.offsetMax = Vector2.zero;
            var tmp = txtGo.AddComponent<TextMeshProUGUI>();
            if (m_txtName != null && m_txtName.font != null) tmp.font = m_txtName.font;
            tmp.text = "i";
            tmp.fontSize = 18f;
            tmp.fontStyle = FontStyles.Bold | FontStyles.Italic;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.98f, 0.88f, 0.58f, 1f);
            tmp.raycastTarget = false;

            m_infoButton = btnGo.AddComponent<Button>();
            m_infoButton.targetGraphic = ringImg;
            m_infoButton.onClick.AddListener(OpenDetailFromInfoButton);
        }

        private void OpenDetailFromInfoButton()
        {
            if (CurrentCard == null) return;
            if (SOManager.instance != null)
            {
                SOManager.instance.PlayAudio("Click2");
            }
            CardDetailScreenController.Open(CurrentCard, CurrentTheme, GetComponentInParent<Canvas>());
        }

        private void ApplyArtOnlyVisuals()
        {
            bool hideChrome = m_artOnlyPosterMode && CurrentCard != null;

            if (m_txtName != null) m_txtName.gameObject.SetActive(!hideChrome);
            if (m_txtStat != null) m_txtStat.gameObject.SetActive(!hideChrome && CurrentCard != null);
            if (m_statPill != null) m_statPill.SetActive(!hideChrome && CurrentCard != null);
            if (m_nameplate != null) m_nameplate.enabled = !hideChrome && CurrentTheme != null && CurrentTheme.NameplateSprite != null;
            if (m_typeBadgeBg != null) m_typeBadgeBg.gameObject.SetActive(!hideChrome && CurrentCard != null);
            if (m_txtTypeBadge != null)
            {
                bool hasBadgeIcon = CurrentTheme != null && CurrentTheme.TypeBadgeSprite != null;
                m_txtTypeBadge.gameObject.SetActive(!hideChrome && CurrentCard != null && !hasBadgeIcon);
            }
            if (m_miniBarFill != null) m_miniBarFill.enabled = !hideChrome && CurrentCard != null;

            if (m_portraitImage != null)
            {
                var portraitArea = m_portraitImage.rectTransform.parent as RectTransform;
                if (portraitArea != null && portraitArea != transform)
                {
                    if (m_portraitAreaBottomDefault < 0f)
                    {
                        m_portraitAreaBottomDefault = portraitArea.anchorMin.y;
                    }
                    Vector2 anchorMin = portraitArea.anchorMin;
                    anchorMin.y = hideChrome ? 0f : m_portraitAreaBottomDefault;
                    portraitArea.anchorMin = anchorMin;
                }

                if (hideChrome)
                {
                    EnsurePosterEchoImage();
                    if (m_posterEchoImage != null)
                    {
                        m_posterEchoImage.sprite = CurrentCard.Avatar;
                        m_posterEchoImage.enabled = CurrentCard.Avatar != null;
                    }
                }
                else if (m_posterEchoImage != null)
                {
                    m_posterEchoImage.enabled = false;
                }
            }
        }

        private void EnsurePosterEchoImage()
        {
            if (m_posterEchoImage != null || m_portraitImage == null) return;
            Transform parent = m_portraitImage.transform.parent;
            if (parent == null) return;

            var go = new GameObject("PosterEchoPortrait", typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.SetSiblingIndex(m_portraitImage.transform.GetSiblingIndex());
            rt.anchorMin = new Vector2(0.15f, 0.20f);
            rt.anchorMax = new Vector2(1.18f, 1.12f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            m_posterEchoImage = go.AddComponent<Image>();
            m_posterEchoImage.preserveAspect = true;
            m_posterEchoImage.color = new Color(0.58f, 0.60f, 0.64f, 0.22f);
            m_posterEchoImage.raycastTarget = false;
        }

        /// <summary>
        /// true: show the whole portrait inside the frame (FitInParent, no cropping) and keep it
        /// above the nameplate so the plate does not cover the lower part of the character.
        /// false: fill the frame and crop the overflow (EnvelopeParent).
        /// </summary>
        public void SetPortraitFitWhole(bool fitWhole)
        {
            if (m_portraitFitter != null)
            {
                m_portraitFitter.aspectMode = fitWhole
                    ? AspectRatioFitter.AspectMode.FitInParent
                    : AspectRatioFitter.AspectMode.EnvelopeParent;
            }

            var portraitArea = m_portraitImage != null ? m_portraitImage.rectTransform.parent as RectTransform : null;
            if (portraitArea == null || portraitArea == transform || m_nameplate == null) return;

            if (m_portraitAreaBottomDefault < 0f)
            {
                m_portraitAreaBottomDefault = portraitArea.anchorMin.y;
            }

            Vector2 anchorMin = portraitArea.anchorMin;
            anchorMin.y = fitWhole
                ? Mathf.Max(m_portraitAreaBottomDefault, m_nameplate.rectTransform.anchorMax.y)
                : m_portraitAreaBottomDefault;
            portraitArea.anchorMin = anchorMin;
        }

        /// <summary>Shows the RA TRẬN tag (card is in the squad). Call after Bind.</summary>
        public void SetDeployed(bool deployed)
        {
            if (m_deployedTag != null)
            {
                m_deployedTag.SetActive(deployed && CurrentCard != null);
            }
        }

        private static Color GetFallbackTypeColor(TeammateCardType type)
        {
            if (type == TeammateCardType.Attack) return ColAttackBorder;
            if (type == TeammateCardType.ManaBoost) return ColManaBorder;
            return type.IsHeal() ? ColHealBorder : ColSupportBorder;
        }

        private static Color GetFallbackBgColor(TeammateCardType type)
        {
            if (type == TeammateCardType.Attack) return ColAttackBg;
            if (type == TeammateCardType.ManaBoost) return ColManaBg;
            return type.IsHeal() ? ColHealBg : ColSupportBg;
        }

        private static string GetFallbackTypeLabel(TeammateCardType type)
        {
            if (type == TeammateCardType.Attack) return UITexts.CardBadgeAttack.Get();
            if (type == TeammateCardType.ManaBoost) return ContentTexts.CardTypeMana.Get();
            return type.IsHeal() ? UITexts.CardBadgeHeal.Get() : UITexts.CardBadgeDefense.Get();
        }

        private void EvaluateFirstSeenBadge(CharacterData card)
        {
            if (!Application.isPlaying || card == null || string.IsNullOrEmpty(card.Id))
            {
                m_pendingSeenCheck = false;
                SetNewBadgeVisible(false);
                return;
            }

            if (!gameObject.activeInHierarchy)
            {
                m_pendingSeenCheck = true;
                SetNewBadgeVisible(false);
                return;
            }

            m_pendingSeenCheck = false;
            User.EnsureLoaded();
            if (User.data == null)
            {
                SetNewBadgeVisible(false);
                return;
            }

            bool isFirstTimeSeen = !User.data.HasSeenTeammate(card.Id);
            if (isFirstTimeSeen)
            {
                User.data.MarkTeammateSeen(card.Id);
                User.Save();
            }

            SetNewBadgeVisible(isFirstTimeSeen);
        }

        private void SetNewBadgeVisible(bool visible)
        {
            m_showingNewBadge = visible;

            if (!visible)
            {
                if (m_badgeNew != null)
                {
                    m_badgeNew.SetActive(false);
                }
                return;
            }

            EnsureNewBadge();
            if (m_badgeNew != null)
            {
                m_badgeNew.SetActive(true);
                m_badgeNew.transform.SetAsLastSibling();
            }
        }

        private void EnsureNewBadge()
        {
            if (m_badgeNew != null) return;

            var existing = transform.Find("BadgeNew");
            if (existing != null)
            {
                m_badgeNew = existing.gameObject;
                return;
            }

            var badgeGo = new GameObject("BadgeNew", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            badgeGo.layer = gameObject.layer;
            var badgeRt = badgeGo.GetComponent<RectTransform>();
            badgeRt.SetParent(transform, false);
            badgeRt.anchorMin = new Vector2(0f, 1f);
            badgeRt.anchorMax = new Vector2(0f, 1f);
            badgeRt.pivot = new Vector2(0f, 1f);
            badgeRt.anchoredPosition = new Vector2(6f, -6f);
            badgeRt.sizeDelta = new Vector2(48f, 20f);

            var bg = badgeGo.GetComponent<Image>();
            if (m_typeBadgeBg != null && m_typeBadgeBg.sprite != null)
            {
                bg.sprite = m_typeBadgeBg.sprite;
                bg.type = m_typeBadgeBg.type;
                bg.pixelsPerUnitMultiplier = m_typeBadgeBg.pixelsPerUnitMultiplier;
            }
            bg.color = ColNewBadgeBg;
            bg.raycastTarget = false;

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            labelGo.layer = gameObject.layer;
            var labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.SetParent(badgeRt, false);
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;

            var tmp = labelGo.GetComponent<TextMeshProUGUI>();
            var refTmp = m_txtTypeBadge != null ? m_txtTypeBadge : m_txtName;
            if (refTmp != null && refTmp.font != null)
            {
                tmp.font = refTmp.font;
            }
            tmp.text = UITexts.NewBadge.Get();
            tmp.fontSize = 11f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = ColNewBadgeText;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;

            m_badgeNew = badgeGo;
        }

        private void CacheBaseScale()
        {
            if (m_baseScaleCached) return;
            m_baseScale = transform.localScale;
            m_baseScaleCached = true;
        }

        private void CacheBaseColors()
        {
            if (m_cardBackground != null) m_baseBgColor = m_cardBackground.color;
            if (m_cardBorder != null) m_baseBorderColor = m_cardBorder.color;
            if (m_typeBadgeBg != null) m_baseBadgeColor = m_typeBadgeBg.color;
            if (m_portraitImage != null) m_basePortraitColor = m_portraitImage.color;
        }

        /// <summary>
        /// Fades the card out (e.g. the character is on the enemy side this level). Call after Bind.
        /// </summary>
        public void SetDimmed(bool dimmed)
        {
            var group = GetComponent<CanvasGroup>();
            if (group == null)
            {
                if (!dimmed) return;
                group = gameObject.AddComponent<CanvasGroup>();
            }
            group.alpha = dimmed ? 0.4f : 1f;
        }

        public void PlaySupportGlow()
        {
            PlayCardHighlight(
                flashBorder: new Color(0.75f, 0.98f, 1f, 1f),
                flashBg: Color.Lerp(m_baseBgColor, new Color(0.35f, 0.88f, 1f, 1f), 0.72f),
                flashPortrait: Color.Lerp(m_basePortraitColor, new Color(0.85f, 0.97f, 1f, 1f), 0.45f),
                scaleMultiplier: 1.1f,
                duration: 0.42f);
        }

        public void PlayHealPulse()
        {
            PlayCardHighlight(
                flashBorder: new Color(0.7f, 1f, 0.7f, 1f),
                flashBg: Color.Lerp(m_baseBgColor, new Color(0.35f, 0.95f, 0.45f, 1f), 0.6f),
                flashPortrait: Color.Lerp(m_basePortraitColor, new Color(0.88f, 1f, 0.88f, 1f), 0.4f),
                scaleMultiplier: 1.08f,
                duration: 0.36f);
        }

        public void PlayAttackPulse()
        {
            PlayCardHighlight(
                flashBorder: new Color(1f, 0.85f, 0.55f, 1f),
                flashBg: Color.Lerp(m_baseBgColor, new Color(1f, 0.45f, 0.25f, 1f), 0.55f),
                flashPortrait: Color.Lerp(m_basePortraitColor, new Color(1f, 0.92f, 0.82f, 1f), 0.35f),
                scaleMultiplier: 1.08f,
                duration: 0.32f);
        }

        private void PlayCardHighlight(Color flashBorder, Color flashBg, Color flashPortrait, float scaleMultiplier, float duration)
        {
            CacheBaseScale();
            KillHighlightTween(restoreVisuals: true);

            if (m_cardBorder != null) m_cardBorder.color = flashBorder;
            if (m_cardBackground != null) m_cardBackground.color = flashBg;
            if (m_typeBadgeBg != null) m_typeBadgeBg.color = Color.white;
            if (m_portraitImage != null && m_portraitImage.enabled) m_portraitImage.color = flashPortrait;

            float upTime = duration * 0.28f;
            float downTime = duration * 0.72f;

            Sequence seq = DOTween.Sequence().SetLink(gameObject);
            seq.Join(DOTween.Sequence()
                .Append(transform.DOScale(m_baseScale * scaleMultiplier, upTime).SetEase(Ease.OutQuad))
                .Append(transform.DOScale(m_baseScale, downTime).SetEase(Ease.OutBack)));

            if (m_cardBorder != null)
                seq.Join(m_cardBorder.DOColor(m_baseBorderColor, duration).SetEase(Ease.OutQuad));
            if (m_cardBackground != null)
                seq.Join(m_cardBackground.DOColor(m_baseBgColor, duration).SetEase(Ease.OutQuad));
            if (m_typeBadgeBg != null)
                seq.Join(m_typeBadgeBg.DOColor(m_baseBadgeColor, duration).SetEase(Ease.OutQuad));
            if (m_portraitImage != null && m_portraitImage.enabled)
                seq.Join(m_portraitImage.DOColor(m_basePortraitColor, duration).SetEase(Ease.OutQuad));

            seq.OnComplete(RestoreBaseVisuals);
            m_highlightSeq = seq;
        }

        private void RestoreBaseVisuals()
        {
            if (m_baseScaleCached) transform.localScale = m_baseScale;
            if (m_cardBackground != null) m_cardBackground.color = m_baseBgColor;
            if (m_cardBorder != null) m_cardBorder.color = m_baseBorderColor;
            if (m_typeBadgeBg != null) m_typeBadgeBg.color = m_baseBadgeColor;
            if (m_portraitImage != null && m_portraitImage.enabled) m_portraitImage.color = m_basePortraitColor;
        }

        public void KillHighlightTween(bool restoreVisuals = true)
        {
            m_highlightSeq?.Kill();
            m_highlightSeq = null;
            transform.DOKill();
            if (m_cardBackground != null) m_cardBackground.DOKill();
            if (m_cardBorder != null) m_cardBorder.DOKill();
            if (m_typeBadgeBg != null) m_typeBadgeBg.DOKill();
            if (m_portraitImage != null) m_portraitImage.DOKill();
            if (restoreVisuals) RestoreBaseVisuals();
        }

        private void OnDestroy()
        {
            KillHighlightTween(restoreVisuals: false);
            if (m_infoButton != null)
            {
                m_infoButton.onClick.RemoveListener(OpenDetailFromInfoButton);
            }
        }

        private void ApplyEmptyState(string emptyLabel)
        {
            m_pendingSeenCheck = false;
            SetNewBadgeVisible(false);
            if (m_emptyIndicator != null) m_emptyIndicator.SetActive(true);

            if (m_cardBackground != null)
            {
                m_cardBackground.color = ColEmptyBg;
            }
            if (m_cardBorder != null)
            {
                m_cardBorder.color = ColEmptyBorder;
            }
            if (m_portraitImage != null)
            {
                m_portraitImage.enabled = false;
                m_portraitImage.sprite = null;
            }
            if (m_posterEchoImage != null)
            {
                m_posterEchoImage.enabled = false;
                m_posterEchoImage.sprite = null;
            }
            if (m_infoButton != null)
            {
                m_infoButton.gameObject.SetActive(false);
            }
            if (m_txtName != null)
            {
                m_txtName.gameObject.SetActive(true);
                m_txtName.text = emptyLabel;
                m_txtName.color = new Color(0.58f, 0.64f, 0.72f, 0.75f);
            }
            if (m_txtStat != null)
            {
                m_txtStat.gameObject.SetActive(false);
            }
            if (m_statPill != null) m_statPill.SetActive(false);
            if (m_typeBadgeBg != null)
            {
                m_typeBadgeBg.gameObject.SetActive(false);
            }
            if (m_miniBarFill != null)
            {
                m_miniBarFill.enabled = false;
            }
            if (m_nameplate != null)
            {
                m_nameplate.enabled = false;
            }
            if (m_deployedTag != null)
            {
                m_deployedTag.SetActive(false);
            }
        }

        public void SetReferences(
            Image cardBackground,
            Image cardBorder,
            Image portraitImage,
            AspectRatioFitter portraitFitter,
            TextMeshProUGUI txtName,
            TextMeshProUGUI txtStat,
            Image typeBadgeBg,
            TextMeshProUGUI txtTypeBadge,
            Image miniBarFill,
            GameObject badgeNew = null)
        {
            m_cardBackground = cardBackground;
            m_cardBorder = cardBorder;
            m_portraitImage = portraitImage;
            m_portraitFitter = portraitFitter;
            m_txtName = txtName;
            m_txtStat = txtStat;
            m_typeBadgeBg = typeBadgeBg;
            m_txtTypeBadge = txtTypeBadge;
            m_miniBarFill = miniBarFill;
            if (badgeNew != null) m_badgeNew = badgeNew;
        }

        public void SetCollectibleReferences(Image nameplate, GameObject deployedTag, GameObject statPill = null)
        {
            m_nameplate = nameplate;
            m_deployedTag = deployedTag;
            m_statPill = statPill;
        }
    }
}
