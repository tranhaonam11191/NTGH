using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Video;

/// <summary>
/// Translations of game data (story, characters, video subtitles, items) as opposed to UI text.
/// The Vietnamese text stays in the assets and is the source; each table under
/// <c>Resources/MasterData/Content/&lt;Table&gt;.json</c> holds the other languages, with the same columns as
/// <c>LocalizedData.json</c> (<c>id</c>, <c>vietnamese</c>, <c>english</c>, …). The <c>vietnamese</c> column is a copy of
/// the source the row was translated from: Validate Content flags rows whose source has changed since.
/// Missing text falls back to English, then to the Vietnamese source, so untranslated data still shows.
/// </summary>
public static class LocalizedContent
{
    public const string RESOURCE_FOLDER = "MasterData/Content/";
    const string ID_COLUMN = "id";

    /// <summary>One Google Sheet tab and one JSON file each.</summary>
    public static class Table
    {
        /// <summary>Proper names (characters, speakers): one row per Vietnamese name, shared by every place that shows it.</summary>
        public const string Names = "Names";
        public const string Characters = "Characters";
        public const string Story = "Story";
        public const string VideoSubs = "VideoSubs";
        /// <summary>Level names, items, outfits, boosters.</summary>
        public const string Items = "Items";
        /// <summary>Text templates built in code (<see cref="ContentText"/>).</summary>
        public const string Common = "Common";
        /// <summary>Interface text: <c>UITexts</c> in code and <see cref="LocalizedContentTMP"/> on prefabs and scenes.</summary>
        public const string UI = "UI";

        public static readonly string[] All = { Names, Characters, Story, VideoSubs, Items, Common, UI };
    }

    static Dictionary<string, Dictionary<string, string>> rows;

    static void EnsureLoaded()
    {
        if (rows == null)
            Reload();
    }

