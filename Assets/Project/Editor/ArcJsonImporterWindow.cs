using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NTGH.Teammates;
using UnityEditor;
using UnityEngine;
using UnityEngine.Video;

namespace NTGH.Editor
{
    public class ArcJsonImporterWindow : EditorWindow
    {
        [Serializable]
        private class ArcExportJson
        {
            public int schemaVersion = 1;
            public string arcId;
            public string arcName;
            public string outputFolder;
            public string arcsDataPath;
            public string defaultPlayerId;
            public List<ImageCatalogEntryJson> imageCatalog = new List<ImageCatalogEntryJson>();
            public List<CharacterEntryJson> characters = new List<CharacterEntryJson>();
            public List<LevelJson> levels = new List<LevelJson>();
        }

        [Serializable]
        private class CharacterEntryJson
        {
            public string characterId;
            public string name;
            public string imageId;
            public int health = 100;
            public int attack = 5;
            public int defence = 5;
            public bool isPlayer;
            public string equippedWeaponId;
            public string equippedOutfitId;
            public string rewardCardId;
            // Card that represents this character itself (exporter falls back to rewardCardId).
            public string linkedCardId;
            public bool hasAttackInterval;
            public float attackInterval;
            public bool hasCardFields;
            public string cardId;
            public string cardDisplayName;
            public string cardRole;
            public string cardType;
            public int cardEffectValue;
            public int cardEffectValueMax;
            public float cardHealIntervalSeconds = 5f;
            public int cardDefense;
            public string cardUnlockSource;
            public string cardUnlockMethod;
            public int cardPriceGold = 300;
            public int cardAdsRequired = 1;
            public bool cardUnlockedByDefault;
            public bool cardIsMainHero;
            public List<string> cardUnlockWithIds = new List<string>();
            public string cardTitle;
            public string cardFaction;
            public string cardDescription;
            public string cardDetail;
            public string cardSkillDetail;
            public bool hasBangHoiChucVu;
            public string bangHoi;
            public string chucVu;
        }

        [Serializable]
        private class ImageCatalogEntryJson
        {
            public string imageId;
            public string assetPath;
            public string driveFileId;
            public string fileExt;
            public string imageBase64;
        }

        [Serializable]
        private class LevelJson
        {
            public string levelId;
            public int levelOrder;
            public string displayName;
            public string defaultPlayerId;
            public string enemyId;
            public float finalStandEnemyHealth;
            public string itemRewardId;
            public string videoClipName;
            public string textJsonName;
            public List<string> lockedCardIds = new List<string>();
            // Levels column enemyCardIds: the enemy's support cards in this level (empty = none).
            // hasEnemyCardIds = the sheet has that column; old JSON without it keeps the cards already on LevelData.
            public bool hasEnemyCardIds;
            public List<string> enemyCardIds = new List<string>();
            // Levels columns stageBackground / stageGroundY. Empty name = keep the background already on LevelData.
            public string stageBackground;
            public float stageGroundY = -1f; // -1 = column absent, keep existing
            public List<ConversationGroupJson> conversations = new List<ConversationGroupJson>();
        }

        [Serializable]
        private class ConversationGroupJson
        {
            public string groupId;
            public string trigger;
            public float healthThreshold;
            public float delaySeconds;
            public List<DialogueLineJson> lines = new List<DialogueLineJson>();
        }

        [Serializable]
        private class DialogueLineJson
        {
            public int lineOrder;
            public bool isPlayer;
            public string imageId;
            public string speaker;
            public string content;
            public string videoClipName;
            public bool enlargeImage;
            public List<string> rewardCardIds = new List<string>();
        }

        private const int MaxEnemyCards = 3;
        private const string StageBackgroundFolder = "Assets/Project/Textures/StageBackgrounds";
        private const string DefaultJsonPath = "Tools/ArcSheet/Arc_DauBu_LiveExport.json";
        private const string DefaultImageSearchFolder = "Assets/Project/Textures/LevelTextures";

        private string m_JsonFilePath = DefaultJsonPath;
        private TextAsset m_JsonTextAsset;
        // JSON pasted from the clipboard (Sheet export dialog -> Copy JSON). Takes priority over file/TextAsset.
        private string m_PastedJson;
        private bool m_SavePastedJsonToFile = true;
        private bool m_UpdateArcsData = true;
        private bool m_OverwriteExistingLevels = true;
        private bool m_ImportEmbeddedImages = true;
        private bool m_OverwriteExistingImages = false;
        private bool m_CreateMissingCharacters = true;
        private bool m_UpdateExistingCharacters = false;
        // Headless imports (menus / MCP / batch) log instead of opening modal dialogs that block the editor.
        private bool m_Headless;
        private ArcExportJson m_PreviewData;
        private readonly List<string> m_PreviewWarnings = new List<string>();
        private Vector2 m_ScrollPos;

        [MenuItem("NTGH/Arc/Import Arc from JSON")]
        public static void OpenWindow()
        {
            var window = GetWindow<ArcJsonImporterWindow>("NTGH Arc JSON Importer");
            window.minSize = new Vector2(540f, 470f);
            window.Show();
        }

        /// <summary>Headless entry point (menus / batch): import a JSON file with default options.</summary>
        public static void ImportFromFile(string jsonPath, bool updateExistingCharacters = false)
        {
            var window = CreateInstance<ArcJsonImporterWindow>();
            try
            {
                window.m_JsonFilePath = jsonPath;
                window.m_UpdateExistingCharacters = updateExistingCharacters;
                window.m_Headless = true;
                window.ImportArcFromCurrentSource();
            }
            finally
            {
                DestroyImmediate(window);
            }
        }

