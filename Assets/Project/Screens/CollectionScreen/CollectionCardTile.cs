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

        [SerializeField] private Button m_button;
        [SerializeField] private Image m_background;
        [SerializeField] private Image m_portrait;
        [SerializeField] private AspectRatioFitter m_portraitFitter;
        [SerializeField] private Image m_border;
        [SerializeField] private GameObject m_lockedMark;

        private TeammateCardSO m_card;
        private bool m_isCollected;
        private Action<TeammateCardSO> m_onClicked;

        public TeammateCardSO Card => m_card;

        private void Awake()
        {
            if (m_button != null) m_button.onClick.AddListener(HandleClick);
        }

        private void OnDestroy()
        {
            if (m_button != null) m_button.onClick.RemoveListener(HandleClick);
        }

        public void Bind(TeammateCardSO card, bool isCollected, TeammateCardThemeSO theme, Action<TeammateCardSO> onClicked)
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

            bool isAttack = card != null && card.CardType == TeammateCardType.Attack;
            Color typeColor = theme != null ? theme.BadgeColor : (isAttack ? ColAttackBorder : ColSupportBorder);
            typeColor.a = 1f;

            if (m_background != null)
            {
                m_background.color = m_isCollected ? Color.Lerp(ColLockedBg, typeColor, 0.22f) : ColLockedBg;
            }

            if (m_border != null)
            {
                m_border.color = m_isCollected ? typeColor : ColLockedBorder;
            }

            if (m_lockedMark != null) m_lockedMark.SetActive(!m_isCollected);
            if (m_button != null) m_button.interactable = m_isCollected;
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
    }
}
