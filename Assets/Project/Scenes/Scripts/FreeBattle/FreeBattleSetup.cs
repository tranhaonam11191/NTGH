using System.Collections.Generic;
using NTGH.Teammates;
using UnityEngine;

namespace NTGH.FreeBattle
{
    /// <summary>One side of a free battle: the fighter and up to MaxSquadSlots teammate cards.</summary>
    public class FreeBattleSide
    {
        public CharacterData Fighter;
        public readonly CharacterData[] Cards = new CharacterData[TeammateCardDatabaseSO.MaxSquadSlots];

        public int CardCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Cards.Length; i++) if (Cards[i] != null) count++;
                return count;
            }
        }

        public bool HasCard(CharacterData card) => IndexOf(card) >= 0;

        public int IndexOf(CharacterData card)
        {
            for (int i = 0; i < Cards.Length; i++)
            {
                if (FreeBattleSetup.SameCard(Cards[i], card)) return i;
            }
            return -1;
        }

        public bool Add(CharacterData card)
        {
            if (card == null || HasCard(card)) return false;
            for (int i = 0; i < Cards.Length; i++)
            {
                if (Cards[i] == null)
                {
                    Cards[i] = card;
                    return true;
                }
            }
            return false;
        }

        public bool Remove(CharacterData card)
        {
            int index = IndexOf(card);
            if (index < 0) return false;
            Cards[index] = null;
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Cards.Length) return;
            Cards[index] = null;
        }

        public void ClearCards()
        {
            for (int i = 0; i < Cards.Length; i++) Cards[i] = null;
        }
    }

    /// <summary>Totals shown on a side panel (the same numbers the battle uses).</summary>
    public struct FreeBattleSideStats
    {
        public int Health;
        public int Attack;
        public int DamageReduction;
        public int HealMin;
        public int HealMax;
        public int HealOverTime;

        public string HealText
        {
            get
            {
                if (HealMax > 0) return HealMax > HealMin ? $"{HealMin}–{HealMax}" : HealMin.ToString();
                return HealOverTime > 0 ? $"{HealOverTime}/s" : "0";
            }
        }
    }

    /// <summary>
    /// The free battle (ĐẤU TỰ DO) team setup and its rules:
    /// player cards must be owned, enemy cards can be any card, and one character appears at most once
    /// in the battle (as a fighter or as a card, on either side).
    /// </summary>
    public class FreeBattleSetup
    {
        public enum Usage
        {
            None,
            CardThisSide,
            CardOtherSide,
            FighterThisSide,
            FighterOtherSide,
        }

        public readonly FreeBattleSide Player = new FreeBattleSide();
        public readonly FreeBattleSide Enemy = new FreeBattleSide();

        readonly TeammateCardDatabaseSO m_database;
        readonly FreeBattleRosterSO m_roster;

        public FreeBattleSetup(TeammateCardDatabaseSO database, FreeBattleRosterSO roster)
        {
            m_database = database;
            m_roster = roster;
            Player.Fighter = roster != null ? roster.DefaultPlayerFighter : null;
        }

        public TeammateCardDatabaseSO Database => m_database;
        public FreeBattleRosterSO Roster => m_roster;
        public bool IsReady => Player.Fighter != null && Enemy.Fighter != null;

        public FreeBattleSide GetSide(bool enemy) => enemy ? Enemy : Player;

        public static bool SameCard(CharacterData a, CharacterData b)
        {
            if (a == null || b == null) return false;
            if (a == b) return true;
            return !string.IsNullOrEmpty(a.Id) && a.Id == b.Id;
        }

        public CharacterData CardOf(CharacterData fighter) => FreeBattleRosterSO.FindCardOf(fighter, m_database);

        public static bool IsOwned(CharacterData card)
        {
            User.EnsureLoaded();
            return card != null && User.data != null && User.data.IsTeammateUnlocked(card.Id);
        }

        /// <summary>Player side: owned teammate cards only (enemy cards never join the player's team).</summary>
        public static bool CanUseForPlayer(CharacterData card) => card != null && !card.IsEnemyCard && IsOwned(card);

        #region Usage

        /// <summary>Where this card's character already is, seen from the side being edited.</summary>
        public Usage GetCardUsage(CharacterData card, bool forEnemy)
        {
            if (card == null) return Usage.None;
            var self = GetSide(forEnemy);
            var other = GetSide(!forEnemy);
            if (SameCard(CardOf(self.Fighter), card)) return Usage.FighterThisSide;
            if (SameCard(CardOf(other.Fighter), card)) return Usage.FighterOtherSide;
            if (self.HasCard(card)) return Usage.CardThisSide;
            if (other.HasCard(card)) return Usage.CardOtherSide;
            return Usage.None;
        }

        /// <summary>Where this fighter's character already is, seen from the side being edited.</summary>
        public Usage GetFighterUsage(CharacterData fighter, bool forEnemy)
        {
            if (fighter == null) return Usage.None;
            var self = GetSide(forEnemy);
            var other = GetSide(!forEnemy);
            if (self.Fighter == fighter) return Usage.FighterThisSide;
            if (other.Fighter == fighter) return Usage.FighterOtherSide;

            var card = CardOf(fighter);
            if (card != null)
            {
                if (self.HasCard(card)) return Usage.CardThisSide;
                if (other.HasCard(card)) return Usage.CardOtherSide;
            }
            return Usage.None;
        }

        #endregion

        #region Edits

        /// <summary>Adds a card to the first free slot. False when the tray is full or the card is not allowed.</summary>
        public bool TryAddCard(CharacterData card, bool forEnemy)
        {
            if (card == null) return false;
            if (!forEnemy && !CanUseForPlayer(card)) return false;
            var usage = GetCardUsage(card, forEnemy);
            if (usage == Usage.FighterThisSide || usage == Usage.FighterOtherSide || usage == Usage.CardThisSide) return false;
            if (usage == Usage.CardOtherSide) return false;
            return GetSide(forEnemy).Add(card);
        }

        /// <summary>
        /// Puts a card in one slot, replacing what is there (null empties the slot). A card already in another
        /// slot of this side swaps places; a card on the other side moves over. False when the card is not allowed.
        /// </summary>
        public bool SetCardAt(CharacterData card, bool forEnemy, int slot)
        {
            var cards = GetSide(forEnemy).Cards;
            if (slot < 0 || slot >= cards.Length) return false;
            if (card == null)
            {
                cards[slot] = null;
                return true;
            }

            if (!forEnemy && !CanUseForPlayer(card)) return false;
            switch (GetCardUsage(card, forEnemy))
            {
                case Usage.FighterThisSide:
                case Usage.FighterOtherSide:
                    return false;
                case Usage.CardThisSide:
                    cards[GetSide(forEnemy).IndexOf(card)] = cards[slot];
                    break;
                case Usage.CardOtherSide:
                    GetSide(!forEnemy).Remove(card);
                    break;
            }
            cards[slot] = card;
            return true;
        }

        /// <summary>
        /// Sets a side's fighter. Picking the other side's fighter swaps the two fighters; the character's own card
        /// leaves both trays.
        /// </summary>
        public void SetFighter(CharacterData fighter, bool forEnemy)
        {
            if (fighter == null) return;
            var self = GetSide(forEnemy);
            var other = GetSide(!forEnemy);
            if (self.Fighter == fighter) return;

            if (other.Fighter == fighter)
            {
                other.Fighter = self.Fighter;
            }
            self.Fighter = fighter;

            RemoveFighterCards(self.Fighter);
            RemoveFighterCards(other.Fighter);
        }

        void RemoveFighterCards(CharacterData fighter)
        {
            var card = CardOf(fighter);
            if (card == null) return;
            Player.Remove(card);
            Enemy.Remove(card);
        }

        /// <summary>XÓA: the enemy loses its fighter and cards; the player goes back to the default fighter.</summary>
        public void ClearSide(bool enemy)
        {
            var side = GetSide(enemy);
            side.ClearCards();
            if (enemy)
            {
                side.Fighter = null;
                return;
            }

            var fallback = m_roster != null ? m_roster.DefaultPlayerFighter : null;
            if (fallback != null && fallback == Enemy.Fighter) fallback = PickFirstFreeFighter(false);
            side.Fighter = fallback;
            RemoveFighterCards(side.Fighter);
        }

        /// <summary>DÙNG ĐỘI HÌNH: loads the Home squad onto the player side. Returns how many cards were skipped.</summary>
        public int UseHomeSquad()
        {
            User.EnsureLoaded();
            Player.ClearCards();
            if (User.data == null || m_database == null) return 0;

            int skipped = 0;
            for (int i = 0; i < UserData.MaxTeammateSlots; i++)
            {
                var card = m_database.GetCardById(User.data.GetEquippedTeammateAt(i));
                if (card == null) continue;
                if (!TryAddCard(card, false)) skipped++;
            }
            return skipped;
        }

        /// <summary>NGẪU NHIÊN: a random enemy fighter and up to MaxSquadSlots random cards that clash with nothing.</summary>
        public void RandomizeEnemy()
        {
            Enemy.ClearCards();
            Enemy.Fighter = null;

            var fighters = new List<CharacterData>();
            if (m_roster != null)
            {
                for (int i = 0; i < m_roster.Fighters.Count; i++)
                {
                    var fighter = m_roster.Fighters[i];
                    if (fighter != null && GetFighterUsage(fighter, true) == Usage.None) fighters.Add(fighter);
                }
            }
            if (fighters.Count > 0) Enemy.Fighter = fighters[Random.Range(0, fighters.Count)];

            var cards = new List<CharacterData>();
            if (m_database != null)
            {
                for (int i = 0; i < m_database.Cards.Count; i++)
                {
                    var card = m_database.Cards[i];
                    if (card != null && GetCardUsage(card, true) == Usage.None) cards.Add(card);
                }
            }
            for (int i = 0; i < TeammateCardDatabaseSO.MaxSquadSlots && cards.Count > 0; i++)
            {
                int pick = Random.Range(0, cards.Count);
                Enemy.Add(cards[pick]);
                cards.RemoveAt(pick);
            }
        }

        CharacterData PickFirstFreeFighter(bool forEnemy)
        {
            if (m_roster == null) return null;
            for (int i = 0; i < m_roster.Fighters.Count; i++)
            {
                var fighter = m_roster.Fighters[i];
                if (fighter != null && GetFighterUsage(fighter, forEnemy) == Usage.None) return fighter;
            }
            return null;
        }

        /// <summary>Drops whatever breaks the rules (lost cards, duplicates, characters used twice).</summary>
        public void Sanitize()
        {
            if (Player.Fighter == null || Player.Fighter == Enemy.Fighter)
            {
                Player.Fighter = m_roster != null ? m_roster.DefaultPlayerFighter : null;
                if (Player.Fighter == Enemy.Fighter) Enemy.Fighter = null;
            }

            var playerCards = (CharacterData[])Player.Cards.Clone();
            var enemyCards = (CharacterData[])Enemy.Cards.Clone();
            Player.ClearCards();
            Enemy.ClearCards();
            for (int i = 0; i < playerCards.Length; i++) RestoreCard(playerCards[i], false, i);
            for (int i = 0; i < enemyCards.Length; i++) RestoreCard(enemyCards[i], true, i);
        }

        /// <summary>Puts a card back in its own slot, only when nothing in the battle uses it yet.</summary>
        void RestoreCard(CharacterData card, bool forEnemy, int slot)
        {
            if (card != null && GetCardUsage(card, forEnemy) == Usage.None) SetCardAt(card, forEnemy, slot);
        }

        #endregion

        #region Stats

        public FreeBattleSideStats ComputeStats(bool enemy)
        {
            var stats = new FreeBattleSideStats();
            var side = GetSide(enemy);
            if (side.Fighter == null || side.Fighter.Character == null) return stats;

            var loadout = enemy ? BuildEnemyLoadout() : BuildPlayerLoadout();
            stats.Health = Mathf.Max(1, side.Fighter.Character.health + loadout.OutfitBonusHealth);
            stats.Attack = loadout.GetPower(side.Fighter.Character);
            stats.DamageReduction = loadout.GetDefense(side.Fighter.Character);
            for (int i = 0; i < loadout.Teammates.Length; i++)
            {
                var card = loadout.Teammates[i];
                if (card == null) continue;
                if (card.CardType == TeammateCardType.HealOnMatch)
                {
                    stats.HealMin += card.EffectValue;
                    stats.HealMax += card.EffectValueMax;
                }
                else if (card.CardType == TeammateCardType.HealOverTime)
                {
                    stats.HealOverTime += card.EffectValue;
                }
            }
            return stats;
        }

        #endregion

        #region Battle

        /// <summary>The player's weapon and outfit always count, whichever fighter is picked.</summary>
        public BattleLoadout BuildPlayerLoadout()
        {
            var loadout = SOManager.instance != null ? SOManager.instance.BuildPlayerBattleLoadout(null) : new BattleLoadout();
            for (int i = 0; i < loadout.Teammates.Length; i++)
            {
                loadout.Teammates[i] = i < Player.Cards.Length ? Player.Cards[i] : null;
            }
            loadout.RemoveDuplicateTeammates();
            return loadout;
        }

        public BattleLoadout BuildEnemyLoadout()
        {
            var loadout = SOManager.instance != null ? SOManager.instance.BuildEnemyBattleLoadout(Enemy.Fighter) : new BattleLoadout();
            loadout.SetTeammates(Enemy.Cards);
            return loadout;
        }

        /// <summary>
        /// A throwaway level for GameController: the two fighters, the enemy cards, no story.
        /// The enemy CharacterData is a copy so the battle never touches the authored asset.
        /// </summary>
        public LevelData CreateBattleLevel()
        {
            if (!IsReady) return null;
            var level = ScriptableObject.CreateInstance<LevelData>();
            level.name = "FreeBattle";
            level.hideFlags = HideFlags.DontSave;
            level.displayName = UITexts.FreeBattleTitle.Source;
            level.defaultPlayer = Player.Fighter;
            level.enemy = CreateEnemyData();
            level.enemyTeammates = new List<CharacterData>();
            for (int i = 0; i < Enemy.Cards.Length; i++)
            {
                if (Enemy.Cards[i] != null) level.enemyTeammates.Add(Enemy.Cards[i]);
            }
            return level;
        }

        CharacterData CreateEnemyData()
        {
            if (Enemy.Fighter == null) return null;
            var enemy = Object.Instantiate(Enemy.Fighter);
            enemy.name = Enemy.Fighter.name;
            enemy.hideFlags = HideFlags.DontSave;
            return enemy;
        }

        #endregion

        #region Save

        public void LoadFromSave()
        {
            User.EnsureLoaded();
            var data = User.data;
            if (data == null || m_roster == null) return;
            data.EnsureFreeBattleDefaults();

            var playerFighter = m_roster.GetFighterById(data.free_battle_player_fighter_id);
            Player.Fighter = playerFighter != null ? playerFighter : m_roster.DefaultPlayerFighter;
            Enemy.Fighter = m_roster.GetFighterById(data.free_battle_enemy_fighter_id);
            Player.ClearCards();
            Enemy.ClearCards();
            FillCards(Player, data.free_battle_player_card_ids);
            FillCards(Enemy, data.free_battle_enemy_card_ids);
            Sanitize();
        }

        void FillCards(FreeBattleSide side, List<string> ids)
        {
            if (ids == null || m_database == null) return;
            for (int i = 0; i < ids.Count && i < side.Cards.Length; i++) side.Cards[i] = m_database.GetCardById(ids[i]);
        }

        public void Save()
        {
            User.EnsureLoaded();
            var data = User.data;
            if (data == null) return;
            data.EnsureFreeBattleDefaults();
            data.free_battle_player_fighter_id = FreeBattleRosterSO.GetFighterId(Player.Fighter);
            data.free_battle_enemy_fighter_id = FreeBattleRosterSO.GetFighterId(Enemy.Fighter);
            WriteCards(Player, data.free_battle_player_card_ids);
            WriteCards(Enemy, data.free_battle_enemy_card_ids);
            User.Save();
        }

        static void WriteCards(FreeBattleSide side, List<string> ids)
        {
            ids.Clear();
            for (int i = 0; i < side.Cards.Length; i++)
            {
                // Empty slots are kept as "" so every card comes back in the slot it was picked for.
                ids.Add(side.Cards[i] != null ? side.Cards[i].Id : string.Empty);
            }
        }

        #endregion
    }
}
