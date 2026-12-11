using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace NTGH.Economy
{
    [Serializable]
    public class CurrencyRuleEntry
    {
        public string id;
        public string category;
        public string flowType;
        public string displayName;
        public int goldAmount;
        public int multiplier = 1;
        public string notes;
    }

    [Serializable]
    public class CurrencyItemEntry
    {
        public string id;
        public string category;
        public string displayName;
        public string subtitle;
        public string unlockMethod;
        public int priceGold;
        public int pack3Gold;
        public int adsRequired = 1;
        public string effectOrStats;
        public string notes;
    }

    [Serializable]
    public class CurrencyConfigData
    {
        public string version;
        public string spreadsheetId;
        public string currencyUnit;
        public List<CurrencyRuleEntry> rules = new List<CurrencyRuleEntry>();
        public List<CurrencyItemEntry> items = new List<CurrencyItemEntry>();
    }

    /// <summary>
    /// Central runtime currency configuration loaded from Resources/Data/CurrencyConfig.json
    /// (exported from the NTGH Google Sheet).
    /// </summary>
    public static class CurrencyConfig
    {
        public const string ResourcesPath = "Data/CurrencyConfig";

        public static class RuleIds
        {
            public const string BattleWinBase = "battle_win_base";
            public const string BattleWinAdMultiplier = "battle_win_ad_multiplier";
            public const string BattleLosePenalty = "battle_lose_penalty";
            public const string BattleReviveCost = "battle_revive_cost";
            public const string HeartFullRefillCost = "heart_full_refill_cost";
            public const string AdFreeGoldDefault = "ad_free_gold_default";
            public const string StartingGold = "starting_gold";
        }

        private static bool s_loaded;
        private static CurrencyConfigData s_data;
        private static readonly Dictionary<string, CurrencyRuleEntry> s_rulesById =
            new Dictionary<string, CurrencyRuleEntry>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, CurrencyItemEntry> s_itemsById =
            new Dictionary<string, CurrencyItemEntry>(StringComparer.OrdinalIgnoreCase);

        public static CurrencyConfigData Data
        {
            get
            {
                EnsureLoaded();
                return s_data;
            }
        }

        public static void EnsureLoaded()
        {
            if (s_loaded)
            {
                return;
            }

            Reload();
        }

        public static void Reload()
        {
            s_loaded = true;
            s_rulesById.Clear();
            s_itemsById.Clear();
            s_data = null;

            TextAsset asset = Resources.Load<TextAsset>(ResourcesPath);
            if (asset == null || string.IsNullOrWhiteSpace(asset.text))
            {
                Debug.LogWarning($"[CurrencyConfig] Missing or empty Resources/{ResourcesPath}.json; using fallback values.");
                return;
            }

            try
            {
                s_data = JsonConvert.DeserializeObject<CurrencyConfigData>(asset.text);
                if (s_data == null)
                {
                    return;
                }

                if (s_data.rules != null)
                {
                    for (int i = 0; i < s_data.rules.Count; i++)
                    {
                        CurrencyRuleEntry rule = s_data.rules[i];
                        if (rule != null && !string.IsNullOrEmpty(rule.id))
                        {
                            s_rulesById[rule.id] = rule;
                        }
                    }
                }

                if (s_data.items != null)
                {
                    for (int i = 0; i < s_data.items.Count; i++)
                    {
                        CurrencyItemEntry item = s_data.items[i];
                        if (item != null && !string.IsNullOrEmpty(item.id))
                        {
                            s_itemsById[item.id] = item;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[CurrencyConfig] Failed to parse Resources/{ResourcesPath}.json: {ex.Message}");
                s_data = null;
            }
        }

        public static bool TryGetRule(string ruleId, out CurrencyRuleEntry rule)
        {
            EnsureLoaded();
            if (string.IsNullOrEmpty(ruleId))
            {
                rule = null;
                return false;
            }

            return s_rulesById.TryGetValue(ruleId, out rule);
        }

        public static int GetRuleGold(string ruleId, int fallback)
        {
            return TryGetRule(ruleId, out CurrencyRuleEntry rule)
                ? Mathf.Max(0, rule.goldAmount)
                : Mathf.Max(0, fallback);
        }

        public static int GetRuleMultiplier(string ruleId, int fallback = 1)
        {
            return TryGetRule(ruleId, out CurrencyRuleEntry rule)
                ? Mathf.Max(1, rule.multiplier)
                : Mathf.Max(1, fallback);
        }

        public static bool TryGetItem(string itemId, out CurrencyItemEntry item)
        {
            EnsureLoaded();
            if (string.IsNullOrEmpty(itemId))
            {
                item = null;
                return false;
            }

            return s_itemsById.TryGetValue(itemId, out item);
        }

        public static int GetItemPrice(string itemId, int fallback)
        {
            return TryGetItem(itemId, out CurrencyItemEntry item)
                ? Mathf.Max(0, item.priceGold)
                : Mathf.Max(0, fallback);
        }

        public static int GetBoosterPackPrice(string boosterId, int packSize, int fallback)
        {
            if (!TryGetItem(boosterId, out CurrencyItemEntry item))
            {
                return Mathf.Max(1, fallback);
            }

            if (packSize >= 3 && item.pack3Gold > 0)
            {
                return item.pack3Gold;
            }

            return item.priceGold > 0 ? item.priceGold : Mathf.Max(1, fallback);
        }

        public static int GetAdsRequired(string itemId, int fallback = 1)
        {
            return TryGetItem(itemId, out CurrencyItemEntry item)
                ? Mathf.Max(1, item.adsRequired)
                : Mathf.Max(1, fallback);
        }

        public static CustomizeUnlockMethod GetUnlockMethod(string itemId, CustomizeUnlockMethod fallback)
        {
            if (!TryGetItem(itemId, out CurrencyItemEntry item) || string.IsNullOrEmpty(item.unlockMethod))
            {
                return fallback;
            }

            if (Enum.TryParse(item.unlockMethod, ignoreCase: true, out CustomizeUnlockMethod parsed))
            {
                return parsed;
            }

            return fallback;
        }
    }
}
