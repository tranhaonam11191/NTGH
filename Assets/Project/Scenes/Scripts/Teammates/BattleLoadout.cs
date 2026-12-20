using System.Collections.Generic;
using NTGH.UI;
using UnityEngine;

namespace NTGH.Teammates
{
    /// <summary>
    /// Snapshot of a combatant's equipped support items (Weapon, Outfit, and up to 4 Teammate Cards)
    /// passed into GameController when starting a battle.
    /// </summary>
    public class BattleLoadout
    {
        public string WeaponId { get; set; }
        public string WeaponName { get; set; }
        public Sprite WeaponIcon { get; set; }
        /// <summary>Legacy flat attack of the weapon. Kept for data/UI, no longer added to Công (the weapon is a cooldown slot now).</summary>
        public int WeaponBonusAttack { get; set; }
        /// <summary>Swords per volley of the weapon slot (0 = no weapon).</summary>
        public int WeaponSwordCount { get; set; }
        public float WeaponDamageMultiplier { get; set; }
        public float WeaponCooldownSeconds { get; set; }
        /// <summary>Direction of the tip in the weapon image, in degrees (0 = right, 90 = up).</summary>
        public float WeaponTipAngle { get; set; }

        public string OutfitId { get; set; }
        public string OutfitName { get; set; }
        public Sprite OutfitIcon { get; set; }
        /// <summary>Bonus HP added to the character's base HP. Outfits are cosmetic since 1.7.0: for the player this is always <see cref="BattleBalance.PlayerBonusHealth"/>; enemies use CharacterData.outfitBonusHealth.</summary>
        public int OutfitBonusHealth { get; set; }

        public CharacterData[] Teammates { get; } = new CharacterData[TeammateCardDatabaseSO.MaxSquadSlots];

        /// <summary>Attack cards (only the first <see cref="BattleBalance.MaxAttackCards"/> count). The weapon no longer adds Công.</summary>
        public int GetTotalAttackBonus()
        {
            int bonus = 0;
            int attackCards = 0;
            for (int i = 0; i < Teammates.Length && attackCards < BattleBalance.MaxAttackCards; i++)
            {
                var card = Teammates[i];
                if (card != null && card.CardType == TeammateCardType.Attack)
                {
                    bonus += Mathf.Max(0, card.EffectValue);
                    attackCards++;
                }
            }
            return bonus;
        }

        /// <summary>Công: character attack + weapon + attack cards.</summary>
        public int GetPower(Character character)
        {
            return Mathf.Max(0, character != null ? character.attack : 0) + GetTotalAttackBonus();
        }

        /// <summary>Thủ: character defence + every card's own Thủ + defender cards.</summary>
        public int GetDefense(Character character)
        {
            return Mathf.Max(0, character != null ? character.defence : 0) + GetTotalDamageReduction();
        }

        public int GetTotalDamageReduction()
        {
            int reduction = 0;
            for (int i = 0; i < Teammates.Length; i++)
            {
                var card = Teammates[i];
                if (card != null) reduction += card.DamageReduction;
            }
            return reduction;
        }

        /// <summary>
        /// A card can only fight once per battle: later copies of the same card (same asset or id) are cleared.
        /// Returns true when something was removed.
        /// </summary>
        public bool RemoveDuplicateTeammates()
        {
            bool removed = false;
            for (int i = 0; i < Teammates.Length; i++)
            {
                var card = Teammates[i];
                if (card == null) continue;
                for (int j = 0; j < i; j++)
                {
                    if (IsSameCard(Teammates[j], card))
                    {
                        Teammates[i] = null;
                        removed = true;
                        break;
                    }
                }
            }
            return removed;
        }

        /// <summary>Fills the 4 slots from a card list (null or short list = empty slots) and drops duplicates.</summary>
        public void SetTeammates(IReadOnlyList<CharacterData> cards)
        {
            for (int i = 0; i < Teammates.Length; i++)
            {
                Teammates[i] = cards != null && i < cards.Count ? cards[i] : null;
            }
            RemoveDuplicateTeammates();
        }

