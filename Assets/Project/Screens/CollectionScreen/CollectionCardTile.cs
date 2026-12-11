using System;
using NTGH.Teammates;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>
    /// One cell of the collection grid: only the character art inside a neon border.
    /// Cards not met yet show the art as a dark silhouette with a "?" mark and cannot be opened.
    /// </summary>
    [DisallowMultipleComponent]
    public class CollectionCardTile : MonoBehaviour
    {
        private static readonly Color ColSilhouette = new Color(0.03f, 0.04f, 0.07f, 0.92f);
        private static readonly Color ColLockedBorder = new Color(0.36f, 0.40f, 0.48f, 0.75f);
        private static readonly Color ColLockedBg = new Color(0.06f, 0.07f, 0.10f, 1f);
        private static readonly Color ColAttackBorder = new Color(0.86f, 0.22f, 0.24f, 1f);
        private static readonly Color ColSupportBorder = new Color(0.20f, 0.70f, 0.92f, 1f);
        private static readonly Color ColHealBorder = new Color(0.18f, 0.90f, 0.54f, 1f);

        [SerializeField] private Button m_button;
        [SerializeField] private Image m_background;
        [SerializeField] private Image m_portrait;
        [SerializeField] private AspectRatioFitter m_portraitFitter;
        [SerializeField] private Image m_border;
        [SerializeField] private GameObject m_lockedMark;

        [Header("Collectible Card Layers (optional)")]
        [SerializeField] private Image m_nameplate;
        [SerializeField] private TMPro.TextMeshProUGUI m_txtName;
        [SerializeField] private Image m_typeBadge;
        [Tooltip("Grey frame used for cards not met yet.")]
        [SerializeField] private Sprite m_unownedFrameSprite;

        private CharacterData m_card;
        private bool m_isCollected;
        private Action<CharacterData> m_onClicked;

        public CharacterData Card => m_card;

        private void Awake()
        {
            if (m_button != null) m_button.onClick.AddListener(HandleClick);
        }

        private void OnDestroy()
        {
            if (m_button != null) m_button.onClick.RemoveListener(HandleClick);
        }

        public void Bind(CharacterData card, bool isCollected, TeammateCardThemeSO theme, Action<CharacterData> onClicked)
        {
            m_card = card;
            m_isCollected = isCollected && card != null;
            m_onClicked = onClicked;

            Sprite avatar = card != null ? card.Avatar : null;
            if (m_portrait != null)
            {
                m_portrait.enabled = avatar != null;
                m_portrait.sprite = avatar;
                m_portrait.color = m_isCollected ? Color.white : ColSilhouette;
                if (m_portraitFitter != null && avatar != null && avatar.rect.height > 0f)
                {
                    m_portraitFitter.aspectRatio = avatar.rect.width / avatar.rect.height;
                }
            }

            Color typeColor = theme != null ? theme.BadgeColor : GetFallbackTypeColor(card);
            typeColor.a = 1f;

            if (m_background != null)
            {
                bool useBgSprite = m_isCollected && theme != null && theme.CardBackgroundSprite != null;
                if (useBgSprite)
                {
                    m_background.sprite = theme.CardBackgroundSprite;
                    m_background.type = Image.Type.Simple;
                    m_background.color = Color.white;
                }
                else
                {
                    m_background.color = m_isCollected ? Color.Lerp(ColLockedBg, typeColor, 0.22f) : ColLockedBg;
                }
            }

            if (m_border != null)
            {
                Sprite frame = m_isCollected
                    ? (theme != null ? theme.CardBorderSprite : null)
                    : m_unownedFrameSprite;
                if (frame != null)
                {
                    // Bronze frame sprites carry their own colors.
                    m_border.sprite = frame;
                    m_border.type = frame.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
                    m_border.color = Color.white;
                }
                else
                {
                    m_border.color = m_isCollected ? typeColor : ColLockedBorder;
                }
            }

            if (m_nameplate != null)
            {
                Sprite plate = m_isCollected && theme != null ? theme.NameplateSprite : null;
                m_nameplate.enabled = plate != null || !m_isCollected;
                if (plate != null)
                {
                    m_nameplate.sprite = plate;
                    m_nameplate.type = plate.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
                    m_nameplate.color = Color.white;
                }
                else
                {
                    m_nameplate.color = ColLockedBg;
                }
            }

            if (m_txtName != null)
            {
                m_txtName.text = m_isCollected && card != null ? card.DisplayName : "???";
            }

            if (m_typeBadge != null)
            {
                Sprite badge = theme != null ? theme.TypeBadgeSprite : null;
                m_typeBadge.enabled = badge != null;
                if (badge != null)
                {
                    m_typeBadge.sprite = badge;
                    m_typeBadge.preserveAspect = true;
                    m_typeBadge.color = m_isCollected ? Color.white : new Color(0.45f, 0.48f, 0.55f, 0.8f);
                }
            }

            if (m_lockedMark != null) m_lockedMark.SetActive(!m_isCollected);
            if (m_button != null) m_button.interactable = m_isCollected;
        }

        /// <summary>
        /// Removes the name strip and lets the art fill the card down to the frame. The collection grid uses this;
        /// other screens that copy the tile (card reward) keep the strip.
        /// </summary>
        public void HideNameplate()
        {
            if (m_nameplate != null) m_nameplate.gameObject.SetActive(false);

            var portraitArea = m_portrait != null ? m_portrait.rectTransform.parent as RectTransform : null;
            if (portraitArea == null || portraitArea == transform) return;
            Vector2 anchorMin = portraitArea.anchorMin;
            anchorMin.y = 1f - portraitArea.anchorMax.y;
            portraitArea.anchorMin = anchorMin;
        }

        private static Color GetFallbackTypeColor(CharacterData card)
        {
            if (card == null || card.CardType == TeammateCardType.Attack) return ColAttackBorder;
            return card.CardType.IsHeal() ? ColHealBorder : ColSupportBorder;
        }

        private void HandleClick()
        {
            if (!m_isCollected || m_card == null) return;
            m_onClicked?.Invoke(m_card);
        }

        public void SetReferences(
            Button button,
            Image background,
            Image portrait,
            AspectRatioFitter portraitFitter,
            Image border,
            GameObject lockedMark)
        {
            m_button = button;
            m_background = background;
            m_portrait = portrait;
            m_portraitFitter = portraitFitter;
            m_border = border;
            m_lockedMark = lockedMark;
        }

        public void SetCollectibleReferences(Image nameplate, TMPro.TextMeshProUGUI txtName, Image typeBadge, Sprite unownedFrameSprite)
        {
            m_nameplate = nameplate;
            m_txtName = txtName;
            m_typeBadge = typeBadge;
            m_unownedFrameSprite = unownedFrameSprite;
        }
    }
}
