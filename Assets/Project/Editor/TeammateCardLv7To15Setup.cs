using System;
using System.Collections.Generic;
using NTGH.Teammates;
using UnityEditor;
using UnityEngine;

namespace NTGH.Editor
{
    /// <summary>
    /// Configures the 8 new CharacterData assets (Lv7-Lv15) as Teammate Cards,
    /// registers them in TeammateCardDatabase.asset, and re-imports Arc_DauBu_LiveExport.json
    /// so all LevelData reward/enemy card references bind cleanly.
    /// </summary>
    public static class TeammateCardLv7To15Setup
    {
        private const string CharacterFolder = "Assets/Project/Scenes/Data/Character/DauBu";
        private const string DatabasePath = "Assets/Project/Data/Teammates/TeammateCardDatabase.asset";

        private struct CardSpec
        {
            public string AssetName;
            public string Id;
            public string DisplayName;
            public int Role; // 0 = Teammate, 1 = Enemy
            public int CardType; // 0 = Attack, 1 = Defender, 2 = HealOnMatch, 3 = HealOverTime
            public string Title;
            public string Faction;
            public string Description;
            public string Detail;
            public string SkillDetail;
            public int EffectValue;
            public int EffectValueMax;
            public float HealInterval;
            public int PriceGold;
        }