        static bool IsSameCard(CharacterData a, CharacterData b)
        {
            if (a == null || b == null) return false;
            if (a == b) return true;
            return !string.IsNullOrEmpty(a.Id) && a.Id == b.Id;
        }

        public static BattleLoadout FromUserData(
            UserData userData,
            ItemCatalogSO weaponCatalog,
            ItemCatalogSO outfitCatalog,
            TeammateCardDatabaseSO teammateDatabase,
            CreateItemReward fallbackWeapon = null)
        {
            var loadout = new BattleLoadout();
            if (userData == null) return loadout;

            userData.EnsureTeammateDefaults(teammateDatabase);

            // 1. Weapon
            string weaponId = userData.current_weapon_id;
            SelectableItemEntry weaponEntry = FindEntry(weaponCatalog, weaponId);
            if (weaponEntry != null)
            {
                loadout.WeaponId = weaponEntry.Id;
                loadout.WeaponName = weaponEntry.DisplayName;
                loadout.WeaponIcon = weaponEntry.PreviewSprite;
                loadout.WeaponBonusAttack = ResolveWeaponBonusAttack(weaponEntry);
                ApplyWeaponSlot(loadout, weaponEntry);
            }
            else if (fallbackWeapon != null && fallbackWeapon.ItemReward != null)
            {
                loadout.WeaponId = fallbackWeapon.ItemReward.ID;
                loadout.WeaponName = fallbackWeapon.ItemReward.Name;
                loadout.WeaponIcon = fallbackWeapon.ItemReward.Sprite;
                int fallbackPrice = NTGH.Economy.CurrencyConfig.GetItemPrice(fallbackWeapon.ItemReward.ID, fallbackWeapon.ItemReward.Price);
                loadout.WeaponBonusAttack = ResolveWeaponBonusAttack(fallbackWeapon.ItemReward.ID, fallbackPrice);
            }

            // 2. Outfit
            string outfitId = userData.current_outfit_id;
            SelectableItemEntry outfitEntry = FindEntry(outfitCatalog, outfitId);
            if (outfitEntry == null && outfitCatalog != null && outfitCatalog.Items != null && outfitCatalog.Items.Count > 0)
            {
                outfitEntry = outfitCatalog.Items[0];
            }
            if (outfitEntry != null)
            {
                loadout.OutfitId = outfitEntry.Id;
                loadout.OutfitName = outfitEntry.DisplayName;
                loadout.OutfitIcon = outfitEntry.PreviewSprite;
            }
            // Outfits are cosmetic since 1.7.0: the player always gets the same bonus HP.
            loadout.OutfitBonusHealth = BattleBalance.PlayerBonusHealth;

            // 3. Teammates (MaxSquadSlots)
            if (teammateDatabase != null)
            {
                for (int i = 0; i < TeammateCardDatabaseSO.MaxSquadSlots; i++)
                {
                    var card = teammateDatabase.GetCardById(userData.GetEquippedTeammateAt(i));
                    loadout.Teammates[i] = card != null && card.CanJoinSquad ? card : null;
                }
            }

            loadout.RemoveDuplicateTeammates();
            return loadout;
        }

