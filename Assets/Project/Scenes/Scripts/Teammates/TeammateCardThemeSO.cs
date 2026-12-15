using UnityEngine;

namespace NTGH.Teammates
{
    [CreateAssetMenu(fileName = "CardTheme", menuName = "NTGH/Teammates/Card Theme")]
    public class TeammateCardThemeSO : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private TeammateCardType m_cardType = TeammateCardType.Attack;
        [SerializeField] private string m_typeLabel = "CÔNG";

        [Header("Reusable Card Visuals (Separate from Character Avatar)")]
        [SerializeField] private Sprite m_cardBackgroundSprite;
        [SerializeField] private Sprite m_cardBorderSprite;
        [SerializeField] private Color m_backgroundTint = Color.white;
        [SerializeField] private Color m_borderTint = new Color(0.85f, 0.67f, 0.28f, 1f);
        [SerializeField] private Color m_badgeColor = new Color(0.82f, 0.16f, 0.20f, 1f);
        [SerializeField] private Color m_barFillColor = new Color(0.95f, 0.30f, 0.28f, 1f);

        [Header("Collectible Card Layers (UI redesign, docs/concepts/ui-redesign)")]
        [Tooltip("Name strip at the bottom of the card, gradient in the type color (9-slice).")]
        [SerializeField] private Sprite m_nameplateSprite;
        [Tooltip("Bronze type badge with the type icon. When set it replaces the text badge.")]
        [SerializeField] private Sprite m_typeBadgeSprite;

        public TeammateCardType CardType => m_cardType;
        /// <summary>Badge text, localized through the Items content table (key CARD_THEME_&lt;ASSET&gt;_LABEL).</summary>
        public string TypeLabel => LocalizedContent.Get(LabelKey, m_typeLabel);
        public string SourceTypeLabel => m_typeLabel;
        public string LabelKey => "CARD_THEME_" + LocalizedContent.Slug(name) + "_LABEL";
        public Sprite CardBackgroundSprite => m_cardBackgroundSprite;
        public Sprite CardBorderSprite => m_cardBorderSprite;
        public Color BackgroundTint => m_backgroundTint;
        public Color BorderTint => m_borderTint;
        public Color BadgeColor => m_badgeColor;
        public Color BarFillColor => m_barFillColor;
        public Sprite NameplateSprite => m_nameplateSprite;
        public Sprite TypeBadgeSprite => m_typeBadgeSprite;

        public void SetCollectibleLayers(Sprite nameplateSprite, Sprite typeBadgeSprite)
        {
            m_nameplateSprite = nameplateSprite;
            m_typeBadgeSprite = typeBadgeSprite;
        }

        public void Configure(
            TeammateCardType cardType,
            string typeLabel,
            Sprite backgroundSprite,
            Sprite borderSprite,
            Color backgroundTint,
            Color borderTint,
            Color badgeColor,
            Color barFillColor)
        {
            m_cardType = cardType;
            m_typeLabel = typeLabel;
            m_cardBackgroundSprite = backgroundSprite;
            m_cardBorderSprite = borderSprite;
            m_backgroundTint = backgroundTint;
            m_borderTint = borderTint;
            m_badgeColor = badgeColor;
            m_barFillColor = barFillColor;
        }
    }
}
