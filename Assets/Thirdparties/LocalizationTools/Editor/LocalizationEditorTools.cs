using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using Object = UnityEngine.Object;

/// <summary>Editor checks for the localization table.</summary>
public static class LocalizationEditorTools
{
    const string DataPath = "Assets/Resources/" + Localizes.RESOURCE_PATH + ".json";

    [MenuItem("NTGH/Localization/Validate Keys")]
    public static void ValidateKeys()
    {
        AssetDatabase.ImportAsset(DataPath);
        Localizes.Reload();

        var problems = new List<string>();

        foreach (LocalizedKey key in Enum.GetValues(typeof(LocalizedKey)))
        {
            string id = key.ToString();
            if (!Localizes.HasKey(id))
            {
                problems.Add("Missing row: " + id);
                continue;
            }

            foreach (string language in SupportedLanguage.All)
            {
                string text = Localizes.GetString(id, language);
                if (text == id)
                    problems.Add(string.Format("Missing {0} text: {1}", language, id));
            }
        }

        foreach (string language in SupportedLanguage.All)
        {
            if (!Localizes.HasKey("LANGUAGE_NAME_" + language.ToUpperInvariant()))
                problems.Add("Missing display name row: LANGUAGE_NAME_" + language.ToUpperInvariant());
        }

        foreach (var component in FindLocalizedTextIdsInPrefabs())
        {
            if (!Localizes.HasKey(component.Value))
                problems.Add(string.Format("Prefab {0} uses unknown id: {1}", component.Key, component.Value));
        }

        if (problems.Count == 0)
            Debug.Log("[Localization] All keys OK (" + Localizes.AllKeys().Count() + " rows).");
        else
            Debug.LogWarning("[Localization] " + problems.Count + " problem(s):\n" + string.Join("\n", problems));
    }

    [MenuItem("NTGH/Localization/Reload Table")]
    public static void ReloadTable()
    {
        AssetDatabase.ImportAsset(DataPath);
        Localizes.Reload();
        Debug.Log("[Localization] Reloaded " + Localizes.AllKeys().Count() + " rows.");
    }

