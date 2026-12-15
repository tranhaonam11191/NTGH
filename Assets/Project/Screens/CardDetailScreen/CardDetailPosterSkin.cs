using System.Collections.Generic;
using DG.Tweening;
using NTGH.Teammates;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>
    /// Transforms <see cref="CardDetailScreenController"/> into a nearly full-screen manga poster showcase:
    /// - Initial state: 100% pure artwork (grunge halftone backdrop, faded monochrome echo portrait,
    ///   full-height character cutout, double ivory poster border) with ZERO text clutter, plus a tiny
    ///   floating 'i' info button and top-right close button.
    /// - Info toggled ON: the character glides slightly left and the manga-style text layout
    ///   (faction crest, title ribbon, bold character name, metadata strips, and scrollable combat
    ///   skill / lore / Home Hero panel) fades and slides smoothly directly ON TOP of the card image.
    /// </summary>
    public sealed class CardDetailPosterSkin
    {
        private const float CardWidth = 650f;
        private const float CardHeight = 1060f;
        private const float HeroInfoOffsetX = -152f;
        private const float HeroInfoScale = 0.94f;
        private const float AnimDuration = 0.32f;

        private static Sprite s_grungeBgSprite;
        private static Sprite s_scrimSprite;
        private static Sprite s_circleSprite;
        private static Sprite s_roundedSprite;

        private readonly RectTransform m_panel;
        private readonly Image m_panelBg;

        private Image m_posterBgImage;
        private Image m_posterGlowImage;
        private Image m_monoPortraitImage;
        private AspectRatioFitter m_monoFitter;

        private RectTransform m_heroWrap;
        private Image m_heroShadowImage;
        private Image m_heroPortraitImage;
        private AspectRatioFitter m_heroFitter;

        private CanvasGroup m_infoOverlayGroup;
        private RectTransform m_infoRightColumn;
        private RectTransform m_crestRoot;
        private TextMeshProUGUI m_txtCrestHanzi;
        private TextMeshProUGUI m_txtCrestName;

        private Image m_nickRibbonBg;
        private TextMeshProUGUI m_txtNickRibbon;
        private TextMeshProUGUI m_txtCardName;
        private Image m_metaRoleBar;
        private TextMeshProUGUI m_txtMetaRole;
        private Image m_metaFactionBar;
        private TextMeshProUGUI m_txtMetaFaction;
        private ScrollRect m_scrollRect;
        private Image m_scrollBackdrop;

        private Button m_btnInfoToggle;
        private Image m_btnInfoBg;
        private Image m_btnInfoRing;
        private TextMeshProUGUI m_txtInfoBtn;

        private bool m_initialized;
        private bool m_infoVisible;

        private Tween m_heroMoveTween;
        private Tween m_heroScaleTween;
        private Tween m_overlayFadeTween;
        private Tween m_rightSlideTween;
        private Tween m_crestSlideTween;
        private Tween m_infoPulseTween;

        public bool IsInfoVisible => m_infoVisible;

        public CardDetailPosterSkin(RectTransform panel)
        {
            m_panel = panel;
            m_panelBg = panel != null ? panel.GetComponent<Image>() : null;
        }

        public void BuildIfNeeded(
            TextMeshProUGUI txtHeaderTitle,
            Button btnClose,
            TeammateCardView cardView,
            TextMeshProUGUI txtCardName,
            TextMeshProUGUI txtTitleAndFaction,
            Image typeBadgeBg,
            Image statusBadgeBg,
            ScrollRect scrollRect,
            Button btnConfirmClose)
        {
            if (m_initialized || m_panel == null) return;
            m_initialized = true;

            EnsureProceduralSprites();

            // Hide legacy card detail chrome so the nearly full-screen poster owns the silhouette.
            SetChildActive(m_panel, "BorderOuter", false);
            SetChildActive(m_panel, "BorderInner", false);
            SetChildActive(m_panel, "ShowcaseSection", false);
            if (cardView != null) cardView.gameObject.SetActive(false);
            if (btnConfirmClose != null) btnConfirmClose.gameObject.SetActive(false);

            if (txtHeaderTitle != null)
            {
                txtHeaderTitle.gameObject.SetActive(false);
                Transform headerTr = txtHeaderTitle.transform.parent;
                if (headerTr != null && headerTr != m_panel && (btnClose == null || btnClose.transform.parent != headerTr))
                {
                    headerTr.gameObject.SetActive(false);
                }
            }

            // Size panel to fill almost the entire portrait phone screen (2:3 poster aspect).
            m_panel.anchorMin = new Vector2(0.5f, 0.5f);
            m_panel.anchorMax = new Vector2(0.5f, 0.5f);
            m_panel.pivot = new Vector2(0.5f, 0.5f);
            m_panel.anchoredPosition = Vector2.zero;
            m_panel.sizeDelta = new Vector2(CardWidth, CardHeight);

            if (m_panelBg != null)
            {
                m_panelBg.sprite = s_roundedSprite;
                m_panelBg.type = Image.Type.Sliced;
                m_panelBg.color = new Color(0.08f, 0.09f, 0.11f, 1f);
            }

            TMP_FontAsset sharedFont = txtCardName != null ? txtCardName.font
                : (txtTitleAndFaction != null ? txtTitleAndFaction.font : null);

            // Clipped poster container
            RectTransform clipRoot = CreateRect("PosterClip", m_panel);
            StretchFill(clipRoot, 0f, 0f, 0f, 0f);
            clipRoot.gameObject.AddComponent<RectMask2D>();

            // 1. Grunge Halftone Poster Background
            RectTransform bgRt = CreateRect("PosterBg", clipRoot);
            StretchFill(bgRt, 0f, 0f, 0f, 0f);
            m_posterBgImage = bgRt.gameObject.AddComponent<Image>();
            m_posterBgImage.sprite = s_grungeBgSprite;
            m_posterBgImage.type = Image.Type.Simple;
            m_posterBgImage.raycastTarget = false;

            // Subtle ambient accent tint layer
            RectTransform glowRt = CreateRect("PosterGlow", clipRoot);
            StretchFill(glowRt, 0f, 0f, 0f, 0f);
            m_posterGlowImage = glowRt.gameObject.AddComponent<Image>();
            m_posterGlowImage.sprite = s_grungeBgSprite;
            m_posterGlowImage.color = new Color(0.65f, 0.11f, 0.13f, 0.18f);
            m_posterGlowImage.raycastTarget = false;

            // 2. Giant Faded Monochrome Background Portrait (Upper-Right)
            RectTransform monoRt = CreateRect("PosterMonoPortrait", clipRoot);
            monoRt.anchorMin = new Vector2(1f, 1f);
            monoRt.anchorMax = new Vector2(1f, 1f);
            monoRt.pivot = new Vector2(0.85f, 1f);
            monoRt.anchoredPosition = new Vector2(40f, 24f);
            monoRt.sizeDelta = new Vector2(560f, 720f);
            m_monoPortraitImage = monoRt.gameObject.AddComponent<Image>();
            m_monoPortraitImage.preserveAspect = true;
            m_monoPortraitImage.color = new Color(0.55f, 0.56f, 0.58f, 0.24f);
            m_monoPortraitImage.raycastTarget = false;
            m_monoFitter = monoRt.gameObject.AddComponent<AspectRatioFitter>();
            m_monoFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;

            // 3. Foreground Character Cutout (Centered cleanly when pure art; slides left when Info opens)
            m_heroWrap = CreateRect("PosterHeroWrap", clipRoot);
            m_heroWrap.anchorMin = new Vector2(0.5f, 0f);
            m_heroWrap.anchorMax = new Vector2(0.5f, 0f);
            m_heroWrap.pivot = new Vector2(0.5f, 0f);
            m_heroWrap.anchoredPosition = new Vector2(0f, -14f);
            m_heroWrap.sizeDelta = new Vector2(620f, 940f);

            RectTransform shadowRt = CreateRect("HeroShadow", m_heroWrap);
            StretchFill(shadowRt, 10f, -10f, -8f, 8f);
            m_heroShadowImage = shadowRt.gameObject.AddComponent<Image>();
            m_heroShadowImage.preserveAspect = true;
            m_heroShadowImage.color = new Color(0f, 0f, 0f, 0.55f);
            m_heroShadowImage.raycastTarget = false;

            RectTransform heroImgRt = CreateRect("HeroPortrait", m_heroWrap);
            StretchFill(heroImgRt, 0f, 0f, 0f, 0f);
            m_heroPortraitImage = heroImgRt.gameObject.AddComponent<Image>();
            m_heroPortraitImage.preserveAspect = true;
            m_heroPortraitImage.color = Color.white;
            m_heroPortraitImage.raycastTarget = false;
            m_heroFitter = heroImgRt.gameObject.AddComponent<AspectRatioFitter>();
            m_heroFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;

            // 4. INFO OVERLAY LAYER (Hidden by default -> fades & slides onto the image on clicking 'i')
            RectTransform infoRoot = CreateRect("PosterInfoOverlay", clipRoot);
            StretchFill(infoRoot, 0f, 0f, 0f, 0f);
            m_infoOverlayGroup = infoRoot.gameObject.AddComponent<CanvasGroup>();
            m_infoOverlayGroup.alpha = 0f;
            m_infoOverlayGroup.interactable = false;
            m_infoOverlayGroup.blocksRaycasts = false;

            // Right-side readability scrim (transparent on left so character art shines, dark on right for crisp text)
            RectTransform scrimRt = CreateRect("InfoScrim", infoRoot);
            StretchFill(scrimRt, 0f, 0f, 0f, 0f);
            Image scrimImg = scrimRt.gameObject.AddComponent<Image>();
            scrimImg.sprite = s_scrimSprite;
            scrimImg.color = Color.white;
            scrimImg.raycastTarget = false;

            // 4a. Top-Left Faction Crest
            m_crestRoot = CreateRect("PosterCrest", infoRoot);
            m_crestRoot.anchorMin = new Vector2(0f, 1f);
            m_crestRoot.anchorMax = new Vector2(0f, 1f);
            m_crestRoot.pivot = new Vector2(0f, 1f);
            m_crestRoot.anchoredPosition = new Vector2(30f, -30f);
            m_crestRoot.sizeDelta = new Vector2(118f, 118f);

            RectTransform crestRingRt = CreateRect("CrestRing", m_crestRoot);
            crestRingRt.anchorMin = new Vector2(0.5f, 1f);
            crestRingRt.anchorMax = new Vector2(0.5f, 1f);
            crestRingRt.pivot = new Vector2(0.5f, 1f);
            crestRingRt.anchoredPosition = Vector2.zero;
            crestRingRt.sizeDelta = new Vector2(82f, 82f);
            Image crestCircleImg = crestRingRt.gameObject.AddComponent<Image>();
            crestCircleImg.sprite = s_circleSprite;
            crestCircleImg.color = new Color(0.08f, 0.09f, 0.12f, 0.84f);
            crestCircleImg.raycastTarget = false;

            Outline crestOutline = crestRingRt.gameObject.AddComponent<Outline>();
            crestOutline.effectColor = new Color(0.95f, 0.93f, 0.89f, 0.85f);
            crestOutline.effectDistance = new Vector2(2f, -2f);

            m_txtCrestHanzi = CreateLabel("TxtCrestHanzi", crestRingRt, sharedFont, 26f, TextAlignmentOptions.Center);
            StretchFill(m_txtCrestHanzi.rectTransform, 4f, 4f, 4f, 4f);
            m_txtCrestHanzi.fontStyle = FontStyles.Bold;
            m_txtCrestHanzi.color = new Color(0.96f, 0.94f, 0.90f, 1f);
            m_txtCrestHanzi.lineSpacing = -12f;

            m_txtCrestName = CreateLabel("TxtCrestName", m_crestRoot, sharedFont, 15f, TextAlignmentOptions.Top);
            RectTransform cnRt = m_txtCrestName.rectTransform;
            cnRt.anchorMin = new Vector2(0f, 0f);
            cnRt.anchorMax = new Vector2(1f, 0f);
            cnRt.pivot = new Vector2(0.5f, 0f);
            cnRt.anchoredPosition = new Vector2(0f, 4f);
            cnRt.sizeDelta = new Vector2(0f, 26f);
            m_txtCrestName.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            m_txtCrestName.color = new Color(0.95f, 0.93f, 0.89f, 0.95f);

            // 4b. Right Manga Poster Typography Column
            m_infoRightColumn = CreateRect("PosterRightCol", infoRoot);
            m_infoRightColumn.anchorMin = new Vector2(1f, 0f);
            m_infoRightColumn.anchorMax = new Vector2(1f, 1f);
            m_infoRightColumn.pivot = new Vector2(1f, 0.5f);
            m_infoRightColumn.offsetMin = new Vector2(-396f, 96f);
            m_infoRightColumn.offsetMax = new Vector2(-26f, -110f);

            // Nickname / Title Ribbon
            RectTransform nickRt = CreateRect("NickRibbon", m_infoRightColumn);
            nickRt.anchorMin = new Vector2(0f, 1f);
            nickRt.anchorMax = new Vector2(1f, 1f);
            nickRt.pivot = new Vector2(1f, 1f);
            nickRt.anchoredPosition = new Vector2(0f, 0f);
            nickRt.sizeDelta = new Vector2(0f, 36f);
            m_nickRibbonBg = nickRt.gameObject.AddComponent<Image>();
            m_nickRibbonBg.color = new Color(0.65f, 0.11f, 0.13f, 0.96f);
            m_nickRibbonBg.raycastTarget = false;

            if (txtTitleAndFaction != null)
            {
                m_txtNickRibbon = txtTitleAndFaction;
                RectTransform tRt = txtTitleAndFaction.rectTransform;
                tRt.SetParent(nickRt, false);
                StretchFill(tRt, 12f, 12f, 2f, 2f);
                txtTitleAndFaction.alignment = TextAlignmentOptions.MidlineRight;
                txtTitleAndFaction.fontStyle = FontStyles.Bold | FontStyles.Italic | FontStyles.UpperCase;
                txtTitleAndFaction.enableAutoSizing = true;
                txtTitleAndFaction.fontSizeMin = 13f;
                txtTitleAndFaction.fontSizeMax = 20f;
                txtTitleAndFaction.color = new Color(0.98f, 0.96f, 0.92f, 1f);
            }

            // Big Slanted Display Character Name
            if (txtCardName != null)
            {
                m_txtCardName = txtCardName;
                RectTransform nRt = txtCardName.rectTransform;
                nRt.SetParent(m_infoRightColumn, false);
                nRt.anchorMin = new Vector2(0f, 1f);
                nRt.anchorMax = new Vector2(1f, 1f);
                nRt.pivot = new Vector2(1f, 1f);
                nRt.anchoredPosition = new Vector2(0f, -40f);
                nRt.sizeDelta = new Vector2(0f, 64f);
                txtCardName.alignment = TextAlignmentOptions.MidlineRight;
                txtCardName.fontStyle = FontStyles.Bold | FontStyles.Italic | FontStyles.UpperCase;
                txtCardName.enableAutoSizing = true;
                txtCardName.fontSizeMin = 26f;
                txtCardName.fontSizeMax = 48f;
                txtCardName.color = new Color(0.97f, 0.95f, 0.91f, 1f);
                txtCardName.gameObject.SetActive(true);

                Shadow nameShadow = txtCardName.GetComponent<Shadow>() ?? txtCardName.gameObject.AddComponent<Shadow>();
                nameShadow.effectColor = new Color(0.06f, 0.06f, 0.08f, 0.92f);
                nameShadow.effectDistance = new Vector2(3f, -3f);
            }

            // Compact Metadata Strip 1 (Card Type + Stat)
            m_txtMetaRole = CreateMetaStrip("MetaStripType", m_infoRightColumn, -112f, sharedFont, out m_metaRoleBar);

            // Compact Metadata Strip 2 (Faction)
            m_txtMetaFaction = CreateMetaStrip("MetaStripFaction", m_infoRightColumn, -154f, sharedFont, out m_metaFactionBar);

            // Position Status & Type Badges cleanly along bottom-left of info overlay
            if (typeBadgeBg != null)
            {
                typeBadgeBg.gameObject.SetActive(false);
            }

            if (statusBadgeBg != null)
            {
                RectTransform sbRt = statusBadgeBg.rectTransform;
                sbRt.SetParent(infoRoot, false);
                sbRt.anchorMin = new Vector2(0f, 0f);
                sbRt.anchorMax = new Vector2(0f, 0f);
                sbRt.pivot = new Vector2(0f, 0f);
                sbRt.anchoredPosition = new Vector2(28f, 28f);
                sbRt.sizeDelta = new Vector2(190f, 38f);
                sbRt.gameObject.SetActive(true);
            }

            // Re-parent existing ScrollRect (Skill, Lore, Unlock, CardHomeHeroPanel) onto the right column!
            if (scrollRect != null)
            {
                m_scrollRect = scrollRect;

                RectTransform scrollBoxRt = CreateRect("PosterScrollBox", m_infoRightColumn);
                scrollBoxRt.anchorMin = new Vector2(0f, 0f);
                scrollBoxRt.anchorMax = new Vector2(1f, 1f);
                scrollBoxRt.offsetMin = new Vector2(0f, 0f);
                scrollBoxRt.offsetMax = new Vector2(0f, -204f);

                m_scrollBackdrop = scrollBoxRt.gameObject.AddComponent<Image>();
                m_scrollBackdrop.sprite = s_roundedSprite;
                m_scrollBackdrop.type = Image.Type.Sliced;
                m_scrollBackdrop.color = new Color(0.08f, 0.09f, 0.12f, 0.86f);

                Outline sbOutline = scrollBoxRt.gameObject.AddComponent<Outline>();
                sbOutline.effectColor = new Color(0.95f, 0.92f, 0.86f, 0.22f);
                sbOutline.effectDistance = new Vector2(1.5f, -1.5f);

                RectTransform srRt = scrollRect.GetComponent<RectTransform>();
                srRt.SetParent(scrollBoxRt, false);
                StretchFill(srRt, 10f, 10f, 10f, 10f);
                scrollRect.gameObject.SetActive(true);
            }

            // 5. Crisp Double Ivory Poster Frame (Always visible on top of art & scrim)
            CreatePosterFrame(clipRoot, "PosterFrameOuter", 12f, 4f, new Color(0.95f, 0.93f, 0.89f, 0.86f));
            CreatePosterFrame(clipRoot, "PosterFrameInner", 20f, 1.5f, new Color(0.95f, 0.93f, 0.89f, 0.36f));

            // 6. Top-Right Minimalist Close Button (re-parented cleanly)
            if (btnClose != null)
            {
                RectTransform closeRt = btnClose.GetComponent<RectTransform>();
                closeRt.SetParent(m_panel, false);
                closeRt.anchorMin = new Vector2(1f, 1f);
                closeRt.anchorMax = new Vector2(1f, 1f);
                closeRt.pivot = new Vector2(1f, 1f);
                closeRt.anchoredPosition = new Vector2(-26f, -26f);
                closeRt.sizeDelta = new Vector2(54f, 54f);
                closeRt.SetAsLastSibling();

                Image closeImg = btnClose.GetComponent<Image>();
                if (closeImg != null)
                {
                    closeImg.sprite = s_circleSprite;
                    closeImg.type = Image.Type.Simple;
                    closeImg.color = new Color(0.08f, 0.09f, 0.13f, 0.78f);
                }
            }

            // 7. Small Floating Circular 'i' Info Button (Bottom-Right Corner)
            BuildInfoToggleButton(sharedFont);
        }

        private void BuildInfoToggleButton(TMP_FontAsset sharedFont)
        {
            RectTransform btnRt = CreateRect("BtnToggleInfo", m_panel);
            btnRt.anchorMin = new Vector2(1f, 0f);
            btnRt.anchorMax = new Vector2(1f, 0f);
            btnRt.pivot = new Vector2(1f, 0f);
            btnRt.anchoredPosition = new Vector2(-28f, 28f);
            btnRt.sizeDelta = new Vector2(68f, 68f);

            m_btnInfoRing = btnRt.gameObject.AddComponent<Image>();
            m_btnInfoRing.sprite = s_circleSprite;
            m_btnInfoRing.color = new Color(0.95f, 0.80f, 0.42f, 0.95f);

            RectTransform innerRt = CreateRect("Inner", btnRt);
            StretchFill(innerRt, 4f, 4f, 4f, 4f);
            m_btnInfoBg = innerRt.gameObject.AddComponent<Image>();
            m_btnInfoBg.sprite = s_circleSprite;
            m_btnInfoBg.color = new Color(0.08f, 0.09f, 0.14f, 0.92f);
            m_btnInfoBg.raycastTarget = false;

            m_txtInfoBtn = CreateLabel("TxtInfoIcon", innerRt, sharedFont, 34f, TextAlignmentOptions.Center);
            StretchFill(m_txtInfoBtn.rectTransform, 0f, 0f, 0f, 0f);
            m_txtInfoBtn.text = "i";
            m_txtInfoBtn.fontStyle = FontStyles.Bold | FontStyles.Italic;
            m_txtInfoBtn.color = new Color(0.98f, 0.88f, 0.58f, 1f);

            m_btnInfoToggle = btnRt.gameObject.AddComponent<Button>();
            m_btnInfoToggle.targetGraphic = m_btnInfoRing;
            m_btnInfoToggle.onClick.AddListener(ToggleInfoOverlay);
            btnRt.SetAsLastSibling();
        }

        public void ApplyCard(CharacterData card, TeammateCardThemeSO theme)
        {
            if (!m_initialized || card == null) return;

            ResolvePalette(card, out Color bgTint, out Color accentColor, out string hanzi, out string crestLabel);

            if (m_posterBgImage != null) m_posterBgImage.color = bgTint;
            if (m_posterGlowImage != null) m_posterGlowImage.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.22f);
            if (m_nickRibbonBg != null) m_nickRibbonBg.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.95f);
            if (m_metaRoleBar != null) m_metaRoleBar.color = accentColor;
            if (m_metaFactionBar != null) m_metaFactionBar.color = accentColor;

            // Character artwork
            Sprite art = card.Avatar;
            if (m_heroPortraitImage != null)
            {
                m_heroPortraitImage.sprite = art;
                m_heroPortraitImage.enabled = art != null;
                if (m_heroFitter != null && art != null && art.rect.height > 0f)
                {
                    m_heroFitter.aspectRatio = art.rect.width / art.rect.height;
                }
            }

            if (m_heroShadowImage != null)
            {
                m_heroShadowImage.sprite = art;
                m_heroShadowImage.enabled = art != null;
            }

            if (m_monoPortraitImage != null)
            {
                m_monoPortraitImage.sprite = art;
                m_monoPortraitImage.enabled = art != null;
                if (m_monoFitter != null && art != null && art.rect.height > 0f)
                {
                    m_monoFitter.aspectRatio = art.rect.width / art.rect.height;
                }
            }

            // Crest
            if (m_crestRoot != null)
            {
                bool hasCrest = !string.IsNullOrEmpty(crestLabel);
                m_crestRoot.gameObject.SetActive(hasCrest);
                if (hasCrest)
                {
                    if (m_txtCrestHanzi != null) m_txtCrestHanzi.text = hanzi;
                    if (m_txtCrestName != null) m_txtCrestName.text = crestLabel;
                }
            }

            // Metadata strips
            if (m_txtMetaRole != null)
            {
                string typeText = card.GetCardTypeDisplayName();
                string statText = card.GetStatShortText();
                m_txtMetaRole.text = string.IsNullOrEmpty(statText) ? typeText : $"{typeText}  •  {statText}";
            }

            if (m_txtMetaFaction != null)
            {
                string faction = !string.IsNullOrWhiteSpace(card.Faction) ? card.Faction : "Giang Hồ";
                int atk = card.Character != null ? card.Character.attack : 0;
                int hp = card.Character != null ? card.Character.health : 0;
                m_txtMetaFaction.text = (atk > 0 || hp > 0)
                    ? $"{faction}  •  ATK {atk} / HP {hp}"
                    : faction;
            }

            if (m_txtNickRibbon != null)
            {
                string title = !string.IsNullOrWhiteSpace(card.Title) ? card.Title : card.Faction;
                bool hasTitle = !string.IsNullOrWhiteSpace(title);
                if (m_nickRibbonBg != null) m_nickRibbonBg.gameObject.SetActive(hasTitle);
                if (hasTitle) m_txtNickRibbon.text = title;
            }

            // Always open in PURE ARTWORK mode (0% text) first!
            SetInfoVisible(false, instant: true);
            StartInfoButtonPulse();
        }

        public void ToggleInfoOverlay()
        {
            if (SOManager.instance != null)
            {
                SOManager.instance.PlayAudio("Click2");
            }
            SetInfoVisible(!m_infoVisible, instant: false);
        }

        public void SetInfoVisible(bool visible, bool instant = false)
        {
            m_infoVisible = visible;
            KillTransitionTweens();

            if (visible)
            {
                StopInfoButtonPulse();
            }

            // Update info button visual ('i' gold when art-only -> '✕' red when text is open)
            if (m_txtInfoBtn != null)
            {
                m_txtInfoBtn.text = visible ? "✕" : "i";
                m_txtInfoBtn.fontStyle = visible ? FontStyles.Bold : (FontStyles.Bold | FontStyles.Italic);
                m_txtInfoBtn.fontSize = visible ? 26f : 34f;
                m_txtInfoBtn.color = visible ? Color.white : new Color(0.98f, 0.88f, 0.58f, 1f);
            }

            if (m_btnInfoBg != null)
            {
                m_btnInfoBg.color = visible
                    ? new Color(0.76f, 0.14f, 0.17f, 0.96f)
                    : new Color(0.08f, 0.09f, 0.14f, 0.92f);
            }

            if (m_btnInfoRing != null)
            {
                m_btnInfoRing.color = visible
                    ? Color.white
                    : new Color(0.95f, 0.80f, 0.42f, 0.95f);
            }

            Vector2 targetHeroPos = new Vector2(visible ? HeroInfoOffsetX : 0f, -14f);
            Vector3 targetHeroScale = visible ? new Vector3(HeroInfoScale, HeroInfoScale, 1f) : Vector3.one;

            if (m_infoOverlayGroup != null)
            {
                m_infoOverlayGroup.interactable = visible;
                m_infoOverlayGroup.blocksRaycasts = visible;
            }

            if (instant)
            {
                if (m_heroWrap != null)
                {
                    m_heroWrap.anchoredPosition = targetHeroPos;
                    m_heroWrap.localScale = targetHeroScale;
                }
                if (m_infoOverlayGroup != null) m_infoOverlayGroup.alpha = visible ? 1f : 0f;
                if (m_infoRightColumn != null)
                {
                    m_infoRightColumn.anchoredPosition = new Vector2(visible ? 0f : 44f, m_infoRightColumn.anchoredPosition.y);
                }
                if (m_crestRoot != null)
                {
                    m_crestRoot.anchoredPosition = new Vector2(30f, visible ? -30f : -12f);
                }
                return;
            }

            if (m_heroWrap != null)
            {
                m_heroMoveTween = m_heroWrap.DOAnchorPos(targetHeroPos, AnimDuration).SetEase(Ease.OutCubic).SetUpdate(true);
                m_heroScaleTween = m_heroWrap.DOScale(targetHeroScale, AnimDuration).SetEase(Ease.OutCubic).SetUpdate(true);
            }

            if (m_infoOverlayGroup != null)
            {
                m_overlayFadeTween = m_infoOverlayGroup.DOFade(visible ? 1f : 0f, 0.24f).SetEase(Ease.OutQuad).SetUpdate(true);
            }

            if (m_infoRightColumn != null)
            {
                if (visible)
                {
                    m_infoRightColumn.anchoredPosition = new Vector2(44f, m_infoRightColumn.anchoredPosition.y);
                    m_rightSlideTween = m_infoRightColumn.DOAnchorPosX(0f, AnimDuration).SetEase(Ease.OutCubic).SetUpdate(true);
                }
                else
                {
                    m_rightSlideTween = m_infoRightColumn.DOAnchorPosX(36f, 0.2f).SetEase(Ease.InQuad).SetUpdate(true);
                }
            }

            if (m_crestRoot != null)
            {
                if (visible)
                {
                    m_crestRoot.anchoredPosition = new Vector2(30f, -12f);
                    m_crestSlideTween = m_crestRoot.DOAnchorPosY(-30f, AnimDuration).SetEase(Ease.OutCubic).SetUpdate(true);
                }
            }

            if (visible && m_scrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                m_scrollRect.verticalNormalizedPosition = 1f;
            }
        }

        public void Dispose()
        {
            KillTransitionTweens();
            StopInfoButtonPulse();
            if (m_btnInfoToggle != null)
            {
                m_btnInfoToggle.onClick.RemoveListener(ToggleInfoOverlay);
            }
        }

        private void StartInfoButtonPulse()
        {
            StopInfoButtonPulse();
            if (m_btnInfoToggle == null) return;
            Transform t = m_btnInfoToggle.transform;
            t.localScale = Vector3.one;
            m_infoPulseTween = t.DOScale(1.09f, 0.72f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true)
                .SetLink(m_btnInfoToggle.gameObject);
        }

        private void StopInfoButtonPulse()
        {
            m_infoPulseTween?.Kill();
            m_infoPulseTween = null;
            if (m_btnInfoToggle != null) m_btnInfoToggle.transform.localScale = Vector3.one;
        }

        private void KillTransitionTweens()
        {
            m_heroMoveTween?.Kill();
            m_heroScaleTween?.Kill();
            m_overlayFadeTween?.Kill();
            m_rightSlideTween?.Kill();
            m_crestSlideTween?.Kill();
            m_heroMoveTween = null;
            m_heroScaleTween = null;
            m_overlayFadeTween = null;
            m_rightSlideTween = null;
            m_crestSlideTween = null;
        }

        private static void ResolvePalette(
            CharacterData card,
            out Color bgTint,
            out Color accentColor,
            out string hanzi,
            out string crestLabel)
        {
            string faction = (card.Faction ?? string.Empty).ToLowerInvariant();
            if (faction.Contains("đông anh") || faction.Contains("dong anh"))
            {
                bgTint = new Color(0.55f, 0.72f, 0.92f, 1f);
                accentColor = new Color(0.14f, 0.45f, 0.75f, 1f);
                hanzi = "東\n英";
                crestLabel = "ĐÔNG ANH";
                return;
            }

            if (faction.Contains("hòa") || faction.Contains("hoa") || faction.Contains("sơn khẩu") || faction.Contains("nhật"))
            {
                bgTint = new Color(0.72f, 0.62f, 0.92f, 1f);
                accentColor = new Color(0.49f, 0.24f, 0.90f, 1f);
                hanzi = "山\n口";
                crestLabel = "SƠN KHẨU TỔ";
                return;
            }

            if (faction.Contains("hồng hưng") || faction.Contains("hong hung"))
            {
                bgTint = new Color(0.86f, 0.84f, 0.84f, 1f);
                accentColor = new Color(0.72f, 0.13f, 0.16f, 1f);
                hanzi = "洪\n興";
                crestLabel = "HỒNG HƯNG";
                return;
            }

            if (card.CardType.IsHeal())
            {
                bgTint = new Color(0.56f, 0.82f, 0.70f, 1f);
                accentColor = new Color(0.12f, 0.56f, 0.38f, 1f);
            }
            else if (card.CardType == TeammateCardType.Attack)
            {
                bgTint = new Color(0.86f, 0.82f, 0.82f, 1f);
                accentColor = new Color(0.74f, 0.14f, 0.16f, 1f);
            }
            else
            {
                bgTint = new Color(0.64f, 0.74f, 0.88f, 1f);
                accentColor = new Color(0.16f, 0.50f, 0.78f, 1f);
            }

            hanzi = "義";
            crestLabel = !string.IsNullOrWhiteSpace(card.Faction) ? card.Faction : "NTGH";
        }

        private static TextMeshProUGUI CreateMetaStrip(
            string name,
            Transform parent,
            float yOffset,
            TMP_FontAsset font,
            out Image accentBar)
        {
            RectTransform rt = CreateRect(name, parent);
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, yOffset);
            rt.sizeDelta = new Vector2(0f, 36f);

            Image bg = rt.gameObject.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.09f, 0.12f, 0.90f);
            bg.raycastTarget = false;

            RectTransform barRt = CreateRect("Bar", rt);
            barRt.anchorMin = new Vector2(0f, 0f);
            barRt.anchorMax = new Vector2(0f, 1f);
            barRt.pivot = new Vector2(0f, 0.5f);
            barRt.anchoredPosition = Vector2.zero;
            barRt.sizeDelta = new Vector2(5f, 0f);
            accentBar = barRt.gameObject.AddComponent<Image>();
            accentBar.raycastTarget = false;

            TextMeshProUGUI txt = CreateLabel("Label", rt, font, 17f, TextAlignmentOptions.MidlineLeft);
            StretchFill(txt.rectTransform, 14f, 10f, 2f, 2f);
            txt.fontStyle = FontStyles.Bold;
            txt.enableAutoSizing = true;
            txt.fontSizeMin = 12f;
            txt.fontSizeMax = 17f;
            txt.color = new Color(0.95f, 0.93f, 0.89f, 1f);
            return txt;
        }

        private static void CreatePosterFrame(Transform parent, string name, float inset, float thickness, Color color)
        {
            RectTransform frameRt = CreateRect(name, parent);
            StretchFill(frameRt, inset, inset, inset, inset);

            CreateEdge(frameRt, "Top", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, thickness), color);
            CreateEdge(frameRt, "Bottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, thickness), color);
            CreateEdge(frameRt, "Left", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(thickness, 0f), color);
            CreateEdge(frameRt, "Right", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(thickness, 0f), color);
        }

        private static void CreateEdge(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 sizeDelta,
            Color color)
        {
            RectTransform rt = CreateRect(name, parent);
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = sizeDelta;
            Image img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
        }

        private static void EnsureProceduralSprites()
        {
            if (s_grungeBgSprite == null)
            {
                const int w = 256;
                const int h = 384;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear
                };
                var pixels = new Color32[w * h];
                uint seed = 2463534242u;
                for (int y = 0; y < h; y++)
                {
                    float ny = (float)y / h;
                    for (int x = 0; x < w; x++)
                    {
                        float nx = (float)x / w;
                        float dx = (nx - 0.36f) * 1.15f;
                        float dy = (ny - 0.54f) * 0.95f;
                        float dist = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                        float baseV = Mathf.Lerp(0.28f, 0.09f, dist);

                        // Bottom dark vignette
                        if (ny < 0.24f)
                        {
                            float vt = 1f - (ny / 0.24f);
                            baseV *= Mathf.Lerp(1f, 0.42f, vt);
                        }

                        // Subtle halftone dots
                        int mx = x % 6;
                        int my = y % 6;
                        if ((mx == 1 && my == 1) || (mx == 4 && my == 4)) baseV += 0.025f;
                        else if ((mx == 4 && my == 1) || (mx == 1 && my == 4)) baseV -= 0.025f;

                        // Subtle paper grain
                        seed ^= seed << 13;
                        seed ^= seed >> 17;
                        seed ^= seed << 5;
                        float grain = ((seed & 0xFF) / 255f - 0.5f) * 0.035f;

                        byte v = (byte)Mathf.Clamp(Mathf.RoundToInt((baseV + grain) * 255f), 0, 255);
                        pixels[y * w + x] = new Color32(v, v, (byte)Mathf.Clamp(v + 4, 0, 255), 255);
                    }
                }
                tex.SetPixels32(pixels);
                tex.Apply(false, true);
                s_grungeBgSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
            }

            if (s_scrimSprite == null)
            {
                const int w = 128;
                var tex = new Texture2D(w, 2, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear
                };
                var pixels = new Color32[w * 2];
                for (int x = 0; x < w; x++)
                {
                    float t = (float)x / (w - 1);
                    float a = t < 0.28f ? 0.06f : Mathf.SmoothStep(0.06f, 0.80f, (t - 0.28f) / 0.72f);
                    var c = new Color32(10, 11, 16, (byte)Mathf.RoundToInt(a * 255f));
                    pixels[x] = c;
                    pixels[w + x] = c;
                }
                tex.SetPixels32(pixels);
                tex.Apply(false, true);
                s_scrimSprite = Sprite.Create(tex, new Rect(0, 0, w, 2), new Vector2(0.5f, 0.5f), 100f);
            }

            if (s_circleSprite == null)
            {
                const int sz = 64;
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
                s_circleSprite = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 100f);
            }

            if (s_roundedSprite == null)
            {
                const int sz = 32;
                const float radius = 8f;
                var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear
                };
                var pixels = new Color32[sz * sz];
                for (int y = 0; y < sz; y++)
                {
                    for (int x = 0; x < sz; x++)
                    {
                        float cx = Mathf.Clamp(x, radius, sz - 1 - radius);
                        float cy = Mathf.Clamp(y, radius, sz - 1 - radius);
                        float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                        float a = Mathf.Clamp01(radius - d + 0.5f);
                        pixels[y * sz + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                    }
                }
                tex.SetPixels32(pixels);
                tex.Apply(false, true);
                s_roundedSprite = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(10, 10, 10, 10));
            }
        }

        private static void SetChildActive(Transform parent, string childName, bool active)
        {
            Transform child = parent.Find(childName);
            if (child != null) child.gameObject.SetActive(active);
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        private static void StretchFill(RectTransform rt, float left, float right, float top, float bottom)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static TextMeshProUGUI CreateLabel(
            string name,
            Transform parent,
            TMP_FontAsset font,
            float size,
            TextAlignmentOptions alignment)
        {
            RectTransform rt = CreateRect(name, parent);
            TextMeshProUGUI txt = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) txt.font = font;
            txt.fontSize = size;
            txt.alignment = alignment;
            txt.raycastTarget = false;
            return txt;
        }
    }
}
