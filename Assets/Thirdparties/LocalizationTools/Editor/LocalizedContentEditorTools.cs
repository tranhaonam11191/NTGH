using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NTGH.Boosters;
using NTGH.UI;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Content localization (story, characters, video subtitles, items): NTGH &gt; Localization &gt; Content.
/// Flow: Assign Keys → Export Source CSVs (docs/Localization/Content) → translate in the Google Sheet →
/// download each tab as CSV over the same file → Import CSVs → Validate. See docs/Localization/Content.md.
/// </summary>
public static class LocalizedContentEditorTools
{
    const string MenuRoot = "NTGH/Localization/Content/";
    const string DataFolder = "Assets/Resources/" + LocalizedContent.RESOURCE_FOLDER;
    const string CsvFolder = "docs/Localization/Content/";
    const string ContextColumn = "context";
    const string StatusColumn = "status";

    /// <summary>JSON/CSV language columns, source first.</summary>
    static readonly string[] LanguageColumns = { "vietnamese", "english", "chinese", "thai", "indonesian" };

    /// <summary>Columns kept in the JSON; anything else in the CSV (context, status, notes) is for translators only.</summary>
    static readonly HashSet<string> JsonColumns = new HashSet<string>(LanguageColumns, StringComparer.OrdinalIgnoreCase);

    public sealed class Entry
    {
        public string Table;
        public string Id;
        public string Source;
        public string Context;
    }

    // ---- Assign keys ---------------------------------------------------------------------

