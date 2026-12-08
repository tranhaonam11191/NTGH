using System.Collections.Generic;
using System.Linq;
using NTGH.Teammates;
using UnityEditor;
using UnityEngine;

namespace NTGH.Editor
{
    /// <summary>
    /// One-click setup for KichBan.txt Lv1-Lv6:
    ///  1. Story.prefab inline video overlay (StoryInlineVideoBuilder)
    ///  2. Import Tools/ArcSheet/Arc_DauBu_KichBan_Lv1-6.json (creates missing CharacterData, rebuilds Level01-06, ArcsData)
    ///  3. Verify references (LevelData, CharacterData, VideoClip, Sprite, CharacterData, ArcsData)
    /// </summary>
    public static class KichBanSetupMenu
    {
        public const string JsonPath = "Tools/ArcSheet/Arc_DauBu_KichBan_Lv1-6.json";
        const string LevelFolder = "Assets/Project/Scenes/Data/DauBu";
        const string ArcsDataPath = "Assets/Project/Scenes/Data/ArcsData.asset";

        static readonly Dictionary<string, string> ExpectedVideos = new Dictionary<string, string>
        {
            { "Level02", "Cutscene_Lv2_Surround" },
            { "Level03", "Cutscene_Lv3_MeetTHN" },
            { "Level06", "Cutscene_Lv6_HacHoGym" },
        };

        [MenuItem("NTGH/Arc/KichBan Lv1-6/Apply All (Overlay + Import + Verify)")]
        public static void ApplyAll()
        {
            AssetDatabase.Refresh();
            StoryInlineVideoBuilder.Build();
            ArcJsonImporterWindow.ImportFromFile(JsonPath);
            Verify();
        }

        [MenuItem("NTGH/Arc/KichBan Lv1-6/Verify References")]
        public static void Verify()
        {
            var errors = new List<string>();
            int lines = 0, videos = 0, cards = 0;

            for (int i = 1; i <= 6; i++)
            {
                string id = $"Level{i:00}";
                var level = AssetDatabase.LoadAssetAtPath<LevelData>($"{LevelFolder}/{id}.asset");
                if (level == null) { errors.Add($"{id}: thiếu LevelData"); continue; }
                if (!level.HasCombatants) errors.Add($"{id}: thiếu defaultPlayer/enemy hợp lệ");
                if (level.defaultPlayer != null && level.defaultPlayer.Character.avatar == null)
                    errors.Add($"{id}: avatar player '{level.defaultPlayer.name}' trống");
                if (level.enemy != null && level.enemy.Character.avatar == null)
                    errors.Add($"{id}: avatar enemy '{level.enemy.name}' trống");

                bool foundVideo = false;
                foreach (var conv in level.conversations)
                {
                    foreach (var line in conv.lines)
                    {
                        lines++;
                        if (!line.HasDialogueContent) errors.Add($"{id}/{conv.trigger}: dòng rỗng");
                        if (line.videoClip != null) { videos++; foundVideo = true; }
                        if (!string.IsNullOrEmpty(line.content) && line.content.Contains(":") && line.imgCharacter == null)
                            errors.Add($"{id}/{conv.trigger}: thiếu Sprite cho \"{Truncate(line.content)}\"");
                        if (line.rewardTeammateCards != null)
                        {
                            foreach (var card in line.rewardTeammateCards)
                            {
                                if (card == null) errors.Add($"{id}: thẻ thưởng (CharacterData) null");
                                else cards++;
                            }
                        }
                    }
                }

                if (ExpectedVideos.TryGetValue(id, out var clipName) && !foundVideo)
                    errors.Add($"{id}: chưa gắn VideoClip '{clipName}'");
            }

            var quaDen = AssetDatabase.FindAssets("QuaDen t:CharacterData")
                .Select(g => AssetDatabase.LoadAssetAtPath<CharacterData>(AssetDatabase.GUIDToAssetPath(g)))
                .FirstOrDefault(c => c != null && c.name == "QuaDen");
            if (quaDen == null) errors.Add("Thiếu CharacterData QuaDen");
            else
            {
                // The enemy's support cards live on the level whose enemy is Quạ Đen.
                var quaDenLevel = AssetDatabase.FindAssets("t:LevelData")
                    .Select(g => AssetDatabase.LoadAssetAtPath<LevelData>(AssetDatabase.GUIDToAssetPath(g)))
                    .FirstOrDefault(l => l != null && l.enemy == quaDen);
                if (quaDenLevel == null) errors.Add("Không có LevelData nào dùng QuaDen làm địch");
                else
                {
                    var ids = (quaDenLevel.enemyTeammates ?? new List<CharacterData>()).Where(c => c != null).Select(c => c.Id).ToList();
                    if (!ids.Contains("tm_tieu_dien_ho") || !ids.Contains("tm_a_dung"))
                        errors.Add($"{quaDenLevel.name}.enemyTeammates thiếu Tiếu Diện Hổ/A Dũng (hiện: {string.Join(", ", ids)})");
                }
            }

            var db = AssetDatabase.LoadAssetAtPath<TeammateCardDatabaseSO>("Assets/Project/Data/Teammates/TeammateCardDatabase.asset");
            foreach (var cardId in new[] { "tm_han_han", "tm_tran_hao_nam", "tm_dai_thien_nhi", "tm_tieu_dien_ho", "tm_a_dung" })
            {
                if (db == null || db.GetCardById(cardId) == null) errors.Add($"TeammateCardDatabase thiếu {cardId}");
            }

            var arcs = AssetDatabase.LoadAssetAtPath<ArcsData>(ArcsDataPath);
            var ordered = arcs != null ? arcs.GetOrderedLevels() : null;
            if (ordered == null || ordered.Count < 6) errors.Add("ArcsData chưa có đủ 6 level");
            else
            {
                for (int i = 0; i < 6; i++)
                {
                    if (ordered[i] == null || ordered[i].name != $"Level{i + 1:00}")
                        errors.Add($"ArcsData[{i}] = {(ordered[i] != null ? ordered[i].name : "null")}, mong đợi Level{i + 1:00}");
                }
            }

            string summary = $"[KichBan Verify] lines={lines}, videos={videos}/3, rewardCards={cards}, errors={errors.Count}";
            if (errors.Count == 0) Debug.Log(summary + " — OK");
            else
            {
                Debug.LogError(summary);
                foreach (var e in errors) Debug.LogError("[KichBan Verify] " + e);
            }
        }

        static string Truncate(string s) => s.Length <= 40 ? s : s.Substring(0, 40) + "…";
    }
}