    [MenuItem("NTGH/Localization/Switch Language (Play Mode)")]
    public static void SwitchLanguage()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[Localization] Enter Play Mode first.");
            return;
        }

        Localizes.SetLanguage(Localizes.NextLanguage());
        Debug.Log("[Localization] Language: " + Localizes.CurrentLanguage());
    }

    // ---- Sheet import -------------------------------------------------------------------

    /// <summary>
    /// Rebuilds LocalizedData.json from a CSV downloaded from the "NTGH Localization" Claude Sheet
    /// (header row: id, vietnamese, english, chinese, thai, indonesian). Rows without an id are skipped.
    /// </summary>
    [MenuItem("NTGH/Localization/Import CSV from Sheet...")]
    public static void ImportCsv()
    {
        string path = EditorUtility.OpenFilePanel("Localization CSV (download from the Claude Sheet)", "", "csv");
        if (string.IsNullOrEmpty(path))
            return;

        List<List<string>> table = ParseCsv(System.IO.File.ReadAllText(path, System.Text.Encoding.UTF8));
        if (table.Count < 2 || table[0].Count == 0 || table[0][0].Trim().TrimStart('﻿') != "id")
        {
            Debug.LogError("[Localization] The CSV must start with a header row whose first column is 'id'.");
            return;
        }

        var header = table[0].Select(h => h.Trim().TrimStart('﻿')).ToList();
        var lines = new List<string>();
        for (int r = 1; r < table.Count; r++)
        {
            var row = table[r];
            if (row.Count == 0 || string.IsNullOrWhiteSpace(row[0]))
                continue;

            var entry = new Dictionary<string, string>();
            for (int c = 0; c < header.Count; c++)
            {
                if (!string.IsNullOrEmpty(header[c]))
                    entry[header[c]] = c < row.Count ? row[c] : string.Empty;
            }

            lines.Add("  " + Newtonsoft.Json.JsonConvert.SerializeObject(entry));
        }

        System.IO.File.WriteAllText(DataPath, "[\n" + string.Join(",\n", lines) + "\n]\n", new System.Text.UTF8Encoding(false));
        AssetDatabase.ImportAsset(DataPath);
        Localizes.Reload();
        Debug.Log("[Localization] Imported " + lines.Count + " rows into " + DataPath + ".");
        ValidateKeys();
    }

    internal static List<List<string>> ParseCsv(string text)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var cell = new System.Text.StringBuilder();
        bool quoted = false;

        for (int i = 0; i < text.Length; i++)
        {
            char ch = text[i];
            if (quoted)
            {
                if (ch == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { cell.Append('"'); i++; }
                    else quoted = false;
                }
                else cell.Append(ch);
            }
            else if (ch == '"') quoted = true;
            else if (ch == ',') { row.Add(cell.ToString()); cell.Length = 0; }
            else if (ch == '\n' || ch == '\r')
            {
                if (ch == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                row.Add(cell.ToString()); cell.Length = 0;
                rows.Add(row); row = new List<string>();
            }
            else cell.Append(ch);
        }

        if (cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            rows.Add(row);
        }

        return rows;
    }

    // ---- Fonts --------------------------------------------------------------------------

    const string FontFolder = "Assets/Project/Font/NotoSans/";

    /// <summary>Source font → dynamic TMP font asset added to the global fallback list (TMP Settings).</summary>
    static readonly string[,] FallbackFonts =
    {
        { "NotoSansSC-Bold.otf", "NotoSansSC-Bold SDF.asset" },   // Simplified Chinese
        { "NotoSansThai-Bold.ttf", "NotoSansThai-Bold SDF.asset" }, // Thai
    };

    /// <summary>
    /// Creates dynamic SDF font assets for Chinese and Thai and puts them first in
    /// TMP Settings' fallback list (before NotoSansJP, so Chinese text uses Simplified glyphs).
    /// Safe to run again.
    /// </summary>
    [MenuItem("NTGH/Localization/Setup Font Fallbacks (Chinese, Thai)")]
    public static void SetupFontFallbacks()
    {
        var created = new List<TMP_FontAsset>();
        for (int i = 0; i < FallbackFonts.GetLength(0); i++)
        {
            var fontAsset = GetOrCreateDynamicFontAsset(FontFolder + FallbackFonts[i, 0], FontFolder + FallbackFonts[i, 1]);
            if (fontAsset != null)
                created.Add(fontAsset);
        }

        var settings = TMP_Settings.instance;
        if (settings == null)
        {
            Debug.LogError("[Localization] TMP Settings asset not found.");
            return;
        }

        var so = new SerializedObject(settings);
        var list = so.FindProperty("m_fallbackFontAssets");
        for (int i = created.Count - 1; i >= 0; i--)
        {
            RemoveFromList(list, created[i]);
            list.InsertArrayElementAtIndex(0);
            list.GetArrayElementAtIndex(0).objectReferenceValue = created[i];
        }

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        Debug.Log("[Localization] TMP fallback fonts: " + string.Join(", ", created.Select(f => f.name)) + " added first.");
    }

    static TMP_FontAsset GetOrCreateDynamicFontAsset(string fontPath, string assetPath)
    {
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (existing != null)
            return existing;

        var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
        if (font == null)
        {
            Debug.LogError("[Localization] Missing font file: " + fontPath);
            return null;
        }

        var fontAsset = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        if (fontAsset == null)
        {
            Debug.LogError("[Localization] Cannot create font asset from " + fontPath);
            return null;
        }

        string name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
        fontAsset.name = name;
        AssetDatabase.CreateAsset(fontAsset, assetPath);

        fontAsset.atlasTextures[0].name = name + " Atlas";
        AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
        fontAsset.material.name = name + " Material";
        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);

        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(assetPath);
        return fontAsset;
    }

    static void RemoveFromList(SerializedProperty list, Object item)
    {
        for (int i = list.arraySize - 1; i >= 0; i--)
        {
            if (list.GetArrayElementAtIndex(i).objectReferenceValue == item)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = null;
                list.DeleteArrayElementAtIndex(i);
            }
        }
    }

    // ---- Country simulation (first-run language) ----------------------------------------

    [MenuItem("NTGH/Localization/Simulate Country/Vietnam (VN)")]
    static void SimulateVN() { SimulateCountry("VN"); }

    [MenuItem("NTGH/Localization/Simulate Country/China (CN)")]
    static void SimulateCN() { SimulateCountry("CN"); }

    [MenuItem("NTGH/Localization/Simulate Country/Thailand (TH)")]
    static void SimulateTH() { SimulateCountry("TH"); }

    [MenuItem("NTGH/Localization/Simulate Country/Indonesia (ID)")]
    static void SimulateID() { SimulateCountry("ID"); }

    [MenuItem("NTGH/Localization/Simulate Country/United States (US)")]
    static void SimulateUS() { SimulateCountry("US"); }

    [MenuItem("NTGH/Localization/Simulate Country/Off (use OS region)")]
    static void SimulateOff() { SimulateCountry(null); }

    /// <summary>
    /// Sets the country DeviceCountry reports in the Editor and clears the saved language,
    /// so the next Play picks the language again as on a first install.
    /// </summary>
    static void SimulateCountry(string code)
    {
        if (string.IsNullOrEmpty(code))
            EditorPrefs.DeleteKey(DeviceCountry.EditorOverrideKey);
        else
            EditorPrefs.SetString(DeviceCountry.EditorOverrideKey, code);

        User.EnsureLoaded();
        User.data.user_language = null;
        User.Save();

        string country = DeviceCountry.GetCountryCode();
        Debug.Log(string.Format("[Localization] Country: {0} -> language on next Play: {1}",
            country ?? "(unknown)", Localizes.DetectDeviceLanguage()));
    }

    static IEnumerable<KeyValuePair<string, string>> FindLocalizedTextIdsInPrefabs()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Project" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                continue;

            foreach (var text in prefab.GetComponentsInChildren<LocalizedTMproText>(true))
            {
                if (!string.IsNullOrEmpty(text.Id))
                    yield return new KeyValuePair<string, string>(path, text.Id);
            }
        }
    }
}