        private static readonly CardSpec[] Specs =
        {
            new CardSpec
            {
                AssetName = "LapHoa",
                Id = "tm_lap_hoa",
                DisplayName = "Lập Hoa Chánh Nhân",
                Role = (int)TeammateCardRole.Teammate,
                CardType = (int)TeammateCardType.Attack,
                Title = "Song Hoa Hồng Côn",
                Faction = "Hòa Ký",
                Description = "Cao thủ Hòa Ký phong thái lạnh lùng. Tăng mạnh sát thương tấn công.",
                Detail = "Lập Hoa Chánh Nhân — Song Hoa Hồng Côn nổi danh giang hồ Hong Kong và Nhật Bản. Điềm tĩnh, trọng nghĩa khí, một khi ra tay luôn dứt khoát và chuẩn xác.",
                SkillDetail = "Khi xuất trận, cộng thêm +3 Công trực tiếp cho mỗi đòn tấn công.",
                EffectValue = 3,
                EffectValueMax = 0,
                HealInterval = 5f,
                PriceGold = 600
            },
            new CardSpec
            {
                AssetName = "LacDa",
                Id = "tm_lac_da",
                DisplayName = "Lạc Đà",
                Role = (int)TeammateCardRole.Enemy,
                CardType = (int)TeammateCardType.Defender,
                Title = "Long Đầu Đông Anh",
                Faction = "Đông Anh",
                Description = "Lão đại tối cao của xã đoàn Đông Anh. Giảm mạnh sát thương nhận vào.",
                Detail = "Lạc Đà — Long Đầu nắm quyền lực tối cao của Đông Anh. Lão luyện, thâm trầm và đầy toan tính trong những ván cờ giang hồ lớn.",
                SkillDetail = "Khi xuất trận, giảm 3 sát thương từ mỗi đòn tấn công của đối thủ.",
                EffectValue = 3,
                EffectValueMax = 0,
                HealInterval = 5f,
                PriceGold = 900
            },
            new CardSpec
            {
                AssetName = "HanTan",
                Id = "tm_han_tan",
                DisplayName = "Hàn Tân",
                Role = (int)TeammateCardRole.Teammate,
                CardType = (int)TeammateCardType.Defender,
                Title = "Chưởng Đà Nhân Quỳ Dũng",
                Faction = "Hồng Hưng",
                Description = "Đại ca Quỳ Dũng mưu trí và điềm tĩnh. Gia cố phòng thủ vững chắc.",
                Detail = "Hàn Tân — Chưởng Đà Nhân Quỳ Dũng của Hồng Hưng, nổi tiếng sâu sắc, nghĩa tình và kiên định khi bảo vệ anh em.",
                SkillDetail = "Khi xuất trận, giảm 3 sát thương từ mỗi đòn đánh của kẻ địch.",
                EffectValue = 3,
                EffectValueMax = 0,
                HealInterval = 5f,
                PriceGold = 650
            },
            new CardSpec
            {
                AssetName = "DaiPhi",
                Id = "tm_dai_phi",
                DisplayName = "Đại Phi",
                Role = (int)TeammateCardRole.Teammate,
                CardType = (int)TeammateCardType.Attack,
                Title = "Chưởng Đà Nhân Bắc Giác",
                Faction = "Hồng Hưng",
                Description = "Hào sảng, thẳng tính và cực kỳ liều lĩnh. Gia tăng lực đánh.",
                Detail = "Đại Phi — đại ca nổi danh hào khí ngút trời của Hồng Hưng. Trực giác giang hồ sắc bén, hết lòng vì huynh đệ vào sinh ra tử.",
                SkillDetail = "Khi xuất trận, cộng thêm +2 Công cho mỗi đòn tấn công.",
                EffectValue = 2,
                EffectValueMax = 0,
                HealInterval = 5f,
                PriceGold = 500
            },
            new CardSpec
            {
                AssetName = "KhungLong",
                Id = "tm_khung_long",
                DisplayName = "Khủng Long",
                Role = (int)TeammateCardRole.Enemy,
                CardType = (int)TeammateCardType.Attack,
                Title = "Cựu Chưởng Đà Nhân Đồn Môn",
                Faction = "Đồn Môn",
                Description = "Anh trai Hàn Tân, tính khí nóng nảy hung hãn. Đòn đánh đầy uy lực.",
                Detail = "Khủng Long — đại ca Đồn Môn nóng máu và kiêu ngạo, luôn xông thẳng vào hỗn chiến không ngại bất kỳ đối thủ nào.",
                SkillDetail = "Khi xuất trận, cộng thêm +3 Công cho mỗi lượt tấn công.",
                EffectValue = 3,
                EffectValueMax = 0,
                HealInterval = 5f,
                PriceGold = 550
            },
            new CardSpec
            {
                AssetName = "ThapTamMuoi",
                Id = "tm_thap_tam_muoi",
                DisplayName = "Thập Tam Muội",
                Role = (int)TeammateCardRole.Teammate,
                CardType = (int)TeammateCardType.HealOnMatch,
                Title = "Chưởng Đà Nhân Bát Lan",
                Faction = "Hồng Hưng",
                Description = "Nữ đại ca cá tính của Hồng Hưng. Hồi máu mỗi khi ghép ô.",
                Detail = "Thập Tam Muội — nữ Chưởng Đà Nhân bản lĩnh tại Vượng Giác / Bát Lan, vừa quyết liệt vừa khéo léo hỗ trợ đồng đội trong giao tranh.",
                SkillDetail = "Khi xuất trận, hồi ngẫu nhiên 2–4 máu mỗi lần người chơi ghép ô thành công.",
                EffectValue = 2,
                EffectValueMax = 4,
                HealInterval = 5f,
                PriceGold = 600
            },
            new CardSpec
            {
                AssetName = "NghiemPhong",
                Id = "tm_nghiem_phong",
                DisplayName = "Nghiêm Phong",
                Role = (int)TeammateCardRole.Enemy,
                CardType = (int)TeammateCardType.Attack,
                Title = "Sát Thủ Đại Lục",
                Faction = "Đông Anh",
                Description = "Sát thủ khét tiếng lạnh lùng tàn độc. Sát thương chí mạng cực lớn.",
                Detail = "Nghiêm Phong — sát thủ Đại Lục được Quạ Đen thuê ra tay với Hồng Hưng. Chưa từng để mục tiêu nào thoát khỏi tay hắn.",
                SkillDetail = "Khi xuất trận, cộng thêm +4 Công cho mỗi đòn tấn công.",
                EffectValue = 4,
                EffectValueMax = 0,
                HealInterval = 5f,
                PriceGold = 850
            },
            new CardSpec
            {
                AssetName = "TuongThienSinh",
                Id = "tm_tuong_thien_sinh",
                DisplayName = "Tưởng Thiên Sinh",
                Role = (int)TeammateCardRole.Teammate,
                CardType = (int)TeammateCardType.HealOverTime,
                Title = "Long Đầu Hồng Hưng",
                Faction = "Hồng Hưng",
                Description = "Long Đầu tối cao Hồng Hưng. Hồi phục sinh lực bền bỉ theo thời gian.",
                Detail = "Tưởng Thiên Sinh — vị Long Đầu điềm tĩnh, lịch lãm và đầy uy quyền của xã đoàn Hồng Hưng, luôn giữ thế chủ động trên mọi bàn đàm phán.",
                SkillDetail = "Khi xuất trận, tự động hồi 5 máu sau mỗi 5 giây trong trận đấu.",
                EffectValue = 5,
                EffectValueMax = 0,
                HealInterval = 5f,
                PriceGold = 1000
            }
        };

