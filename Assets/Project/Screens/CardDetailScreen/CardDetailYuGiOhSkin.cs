using System.Collections.Generic;
using NTGH.Teammates;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>
    /// Transforms <see cref="CardDetailScreenController"/>'s popup panel into a full-size
    /// Yu-Gi-Oh! Imperial Relic collector card (color-coded by Attack / Defender / Heal)
    /// while preserving all existing prefab references, ScrollView boxes, and <see cref="CardHomeHeroPanel"/>.
    /// </summary>
    public sealed class CardDetailYuGiOhSkin
    {
        private const string ResourceRoot = "UI/CardDetailYGO/";

        private static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>();

        private static readonly Vector4 BorderBody = new Vector4(48f, 48f, 48f, 48f);
        private static readonly Vector4 BorderTitle = new Vector4(20f, 20f, 10f, 10f);
        private static readonly Vector4 BorderArtFrame = new Vector4(24f, 24f, 24f, 24f);
        private static readonly Vector4 BorderInfoBox = new Vector4(24f, 24f, 24f, 24f);

        private static readonly Color ColAtkAccent = new Color(1f, 0.85f, 0.44f, 1f);
        private static readonly Color ColDefAccent = new Color(0.74f, 0.92f, 1f, 1f);
        private static readonly Color ColHealAccent = new Color(0.68f, 1f, 0.80f, 1f);

        private readonly RectTransform m_panel;
        private readonly Image m_panelBg;

        private Image m_titleBarBg;
        private Image m_attrOrbImage;
        private readonly List<Image> m_starImages = new List<Image>(5);

        private Image m_artBgImage;
        private Image m_artPortraitImage;
        private AspectRatioFitter m_artPortraitFitter;
        private Image m_artFoilImage;
        private Image m_artFrameImage;

        private Image m_infoBoxBg;
        private Image m_topDivider;
        private Image m_bottomDivider;
        private TextMeshProUGUI m_txtFooterType;
        private TextMeshProUGUI m_txtFooterStat;

        private bool m_initialized;

        public CardDetailYuGiOhSkin(RectTransform panel)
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
            Image statusBadgeBg,
            ScrollRect scrollRect,
            Button btnConfirmClose)
        {
            if (m_initialized || m_panel == null) return;
            m_initialized = true;

            // Hide legacy panel outer/inner border ornaments so the Yu-Gi-Oh! card slab owns the silhouette.
            SetChildActive(m_panel, "BorderOuter", false);
            SetChildActive(m_panel, "BorderInner", false);
            SetChildActive(m_panel, "ShowcaseSection", false);
            if (cardView != null) cardView.gameObject.SetActive(false);

            // Hide old "CHI TIẾT ĐỒNG ĐỘI" header bar (card title plaque replaces it).
            if (txtHeaderTitle != null)
            {
                txtHeaderTitle.gameObject.SetActive(false);
                Transform headerTr = txtHeaderTitle.transform.parent;
                if (headerTr != null && headerTr != m_panel && (btnClose == null || btnClose.transform.parent != headerTr))
                {
                    headerTr.gameObject.SetActive(false);
                }
            }

            // Ensure Panel fits the classic collector card proportion nicely.
            m_panel.sizeDelta = new Vector2(640f, 990f);

            TMP_FontAsset sharedFont = txtCardName != null ? txtCardName.font
                : (txtTitleAndFaction != null ? txtTitleAndFaction.font : null);

            // 1. TOP TITLE BAR (Name left + Attribute Orb right)
            RectTransform titleBarRt = CreateRect("YgoTitleBar", m_panel);
            titleBarRt.anchorMin = new Vector2(0f, 1f);
            titleBarRt.anchorMax = new Vector2(1f, 1f);
            titleBarRt.pivot = new Vector2(0.5f, 1f);
            titleBarRt.anchoredPosition = new Vector2(0f, -26f);
            titleBarRt.sizeDelta = new Vector2(-56f, 66f);
            m_titleBarBg = titleBarRt.gameObject.AddComponent<Image>();
            m_titleBarBg.type = Image.Type.Sliced;
            m_titleBarBg.raycastTarget = false;

            if (txtCardName != null)
            {
                RectTransform nameRt = txtCardName.rectTransform;
                nameRt.SetParent(titleBarRt, false);
                nameRt.anchorMin = new Vector2(0f, 0f);
                nameRt.anchorMax = new Vector2(1f, 1f);
                nameRt.offsetMin = new Vector2(20f, 6f);
                nameRt.offsetMax = new Vector2(-72f, -6f);
                txtCardName.alignment = TextAlignmentOptions.MidlineLeft;
                txtCardName.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
                txtCardName.enableAutoSizing = true;
                txtCardName.fontSizeMin = 20f;
                txtCardName.fontSizeMax = 32f;
                txtCardName.color = new Color(1f, 0.96f, 0.86f, 1f);
                txtCardName.gameObject.SetActive(true);
            }

            RectTransform orbRt = CreateRect("YgoAttrOrb", titleBarRt);
            orbRt.anchorMin = new Vector2(1f, 0.5f);
            orbRt.anchorMax = new Vector2(1f, 0.5f);
            orbRt.pivot = new Vector2(1f, 0.5f);
            orbRt.anchoredPosition = new Vector2(-12f, 0f);
            orbRt.sizeDelta = new Vector2(46f, 46f);
            m_attrOrbImage = orbRt.gameObject.AddComponent<Image>();
            m_attrOrbImage.preserveAspect = true;
            m_attrOrbImage.raycastTarget = false;

            // 2. LEVEL STARS ROW (right-aligned Yu-Gi-Oh! stars + left-aligned StatusBadge)
            RectTransform starsRowRt = CreateRect("YgoStarsRow", m_panel);
            starsRowRt.anchorMin = new Vector2(0f, 1f);
            starsRowRt.anchorMax = new Vector2(1f, 1f);
            starsRowRt.pivot = new Vector2(0.5f, 1f);
            starsRowRt.anchoredPosition = new Vector2(0f, -98f);
            starsRowRt.sizeDelta = new Vector2(-64f, 34f);

            if (statusBadgeBg != null)
            {
                RectTransform sbRt = statusBadgeBg.rectTransform;
                sbRt.SetParent(starsRowRt, false);
                sbRt.anchorMin = new Vector2(0f, 0.5f);
                sbRt.anchorMax = new Vector2(0f, 0.5f);
                sbRt.pivot = new Vector2(0f, 0.5f);
                sbRt.anchoredPosition = new Vector2(0f, 0f);
                sbRt.sizeDelta = new Vector2(170f, 28f);
                sbRt.gameObject.SetActive(true);
            }

            RectTransform starsGroupRt = CreateRect("StarsGroup", starsRowRt);
            starsGroupRt.anchorMin = new Vector2(1f, 0.5f);
            starsGroupRt.anchorMax = new Vector2(1f, 0.5f);
            starsGroupRt.pivot = new Vector2(1f, 0.5f);
            starsGroupRt.anchoredPosition = Vector2.zero;
            starsGroupRt.sizeDelta = new Vector2(190f, 32f);

            HorizontalLayoutGroup hlg = starsGroupRt.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.childAlignment = TextAnchor.MiddleRight;
            hlg.spacing = 4f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            Sprite starSprite = LoadCachedSprite("ygo_star", Vector4.zero);
            for (int i = 0; i < 5; i++)
            {
                RectTransform sRt = CreateRect($"Star_{i + 1}", starsGroupRt);
                sRt.sizeDelta = new Vector2(30f, 30f);
                Image sImg = sRt.gameObject.AddComponent<Image>();
                sImg.sprite = starSprite;
                sImg.preserveAspect = true;
                sImg.raycastTarget = false;
                m_starImages.Add(sImg);
            }

            // 3. RECESSED ARTWORK WINDOW (BG + Full Character Portrait + Foil + Metallic Art Frame)
            RectTransform artWindowRt = CreateRect("YgoArtWindow", m_panel);
            artWindowRt.anchorMin = new Vector2(0f, 1f);
            artWindowRt.anchorMax = new Vector2(1f, 1f);
            artWindowRt.pivot = new Vector2(0.5f, 1f);
            artWindowRt.anchoredPosition = new Vector2(0f, -138f);
            artWindowRt.sizeDelta = new Vector2(-80f, 376f);

            // Inner clipped art area inside the 16px frame bevel
            RectTransform artClipRt = CreateRect("ArtClip", artWindowRt);
            StretchFill(artClipRt, 14f, 14f, 14f, 14f);
            artClipRt.gameObject.AddComponent<RectMask2D>();

            RectTransform bgRt = CreateRect("ArtBg", artClipRt);
            StretchFill(bgRt, 0f, 0f, 0f, 0f);
            m_artBgImage = bgRt.gameObject.AddComponent<Image>();
            m_artBgImage.raycastTarget = false;

            RectTransform portraitRt = CreateRect("ArtPortrait", artClipRt);
            StretchFill(portraitRt, 8f, 8f, 10f, 0f);
            m_artPortraitImage = portraitRt.gameObject.AddComponent<Image>();
            m_artPortraitImage.preserveAspect = true;
            m_artPortraitImage.raycastTarget = false;
            m_artPortraitFitter = portraitRt.gameObject.AddComponent<AspectRatioFitter>();
            m_artPortraitFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;

            RectTransform foilRt = CreateRect("ArtFoil", artClipRt);
            StretchFill(foilRt, 0f, 0f, 0f, 0f);
            m_artFoilImage = foilRt.gameObject.AddComponent<Image>();
            Sprite foilSprite = FindFoilSprite(cardView);
            m_artFoilImage.sprite = foilSprite;
            m_artFoilImage.enabled = foilSprite != null;
            m_artFoilImage.color = new Color(1f, 1f, 1f, 0.45f);
            m_artFoilImage.raycastTarget = false;

            RectTransform frameRt = CreateRect("ArtFrame", artWindowRt);
            StretchFill(frameRt, 0f, 0f, 0f, 0f);
            m_artFrameImage = frameRt.gameObject.AddComponent<Image>();
            m_artFrameImage.type = Image.Type.Sliced;
            m_artFrameImage.raycastTarget = false;

            // 4. STRUCTURED YU-GI-OH! LORE & EFFECT BOX
            RectTransform infoBoxRt = CreateRect("YgoInfoBox", m_panel);
            infoBoxRt.anchorMin = new Vector2(0f, 0f);
            infoBoxRt.anchorMax = new Vector2(1f, 1f);
            infoBoxRt.offsetMin = new Vector2(28f, 82f);
            infoBoxRt.offsetMax = new Vector2(-28f, -524f);
            m_infoBoxBg = infoBoxRt.gameObject.AddComponent<Image>();
            m_infoBoxBg.type = Image.Type.Sliced;
            m_infoBoxBg.raycastTarget = false;

            // Lore Box Header: [TITLE • FACTION]
            if (txtTitleAndFaction != null)
            {
                RectTransform subRt = txtTitleAndFaction.rectTransform;
                subRt.SetParent(infoBoxRt, false);
                subRt.anchorMin = new Vector2(0f, 1f);
                subRt.anchorMax = new Vector2(1f, 1f);
                subRt.pivot = new Vector2(0.5f, 1f);
                subRt.anchoredPosition = new Vector2(0f, -12f);
                subRt.sizeDelta = new Vector2(-32f, 28f);
                txtTitleAndFaction.alignment = TextAlignmentOptions.MidlineLeft;
                txtTitleAndFaction.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
                txtTitleAndFaction.fontSize = 18f;
                txtTitleAndFaction.enableAutoSizing = true;
                txtTitleAndFaction.fontSizeMin = 14f;
                txtTitleAndFaction.fontSizeMax = 19f;
            }

            // Top metallic divider
            RectTransform topDivRt = CreateRect("TopDivider", infoBoxRt);
            topDivRt.anchorMin = new Vector2(0f, 1f);
            topDivRt.anchorMax = new Vector2(1f, 1f);
            topDivRt.pivot = new Vector2(0.5f, 1f);
            topDivRt.anchoredPosition = new Vector2(0f, -44f);
            topDivRt.sizeDelta = new Vector2(-28f, 2f);
            m_topDivider = topDivRt.gameObject.AddComponent<Image>();
            m_topDivider.raycastTarget = false;

            // Re-parent ScrollView inside the Info Box between TopDivider and BottomStatFooter
            if (scrollRect != null)
            {
                RectTransform srRt = scrollRect.GetComponent<RectTransform>();
                srRt.SetParent(infoBoxRt, false);
                srRt.anchorMin = Vector2.zero;
                srRt.anchorMax = Vector2.one;
                srRt.offsetMin = new Vector2(14f, 48f);
                srRt.offsetMax = new Vector2(-14f, -50f);
            }

            // Bottom metallic divider (classic Yu-Gi-Oh! ATK/DEF rule)
            RectTransform botDivRt = CreateRect("BottomDivider", infoBoxRt);
            botDivRt.anchorMin = new Vector2(0f, 0f);
            botDivRt.anchorMax = new Vector2(1f, 0f);
            botDivRt.pivot = new Vector2(0.5f, 0f);
            botDivRt.anchoredPosition = new Vector2(0f, 44f);
            botDivRt.sizeDelta = new Vector2(-28f, 2f);
            m_bottomDivider = botDivRt.gameObject.AddComponent<Image>();
            m_bottomDivider.raycastTarget = false;

            // Bottom Footer Left (Type) & Right (Stat)
            m_txtFooterType = CreateLabel("TxtYgoFooterType", infoBoxRt, sharedFont, 18f, TextAlignmentOptions.MidlineLeft);
            RectTransform ftRt = m_txtFooterType.rectTransform;
            ftRt.anchorMin = new Vector2(0f, 0f);
            ftRt.anchorMax = new Vector2(0.5f, 0f);
            ftRt.pivot = new Vector2(0f, 0f);
            ftRt.anchoredPosition = new Vector2(18f, 10f);
            ftRt.sizeDelta = new Vector2(-18f, 30f);

            m_txtFooterStat = CreateLabel("TxtYgoFooterStat", infoBoxRt, sharedFont, 22f, TextAlignmentOptions.MidlineRight);
            RectTransform fsRt = m_txtFooterStat.rectTransform;
            fsRt.anchorMin = new Vector2(0.5f, 0f);
            fsRt.anchorMax = new Vector2(1f, 0f);
            fsRt.pivot = new Vector2(1f, 0f);
            fsRt.anchoredPosition = new Vector2(-18f, 10f);
            fsRt.sizeDelta = new Vector2(-18f, 30f);

            // 5. Keep Confirm Close button centered neatly at bottom & Floating X button on top
            if (btnConfirmClose != null)
            {
                RectTransform confirmRt = btnConfirmClose.GetComponent<RectTransform>();
                confirmRt.SetParent(m_panel, false);
                confirmRt.anchorMin = new Vector2(0.5f, 0f);
                confirmRt.anchorMax = new Vector2(0.5f, 0f);
                confirmRt.pivot = new Vector2(0.5f, 0f);
                confirmRt.anchoredPosition = new Vector2(0f, 20f);
                confirmRt.sizeDelta = new Vector2(240f, 50f);
                confirmRt.SetAsLastSibling();
            }

            if (btnClose != null)
            {
                RectTransform closeRt = btnClose.GetComponent<RectTransform>();
                closeRt.SetParent(m_panel, false);
                closeRt.anchorMin = new Vector2(1f, 1f);
                closeRt.anchorMax = new Vector2(1f, 1f);
                closeRt.pivot = new Vector2(0.5f, 0.5f);
                closeRt.anchoredPosition = new Vector2(-6f, -6f);
                closeRt.sizeDelta = new Vector2(52f, 52f);
                closeRt.SetAsLastSibling();
            }
        }

        public void ApplyTheme(CharacterData card, TeammateCardThemeSO theme, TextMeshProUGUI txtTitleAndFaction)
        {
            if (!m_initialized || card == null) return;

            string key = GetThemeKey(card.CardType);
            Color accent = GetAccentColor(card.CardType);

            if (m_panelBg != null)
            {
                Sprite body = LoadCachedSprite($"ygo_card_body_{key}", BorderBody);
                if (body != null)
                {
                    m_panelBg.sprite = body;
                    m_panelBg.type = Image.Type.Sliced;
                    m_panelBg.color = Color.white;
                }
            }

            if (m_titleBarBg != null)
            {
                m_titleBarBg.sprite = LoadCachedSprite($"ygo_title_bar_{key}", BorderTitle);
                m_titleBarBg.color = Color.white;
            }

            if (m_attrOrbImage != null)
            {
                Sprite orb = theme != null ? theme.TypeBadgeSprite : null;
                m_attrOrbImage.enabled = orb != null;
                m_attrOrbImage.sprite = orb;
                m_attrOrbImage.color = Color.white;
            }

            // Rank Stars (3..5 based on hero/enemy/type prominence)
            int starCount = ComputeStarCount(card);
            for (int i = 0; i < m_starImages.Count; i++)
            {
                m_starImages[i].gameObject.SetActive(i < starCount);
            }

            if (m_artBgImage != null)
            {
                m_artBgImage.sprite = theme != null ? theme.CardBackgroundSprite : null;
                m_artBgImage.color = theme != null ? theme.BackgroundTint : Color.white;
            }

            if (m_artPortraitImage != null)
            {
                m_artPortraitImage.enabled = card.Avatar != null;
                m_artPortraitImage.sprite = card.Avatar;
                m_artPortraitImage.color = Color.white;
                if (m_artPortraitFitter != null && card.Avatar != null && card.Avatar.rect.height > 0f)
                {
                    m_artPortraitFitter.aspectRatio = card.Avatar.rect.width / card.Avatar.rect.height;
                }
            }

            if (m_artFrameImage != null)
            {
                m_artFrameImage.sprite = LoadCachedSprite($"ygo_art_frame_{key}", BorderArtFrame);
                m_artFrameImage.color = Color.white;
            }

            if (m_infoBoxBg != null)
            {
                m_infoBoxBg.sprite = LoadCachedSprite($"ygo_info_box_{key}", BorderInfoBox);
                m_infoBoxBg.color = Color.white;
            }

            if (txtTitleAndFaction != null)
            {
                txtTitleAndFaction.color = accent;
                if (txtTitleAndFaction.gameObject.activeSelf && !string.IsNullOrWhiteSpace(txtTitleAndFaction.text))
                {
                    string raw = txtTitleAndFaction.text.Trim();
                    if (!raw.StartsWith("["))
                    {
                        txtTitleAndFaction.text = $"[{raw}]";
                    }
                }
            }

            Color divCol = new Color(accent.r, accent.g, accent.b, 0.55f);
            if (m_topDivider != null) m_topDivider.color = divCol;
            if (m_bottomDivider != null) m_bottomDivider.color = divCol;

            if (m_txtFooterType != null)
            {
                m_txtFooterType.text = card.GetCardTypeDisplayName().ToUpperInvariant();
                m_txtFooterType.color = new Color(0.92f, 0.90f, 0.84f, 0.92f);
            }

            if (m_txtFooterStat != null)
            {
                m_txtFooterStat.text = card.GetStatShortText();
                m_txtFooterStat.color = accent;
            }
        }

        private static string GetThemeKey(TeammateCardType type)
        {
            if (type == TeammateCardType.Attack) return "atk";
            return type.IsHeal() ? "heal" : "def";
        }

        private static Color GetAccentColor(TeammateCardType type)
        {
            if (type == TeammateCardType.Attack) return ColAtkAccent;
            return type.IsHeal() ? ColHealAccent : ColDefAccent;
        }

        private static int ComputeStarCount(CharacterData card)
        {
            if (card == null) return 3;
            if (card.IsMainHero || card.IsEnemyCard) return 5;
            if (card.CardType == TeammateCardType.Attack) return 5;
            return card.CardType.IsHeal() ? 4 : 4;
        }

        private static Sprite LoadCachedSprite(string name, Vector4 border)
        {
            if (SpriteCache.TryGetValue(name, out Sprite cached) && cached != null)
            {
                return cached;
            }

            Texture2D tex = Resources.Load<Texture2D>(ResourceRoot + name);
            if (tex == null) return null;

            Sprite created = Sprite.Create(
                tex,
                new Rect(0f, 0f, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0u,
                SpriteMeshType.FullRect,
                border);
            created.name = name;
            SpriteCache[name] = created;
            return created;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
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
            float fontSize,
            TextAlignmentOptions alignment)
        {
            RectTransform rt = CreateRect(name, parent);
            var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = alignment;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            return tmp;
        }

        private static Sprite FindFoilSprite(TeammateCardView cardView)
        {
            if (cardView == null) return null;
            Transform foil = cardView.transform.Find("FoilSheen");
            if (foil == null) return null;
            Image img = foil.GetComponent<Image>();
            return img != null ? img.sprite : null;
        }

        private static void SetChildActive(Transform parent, string childName, bool active)
        {
            Transform child = parent.Find(childName);
            if (child != null) child.gameObject.SetActive(active);
        }
    }
}
