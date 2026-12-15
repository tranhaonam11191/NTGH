using System.Collections.Generic;
using UnityEngine;

namespace NTGH.Teammates
{
    [CreateAssetMenu(fileName = "TeammateCardDatabase", menuName = "NTGH/Teammates/Card Database")]
    public class TeammateCardDatabaseSO : ScriptableObject
    {
        public const int MaxSquadSlots = 4;

        [Header("Reusable Card Themes")]
        [SerializeField] private TeammateCardThemeSO m_attackTheme;
        [SerializeField] private TeammateCardThemeSO m_supportTheme;
        [Tooltip("Heal cards (HealOnMatch / HealOverTime). Falls back to the support theme when empty.")]
        [SerializeField] private TeammateCardThemeSO m_healTheme;
        [Tooltip("Mana cards (ManaBoost). Falls back to the support theme when empty.")]
        [SerializeField] private TeammateCardThemeSO m_manaTheme;

        [Header("All Teammate Cards")]
        [SerializeField] private List<CharacterData> m_cards = new List<CharacterData>();

        public TeammateCardThemeSO AttackTheme => m_attackTheme;
        public TeammateCardThemeSO SupportTheme => m_supportTheme;
        public TeammateCardThemeSO HealTheme => m_healTheme;
        public TeammateCardThemeSO ManaTheme => m_manaTheme;
        public IReadOnlyList<CharacterData> Cards => m_cards;

        public TeammateCardThemeSO GetTheme(TeammateCardType cardType)
        {
            if (cardType == TeammateCardType.Attack) return m_attackTheme;
            if (cardType.IsHeal() && m_healTheme != null) return m_healTheme;
            if (cardType == TeammateCardType.ManaBoost && m_manaTheme != null) return m_manaTheme;
            return m_supportTheme;
        }

        public void SetHealTheme(TeammateCardThemeSO healTheme)
        {
            m_healTheme = healTheme;
        }

        public CharacterData GetCardById(string id)
        {
            if (string.IsNullOrEmpty(id) || m_cards == null) return null;
            for (int i = 0; i < m_cards.Count; i++)
            {
                var card = m_cards[i];
                if (card != null && card.Id == id)
                {
                    return card;
                }
            }
            return null;
        }

        /// <summary>The main hero's card (Đầu Bự): owned from the start, never in the squad.</summary>
        public CharacterData MainHeroCard
        {
            get
            {
                if (m_cards == null) return null;
                for (int i = 0; i < m_cards.Count; i++)
                {
                    if (m_cards[i] != null && m_cards[i].IsMainHero) return m_cards[i];
                }
                return null;
            }
        }

        /// <summary>Squad cards handed out by default (the main hero card is granted separately).</summary>
        public List<CharacterData> GetDefaultUnlockedCards()
        {
            var result = new List<CharacterData>();
            if (m_cards == null) return result;
            for (int i = 0; i < m_cards.Count; i++)
            {
                if (m_cards[i] != null && m_cards[i].UnlockedByDefault && !m_cards[i].IsMainHero)
                {
                    result.Add(m_cards[i]);
                }
            }
            return result;
        }

        public void Configure(
            TeammateCardThemeSO attackTheme,
            TeammateCardThemeSO supportTheme,
            List<CharacterData> cards)
        {
            m_attackTheme = attackTheme;
            m_supportTheme = supportTheme;
            m_cards = cards ?? new List<CharacterData>();
        }
    }
}