    public static void Reload()
    {
        rows = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        foreach (string table in Table.All)
        {
            TextAsset asset = Resources.Load<TextAsset>(RESOURCE_FOLDER + table);
            if (asset == null || string.IsNullOrWhiteSpace(asset.text))
                continue;

            List<Dictionary<string, string>> list;
            try
            {
                list = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(asset.text);
            }
            catch (Exception e)
            {
                Debug.LogError("[LocalizedContent] Cannot parse " + RESOURCE_FOLDER + table + ": " + e.Message);
                continue;
            }

            if (list == null)
                continue;

            foreach (var row in list)
            {
                if (row == null || !row.TryGetValue(ID_COLUMN, out string id) || string.IsNullOrEmpty(id))
                    continue;
                if (rows.ContainsKey(id))
                {
                    Debug.LogWarning("[LocalizedContent] Duplicate id " + id + " in " + table);
                    continue;
                }

                var texts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var pair in row)
                {
                    if (pair.Key != ID_COLUMN)
                        texts[pair.Key] = pair.Value;
                }
                rows.Add(id, texts);
            }
        }
    }

    /// <summary>Row of <paramref name="key"/> (column → text), or null. Used by the editor validator.</summary>
    public static IReadOnlyDictionary<string, string> GetRow(string key)
    {
        EnsureLoaded();
        return !string.IsNullOrEmpty(key) && rows.TryGetValue(key, out var row) ? row : null;
    }

    /// <summary>
    /// Text of <paramref name="key"/> in the current language. Vietnamese always returns <paramref name="source"/>
    /// (the asset is the source of truth); other languages fall back to English, then to the source.
    /// </summary>
    public static string Get(string key, string source)
    {
        return Get(key, source, Localizes.CurrentLanguage());
    }

    public static string Get(string key, string source, string language)
    {
        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(key))
            return source ?? string.Empty;
        if (string.Equals(language, SupportedLanguage.vietnamese, StringComparison.OrdinalIgnoreCase))
            return source;

        EnsureLoaded();
        if (!rows.TryGetValue(key, out var texts))
            return source;

        if (!string.IsNullOrEmpty(language) && texts.TryGetValue(language, out string text) && !string.IsNullOrEmpty(text))
            return Unescape(text);
        if (texts.TryGetValue(SupportedLanguage.Default, out string fallback) && !string.IsNullOrEmpty(fallback))
            return Unescape(fallback);
        return source;
    }

    /// <summary><c>string.Format</c> over <see cref="Get(string,string)"/>; a broken translation falls back to the source format.</summary>
    public static string Format(string key, string sourceFormat, params object[] args)
    {
        string format = Get(key, sourceFormat);
        try
        {
            return string.Format(format, args);
        }
        catch (FormatException)
        {
            Debug.LogWarning("[LocalizedContent] Bad format string for " + key + ": " + format);
            return string.Format(sourceFormat, args);
        }
    }

    // ---- Names ------------------------------------------------------------------------

    /// <summary>
    /// A character or speaker name in the current language. Names are keyed by their Vietnamese spelling
    /// (<see cref="NameKey"/>), so a card name, a dialogue speaker and a subtitle speaker share one translation.
    /// Placeholders such as <c>???</c> are returned unchanged.
    /// </summary>
    public static string Name(string vietnameseName)
    {
        if (string.IsNullOrWhiteSpace(vietnameseName))
            return vietnameseName ?? string.Empty;
        string key = NameKey(vietnameseName);
        return key == null ? vietnameseName : Get(key, vietnameseName.Trim());
    }

    /// <summary><c>NAME_DAU_BU</c> for "Đầu Bự"; null when the name has no letter or digit (e.g. <c>???</c>).</summary>
    public static string NameKey(string vietnameseName)
    {
        string slug = Slug(vietnameseName);
        return string.IsNullOrEmpty(slug) ? null : "NAME_" + slug;
    }

    // ---- Keys -------------------------------------------------------------------------

    public static string CharacterKey(string characterId, string field) => "CHAR_" + Slug(characterId) + "_" + field;
    public static string LevelNameKey(string levelAssetName) => "LEVEL_" + Slug(levelAssetName) + "_NAME";
    public static string ItemKey(string itemId, string field) => "ITEM_" + Slug(itemId) + "_" + field;
    public static string CatalogKey(string catalogAssetName, string field) => "CATALOG_" + Slug(catalogAssetName) + "_" + field;
    public static string OutfitKey(string outfitId, string field) => "OUTFIT_" + Slug(outfitId) + "_" + field;
    public static string BoosterKey(string boosterId, string field) => "BOOSTER_" + Slug(boosterId) + "_" + field;

    /// <summary>Upper-case ASCII id: Vietnamese marks removed, đ → D, any other run of symbols → <c>_</c>.</summary>
    public static string Slug(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        string decomposed = text.Trim().Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        bool pendingSeparator = false;
        foreach (char ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                continue;
            if (ch < 128 && char.IsLetterOrDigit(ch))
            {
                if (pendingSeparator && sb.Length > 0)
                    sb.Append('_');
                pendingSeparator = false;
                sb.Append(char.ToUpperInvariant(ch));
            }
            else
            {
                pendingSeparator = true;
            }
        }
        return sb.ToString();
    }

    // ---- Video ------------------------------------------------------------------------

    /// <summary>
    /// The clip to play in the current language: the variant for that language, else the English variant, else
    /// <paramref name="baseClip"/>. Watched-state keys keep using <paramref name="baseClip"/>.
    /// </summary>
    public static VideoClip PickClip(VideoClip baseClip, IList<LocalizedVideoClip> variants)
    {
        if (variants == null || variants.Count == 0)
            return baseClip;

        string language = Localizes.CurrentLanguage();
        VideoClip english = null;
        for (int i = 0; i < variants.Count; i++)
        {
            var variant = variants[i];
            if (variant == null || variant.clip == null)
                continue;
            if (string.Equals(variant.language, language, StringComparison.OrdinalIgnoreCase))
                return variant.clip;
            if (string.Equals(variant.language, SupportedLanguage.Default, StringComparison.OrdinalIgnoreCase))
                english = variant.clip;
        }

        bool vietnamese = string.Equals(language, SupportedLanguage.vietnamese, StringComparison.OrdinalIgnoreCase);
        return !vietnamese && english != null ? english : baseClip;
    }

    static string Unescape(string text) => text.Replace("\\n", "\n");
}

/// <summary>A video re-rendered for one language (burned-in text). The base clip is the Vietnamese one.</summary>
[Serializable]
public class LocalizedVideoClip
{
    [Tooltip("Ngôn ngữ: English, Chinese, Thai, Indonesian (giá trị của SupportedLanguage).")]
    public string language;
    public VideoClip clip;
}

/// <summary>
/// A text template built in code, with its Vietnamese source. Declare instances as <c>static readonly</c> fields of
/// <see cref="ContentTexts"/> so NTGH &gt; Localization &gt; Content &gt; Export finds them.
/// </summary>
public sealed class ContentText
{
    public readonly string Key;
    public readonly string Source;

    public ContentText(string key, string source)
    {
        Key = key;
        Source = source;
    }

    public string Get() => LocalizedContent.Get(Key, Source);
    public string Format(params object[] args) => LocalizedContent.Format(Key, Source, args);
    public override string ToString() => Get();
}
