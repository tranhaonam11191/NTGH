using System.Collections.Generic;
using System.Text.RegularExpressions;
using NTGH.Teammates;
using NTGH.UI;
using UnityEditor;
using UnityEngine;

namespace NTGH.EditorTools
{
    /// <summary>
    /// Writes the Arc Đầu Bự balance numbers (Tools/Balance/NTGH_Balance_Sim.xlsx, sheet DauBu_Man / DB_*)
    /// into cards, item catalogs, characters and levels. Safe to run again: it only sets values.
    /// </summary>
    public static class ArcDauBuBalanceApplier
    {
        const string CharFolder = "Assets/Project/Scenes/Data/Character/DauBu/";
        const string LevelFolder = "Assets/Project/Scenes/Data/DauBu/";
        const string WeaponCatalog = "Assets/Project/Data/ItemCatalogs/ItemCatalog_Weapon.asset";
        const string OutfitCatalog = "Assets/Project/Data/ItemCatalogs/ItemCatalog_Outfit.asset";

        // card name (CharacterData asset, legacy "Card_" prefix allowed) -> new effect value
        static readonly Dictionary<string, int> CardValues = new Dictionary<string, int>
        {
            { "Card_ADung", 3 }, { "Card_HanHan", 1 }, { "Card_TieuDienHo", 4 }, { "Card_DieuDuong", 5 },
            { "Card_TranHaoNam", 2 }, { "Card_DaiThienNhi", 2 }, { "Card_ThaiTu", 3 }, { "Card_QuaDen", 3 },
        };

        // item id -> (stat, subtitle)
        static readonly Dictionary<string, (int stat, string subtitle)> Items = new Dictionary<string, (int, string)>
        {
            { "Katana", (3, "Sắc bén • +3 Công") },
            { "MaLoan", (5, "Uy lực • +5 Công") },
            { "outfit_lv1_tucuu", (20, "Tứ Cửu • +20 HP") },
            { "outfit_lv2_hongcon", (50, "Hồng Côn • +50 HP") },
            { "outfit_lv3_songhoa", (90, "Song Hoa Hồng Côn • +90 HP") },
            { "outfit_lv4_nhilo", (150, "Nhị Lộ Nguyên Soái • +150 HP") },
            { "outfit_lv5_longdau", (250, "Long Đầu • +250 HP") },
        };

        struct PlayerStat { public string asset; public int atk, hp, def; }

        static readonly PlayerStat[] Players =
        {
            new PlayerStat { asset = "DauBu", atk = 7, hp = 100, def = 2 },
            new PlayerStat { asset = "ADung", atk = 8, hp = 100, def = 2 },
            new PlayerStat { asset = "DaiThienNhi", atk = 9, hp = 110, def = 2 },
        };

        struct EnemyStat
        {
            public int level;
            public string asset, copyFrom, weapon, linked;
            public int atk, hp, def;
            public string[] cards;
            public float interval;
            public bool attackOnStart;
        }

        static readonly EnemyStat[] Enemies =
        {
            new EnemyStat { level = 1, asset = "TuongChay", weapon = "", atk = 6, hp = 70, cards = new string[0], interval = 16.7f, attackOnStart = true },
            new EnemyStat { level = 2, asset = "TuongChay_L2", copyFrom = "TuongChay", weapon = "Katana", atk = 9, hp = 130, cards = new string[0], interval = 16.7f },
            new EnemyStat { level = 3, asset = "TranHaoNam", weapon = "Katana", linked = "Card_TranHaoNam", atk = 12, hp = 140, cards = new string[0], interval = 15f },
            new EnemyStat { level = 4, asset = "ALac", weapon = "Katana", linked = "Card_ALac", atk = 17, hp = 150, cards = new[] { "Card_TieuDienHo", "Card_TuongChay" }, interval = 15f },
            new EnemyStat { level = 5, asset = "ADung_L5_Boss", copyFrom = "ADung", weapon = "Katana", linked = "Card_ADung", atk = 17, hp = 310, cards = new[] { "Card_ALac", "Card_TieuDienHo" }, interval = 14f, attackOnStart = true },
            new EnemyStat { level = 6, asset = "QuaDen", weapon = "Katana", linked = "Card_QuaDen", atk = 25, hp = 155, cards = new[] { "Card_TieuDienHo", "Card_ADung", "Card_TuongChay" }, interval = 15f },
            new EnemyStat { level = 7, asset = "CuuCa", weapon = "Katana", atk = 26, hp = 215, cards = new[] { "Card_ALac", "Card_TieuDienHo" }, interval = 13f },
            new EnemyStat { level = 8, asset = "ALac_L8", copyFrom = "ALac", weapon = "Katana", linked = "Card_ALac", atk = 23, hp = 160, cards = new[] { "Card_TuongChay", "Card_TieuDienHo", "Card_ADung" }, interval = 12f },
            new EnemyStat { level = 9, asset = "SatThu", weapon = "Katana", atk = 20, hp = 300, cards = new[] { "Card_ALac", "Card_TieuDienHo", "Card_TuongChay" }, interval = 20f, attackOnStart = true },
        };