    /// <summary>
    /// Gives every dialogue line a Story key and every video cue a VideoSubs id, and moves a leading "Name: "
    /// out of the line into <see cref="ConversationData.speaker"/>. Existing keys are never changed. Safe to run again.
    /// </summary>
    [MenuItem(MenuRoot + "Assign Keys and Split Speakers")]
    public static void AssignKeys()
    {
        int keys = 0, speakers = 0, cues = 0;
        var prefixes = new Dictionary<string, string>();

        foreach (var owner in LoadAll<LevelData>())
        {
            var lines = owner.conversations?.Where(c => c?.lines != null).SelectMany(c => c.lines);
            AssignLineKeys(owner, lines, prefixes, ref keys, ref speakers);
        }
        foreach (var owner in LoadAll<StoryConversations>())
        {
            AssignLineKeys(owner, owner.conversations, prefixes, ref keys, ref speakers);
        }
        foreach (var file in FindCueFiles())
        {
            cues += AssignCueIds(file);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[LocalizedContent] Assigned {keys} line keys, split {speakers} speakers, assigned {cues} cue ids.");
    }

    static void AssignLineKeys(Object owner, IEnumerable<ConversationData> lines, Dictionary<string, string> prefixes,
        ref int keys, ref int speakers)
    {
        if (lines == null) return;
        var list = lines.Where(l => l != null).ToList();
        if (list.Count == 0) return;

        string prefix = "STORY_" + LocalizedContent.Slug(owner.name) + "_";
        string path = AssetDatabase.GetAssetPath(owner);
        if (prefixes.TryGetValue(prefix, out string otherPath) && otherPath != path)
        {
            Debug.LogError($"[LocalizedContent] '{path}' and '{otherPath}' share the key prefix {prefix}: rename one asset before assigning keys.", owner);
            return;
        }
        prefixes[prefix] = path;

        int next = list.Select(l => ParseKeyNumber(l.key, prefix)).DefaultIfEmpty(0).Max() + 1;
        bool changed = false;
        Undo.RecordObject(owner, "Assign content keys");

        foreach (var line in list)
        {
            string speaker = line.speaker, content = line.content;
            ConversationData.SplitSpeaker(ref speaker, ref content);
            if (speaker != line.speaker || content != line.content)
            {
                line.speaker = speaker;
                line.content = content;
                speakers++;
                changed = true;
            }

            if (string.IsNullOrEmpty(line.key) && !string.IsNullOrWhiteSpace(line.content))
            {
                line.key = prefix + (next++).ToString("0000");
                keys++;
                changed = true;
            }
        }

        if (changed) EditorUtility.SetDirty(owner);
    }

    static int ParseKeyNumber(string key, string prefix)
    {
        if (string.IsNullOrEmpty(key) || !key.StartsWith(prefix, StringComparison.Ordinal)) return 0;
        return int.TryParse(key.Substring(prefix.Length), out int n) ? n : 0;
    }

    /// <summary>Subtitle files: every LevelData.textJson plus any *Cues*.json under Assets/Project.</summary>
    static List<TextAsset> FindCueFiles()
    {
        var files = new List<TextAsset>();
        foreach (var level in LoadAll<LevelData>())
        {
            if (level.textJson != null && !files.Contains(level.textJson)) files.Add(level.textJson);
        }
        foreach (string guid in AssetDatabase.FindAssets("Cues t:TextAsset", new[] { "Assets/Project" }))
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset != null && !files.Contains(asset)) files.Add(asset);
        }
        return files;
    }

    static int AssignCueIds(TextAsset file)
    {
        string path = AssetDatabase.GetAssetPath(file);
        JObject root;
        try { root = JObject.Parse(File.ReadAllText(path, Encoding.UTF8)); }
        catch (Exception e)
        {
            Debug.LogWarning($"[LocalizedContent] Skip {path}: {e.Message}");
            return 0;
        }

        if (!(root["cues"] is JArray cues)) return 0;
        string prefix = "VIDEO_" + LocalizedContent.Slug(file.name) + "_";
        int next = cues.OfType<JObject>().Select(c => ParseKeyNumber((string)c["id"], prefix)).DefaultIfEmpty(0).Max() + 1;
        int assigned = 0;

        foreach (var cue in cues.OfType<JObject>().ToList())
        {
            if (!string.IsNullOrEmpty((string)cue["id"]) || string.IsNullOrWhiteSpace((string)cue["text"])) continue;
            // Put id first so the file stays readable.
            var copy = new JObject { ["id"] = prefix + (next++).ToString("000") };
            foreach (var property in cue.Properties()) copy[property.Name] = property.Value;
            cue.Replace(copy);
            assigned++;
        }

        if (assigned > 0)
        {
            File.WriteAllText(path, root.ToString(Formatting.Indented) + "\n", new UTF8Encoding(false));
            AssetDatabase.ImportAsset(path);
        }
        return assigned;
    }

    // ---- Collect sources -----------------------------------------------------------------

    /// <summary>Every translatable text in the project with its key and Vietnamese source.</summary>
    public static List<Entry> CollectEntries()
    {
        var entries = new List<Entry>();
        var names = new Dictionary<string, Entry>();
        var byId = new Dictionary<string, Entry>();

        void Add(string table, string id, string source, string context)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrWhiteSpace(source)) return;
            source = source.Trim();
            // The same text can come from two places (a house item is in ItemCatalog_House and HomeHouseTheme): one row.
            if (byId.TryGetValue(id, out var existing))
            {
                if (existing.Source == source) existing.Context += "; " + context;
                else Debug.LogWarning($"[LocalizedContent] {id} has two sources: '{existing.Source}' ({existing.Context}) and '{source}' ({context}). Kept the first.");
                return;
            }
            var entry = new Entry { Table = table, Id = id, Source = source, Context = context };
            byId.Add(id, entry);
            entries.Add(entry);
        }

        void AddName(string name, string context)
        {
            string key = LocalizedContent.NameKey(name);
            if (key == null) return;
            if (names.TryGetValue(key, out var existing))
            {
                if (existing.Context.Length < 160 && !existing.Context.Contains(context)) existing.Context += "; " + context;
                return;
            }
            var entry = new Entry { Table = LocalizedContent.Table.Names, Id = key, Source = name.Trim(), Context = context };
            names.Add(key, entry);
            entries.Add(entry);
        }

        // Characters
        foreach (var character in LoadAll<CharacterData>())
        {
            var so = new SerializedObject(character);
            string cardName = so.FindProperty("m_displayName").stringValue;
            AddName(cardName, "card " + character.name);
            if (character.Character != null) AddName(character.Character.Name, "battle " + character.name);

            string context = $"{character.name} ({cardName})";
            AddCharacterField(Add, character, so, "m_description", CharacterData.FieldDescription, context + " · mô tả ngắn");
            AddCharacterField(Add, character, so, "m_title", CharacterData.FieldTitle, context + " · danh hiệu");
            AddCharacterField(Add, character, so, "m_faction", CharacterData.FieldFaction, context + " · phe phái");
            AddCharacterField(Add, character, so, "m_detail", CharacterData.FieldDetail, context + " · tiểu sử");
            AddCharacterField(Add, character, so, "m_skillDetail", CharacterData.FieldSkillDetail, context + " · kỹ năng");
        }

        // Story
        foreach (var level in LoadAll<LevelData>())
        {
            Add(LocalizedContent.Table.Items, LocalizedContent.LevelNameKey(level.name), level.displayName, $"tên màn {level.name}");
            if (level.conversations == null) continue;
            for (int c = 0; c < level.conversations.Count; c++)
            {
                var group = level.conversations[c];
                if (group?.lines == null) continue;
                foreach (var line in group.lines)
                {
                    if (line == null) continue;
                    AddName(line.speaker, "thoại " + level.name);
                    Add(LocalizedContent.Table.Story, line.key, line.content,
                        $"{level.name} · hội thoại {c} ({group.trigger}) · {SpeakerLabel(line)}");
                }
            }
        }
        foreach (var asset in LoadAll<StoryConversations>())
        {
            if (asset.conversations == null) continue;
            foreach (var line in asset.conversations)
            {
                if (line == null) continue;
                AddName(line.speaker, "thoại " + asset.name);
                Add(LocalizedContent.Table.Story, line.key, line.content, $"{asset.name} · {SpeakerLabel(line)}");
            }
        }

        // Video subtitles
        foreach (var file in FindCueFiles())
        {
            var data = StoryVideoCuesData.Parse(file);
            foreach (var cue in data.cues)
            {
                if (cue == null) continue;
                AddName(cue.speaker, "video " + file.name);
                Add(LocalizedContent.Table.VideoSubs, cue.id, cue.text,
                    $"{file.name} · {cue.startSeconds:0.0}-{cue.endSeconds:0.0}s · {cue.kind} · {(string.IsNullOrEmpty(cue.speaker) ? "lời dẫn" : cue.speaker)}");
            }
        }

        // Items: catalogs, outfits, boosters, house
        foreach (var catalog in LoadAll<ItemCatalogSO>())
        {
            var so = new SerializedObject(catalog);
            Add(LocalizedContent.Table.Items, LocalizedContent.CatalogKey(catalog.name, "DEFAULT"), so.FindProperty("m_defaultLabel").stringValue, catalog.name + " · nhãn mặc định");
            Add(LocalizedContent.Table.Items, LocalizedContent.CatalogKey(catalog.name, "EQUIP"), so.FindProperty("m_equipActionLabel").stringValue, catalog.name + " · nút chọn");
            Add(LocalizedContent.Table.Items, LocalizedContent.CatalogKey(catalog.name, "EQUIPPED"), so.FindProperty("m_equippedStatusLabel").stringValue, catalog.name + " · trạng thái đang dùng");

            var items = so.FindProperty("m_items");
            for (int i = 0; i < items.arraySize; i++)
            {
                var item = items.GetArrayElementAtIndex(i);
                string id = item.FindPropertyRelative("m_id").stringValue;
                if (string.IsNullOrEmpty(id)) continue;
                string label = $"{catalog.name} · {id}";
                Add(LocalizedContent.Table.Items, LocalizedContent.ItemKey(id, "NAME"), item.FindPropertyRelative("m_displayName").stringValue, label + " · tên");
                Add(LocalizedContent.Table.Items, LocalizedContent.ItemKey(id, "SUB"), item.FindPropertyRelative("m_subtitle").stringValue, label + " · dòng phụ");
                Add(LocalizedContent.Table.Items, LocalizedContent.ItemKey(id, "GROUP"), item.FindPropertyRelative("m_groupLabel").stringValue, label + " · nhóm");
            }
        }
        foreach (var outfit in LoadAll<OutfitData>())
        {
            var so = new SerializedObject(outfit);
            string id = so.FindProperty("m_outfitId").stringValue;
            if (string.IsNullOrEmpty(id)) continue;
            Add(LocalizedContent.Table.Items, LocalizedContent.OutfitKey(id, "NAME"), so.FindProperty("m_displayName").stringValue, $"trang phục {outfit.name} · tên");
            Add(LocalizedContent.Table.Items, LocalizedContent.OutfitKey(id, "RANK"), so.FindProperty("m_rankTitle").stringValue, $"trang phục {outfit.name} · cấp bậc");
        }
        foreach (var database in LoadAll<BoosterDatabaseSO>())
        {
            var boosters = new SerializedObject(database).FindProperty("m_boosters");
            for (int i = 0; i < boosters.arraySize; i++)
            {
                var booster = boosters.GetArrayElementAtIndex(i);
                string id = booster.FindPropertyRelative("id").stringValue;
                if (string.IsNullOrEmpty(id)) continue;
                Add(LocalizedContent.Table.Items, LocalizedContent.BoosterKey(id, "NAME"), booster.FindPropertyRelative("displayName").stringValue, $"booster {id} · tên");
                Add(LocalizedContent.Table.Items, LocalizedContent.BoosterKey(id, "DESC"), booster.FindPropertyRelative("description").stringValue, $"booster {id} · mô tả");
                Add(LocalizedContent.Table.Items, LocalizedContent.BoosterKey(id, "HINT"), booster.FindPropertyRelative("targetingHint").stringValue, $"booster {id} · hướng dẫn chọn ô");
            }
        }
        foreach (HomeHouseTheme.Part part in Enum.GetValues(typeof(HomeHouseTheme.Part)))
        {
            Add(LocalizedContent.Table.Items, LocalizedContent.ItemKey("house_" + part, "NAME"), HomeHouseTheme.GetSourcePartDisplayName(part), $"nhà · bộ phận {part}");
            foreach (HomeHouseTheme.Level level in Enum.GetValues(typeof(HomeHouseTheme.Level)))
            {
                var spec = HomeHouseTheme.GetSourceItemSpec(part, level);
                string id = HomeHouseTheme.GetItemId(part, level);
                Add(LocalizedContent.Table.Items, LocalizedContent.ItemKey(id, "NAME"), spec.DisplayName, $"nhà · {part} cấp {(int)level} · tên");
                Add(LocalizedContent.Table.Items, LocalizedContent.ItemKey(id, "TIER"), spec.TierLabel, $"nhà · {part} cấp {(int)level} · nhãn cấp");
            }
        }

        // Card theme badges
        foreach (var theme in LoadAll<NTGH.Teammates.TeammateCardThemeSO>())
            Add(LocalizedContent.Table.Items, theme.LabelKey, theme.SourceTypeLabel, $"thẻ · nhãn loại ({theme.name}) · rất ngắn");

        // Templates built in code
        foreach (var field in typeof(ContentTexts).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.GetValue(null) is ContentText text)
                Add(LocalizedContent.Table.Common, text.Key, text.Source, "ContentTexts." + field.Name + " · giữ nguyên {0}, {1}…");
        }
        foreach (var field in typeof(UITexts).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.GetValue(null) is ContentText text)
                Add(LocalizedContent.Table.UI, text.Key, text.Source, "UITexts." + field.Name + (text.Source.Contains("{") ? " · giữ nguyên {0}, {1}…" : string.Empty));
        }

        // Static texts on prefabs and scenes
        foreach (var text in StaticTexts.CollectLocalized())
            Add(LocalizedContent.Table.UI, text.Key, text.Source, text.Context);

        return entries;
    }

    delegate void AddEntry(string table, string id, string source, string context);

    static void AddCharacterField(AddEntry add, CharacterData character, SerializedObject so, string property, string field, string context)
    {
        add(LocalizedContent.Table.Characters, LocalizedContent.CharacterKey(character.ContentId, field), so.FindProperty(property).stringValue, context);
    }

    static string SpeakerLabel(ConversationData line) =>
        (string.IsNullOrWhiteSpace(line.speaker) ? "lời dẫn" : line.speaker) + (line.isPlayer ? " (người chơi)" : string.Empty);

    // ---- Export --------------------------------------------------------------------------

    /// <summary>
    /// Writes docs/Localization/Content/&lt;Table&gt;.csv: id, context, status, then the language columns. Translations
    /// already in the JSON are kept; status is NEW (no row yet), STALE (Vietnamese changed since translation) or empty.
    /// </summary>
    [MenuItem(MenuRoot + "Export Source CSVs")]
    public static void ExportSourceCsvs()
    {
        LocalizedContent.Reload();
        var entries = CollectEntries();
        Directory.CreateDirectory(CsvFolder);

        foreach (string table in LocalizedContent.Table.All)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", new[] { "id", ContextColumn, StatusColumn }.Concat(LanguageColumns)));
            int count = 0;
            foreach (var entry in entries.Where(e => e.Table == table))
            {
                var row = LocalizedContent.GetRow(entry.Id);
                string source = Escape(entry.Source);
                string status = row == null ? "NEW" : !SameSource(row, source) ? "STALE" : string.Empty;

                var cells = new List<string> { entry.Id, entry.Context, status, source };
                for (int i = 1; i < LanguageColumns.Length; i++)
                    cells.Add(row != null && row.TryGetValue(LanguageColumns[i], out string text) ? text : string.Empty);

                sb.AppendLine(string.Join(",", cells.Select(Csv)));
                count++;
            }

            File.WriteAllText(CsvFolder + table + ".csv", sb.ToString(), new UTF8Encoding(true));
            Debug.Log($"[LocalizedContent] {CsvFolder}{table}.csv: {count} rows.");
        }
    }

    // ---- Import --------------------------------------------------------------------------

    [MenuItem(MenuRoot + "Import CSVs from docs folder")]
    public static void ImportCsvFolder()
    {
        int tables = 0;
        foreach (string table in LocalizedContent.Table.All)
        {
            string path = CsvFolder + table + ".csv";
            if (File.Exists(path) && ImportCsv(path, table)) tables++;
        }
        FinishImport(tables);
    }

    /// <summary>One tab downloaded from the Google Sheet; the file name must be the table name (e.g. Story.csv).</summary>
    [MenuItem(MenuRoot + "Import CSV...")]
    public static void ImportCsvFile()
    {
        string path = EditorUtility.OpenFilePanel("Content CSV (file name = table: Names, Characters, Story, VideoSubs, Items, Common)", CsvFolder, "csv");
        if (string.IsNullOrEmpty(path)) return;

        string table = LocalizedContent.Table.All.FirstOrDefault(t =>
            Path.GetFileNameWithoutExtension(path).EndsWith(t, StringComparison.OrdinalIgnoreCase));
        if (table == null)
        {
            Debug.LogError("[LocalizedContent] File name must end with a table name: " + string.Join(", ", LocalizedContent.Table.All));
            return;
        }
        FinishImport(ImportCsv(path, table) ? 1 : 0);
    }

    static bool ImportCsv(string path, string table)
    {
        var rows = LocalizationEditorTools.ParseCsv(File.ReadAllText(path, Encoding.UTF8));
        if (rows.Count == 0 || rows[0].Count == 0 || rows[0][0].Trim().TrimStart('﻿') != "id")
        {
            Debug.LogError($"[LocalizedContent] {path}: header row must start with 'id'.");
            return false;
        }

        var header = rows[0].Select(h => h.Trim().TrimStart('﻿')).ToList();
        var lines = new List<string>();
        for (int r = 1; r < rows.Count; r++)
        {
            var row = rows[r];
            if (row.Count == 0 || string.IsNullOrWhiteSpace(row[0])) continue;

            var entry = new Dictionary<string, string> { ["id"] = row[0].Trim() };
            for (int c = 1; c < header.Count; c++)
            {
                if (JsonColumns.Contains(header[c]))
                    entry[header[c].ToLowerInvariant()] = c < row.Count ? row[c] : string.Empty;
            }
            lines.Add("  " + JsonConvert.SerializeObject(entry));
        }

        Directory.CreateDirectory(DataFolder);
        string jsonPath = DataFolder + table + ".json";
        File.WriteAllText(jsonPath, "[\n" + string.Join(",\n", lines) + "\n]\n", new UTF8Encoding(false));
        AssetDatabase.ImportAsset(jsonPath);
        Debug.Log($"[LocalizedContent] Imported {lines.Count} rows into {jsonPath}.");
        return true;
    }

    static void FinishImport(int tables)
    {
        if (tables == 0) return;
        LocalizedContent.Reload();
        Validate();
    }

    // ---- Validate ------------------------------------------------------------------------

    /// <summary>Reports missing rows, missing translations per language, stale rows and rows no data uses.</summary>
    [MenuItem(MenuRoot + "Validate")]
    public static void Validate()
    {
        LocalizedContent.Reload();
        var entries = CollectEntries();
        var report = new StringBuilder();
        int missingRows = 0, stale = 0;
        var missingByLanguage = LanguageColumns.Skip(1).ToDictionary(l => l, l => 0);

        foreach (var entry in entries)
        {
            var row = LocalizedContent.GetRow(entry.Id);
            if (row == null)
            {
                if (missingRows++ < 20) report.AppendLine($"  missing row {entry.Table}/{entry.Id}: {Truncate(entry.Source)}");
                continue;
            }
            if (!SameSource(row, Escape(entry.Source)))
            {
                if (stale++ < 20) report.AppendLine($"  stale {entry.Table}/{entry.Id}: Vietnamese changed to \"{Truncate(entry.Source)}\"");
            }
            foreach (string language in missingByLanguage.Keys.ToList())
            {
                if (!row.TryGetValue(language, out string text) || string.IsNullOrWhiteSpace(text)) missingByLanguage[language]++;
            }
        }

        var duplicates = entries.GroupBy(e => e.Id).Where(g => g.Count() > 1 && g.Select(e => e.Source).Distinct().Count() > 1).ToList();
        foreach (var group in duplicates.Take(20))
            report.AppendLine($"  duplicate key {group.Key} with different sources ({group.Count()} places)");

        Debug.Log($"[LocalizedContent] {entries.Count} texts: {missingRows} without row, {stale} stale, {duplicates.Count} duplicate keys; missing " +
                  string.Join(", ", missingByLanguage.Select(p => $"{p.Key} {p.Value}")) + (report.Length > 0 ? "\n" + report : string.Empty));
    }

    // ---- Helpers -------------------------------------------------------------------------

    static IEnumerable<T> LoadAll<T>() where T : Object
    {
        foreach (string guid in AssetDatabase.FindAssets("t:" + typeof(T).Name))
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset != null) yield return asset;
        }
    }

    /// <summary>Line breaks are stored as the two characters <c>\n</c> so each CSV row stays on one line.</summary>
    static string Escape(string text) => (text ?? string.Empty).Replace("\r\n", "\n").Replace("\n", "\\n");

    static bool SameSource(IReadOnlyDictionary<string, string> row, string escapedSource) =>
        row.TryGetValue("vietnamese", out string vietnamese) && Escape(vietnamese).Trim() == escapedSource.Trim();

    static string Csv(string cell)
    {
        cell = cell ?? string.Empty;
        return cell.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0 ? "\"" + cell.Replace("\"", "\"\"") + "\"" : cell;
    }

    static string Truncate(string text) => text.Length > 60 ? text.Substring(0, 60) + "…" : text;
}

