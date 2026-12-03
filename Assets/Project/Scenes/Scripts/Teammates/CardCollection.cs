using System.Collections.Generic;

namespace NTGH.Teammates
{
    /// <summary>
    /// Bộ sưu tập thẻ nhân vật: một thẻ được tính là "đã xuất hiện" khi người chơi đã mở khóa nó,
    /// hoặc nhân vật của thẻ (người chơi, kẻ địch, hay đồng đội kẻ địch mang theo) có mặt trong một màn đã qua.
    /// Thứ tự hiển thị theo <see cref="TeammateCardDatabaseSO.Cards"/>.
    /// </summary>
    public static class CardCollection
    {
        public readonly struct Entry
        {
            public readonly TeammateCardSO Card;
            public readonly bool IsCollected;

            public Entry(TeammateCardSO card, bool isCollected)
            {
                Card = card;
                IsCollected = isCollected;
            }
        }

        public static List<Entry> BuildEntries(TeammateCardDatabaseSO database)
        {
            var entries = new List<Entry>();
            if (database == null || database.Cards == null) return entries;

            User.EnsureLoaded();
            HashSet<TeammateCardSO> metCards = CollectCardsMetInStory();

            for (int i = 0; i < database.Cards.Count; i++)
            {
                var card = database.Cards[i];
                if (card == null) continue;

                bool collected = metCards.Contains(card) ||
                                 (User.data != null && User.data.IsTeammateUnlocked(card.Id));
                entries.Add(new Entry(card, collected));
            }
            return entries;
        }

        public static int CountCollected(List<Entry> entries)
        {
            int count = 0;
            if (entries == null) return count;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].IsCollected) count++;
            }
            return count;
        }

        /// <summary>Cards whose character appeared in a level the player has already beaten (main run included).</summary>
        private static HashSet<TeammateCardSO> CollectCardsMetInStory()
        {
            var result = new HashSet<TeammateCardSO>();
            var soManager = SOManager.instance;
            if (soManager == null || soManager.ArcsData == null || User.data == null) return result;

            List<LevelData> levels = soManager.ArcsData.GetOrderedLevels();
            if (levels == null) return result;

            int reached = User.data.level;
            if (User.data.replay_active && User.data.replay_main_level > reached)
            {
                reached = User.data.replay_main_level;
            }

            int beatenCount = reached < levels.Count ? reached : levels.Count;
            for (int i = 0; i < beatenCount; i++)
            {
                var level = levels[i];
                if (level == null) continue;
                AddCharacterCards(level.defaultPlayer, result);
                AddCharacterCards(level.enemy, result);
            }
            return result;
        }

        private static void AddCharacterCards(CharacterData character, HashSet<TeammateCardSO> result)
        {
            if (character == null) return;
            if (character.linkedCard != null) result.Add(character.linkedCard);

            if (character.equippedTeammates == null) return;
            for (int i = 0; i < character.equippedTeammates.Count; i++)
            {
                var card = character.equippedTeammates[i];
                if (card != null) result.Add(card);
            }
        }
    }
}