        [MenuItem("NTGH/Balance/Apply Arc Dau Bu Balance")]
        public static void Apply()
        {
            var log = new List<string>();
            ApplyCards(log);
            ApplyCatalog(WeaponCatalog, log);
            ApplyCatalog(OutfitCatalog, log);
            ApplyPlayers(log);
            ApplyEnemiesAndLevels(log);
            AssetDatabase.SaveAssets();
            Debug.Log("[Balance] Arc Đầu Bự applied:\n" + string.Join("\n", log));
        }

        static void ApplyCards(List<string> log)
        {
            foreach (var kv in CardValues)
            {
                var card = LoadCard(kv.Key);
                if (card == null) { log.Add("MISSING card " + kv.Key); continue; }

                var so = new SerializedObject(card);
                so.FindProperty("m_effectValue").intValue = kv.Value;
                var skill = so.FindProperty("m_skillDetail");
                // Heal cards keep their hand-written skill text (range / interval are not in this table).
                if (skill != null && !string.IsNullOrEmpty(skill.stringValue) && !card.CardType.IsHeal())
                {
                    string text = skill.stringValue;
                    text = card.CardType == TeammateCardType.Attack
                        ? Regex.Replace(text, @"\+\d+ sát thương", $"+{kv.Value} Công")
                        : Regex.Replace(text, @"giảm \d+ sát thương", $"giảm {kv.Value} sát thương");
                    skill.stringValue = text;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                log.Add($"{kv.Key}: {kv.Value}");
            }
        }

        static void ApplyCatalog(string path, List<string> log)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ItemCatalogSO>(path);
            if (catalog == null) { log.Add("MISSING catalog " + path); return; }

            var so = new SerializedObject(catalog);
            var items = so.FindProperty("m_items");
            for (int i = 0; i < items.arraySize; i++)
            {
                var item = items.GetArrayElementAtIndex(i);
                string id = item.FindPropertyRelative("m_id").stringValue;
                if (!Items.TryGetValue(id, out var data)) continue;
                item.FindPropertyRelative("m_statValue").intValue = data.stat;
                item.FindPropertyRelative("m_subtitle").stringValue = data.subtitle;
                log.Add($"{id}: {data.stat} ({data.subtitle})");
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void ApplyPlayers(List<string> log)
        {
            foreach (var p in Players)
            {
                var data = LoadChar(p.asset);
                if (data == null) { log.Add("MISSING player " + p.asset); continue; }
                data.Character.attack = p.atk;
                data.Character.health = p.hp;
                data.Character.defence = p.def;
                EditorUtility.SetDirty(data);
                log.Add($"Player {p.asset}: atk {p.atk} hp {p.hp} def {p.def}");
            }
        }

        static void ApplyEnemiesAndLevels(List<string> log)
        {
            foreach (var e in Enemies)
            {
                string path = CharFolder + e.asset + ".asset";
                if (!string.IsNullOrEmpty(e.copyFrom) && AssetDatabase.LoadAssetAtPath<CharacterData>(path) == null)
                {
                    AssetDatabase.CopyAsset(CharFolder + e.copyFrom + ".asset", path);
                    AssetDatabase.ImportAsset(path);
                    // A variant is not a card itself: drop the copied card Id (it links to the source card instead).
                    var copy = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                    if (copy != null)
                    {
                        var copySo = new SerializedObject(copy);
                        copySo.FindProperty("m_id").stringValue = string.Empty;
                        copySo.ApplyModifiedPropertiesWithoutUndo();
                    }
                    log.Add($"Created {e.asset} from {e.copyFrom}");
                }

                var data = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                if (data == null) { log.Add("MISSING enemy " + e.asset); continue; }

                data.Character.attack = e.atk;
                data.Character.health = e.hp;
                data.Character.defence = e.def;
                data.equippedWeaponId = e.weapon;
                data.weaponBonusAttack = 0;
                data.outfitBonusHealth = 0;
                var linked = string.IsNullOrEmpty(e.linked) ? null : LoadCard(e.linked);
                data.linkedCard = linked == data ? null : linked;
                EditorUtility.SetDirty(data);

                var level = AssetDatabase.LoadAssetAtPath<LevelData>($"{LevelFolder}Level{e.level:00}.asset");
                if (level == null) { log.Add($"MISSING Level{e.level:00}"); continue; }
                level.enemy = data;
                // The enemy's support cards belong to the level, not to the enemy character.
                level.enemyTeammates = new List<CharacterData>();
                foreach (var c in e.cards)
                {
                    var card = LoadCard(c);
                    if (card != null) level.enemyTeammates.Add(card);
                    else log.Add("MISSING card " + c);
                }
                level.enemyAttackInterval = e.interval;
                level.enemyAttackOnStart = e.attackOnStart;
                EditorUtility.SetDirty(level);
                log.Add($"Level{e.level:00}: {e.asset} atk {e.atk} hp {e.hp} cards [{string.Join(", ", e.cards)}] every {e.interval}s{(e.attackOnStart ? " (đánh ngay)" : "")}");
            }
        }

        static CharacterData LoadChar(string name) => AssetDatabase.LoadAssetAtPath<CharacterData>(CharFolder + name + ".asset");
        static CharacterData LoadCard(string name)
        {
            var card = CharacterCardAssets.FindByName(name);
            return card != null && card.IsTeammateCard ? card : null;
        }
    }
}