/// <summary>
/// Story keys of the lines of a level before it is rebuilt (Arc JSON import), matched back by speaker and
/// Vietnamese text so unchanged lines keep their translations. Lines left without a key get one from
/// NTGH &gt; Localization &gt; Content &gt; Assign Keys.
/// </summary>
public sealed class ConversationKeyMap
{
    readonly Dictionary<string, Queue<string>> m_keys = new Dictionary<string, Queue<string>>(StringComparer.Ordinal);

    public static ConversationKeyMap Collect(List<LevelConversation> conversations)
    {
        var map = new ConversationKeyMap();
        if (conversations == null) return map;
        foreach (var line in conversations.Where(c => c?.lines != null).SelectMany(c => c.lines))
        {
            if (line == null || string.IsNullOrEmpty(line.key)) continue;
            string speaker = line.speaker, content = line.content;
            ConversationData.SplitSpeaker(ref speaker, ref content);
            string match = Match(speaker, content);
            if (!map.m_keys.TryGetValue(match, out var queue)) map.m_keys[match] = queue = new Queue<string>();
            queue.Enqueue(line.key);
        }
        return map;
    }

    /// <summary>The key of an old line with this speaker and text (each key is handed out once), or null.</summary>
    public string Take(string speaker, string content)
    {
        return m_keys.TryGetValue(Match(speaker, content), out var queue) && queue.Count > 0 ? queue.Dequeue() : null;
    }

    static string Match(string speaker, string content) => (speaker ?? string.Empty).Trim() + "\u0001" + (content ?? string.Empty).Trim();
}