        [MenuItem("NTGH/Teammates/Configure 8 Cards (Lv7-15) & Re-Import Arc")]
        public static void ConfigureAllAndReimport()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var db = AssetDatabase.LoadAssetAtPath<TeammateCardDatabaseSO>(DatabasePath);
            if (db == null)
            {
                Debug.LogError($"[TeammateCardLv7To15Setup] Không tìm thấy {DatabasePath}");
                return;
            }

            var dbSo = new SerializedObject(db);
            var cardsProp = dbSo.FindProperty("m_cards");
            var existingInDb = new HashSet<CharacterData>();
            for (int i = 0; i < cardsProp.arraySize; i++)
            {
                var c = cardsProp.GetArrayElementAtIndex(i).objectReferenceValue as CharacterData;
                if (c != null) existingInDb.Add(c);
            }

            int configured = 0;
            int addedToDb = 0;

            foreach (var spec in Specs)
            {
                string path = $"{CharacterFolder}/{spec.AssetName}.asset";
                var ch = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                if (ch == null)
                {
                    Debug.LogError($"[TeammateCardLv7To15Setup] Thiếu CharacterData: {path}");
                    continue;
                }

                var so = new SerializedObject(ch);
                so.FindProperty("m_id").stringValue = spec.Id;
                so.FindProperty("m_displayName").stringValue = spec.DisplayName;
                so.FindProperty("m_role").enumValueIndex = spec.Role;
                so.FindProperty("m_cardType").enumValueIndex = spec.CardType;
                so.FindProperty("m_description").stringValue = spec.Description;
                so.FindProperty("m_title").stringValue = spec.Title;
                so.FindProperty("m_faction").stringValue = spec.Faction;
                so.FindProperty("m_detail").stringValue = spec.Detail;
                so.FindProperty("m_skillDetail").stringValue = spec.SkillDetail;

                var avatarProp = so.FindProperty("m_avatar");
                if (avatarProp != null && ch.Character != null && ch.Character.avatar != null)
                {
                    avatarProp.objectReferenceValue = ch.Character.avatar;
                }

                so.FindProperty("m_isMainHero").boolValue = false;
                so.FindProperty("m_effectValue").intValue = spec.EffectValue;
                so.FindProperty("m_effectValueMax").intValue = spec.EffectValueMax;
                so.FindProperty("m_healIntervalSeconds").floatValue = spec.HealInterval;
                so.FindProperty("m_unlockSource").enumValueIndex = (int)TeammateUnlockSource.Story;
                so.FindProperty("m_unlockMethod").intValue = 1;
                so.FindProperty("m_priceGold").intValue = spec.PriceGold;
                so.FindProperty("m_adsRequired").intValue = 1;
                so.FindProperty("m_unlockedByDefault").boolValue = false;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(ch);
                configured++;

                if (!existingInDb.Contains(ch))
                {
                    int idx = cardsProp.arraySize;
                    cardsProp.InsertArrayElementAtIndex(idx);
                    cardsProp.GetArrayElementAtIndex(idx).objectReferenceValue = ch;
                    existingInDb.Add(ch);
                    addedToDb++;
                }
            }

            dbSo.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();

            Debug.Log($"[TeammateCardLv7To15Setup] Configured={configured}/8, AddedToDatabase={addedToDb}, TotalInDatabase={cardsProp.arraySize}");

            // Re-import live JSON so Level07..Level15 bind all 8 newly configured cards cleanly
            ArcJsonImporterWindow.ImportFromFile("Tools/ArcSheet/Arc_DauBu_LiveExport.json", updateExistingCharacters: false);
            AssetDatabase.SaveAssets();
        }
    }
}
