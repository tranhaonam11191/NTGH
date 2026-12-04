using System;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>Button color presets from docs/concepts/ui-redesign/concept.md (section 2.1).</summary>
    public enum NeonButtonPreset
    {
        None = 0,
        CtaRed = 1,
        ConfirmJade = 2,
        BuyAmber = 3,
        AdViolet = 4,
        NeutralSlate = 5,
    }

    /// <summary>Title lightbox color, picked by popup context.</summary>
    public enum PopupHeaderTone
    {
        Jade = 0,
        Amber = 1,
        Red = 2,
    }

    /// <summary>
    /// Shared UI kit sprites (lacquer + antique bronze). Buttons carry their colors in the sprite,
    /// so code swaps sprites instead of tinting white 9-slices.
    /// Loaded from Resources/UIKitSkin.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "UIKitSkin", menuName = "NTGH/UI/UI Kit Skin")]
    public class UIKitSkinSO : ScriptableObject
    {
        public const string ResourcePath = "UIKitSkin";

        [Serializable]
        public struct ButtonSkin
        {
            public Sprite normal;
            public Sprite pressed;
        }

        [Header("Buttons (5 presets x normal/pressed)")]
        [SerializeField] private ButtonSkin m_ctaRed;
        [SerializeField] private ButtonSkin m_confirmJade;
        [SerializeField] private ButtonSkin m_buyAmber;
        [SerializeField] private ButtonSkin m_adViolet;
        [SerializeField] private ButtonSkin m_neutralSlate;
        [SerializeField] private Color m_buttonLabelColor = new Color(1f, 0.97f, 0.88f, 1f);

        [Header("Popup")]
        [SerializeField] private Sprite m_panel;
        [SerializeField] private Sprite m_headerJade;
        [SerializeField] private Sprite m_headerAmber;
        [SerializeField] private Sprite m_headerRed;

        [Header("Toggle")]
        [SerializeField] private Sprite m_toggleOn;
        [SerializeField] private Sprite m_toggleOff;

        [Header("Tab (dark lacquer plate, thin bronze rim)")]
        [SerializeField] private Sprite m_tab;

        private static UIKitSkinSO s_instance;

        public static UIKitSkinSO Instance
        {
            get
            {
                if (s_instance == null) s_instance = Resources.Load<UIKitSkinSO>(ResourcePath);
                return s_instance;
            }
        }

        public Color ButtonLabelColor => m_buttonLabelColor;
        public Sprite Panel => m_panel;
        public Sprite ToggleOn => m_toggleOn;
        public Sprite ToggleOff => m_toggleOff;
        public Sprite Tab => m_tab;

        private static readonly Color TabActiveTint = new Color(0.55f, 1f, 0.85f, 1f);
        private static readonly Color TabInactiveTint = new Color(1f, 1f, 1f, 0.9f);
        private static readonly Color TabActiveLabel = new Color(1f, 0.97f, 0.88f, 1f);
        private static readonly Color TabInactiveLabel = new Color(0.78f, 0.74f, 0.66f, 1f);

        /// <summary>
        /// Styles a filter tab: lacquer plate with a jade rim when active, bronze rim otherwise.
        /// Returns false when the kit has no tab sprite, so callers can fall back to tinting.
        /// </summary>
        public static bool ApplyTab(Image image, bool active, Graphic label = null)
        {
            var kit = Instance;
            if (image == null || kit == null || kit.m_tab == null) return false;

            image.sprite = kit.m_tab;
            image.type = Image.Type.Sliced;
            image.color = active ? TabActiveTint : TabInactiveTint;
            if (label != null) label.color = active ? TabActiveLabel : TabInactiveLabel;
            return true;
        }

        public void SetTab(Sprite tab)
        {
            m_tab = tab;
        }

        public Sprite GetHeader(PopupHeaderTone tone)
        {
            switch (tone)
            {
                case PopupHeaderTone.Amber: return m_headerAmber;
                case PopupHeaderTone.Red: return m_headerRed;
                default: return m_headerJade;
            }
        }

        public bool TryGetButton(NeonButtonPreset preset, out ButtonSkin skin)
        {
            switch (preset)
            {
                case NeonButtonPreset.CtaRed: skin = m_ctaRed; break;
                case NeonButtonPreset.ConfirmJade: skin = m_confirmJade; break;
                case NeonButtonPreset.BuyAmber: skin = m_buyAmber; break;
                case NeonButtonPreset.AdViolet: skin = m_adViolet; break;
                case NeonButtonPreset.NeutralSlate: skin = m_neutralSlate; break;
                default: skin = default(ButtonSkin); break;
            }
            return skin.normal != null;
        }

        /// <summary>
        /// Puts the preset sprite on a button image. Returns false when no skin is set up,
        /// so callers can fall back to tinting.
        /// </summary>
        public static bool ApplyButtonSkin(Image image, NeonButtonPreset preset, bool pressed = false)
        {
            if (image == null) return false;
            var kit = Instance;
            if (kit == null || !kit.TryGetButton(preset, out ButtonSkin skin)) return false;

            image.sprite = pressed && skin.pressed != null ? skin.pressed : skin.normal;
            image.type = Image.Type.Sliced;
            image.color = Color.white;
            return true;
        }

        /// <summary>Maps an old neon accent color to the closest preset.</summary>
        public static NeonButtonPreset GuessPreset(Color accent)
        {
            Color.RGBToHSV(accent, out float h, out float s, out float v);
            if (accent.a < 0.6f || s < 0.4f || v < 0.3f) return NeonButtonPreset.NeutralSlate;
            if (h < 0.05f || h >= 0.9f) return NeonButtonPreset.CtaRed;
            if (h < 0.17f) return NeonButtonPreset.BuyAmber;
            if (h < 0.7f) return NeonButtonPreset.ConfirmJade;
            return NeonButtonPreset.AdViolet;
        }

        public void Configure(
            ButtonSkin ctaRed,
            ButtonSkin confirmJade,
            ButtonSkin buyAmber,
            ButtonSkin adViolet,
            ButtonSkin neutralSlate,
            Sprite panel,
            Sprite headerJade,
            Sprite headerAmber,
            Sprite headerRed,
            Sprite toggleOn,
            Sprite toggleOff)
        {
            m_ctaRed = ctaRed;
            m_confirmJade = confirmJade;
            m_buyAmber = buyAmber;
            m_adViolet = adViolet;
            m_neutralSlate = neutralSlate;
            m_panel = panel;
            m_headerJade = headerJade;
            m_headerAmber = headerAmber;
            m_headerRed = headerRed;
            m_toggleOn = toggleOn;
            m_toggleOff = toggleOff;
        }
    }
}
