using NTGH.Teammates;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.FreeBattle
{
    /// <summary>One of the 4 teammate slots of a free battle side: a card (with a remove button) or an empty "+".</summary>
    [DisallowMultipleComponent]
    public class FreeBattleCardSlot : MonoBehaviour
    {
        [SerializeField] private TeammateCardView m_cardView;
        [SerializeField] private Button m_slotButton;
        [SerializeField] private Button m_removeButton;

        public Button SlotButton => m_slotButton;
        public Button RemoveButton => m_removeButton;

        public void Bind(CharacterData card, TeammateCardDatabaseSO database)
        {
            if (m_cardView != null)
            {
                m_cardView.OpenDetailOnClick = false;
                m_cardView.PassClicksToParent();
                var theme = card != null && database != null ? database.GetTheme(card.CardType) : null;
                m_cardView.Bind(card, theme, UITexts.CardAdd);
            }
            if (m_removeButton != null) m_removeButton.gameObject.SetActive(card != null);
        }

        public void SetReferences(TeammateCardView cardView, Button slotButton, Button removeButton)
        {
            m_cardView = cardView;
            m_slotButton = slotButton;
            m_removeButton = removeButton;
        }
    }
}
