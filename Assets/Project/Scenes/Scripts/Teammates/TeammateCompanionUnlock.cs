using System.Collections.Generic;

namespace NTGH.Teammates
{
    /// <summary>
    /// "Mở thẻ cùng": a card can list companion cards (<see cref="TeammateCardSO.UnlockWithCards"/>)
    /// that are granted at the same moment it is granted, e.g. Hạt Tiêu together with Trần Hạo Nam.
    /// Companions chain (a companion's own companions are included) and cycles are ignored.
    /// </summary>
    public static class TeammateCompanionUnlock
    {
        /// <summary>
        /// Returns <paramref name="cards"/> followed by every companion not already in the list and not yet owned.
        /// Order is kept: each companion appears after the cards that bring it.
        /// </summary>
        public static List<TeammateCardSO> ExpandWithCompanions(IReadOnlyList<TeammateCardSO> cards, UserData userData)
        {
            var result = new List<TeammateCardSO>();
            if (cards == null) return result;

            var seenIds = new HashSet<string>();
            for (int i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                if (card == null || string.IsNullOrEmpty(card.Id) || !seenIds.Add(card.Id)) continue;
                result.Add(card);
            }

            // Breadth-first so chained companions are picked up; result grows while we walk it.
            for (int i = 0; i < result.Count; i++)
            {
                var companions = result[i].UnlockWithCards;
                if (companions == null) continue;
                for (int j = 0; j < companions.Count; j++)
                {
                    var companion = companions[j];
                    if (companion == null || string.IsNullOrEmpty(companion.Id)) continue;
                    if (!seenIds.Add(companion.Id)) continue;
                    if (userData != null && userData.IsTeammateUnlocked(companion.Id)) continue;
                    result.Add(companion);
                }
            }

            return result;
        }

        /// <summary>
        /// Unlocks <paramref name="card"/> and all its companions. Returns the ids that were newly unlocked.
        /// Does not save.
        /// </summary>
        public static List<string> UnlockWithCompanions(UserData userData, TeammateCardSO card, bool markAsNew)
        {
            var unlocked = new List<string>();
            if (userData == null || card == null) return unlocked;

            var all = ExpandWithCompanions(new[] { card }, userData);
            for (int i = 0; i < all.Count; i++)
            {
                if (userData.UnlockTeammate(all[i].Id, markAsNew))
                {
                    unlocked.Add(all[i].Id);
                }
            }
            return unlocked;
        }

        /// <summary>
        /// Save migration: grants companions of cards the player already owns (e.g. saves that got
        /// Trần Hạo Nam before Hạt Tiêu existed). Newly granted companions are marked as new.
        /// Returns true if anything changed. Does not save.
        /// </summary>
        public static bool SyncOwnedCompanions(UserData userData, TeammateCardDatabaseSO database)
        {
            if (userData == null || database == null || database.Cards == null) return false;

            var owned = new List<TeammateCardSO>();
            for (int i = 0; i < database.Cards.Count; i++)
            {
                var card = database.Cards[i];
                if (card != null && !string.IsNullOrEmpty(card.Id) && userData.unlocked_teammate_ids.Contains(card.Id))
                {
                    owned.Add(card);
                }
            }

            bool changed = false;
            var expanded = ExpandWithCompanions(owned, userData);
            for (int i = owned.Count; i < expanded.Count; i++)
            {
                if (userData.UnlockTeammate(expanded[i].Id, markAsNew: true))
                {
                    changed = true;
                }
            }
            return changed;
        }
    }
}