        public static BattleLoadout FromCharacterData(
            CharacterData characterData,
            ItemCatalogSO weaponCatalog,
            ItemCatalogSO outfitCatalog)
        {
            var loadout = new BattleLoadout();
            if (characterData == null) return loadout;

            // Enemy Weapon
            if (!string.IsNullOrEmpty(characterData.equippedWeaponId))
            {
                var entry = FindEntry(weaponCatalog, characterData.equippedWeaponId);
                if (entry != null)
                {
                    loadout.WeaponId = entry.Id;
                    loadout.WeaponName = entry.DisplayName;
                    loadout.WeaponIcon = entry.PreviewSprite;
                    loadout.WeaponBonusAttack = characterData.weaponBonusAttack > 0
                        ? characterData.weaponBonusAttack
                        : ResolveWeaponBonusAttack(entry);
                    ApplyWeaponSlot(loadout, entry);
                }
            }
            if (loadout.WeaponIcon == null && characterData.weaponIcon != null)
            {
                loadout.WeaponIcon = characterData.weaponIcon;
                loadout.WeaponBonusAttack = Mathf.Max(0, characterData.weaponBonusAttack);
            }

            // Enemy Outfit
            if (!string.IsNullOrEmpty(characterData.equippedOutfitId))
            {
                var entry = FindEntry(outfitCatalog, characterData.equippedOutfitId);
                if (entry != null)
                {
                    loadout.OutfitId = entry.Id;
                    loadout.OutfitName = entry.DisplayName;
                    loadout.OutfitIcon = entry.PreviewSprite;
                    // Enemy HP is authored in CharacterData.health; the outfit is cosmetic unless a bonus is set explicitly.
                    loadout.OutfitBonusHealth = Mathf.Max(0, characterData.outfitBonusHealth);
                }
            }
            if (loadout.OutfitIcon == null && characterData.outfitIcon != null)
            {
                loadout.OutfitIcon = characterData.outfitIcon;
                loadout.OutfitBonusHealth = Mathf.Max(0, characterData.outfitBonusHealth);
            }

            // Support cards come from the level (LevelData.enemyTeammates), see SOManager.BuildEnemyBattleLoadout.
            return loadout;
        }

        private static SelectableItemEntry FindEntry(ItemCatalogSO catalog, string id)
        {
            if (catalog == null || catalog.Items == null || string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < catalog.Items.Count; i++)
            {
                var item = catalog.Items[i];
                if (item != null && item.Id == id) return item;
            }
            return null;
        }

        private static void ApplyWeaponSlot(BattleLoadout loadout, SelectableItemEntry entry)
        {
            loadout.WeaponSwordCount = entry.WeaponSwordCount;
            loadout.WeaponDamageMultiplier = entry.WeaponDamageMultiplier;
            loadout.WeaponCooldownSeconds = entry.WeaponCooldownSeconds;
            loadout.WeaponTipAngle = entry.WeaponTipAngle;
        }

        private static int ResolveWeaponBonusAttack(SelectableItemEntry entry)
        {
            if (entry == null) return 0;
            return entry.StatValue > 0 ? entry.StatValue : ResolveWeaponBonusAttack(entry.Id, entry.PriceGold);
        }

        private static int ResolveWeaponBonusAttack(string weaponId, int priceGold)
        {
            if (string.IsNullOrEmpty(weaponId)) return 0;
            string lower = weaponId.ToLowerInvariant();
            if (lower.Contains("katana")) return 3;
            if (lower.Contains("maloan")) return 5;
            return Mathf.Max(1, priceGold / 120);
        }

        private static int ResolveOutfitBonusHealth(SelectableItemEntry entry)
        {
            if (entry == null) return 0;
            return entry.StatValue > 0 ? entry.StatValue : ResolveOutfitBonusHealth(entry.Id, entry.SourceSubtitle);
        }

        private static int ResolveOutfitBonusHealth(string outfitId, string subtitle)
        {
            if (!string.IsNullOrEmpty(subtitle))
            {
                int plusIdx = subtitle.IndexOf('+');
                if (plusIdx >= 0)
                {
                    int num = 0;
                    bool found = false;
                    for (int i = plusIdx + 1; i < subtitle.Length; i++)
                    {
                        char c = subtitle[i];
                        if (char.IsDigit(c))
                        {
                            num = num * 10 + (c - '0');
                            found = true;
                        }
                        else if (found)
                        {
                            break;
                        }
                    }
                    if (found) return num;
                }
            }

            if (string.IsNullOrEmpty(outfitId)) return 0;
            if (outfitId.Contains("lv5")) return 250;
            if (outfitId.Contains("lv4")) return 150;
            if (outfitId.Contains("lv3")) return 90;
            if (outfitId.Contains("lv2")) return 50;
            if (outfitId.Contains("lv1")) return 20;
            return 0;
        }
    }
}
