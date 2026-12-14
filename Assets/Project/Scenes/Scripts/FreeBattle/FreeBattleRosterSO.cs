using System.Collections.Generic;
using NTGH.Teammates;
using UnityEngine;

namespace NTGH.FreeBattle
{
    /// <summary>
    /// Characters the player can pick as a fighter in the free battle mode (both sides).
    /// Loaded from Resources so no scene needs a reference.
    /// </summary>
    [CreateAssetMenu(fileName = "FreeBattleRoster", menuName = "NTGH/Free Battle/Roster")]
    public class FreeBattleRosterSO : ScriptableObject
    {
        public const string ResourcePath = "FreeBattleRoster";

        [Tooltip("Nhân vật chọn được làm đấu thủ (cả phe ta và đối thủ), theo thứ tự hiển thị.")]
        [SerializeField] private List<CharacterData> m_fighters = new List<CharacterData>();

        [Tooltip("Đấu thủ mặc định của phe ta (Đầu Bự).")]
        [SerializeField] private CharacterData m_defaultPlayerFighter;

        static FreeBattleRosterSO s_instance;

        public static FreeBattleRosterSO Instance
        {
            get
            {
                if (s_instance == null)
                {
                    s_instance = Resources.Load<FreeBattleRosterSO>(ResourcePath);
                }
                return s_instance;
            }
        }

        public IReadOnlyList<CharacterData> Fighters => m_fighters;

        public CharacterData DefaultPlayerFighter =>
            m_defaultPlayerFighter != null ? m_defaultPlayerFighter : (m_fighters.Count > 0 ? m_fighters[0] : null);

        /// <summary>Fighters are saved by asset name (unique inside the roster).</summary>
        public static string GetFighterId(CharacterData fighter) => fighter != null ? fighter.name : string.Empty;

        public CharacterData GetFighterById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < m_fighters.Count; i++)
            {
                if (m_fighters[i] != null && m_fighters[i].name == id) return m_fighters[i];
            }
            return null;
        }

        /// <summary>
        /// The teammate card that is this character (itself, its linkedCard, or a card with the same display name),
        /// so one character never fights twice in a battle.
        /// </summary>
        public static CharacterData FindCardOf(CharacterData fighter, TeammateCardDatabaseSO database)
        {
            if (fighter == null) return null;
            if (fighter.Card != null) return fighter.Card;
            if (database == null || fighter.Character == null || string.IsNullOrEmpty(fighter.Character.Name)) return null;

            string name = fighter.Character.Name.Trim();
            var cards = database.Cards;
            for (int i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                if (card != null && string.Equals(card.SourceDisplayName?.Trim(), name, System.StringComparison.OrdinalIgnoreCase))
                {
                    return card;
                }
            }
            return null;
        }
    }
}