        /// <summary>Batchmode entry point: -executeMethod NTGH.Editor.ArcJsonImporterWindow.ImportLiveExportBatch</summary>
        public static void ImportLiveExportBatch()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { DefaultImageSearchFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null && importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.SaveAndReimport();
                }
            }
            ImportFromFile(DefaultJsonPath, updateExistingCharacters: true);
            AssetDatabase.SaveAssets();
        }

        [MenuItem("NTGH/Arc/Verify Round-Trip Import (Live Export JSON)")]
        public static void VerifyRoundTripImport()
        {
            string fullPath = Path.GetFullPath(DefaultJsonPath);
            if (!File.Exists(fullPath))
            {
                Debug.LogError($"[ArcJsonVerify] Không tìm thấy file: {fullPath}");
                return;
            }

            var data = JsonUtility.FromJson<ArcExportJson>(File.ReadAllText(fullPath));
            if (data == null || data.levels == null || data.levels.Count == 0)
            {
                Debug.LogError("[ArcJsonVerify] JSON rỗng hoặc parse lỗi.");
                return;
            }

            var resolver = new AssetLookup(data.imageCatalog);
            var warnings = new List<string>();
            ValidateData(data, resolver, true, warnings);

            int matchedLevels = 0;
            int totalLinesJson = 0;
            int totalLinesAsset = 0;
            int mismatches = 0;

            foreach (var lvJson in data.levels.OrderBy(l => l.levelOrder))
            {
                string assetPath = $"{data.outputFolder.TrimEnd('/')}/{lvJson.levelId}.asset";
                var existing = AssetDatabase.LoadAssetAtPath<LevelData>(assetPath);
                if (existing == null)
                {
                    Debug.LogError($"[ArcJsonVerify] Thiếu asset: {assetPath}");
                    mismatches++;
                    continue;
                }

                matchedLevels++;
                int jLines = lvJson.conversations.Sum(c => c.lines != null ? c.lines.Count : 0);
                int aLines = existing.conversations.Sum(c => c.lines != null ? c.lines.Count : 0);
                totalLinesJson += jLines;
                totalLinesAsset += aLines;

                if (existing.displayName != lvJson.displayName ||
                    existing.conversations.Count != lvJson.conversations.Count ||
                    jLines != aLines)
                {
                    Debug.LogError($"[ArcJsonVerify] Lệch dữ liệu tại {lvJson.levelId}: JSON(convs={lvJson.conversations.Count}, lines={jLines}) vs Asset(convs={existing.conversations.Count}, lines={aLines})");
                    mismatches++;
                }
            }

            Debug.Log($"[ArcJsonVerify] RESULT: levels={matchedLevels}/{data.levels.Count}, lines={totalLinesJson}/{totalLinesAsset}, warnings={warnings.Count}, mismatches={mismatches}");
            foreach (var w in warnings)
            {
                Debug.LogWarning($"[ArcJsonVerify] Warning: {w}");
            }
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("NTGH — Google Sheet JSON → Arc ScriptableObject", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Import JSON xuất từ Google Sheet (NTGH Arc Tools -> Export Arc JSON): chọn file, hoặc bấm Copy JSON trên Sheet rồi \"Dán JSON từ clipboard\". Tự import ảnh Sprite mới từ Drive, tạo/cập nhật LevelData SO và ArcsData SO.",
                MessageType.Info);

            EditorGUILayout.Space(6f);

            using (new EditorGUILayout.HorizontalScope())
            {
                m_JsonFilePath = EditorGUILayout.TextField("JSON File Path", m_JsonFilePath);
                if (GUILayout.Button("Browse...", GUILayout.Width(84f)))
                {
                    string startDir = Path.GetDirectoryName(Path.GetFullPath(
                        string.IsNullOrWhiteSpace(m_JsonFilePath) ? DefaultJsonPath : m_JsonFilePath));
                    if (string.IsNullOrEmpty(startDir) || !Directory.Exists(startDir))
                        startDir = Application.dataPath;

                    string selected = EditorUtility.OpenFilePanel("Select Arc Export JSON", startDir, "json");
                    if (!string.IsNullOrEmpty(selected))
                    {
                        m_JsonFilePath = MakeProjectRelativeIfPossible(selected);
                        m_JsonTextAsset = null;
                        m_PastedJson = null;
                        LoadPreview();
                    }
                }
            }

            EditorGUI.BeginChangeCheck();
            m_JsonTextAsset = (TextAsset)EditorGUILayout.ObjectField(
                "Or TextAsset (Optional)", m_JsonTextAsset, typeof(TextAsset), false);
            if (EditorGUI.EndChangeCheck() && m_JsonTextAsset != null)
            {
                m_JsonFilePath = AssetDatabase.GetAssetPath(m_JsonTextAsset);
                m_PastedJson = null;
                LoadPreview();
            }

            DrawClipboardSource();

            EditorGUILayout.Space(4f);
            m_ImportEmbeddedImages = EditorGUILayout.ToggleLeft(
                "Tự động import ảnh (Base64 từ Google Drive) vào Assets/Project/Textures/LevelTextures", m_ImportEmbeddedImages);
            using (new EditorGUI.DisabledScope(!m_ImportEmbeddedImages))
            {
                EditorGUI.indentLevel++;
                m_OverwriteExistingImages = EditorGUILayout.ToggleLeft(
                    "Ghi đè ảnh nếu đã tồn tại trong Unity", m_OverwriteExistingImages);
                EditorGUI.indentLevel--;
            }

            m_OverwriteExistingLevels = EditorGUILayout.ToggleLeft(
                "Ghi đè LevelData.asset đã tồn tại (giữ nguyên GUID & reference)", m_OverwriteExistingLevels);
            m_CreateMissingCharacters = EditorGUILayout.ToggleLeft(
                "Tự tạo CharacterData còn thiếu từ tab Characters (Assets/Project/Scenes/Data/Character/<arcId>)", m_CreateMissingCharacters);
            using (new EditorGUI.DisabledScope(!m_CreateMissingCharacters))
            {
                EditorGUI.indentLevel++;
                m_UpdateExistingCharacters = EditorGUILayout.ToggleLeft(
                    "Ghi đè chỉ số/ảnh/thẻ của CharacterData đã tồn tại theo Sheet", m_UpdateExistingCharacters);
                EditorGUI.indentLevel--;
            }
            m_UpdateArcsData = EditorGUILayout.ToggleLeft(
                "Tự động cập nhật / thêm mới Arc vào ArcsData.asset", m_UpdateArcsData);

            EditorGUILayout.Space(8f);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Preview & Validate JSON", GUILayout.Height(30f)))
                {
                    LoadPreview();
                }

                GUI.backgroundColor = new Color(0.28f, 0.72f, 0.38f);
                if (GUILayout.Button("Import & Build Arc SO", GUILayout.Height(30f)))
                {
                    ImportArcFromCurrentSource();
                }
                GUI.backgroundColor = Color.white;
            }

            EditorGUILayout.Space(8f);
            DrawPreviewSection();
        }

        private void DrawClipboardSource()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Dán JSON từ clipboard", GUILayout.Height(24f), GUILayout.Width(180f)))
                {
                    PasteJsonFromClipboard();
                }

                if (!string.IsNullOrEmpty(m_PastedJson))
                {
                    EditorGUILayout.LabelField(
                        $"Đang dùng JSON đã dán ({m_PastedJson.Length / 1024f:0.#} KB)", EditorStyles.miniBoldLabel);
                    if (GUILayout.Button("Bỏ", GUILayout.Width(40f)))
                    {
                        m_PastedJson = null;
                        LoadPreview();
                    }
                }
                else
                {
                    EditorGUILayout.LabelField("Sheet: Export -> Copy JSON, rồi bấm nút này (không cần lưu file).", EditorStyles.miniLabel);
                }
            }

            if (!string.IsNullOrEmpty(m_PastedJson))
            {
                EditorGUI.indentLevel++;
                m_SavePastedJsonToFile = EditorGUILayout.ToggleLeft(
                    $"Khi Import, lưu bản dán vào JSON File Path ({m_JsonFilePath})", m_SavePastedJsonToFile);
                EditorGUI.indentLevel--;
            }
        }

        private void PasteJsonFromClipboard()
        {
            string text = GUIUtility.systemCopyBuffer;
            if (string.IsNullOrWhiteSpace(text) || !text.TrimStart().StartsWith("{", StringComparison.Ordinal))
            {
                EditorUtility.DisplayDialog(
                    "Clipboard không có JSON",
                    "Clipboard không chứa JSON hợp lệ. Trên Google Sheet chọn NTGH Arc Tools -> Export Arc JSON -> Copy JSON rồi thử lại.",
                    "OK");
                return;
            }

            m_PastedJson = text;
            m_JsonTextAsset = null;
            LoadPreview();
        }

        /// <summary>Keeps the repo copy of the export in sync (Verify Round-Trip reads it).</summary>
        private void SavePastedJsonIfRequested()
        {
            if (string.IsNullOrEmpty(m_PastedJson) || !m_SavePastedJsonToFile || string.IsNullOrWhiteSpace(m_JsonFilePath))
                return;

            try
            {
                string fullPath = Path.IsPathRooted(m_JsonFilePath) ? m_JsonFilePath : Path.GetFullPath(m_JsonFilePath);
                string dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(fullPath, m_PastedJson, new System.Text.UTF8Encoding(false));
                Debug.Log($"[ArcJsonImporter] Đã lưu JSON đã dán vào {m_JsonFilePath}.");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[ArcJsonImporter] Không lưu được JSON đã dán vào {m_JsonFilePath}: {ex.Message}");
            }
        }

        private void DrawPreviewSection()
        {
            if (m_PreviewData == null) return;

            int totalConvs = 0;
            int totalLines = 0;
            foreach (var lv in m_PreviewData.levels)
            {
                if (lv?.conversations == null) continue;
                totalConvs += lv.conversations.Count;
                foreach (var c in lv.conversations)
                {
                    if (c?.lines != null) totalLines += c.lines.Count;
                }
            }

            int embeddedCount = m_PreviewData.imageCatalog != null
                ? m_PreviewData.imageCatalog.Count(e => e != null && !string.IsNullOrWhiteSpace(e.imageBase64))
                : 0;

            EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField($"Arc ID: {m_PreviewData.arcId}");
                EditorGUILayout.LabelField($"Arc Name: {m_PreviewData.arcName}");
                EditorGUILayout.LabelField($"Output Folder: {m_PreviewData.outputFolder}");
                EditorGUILayout.LabelField($"ArcsData Asset: {m_PreviewData.arcsDataPath}");
                EditorGUILayout.LabelField(
                    $"Levels: {m_PreviewData.levels.Count}  |  Conversations: {totalConvs}  |  Lines: {totalLines}  |  Embedded Images: {embeddedCount}");
            }

            if (m_PreviewWarnings.Count > 0)
            {
                EditorGUILayout.LabelField($"Cảnh báo ({m_PreviewWarnings.Count})", EditorStyles.boldLabel);
                m_ScrollPos = EditorGUILayout.BeginScrollView(m_ScrollPos, GUILayout.ExpandHeight(true));
                foreach (var w in m_PreviewWarnings)
                {
                    EditorGUILayout.HelpBox(w, MessageType.Warning);
                }
                EditorGUILayout.EndScrollView();
            }
            else
            {
                EditorGUILayout.HelpBox("Không có cảnh báo. Sẵn sàng import!", MessageType.None);
            }
        }

        private string ReadJsonText()
        {
            if (!string.IsNullOrEmpty(m_PastedJson)) return m_PastedJson;
            if (m_JsonTextAsset != null) return m_JsonTextAsset.text;
            if (string.IsNullOrWhiteSpace(m_JsonFilePath)) return null;

            string fullPath = Path.IsPathRooted(m_JsonFilePath)
                ? m_JsonFilePath
                : Path.GetFullPath(m_JsonFilePath);

            if (!File.Exists(fullPath))
            {
                if (m_Headless) Debug.LogError($"[ArcJsonImporter] Không tìm thấy file JSON: {fullPath}");
                else EditorUtility.DisplayDialog("File Not Found", $"Không tìm thấy file JSON:\n{fullPath}", "OK");
                return null;
            }

            return File.ReadAllText(fullPath);
        }

        private void LoadPreview()
        {
            m_PreviewData = null;
            m_PreviewWarnings.Clear();

            string jsonText = ReadJsonText();
            if (string.IsNullOrEmpty(jsonText)) return;

            try
            {
                m_PreviewData = JsonUtility.FromJson<ArcExportJson>(jsonText);
            }
            catch (Exception ex)
            {
                if (m_Headless) Debug.LogError($"[ArcJsonImporter] JSON Parse Error: {ex.Message}");
                else EditorUtility.DisplayDialog("JSON Parse Error", ex.Message, "OK");
                return;
            }

            if (m_PreviewData == null || m_PreviewData.levels == null || m_PreviewData.levels.Count == 0)
            {
                m_PreviewWarnings.Add("JSON không có danh sách levels hợp lệ.");
                return;
            }

            var resolver = new AssetLookup(m_PreviewData.imageCatalog);
            ValidateData(m_PreviewData, resolver, m_ImportEmbeddedImages, m_PreviewWarnings);
        }

        private void ImportArcFromCurrentSource()
        {
            LoadPreview();
            if (m_PreviewData == null || m_PreviewData.levels == null || m_PreviewData.levels.Count == 0)
            {
                return;
            }

            SavePastedJsonIfRequested();

            int importedImages = 0;
            if (m_ImportEmbeddedImages && m_PreviewData.imageCatalog != null && m_PreviewData.imageCatalog.Count > 0)
            {
                importedImages = ImportEmbeddedImagesToProject(m_PreviewData.imageCatalog, m_OverwriteExistingImages);
            }

            string outputFolder = string.IsNullOrWhiteSpace(m_PreviewData.outputFolder)
                ? $"Assets/Project/Scenes/Data/{m_PreviewData.arcId}"
                : m_PreviewData.outputFolder.Replace("\\", "/").TrimEnd('/');

            EnsureAssetFolderExists(outputFolder);

            var resolver = new AssetLookup(m_PreviewData.imageCatalog);
            int createdCharacters = 0;
            int updatedCharacters = 0;
            if (m_CreateMissingCharacters)
            {
                SyncCharacters(m_PreviewData, resolver, m_UpdateExistingCharacters, ref createdCharacters, ref updatedCharacters);
            }

            var orderedLevels = m_PreviewData.levels
                .Where(l => l != null && !string.IsNullOrWhiteSpace(l.levelId))
                .OrderBy(l => l.levelOrder)
                .ToList();

            var createdOrUpdatedLevels = new List<LevelData>();
            int createdCount = 0;
            int updatedCount = 0;

            foreach (var lvJson in orderedLevels)
            {
                string assetPath = $"{outputFolder}/{lvJson.levelId}.asset";
                LevelData levelAsset = AssetDatabase.LoadAssetAtPath<LevelData>(assetPath);
                bool existed = levelAsset != null;

                if (existed && !m_OverwriteExistingLevels)
                {
                    createdOrUpdatedLevels.Add(levelAsset);
                    continue;
                }

                if (!existed)
                {
                    levelAsset = CreateInstance<LevelData>();
                    AssetDatabase.CreateAsset(levelAsset, assetPath);
                    createdCount++;
                }
                else
                {
                    Undo.RecordObject(levelAsset, "Import LevelData from JSON");
                    updatedCount++;
                }

                ApplyLevelJson(levelAsset, lvJson, m_PreviewData.defaultPlayerId, resolver);
                EditorUtility.SetDirty(levelAsset);
                createdOrUpdatedLevels.Add(levelAsset);
            }

            if (m_UpdateArcsData)
            {
                string arcsDataPath = string.IsNullOrWhiteSpace(m_PreviewData.arcsDataPath)
                    ? "Assets/Project/Scenes/Data/ArcsData.asset"
                    : m_PreviewData.arcsDataPath.Replace("\\", "/");
                UpdateArcsDataAsset(arcsDataPath, m_PreviewData.arcName, createdOrUpdatedLevels);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Re-validate after import to reflect newly imported sprites
            m_PreviewWarnings.Clear();
            ValidateData(m_PreviewData, resolver, false, m_PreviewWarnings);

            string summary =
                $"Import Arc \"{m_PreviewData.arcName}\" thành công!\n" +
                $"- Import ảnh mới: {importedImages} Sprite\n" +
                $"- CharacterData: tạo mới {createdCharacters}, cập nhật {updatedCharacters}\n" +
                $"- Tạo mới: {createdCount} LevelData\n" +
                $"- Cập nhật: {updatedCount} LevelData\n" +
                $"- Thư mục: {outputFolder}\n" +
                $"- Cảnh báo còn lại: {m_PreviewWarnings.Count}";

            Debug.Log($"[ArcJsonImporter] {summary}");
            if (!m_Headless)
                EditorUtility.DisplayDialog("Import Thành Công", summary, "OK");
        }

        private static int ImportEmbeddedImagesToProject(List<ImageCatalogEntryJson> catalog, bool overwriteExisting)
        {
            EnsureAssetFolderExists(DefaultImageSearchFolder);

            var existingIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string guid in AssetDatabase.FindAssets("t:Sprite", new[] { DefaultImageSearchFolder }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                existingIds.Add(Path.GetFileNameWithoutExtension(p));
            }

            var writtenPaths = new List<string>();
            foreach (var entry in catalog)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.imageId) || string.IsNullOrWhiteSpace(entry.imageBase64))
                    continue;

                string id = entry.imageId.Trim();
                if (!overwriteExisting && existingIds.Contains(id))
                    continue;

                string ext = string.IsNullOrWhiteSpace(entry.fileExt) ? "png" : entry.fileExt.Trim().TrimStart('.').ToLowerInvariant();
                if (ext != "png" && ext != "jpg" && ext != "jpeg") ext = "png";

                string assetPath = $"{DefaultImageSearchFolder}/{id}.{ext}";
                string fullPath = Path.GetFullPath(assetPath);

                try
                {
                    byte[] bytes = Convert.FromBase64String(entry.imageBase64);
                    File.WriteAllBytes(fullPath, bytes);
                    writtenPaths.Add(assetPath);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[ArcJsonImporter] Không thể ghi ảnh '{id}': {ex.Message}");
                }
            }

            if (writtenPaths.Count == 0) return 0;

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            foreach (string assetPath in writtenPaths)
            {
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer != null)
                {
                    bool changed = false;
                    if (importer.textureType != TextureImporterType.Sprite)
                    {
                        importer.textureType = TextureImporterType.Sprite;
                        changed = true;
                    }
                    if (importer.spriteImportMode != SpriteImportMode.Single)
                    {
                        importer.spriteImportMode = SpriteImportMode.Single;
                        changed = true;
                    }
                    if (!importer.alphaIsTransparency)
                    {
                        importer.alphaIsTransparency = true;
                        changed = true;
                    }
                    if (importer.mipmapEnabled)
                    {
                        importer.mipmapEnabled = false;
                        changed = true;
                    }

                    if (changed)
                    {
                        importer.SaveAndReimport();
                    }
                }
            }

            return writtenPaths.Count;
        }

        private static void ApplyLevelJson(
            LevelData target,
            LevelJson src,
            string fallbackPlayerId,
            AssetLookup resolver)
        {
            target.displayName = src.displayName ?? string.Empty;

            string playerId = !string.IsNullOrWhiteSpace(src.defaultPlayerId) ? src.defaultPlayerId : fallbackPlayerId;
            target.defaultPlayer = resolver.FindCharacter(playerId);
            target.enemy = resolver.FindCharacter(src.enemyId);
            target.finalStandEnemyHealth = Mathf.Clamp01(src.finalStandEnemyHealth);
            target.itemReward = resolver.FindItemReward(src.itemRewardId);

            if (!string.IsNullOrWhiteSpace(src.videoClipName) && !HasInlineVideoClip(src, src.videoClipName))
            {
                target.videoClip = resolver.FindVideoClip(src.videoClipName);
            }
            else
            {
                target.videoClip = null;
            }

            if (!string.IsNullOrWhiteSpace(src.textJsonName))
            {
                target.textJson = resolver.FindTextAsset(src.textJsonName);
            }
            else
            {
                target.textJson = null;
            }

            // The sheet is the source of truth for story locks, like conversations.
            target.lockedPlayerTeammates = new List<CharacterData>();
            if (src.lockedCardIds != null)
            {
                foreach (var cardId in src.lockedCardIds)
                {
                    if (string.IsNullOrWhiteSpace(cardId)) continue;
                    var card = resolver.FindTeammateCard(cardId);
                    if (card != null && !target.lockedPlayerTeammates.Contains(card))
                    {
                        target.lockedPlayerTeammates.Add(card);
                    }
                }
            }

            // Enemy support cards for this level: the sheet is the source of truth (empty cell = no support).
            if (src.hasEnemyCardIds)
            {
                target.enemyTeammates = new List<CharacterData>();
                foreach (var cardId in src.enemyCardIds ?? new List<string>())
                {
                    if (string.IsNullOrWhiteSpace(cardId)) continue;
                    var card = resolver.FindTeammateCard(cardId);
                    if (card != null && !target.enemyTeammates.Contains(card) &&
                        target.enemyTeammates.Count < MaxEnemyCards)
                    {
                        target.enemyTeammates.Add(card);
                    }
                }
            }

            // Stage background (1.7.0): file name without extension in StageBackgrounds; empty cell = keep existing.
            if (!string.IsNullOrWhiteSpace(src.stageBackground))
            {
                var bg = AssetDatabase.LoadAssetAtPath<Sprite>($"{StageBackgroundFolder}/{src.stageBackground.Trim()}.png");
                if (bg != null) target.stageBackground = bg;
                else Debug.LogWarning($"[ArcJsonImporter] {src.levelId}: không tìm thấy nền '{src.stageBackground}' trong {StageBackgroundFolder}.");
            }
            if (src.stageGroundY >= 0f)
            {
                target.stageGroundY = Mathf.Clamp01(src.stageGroundY);
            }

            // Keep translation keys of lines whose Vietnamese text did not change (see ConversationKeyMap).
            var previousKeys = ConversationKeyMap.Collect(target.conversations);
            target.conversations = new List<LevelConversation>();
            if (src.conversations == null) return;

            foreach (var convJson in src.conversations)
            {
                if (convJson == null) continue;

                if (!Enum.TryParse(convJson.trigger, true, out ConversationTrigger triggerEnum))
                {
                    triggerEnum = ConversationTrigger.Start;
                }

                var conv = new LevelConversation
                {
                    trigger = triggerEnum,
                    healthThreshold = (triggerEnum == ConversationTrigger.PlayerHealth || triggerEnum == ConversationTrigger.EnemyHealth)
                        ? Mathf.Clamp01(convJson.healthThreshold)
                        : 0f,
                    delaySeconds = triggerEnum == ConversationTrigger.TimeAfterFirstClick
                        ? Mathf.Max(0f, convJson.delaySeconds)
                        : 0f,
                    lines = new List<ConversationData>()
                };

                if (convJson.lines != null)
                {
                    foreach (var lineJson in convJson.lines.OrderBy(l => l.lineOrder))
                    {
                        if (lineJson == null) continue;
                        string speaker = lineJson.speaker ?? string.Empty;
                        string content = lineJson.content ?? string.Empty;
                        ConversationData.SplitSpeaker(ref speaker, ref content);

                        var lineData = new ConversationData
                        {
                            key = previousKeys.Take(speaker, content),
                            speaker = speaker,
                            content = content,
                            imgCharacter = resolver.FindSprite(lineJson.imageId),
                            isPlayer = lineJson.isPlayer,
                            enlargeImage = lineJson.enlargeImage,
                            rewardTeammateCards = new List<CharacterData>(),
                            videoClip = resolver.FindVideoClip(lineJson.videoClipName)
                        };

                        if (lineJson.rewardCardIds != null)
                        {
                            foreach (var cardId in lineJson.rewardCardIds)
                            {
                                if (string.IsNullOrWhiteSpace(cardId)) continue;
                                var card = resolver.FindTeammateCard(cardId);
                                if (card != null && lineData.rewardTeammateCards.Count < ConversationData.MaxRewardCardsPerLine)
                                {
                                    lineData.rewardTeammateCards.Add(card);
                                }
                            }
                        }

                        conv.lines.Add(lineData);
                    }
                }

                target.conversations.Add(conv);
            }
        }

        private static bool HasInlineVideoClip(LevelJson src, string clipName)
        {
            if (src == null || src.conversations == null || string.IsNullOrWhiteSpace(clipName))
                return false;

            string trimmed = clipName.Trim();
            foreach (var conv in src.conversations)
            {
                if (conv == null || conv.lines == null) continue;
                foreach (var line in conv.lines)
                {
                    if (line == null || string.IsNullOrWhiteSpace(line.videoClipName)) continue;
                    if (string.Equals(line.videoClipName.Trim(), trimmed, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return false;
        }

        private static void UpdateArcsDataAsset(string arcsDataPath, string arcName, List<LevelData> levels)
        {
            var arcsData = AssetDatabase.LoadAssetAtPath<ArcsData>(arcsDataPath);
            if (arcsData == null)
            {
                EnsureAssetFolderExists(Path.GetDirectoryName(arcsDataPath)?.Replace("\\", "/"));
                arcsData = CreateInstance<ArcsData>();
                AssetDatabase.CreateAsset(arcsData, arcsDataPath);
            }

            Undo.RecordObject(arcsData, "Update ArcsData from JSON");

            var so = new SerializedObject(arcsData);
            var arcsProp = so.FindProperty("m_Arcs");

            int foundIndex = -1;
            for (int i = 0; i < arcsProp.arraySize; i++)
            {
                var elem = arcsProp.GetArrayElementAtIndex(i);
                var nameProp = elem.FindPropertyRelative("name");
                if (nameProp != null && string.Equals(nameProp.stringValue, arcName, StringComparison.Ordinal))
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex < 0)
            {
                foundIndex = arcsProp.arraySize;
                arcsProp.InsertArrayElementAtIndex(foundIndex);
            }

            var arcElem = arcsProp.GetArrayElementAtIndex(foundIndex);
            arcElem.FindPropertyRelative("name").stringValue = arcName ?? string.Empty;

            var levelsProp = arcElem.FindPropertyRelative("levels");
            levelsProp.arraySize = levels.Count;
            for (int i = 0; i < levels.Count; i++)
            {
                levelsProp.GetArrayElementAtIndex(i).objectReferenceValue = levels[i];
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(arcsData);
        }

        private static void ValidateData(ArcExportJson data, AssetLookup resolver, bool willImportEmbedded, List<string> warnings)
        {
            var embeddedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (willImportEmbedded && data.imageCatalog != null)
            {
                foreach (var e in data.imageCatalog)
                {
                    if (e != null && !string.IsNullOrWhiteSpace(e.imageId) && !string.IsNullOrWhiteSpace(e.imageBase64))
                        embeddedIds.Add(e.imageId.Trim());
                }
            }

            foreach (var lv in data.levels)
            {
                if (lv == null) continue;
                string pid = !string.IsNullOrWhiteSpace(lv.defaultPlayerId) ? lv.defaultPlayerId : data.defaultPlayerId;
                if (!string.IsNullOrWhiteSpace(pid) && resolver.FindCharacter(pid) == null && !IsDeclaredCharacter(data, pid))
                    warnings.Add($"{lv.levelId}: Không tìm thấy CharacterData cho defaultPlayerId '{pid}'.");

                if (!string.IsNullOrWhiteSpace(lv.enemyId) && resolver.FindCharacter(lv.enemyId) == null &&
                    !IsDeclaredCharacter(data, lv.enemyId))
                    warnings.Add($"{lv.levelId}: Không tìm thấy CharacterData cho enemyId '{lv.enemyId}'.");

                if (!string.IsNullOrWhiteSpace(lv.itemRewardId) && resolver.FindItemReward(lv.itemRewardId) == null)
                    warnings.Add($"{lv.levelId}: Không tìm thấy CreateItemReward '{lv.itemRewardId}'.");

                if (lv.lockedCardIds != null)
                {
                    foreach (var cid in lv.lockedCardIds)
                    {
                        if (!string.IsNullOrWhiteSpace(cid) && resolver.FindTeammateCard(cid) == null)
                            warnings.Add($"{lv.levelId}: Không tìm thấy thẻ (CharacterData) '{cid}' trong lockedCardIds.");
                    }
                }

                if (lv.enemyCardIds != null)
                {
                    foreach (var cid in lv.enemyCardIds)
                    {
                        if (string.IsNullOrWhiteSpace(cid)) continue;
                        var card = resolver.FindTeammateCard(cid);
                        if (card == null)
                            warnings.Add($"{lv.levelId}: Không tìm thấy thẻ (CharacterData) '{cid}' trong enemyCardIds.");
                        else if (card.IsShopCard)
                            warnings.Add($"{lv.levelId}: '{cid}' là thẻ Shop (vàng/quảng cáo), không được nằm trong cốt truyện (enemyCardIds).");
                    }
                    if (lv.enemyCardIds.Count > MaxEnemyCards)
                        warnings.Add($"{lv.levelId}: enemyCardIds có {lv.enemyCardIds.Count} thẻ, chỉ {MaxEnemyCards} thẻ đầu được dùng.");
                }

                if (lv.conversations == null) continue;
                foreach (var conv in lv.conversations)
                {
                    if (conv == null) continue;
                    if (!Enum.TryParse(conv.trigger, true, out ConversationTrigger _))
                        warnings.Add($"{lv.levelId}/{conv.groupId}: Trigger '{conv.trigger}' không hợp lệ.");

                    if (conv.lines == null) continue;
                    foreach (var ln in conv.lines)
                    {
                        if (ln == null) continue;
                        if (!string.IsNullOrWhiteSpace(ln.imageId) &&
                            resolver.FindSprite(ln.imageId) == null &&
                            !embeddedIds.Contains(ln.imageId.Trim()))
                        {
                            warnings.Add($"{lv.levelId}/{conv.groupId}#{ln.lineOrder}: Không tìm thấy Sprite cho imageId '{ln.imageId}'.");
                        }

                        if (!string.IsNullOrWhiteSpace(ln.videoClipName) && resolver.FindVideoClip(ln.videoClipName) == null)
                        {
                            warnings.Add($"{lv.levelId}/{conv.groupId}#{ln.lineOrder}: Không tìm thấy VideoClip '{ln.videoClipName}'.");
                        }

                        if (ln.rewardCardIds != null)
                        {
                            foreach (var cid in ln.rewardCardIds)
                            {
                                if (string.IsNullOrWhiteSpace(cid)) continue;
                                var card = resolver.FindTeammateCard(cid);
                                if (card == null)
                                    warnings.Add($"{lv.levelId}/{conv.groupId}#{ln.lineOrder}: Không tìm thấy thẻ (CharacterData) '{cid}'.");
                                else if (card.IsShopCard)
                                    warnings.Add($"{lv.levelId}/{conv.groupId}#{ln.lineOrder}: '{cid}' là thẻ Shop (vàng/quảng cáo), không được tặng trong cốt truyện.");
                            }
                        }
                    }
                }
            }
        }

        private static bool IsDeclaredCharacter(ArcExportJson data, string id)
        {
            if (data?.characters == null || string.IsNullOrWhiteSpace(id)) return false;
            string key = id.Trim();
            return data.characters.Any(c => c != null && string.Equals(c.characterId?.Trim(), key, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Creates CharacterData assets for Characters-tab rows that have no asset yet
        /// (optionally refreshes existing ones), then registers them in the resolver.
        /// </summary>
        private static void SyncCharacters(
            ArcExportJson data,
            AssetLookup resolver,
            bool updateExisting,
            ref int created,
            ref int updated)
        {
            if (data.characters == null || data.characters.Count == 0) return;

            string arcFolderName = string.IsNullOrWhiteSpace(data.arcId) ? "Shared" : data.arcId.Trim();
            string folder = $"Assets/Project/Scenes/Data/Character/{arcFolderName}";

            foreach (var entry in data.characters)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.characterId)) continue;
                string id = entry.characterId.Trim();

                var asset = resolver.FindCharacter(id);
                bool isNew = asset == null;
                if (!isNew && !updateExisting)
                {
                    // Stats stay untouched, but the side-lock link is safe to keep in sync.
                    if (ApplyLinkedCard(asset, entry, resolver, id))
                    {
                        EditorUtility.SetDirty(asset);
                    }
                    resolver.RegisterCharacter(id, asset);
                    continue;
                }

                if (isNew)
                {
                    EnsureAssetFolderExists(folder);
                    asset = CreateInstance<CharacterData>();
                    asset.Character = new Character();
                    AssetDatabase.CreateAsset(asset, $"{folder}/{id}.asset");
                    created++;
                }
                else
                {
                    Undo.RecordObject(asset, "Update CharacterData from JSON");
                    updated++;
                }

                if (asset.Character == null) asset.Character = new Character();
                asset.Character.Name = string.IsNullOrWhiteSpace(entry.name) ? id : entry.name;
                var avatar = resolver.FindSprite(entry.imageId);
                if (avatar != null || isNew) asset.Character.avatar = avatar;
                asset.Character.health = Mathf.Max(1, entry.health);
                asset.Character.attack = Mathf.Max(0, entry.attack);
                asset.Character.defence = Mathf.Max(0, entry.defence);
                asset.Character.isPlayer = entry.isPlayer;
                asset.equippedWeaponId = entry.equippedWeaponId ?? string.Empty;
                asset.equippedOutfitId = entry.equippedOutfitId ?? string.Empty;
                if (entry.hasAttackInterval)
                {
                    asset.attackInterval = Mathf.Max(0f, entry.attackInterval);
                }
                if (entry.hasCardFields)
                {
                    ApplyCardFields(asset, entry);
                }
                if (entry.hasBangHoiChucVu)
                {
                    ApplyBangHoiAndChucVu(asset, entry);
                }
                ApplyLinkedCard(asset, entry, resolver, id);

                EditorUtility.SetDirty(asset);
                resolver.RegisterCharacter(id, asset);
            }

            // Second pass for m_unlockWithCards so forward character references resolve cleanly.
            foreach (var entry in data.characters)
            {
                if (entry == null || !entry.hasCardFields || string.IsNullOrWhiteSpace(entry.cardId) || string.IsNullOrWhiteSpace(entry.characterId))
                    continue;
                var asset = resolver.FindCharacter(entry.characterId.Trim());
                if (asset == null) continue;
                if (!updateExisting && asset.UnlockWithCards != null && asset.UnlockWithCards.Count > 0)
                    continue;

                var so = new SerializedObject(asset);
                var prop = so.FindProperty("m_unlockWithCards");
                if (prop != null && entry.cardUnlockWithIds != null)
                {
                    var resolved = new List<CharacterData>();
                    foreach (var refId in entry.cardUnlockWithIds)
                    {
                        if (string.IsNullOrWhiteSpace(refId)) continue;
                        var target = resolver.FindCharacter(refId) ?? resolver.FindTeammateCard(refId);
                        if (target != null && target != asset && !resolved.Contains(target))
                            resolved.Add(target);
                    }
                    prop.arraySize = resolved.Count;
                    for (int i = 0; i < resolved.Count; i++)
                        prop.GetArrayElementAtIndex(i).objectReferenceValue = resolved[i];
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(asset);
                }
            }
        }

        private static void ApplyCardFields(CharacterData asset, CharacterEntryJson entry)
        {
            if (asset == null || entry == null || string.IsNullOrWhiteSpace(entry.cardId)) return;

            var so = new SerializedObject(asset);
            SetStringProp(so, "m_id", entry.cardId.Trim());
            SetStringProp(so, "m_displayName", string.IsNullOrWhiteSpace(entry.cardDisplayName) ? entry.name : entry.cardDisplayName);

            if (Enum.TryParse(entry.cardRole, true, out TeammateCardRole role))
                SetEnumProp(so, "m_role", (int)role);
            if (Enum.TryParse(entry.cardType, true, out TeammateCardType cardType))
                SetEnumProp(so, "m_cardType", (int)cardType);

            SetIntProp(so, "m_effectValue", Mathf.Max(0, entry.cardEffectValue));
            SetIntProp(so, "m_effectValueMax", Mathf.Max(0, entry.cardEffectValueMax));
            SetFloatProp(so, "m_healIntervalSeconds", Mathf.Max(0.5f, entry.cardHealIntervalSeconds > 0f ? entry.cardHealIntervalSeconds : 5f));
            SetIntProp(so, "m_cardDefense", Mathf.Max(0, entry.cardDefense));

            if (Enum.TryParse(entry.cardUnlockSource, true, out TeammateUnlockSource unlockSource))
                SetEnumProp(so, "m_unlockSource", (int)unlockSource);
            if (Enum.TryParse(entry.cardUnlockMethod, true, out CustomizeUnlockMethod unlockMethod))
                SetEnumProp(so, "m_unlockMethod", (int)unlockMethod);

            SetIntProp(so, "m_priceGold", Mathf.Max(0, entry.cardPriceGold));
            SetIntProp(so, "m_adsRequired", Mathf.Max(1, entry.cardAdsRequired));
            SetBoolProp(so, "m_unlockedByDefault", entry.cardUnlockedByDefault);
            SetBoolProp(so, "m_isMainHero", entry.cardIsMainHero);

            SetStringProp(so, "m_title", entry.cardTitle ?? string.Empty);
            SetStringProp(so, "m_faction", entry.cardFaction ?? string.Empty);
            SetStringProp(so, "m_description", entry.cardDescription ?? string.Empty);
            SetStringProp(so, "m_detail", entry.cardDetail ?? string.Empty);
            SetStringProp(so, "m_skillDetail", entry.cardSkillDetail ?? string.Empty);

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ApplyBangHoiAndChucVu(CharacterData asset, CharacterEntryJson entry)
        {
            if (asset == null || entry == null) return;
            var so = new SerializedObject(asset);
            if (!string.IsNullOrWhiteSpace(entry.bangHoi))
            {
                var bangHoi = FindBangHoiByKey(entry.bangHoi.Trim());
                var p = so.FindProperty("m_bangHoi");
                if (p != null && bangHoi != null) p.objectReferenceValue = bangHoi;
            }
            if (!string.IsNullOrWhiteSpace(entry.chucVu))
            {
                var chucVu = FindChucVuByKey(entry.chucVu.Trim());
                var p = so.FindProperty("m_chucVu");
                if (p != null && chucVu != null) p.objectReferenceValue = chucVu;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static BangHoiData FindBangHoiByKey(string key)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:BangHoiData"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var item = AssetDatabase.LoadAssetAtPath<BangHoiData>(path);
                if (item == null) continue;
                if (string.Equals(item.Id, key, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(item.DisplayName, key, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(item.name, key, StringComparison.OrdinalIgnoreCase))
                    return item;
            }
            return null;
        }

        private static ChucVuData FindChucVuByKey(string key)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:ChucVuData"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var item = AssetDatabase.LoadAssetAtPath<ChucVuData>(path);
                if (item == null) continue;
                if (string.Equals(item.Id, key, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(item.DisplayName, key, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(item.name, key, StringComparison.OrdinalIgnoreCase))
                    return item;
            }
            return null;
        }

        private static void SetStringProp(SerializedObject so, string name, string value)
        {
            var p = so.FindProperty(name);
            if (p != null) p.stringValue = value ?? string.Empty;
        }

        private static void SetIntProp(SerializedObject so, string name, int value)
        {
            var p = so.FindProperty(name);
            if (p != null) p.intValue = value;
        }

        private static void SetFloatProp(SerializedObject so, string name, float value)
        {
            var p = so.FindProperty(name);
            if (p != null) p.floatValue = value;
        }

        private static void SetBoolProp(SerializedObject so, string name, bool value)
        {
            var p = so.FindProperty(name);
            if (p != null) p.boolValue = value;
        }

        private static void SetEnumProp(SerializedObject so, string name, int enumValue)
        {
            var p = so.FindProperty(name);
            if (p != null) p.enumValueIndex = enumValue;
        }

        /// <summary>
        /// Sets CharacterData.linkedCard from linkedCardId (falls back to rewardCardId).
        /// Returns true when the asset changed. An empty id never clears an existing link.
        /// </summary>
        private static bool ApplyLinkedCard(CharacterData asset, CharacterEntryJson entry, AssetLookup resolver, string id)
        {
            string linkedId = !string.IsNullOrWhiteSpace(entry.linkedCardId) ? entry.linkedCardId : entry.rewardCardId;
            if (string.IsNullOrWhiteSpace(linkedId)) return false;

            var linked = resolver.FindTeammateCard(linkedId);
            if (linked == null)
            {
                Debug.LogWarning($"[ArcJsonImporter] {id}: Không tìm thấy thẻ (CharacterData) '{linkedId}' cho linkedCard.");
                return false;
            }

            // The character carries this card itself: no link needed.
            if (linked == asset || asset.linkedCard == linked) return false;
            Undo.RecordObject(asset, "Link CharacterData card from JSON");
            asset.linkedCard = linked;
            return true;
        }

                private static void EnsureAssetFolderExists(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath) || AssetDatabase.IsValidFolder(folderPath))
                return;

            string[] parts = folderPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }

        private static string MakeProjectRelativeIfPossible(string fullPath)
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace("\\", "/");
            string normalized = Path.GetFullPath(fullPath).Replace("\\", "/");
            if (normalized.StartsWith(projectRoot + "/", StringComparison.OrdinalIgnoreCase))
            {
                return normalized.Substring(projectRoot.Length + 1);
            }
            return fullPath;
        }

        private sealed class AssetLookup
        {
            private readonly Dictionary<string, string> m_CatalogImagePaths =
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, Sprite> m_SpritesById =
                new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, CharacterData> m_CharactersById =
                new Dictionary<string, CharacterData>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, CharacterData> m_CardsById =
                new Dictionary<string, CharacterData>(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, CreateItemReward> m_RewardsById =
                new Dictionary<string, CreateItemReward>(StringComparer.OrdinalIgnoreCase);

            public AssetLookup(List<ImageCatalogEntryJson> imageCatalog)
            {
                if (imageCatalog != null)
                {
                    foreach (var entry in imageCatalog)
                    {
                        if (entry != null && !string.IsNullOrWhiteSpace(entry.imageId) && !string.IsNullOrWhiteSpace(entry.assetPath))
                        {
                            m_CatalogImagePaths[entry.imageId.Trim()] = entry.assetPath.Trim().Replace("\\", "/");
                        }
                    }
                }

                IndexAssets("t:CharacterData", m_CharactersById, new[] { "Assets/Project" });
                IndexCards(m_CardsById, new[] { "Assets/Project" });
                IndexAssets("t:CreateItemReward", m_RewardsById, new[] { "Assets/Project" });
                IndexSprites(new[]
                {
                    DefaultImageSearchFolder,
                    "Assets/Project/Textures/Characters",
                    "Assets/Project/Textures/UI",
                    "Assets/Project/Sprites",
                    "Assets/Project/Scenes/Sprites"
                });
            }

            private static void IndexAssets<T>(string filter, Dictionary<string, T> map, string[] folders) where T : UnityEngine.Object
            {
                foreach (string guid in AssetDatabase.FindAssets(filter, folders))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var asset = AssetDatabase.LoadAssetAtPath<T>(path);
                    if (asset == null) continue;
                    string key = Path.GetFileNameWithoutExtension(path);
                    if (!map.ContainsKey(key)) map[key] = asset;
                }
            }

            /// <summary>Indexes CharacterData assets that carry a teammate card, by asset name and by card Id.</summary>
            private static void IndexCards(Dictionary<string, CharacterData> map, string[] folders)
            {
                foreach (string guid in AssetDatabase.FindAssets("t:CharacterData", folders))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var card = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                    if (card == null || !card.IsTeammateCard) continue;
                    string key = Path.GetFileNameWithoutExtension(path);
                    if (!map.ContainsKey(key)) map[key] = card;
                    if (!map.ContainsKey(card.Id)) map[card.Id] = card;
                }
            }

            private void IndexSprites(string[] folders)
            {
                if (folders == null) return;

                foreach (string folder in folders)
                {
                    if (!AssetDatabase.IsValidFolder(folder)) continue;

                    foreach (string guid in AssetDatabase.FindAssets("t:Sprite", new[] { folder }))
                    {
                        string path = AssetDatabase.GUIDToAssetPath(guid);
                        string key = Path.GetFileNameWithoutExtension(path);
                        if (m_SpritesById.ContainsKey(key)) continue;

                        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                        if (sprite != null) m_SpritesById[key] = sprite;
                    }
                }
            }

            public Sprite FindSprite(string imageId)
            {
                if (string.IsNullOrWhiteSpace(imageId)) return null;
                string key = imageId.Trim();

                if (m_CatalogImagePaths.TryGetValue(key, out string exactPath))
                {
                    var exact = AssetDatabase.LoadAssetAtPath<Sprite>(exactPath);
                    if (exact != null) return exact;
                }

                return m_SpritesById.TryGetValue(key, out var sprite) ? sprite : null;
            }

            public CharacterData FindCharacter(string id)
            {
                if (string.IsNullOrWhiteSpace(id)) return null;
                return m_CharactersById.TryGetValue(id.Trim(), out var c) ? c : null;
            }

            public void RegisterCharacter(string id, CharacterData asset)
            {
                if (string.IsNullOrWhiteSpace(id) || asset == null) return;
                m_CharactersById[id.Trim()] = asset;
            }

            public CharacterData FindTeammateCard(string id)
            {
                if (string.IsNullOrWhiteSpace(id)) return null;
                string key = id.Trim();
                if (m_CardsById.TryGetValue(key, out var card)) return card;
                if (m_CardsById.TryGetValue("Card_" + key, out var prefixed)) return prefixed;
                if (key.StartsWith("Card_", StringComparison.OrdinalIgnoreCase) &&
                    m_CardsById.TryGetValue(key.Substring(5), out var stripped)) return stripped;
                return null;
            }

            public CreateItemReward FindItemReward(string id)
            {
                if (string.IsNullOrWhiteSpace(id)) return null;
                return m_RewardsById.TryGetValue(id.Trim(), out var r) ? r : null;
            }

            public VideoClip FindVideoClip(string name)
            {
                if (string.IsNullOrWhiteSpace(name)) return null;
                foreach (string guid in AssetDatabase.FindAssets($"{name} t:VideoClip"))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.Equals(Path.GetFileNameWithoutExtension(path), name, StringComparison.OrdinalIgnoreCase))
                    {
                        return AssetDatabase.LoadAssetAtPath<VideoClip>(path);
                    }
                }
                return null;
            }

            public TextAsset FindTextAsset(string name)
            {
                if (string.IsNullOrWhiteSpace(name)) return null;
                foreach (string guid in AssetDatabase.FindAssets($"{name} t:TextAsset", new[] { "Assets/Project" }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (string.Equals(Path.GetFileNameWithoutExtension(path), name, StringComparison.OrdinalIgnoreCase))
                    {
                        return AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                    }
                }
                return null;
            }
        }
    }
}
