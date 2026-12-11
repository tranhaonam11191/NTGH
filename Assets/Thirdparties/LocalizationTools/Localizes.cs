using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

/// <summary>
/// Language ids. The value is what gets saved in <c>User.data.user_language</c>;
/// the lower-case value is the column name in <c>Resources/MasterData/LocalizedData.json</c>.
/// To add a language: add a constant here, add it to <see cref="All"/>, add the column to the JSON
/// and a <c>LANGUAGE_NAME_*</c> row for its display name.
/// </summary>
public static class SupportedLanguage
{
    public const string vietnamese = "Vietnamese";
    public const string english = "English";
    /// <summary>Simplified Chinese.</summary>
    public const string chinese = "Chinese";
    public const string thai = "Thai";
    public const string indonesian = "Indonesian";

    /// <summary>Fallback language: used when the device country has no language of its own and when a translation is missing.</summary>
    public const string Default = english;

    /// <summary>Order used by the language picker in Settings.</summary>
    public static readonly string[] All = { english, vietnamese, chinese, thai, indonesian };

    public static bool IsSupported(string language)
    {
        if (string.IsNullOrEmpty(language))
            return false;

        for (int i = 0; i < All.Length; i++)
        {
            if (string.Equals(All[i], language, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}

/// <summary>
/// Localization table ported from CoffeeMania's LocalizationTools.
/// Rows are read from <c>Resources/MasterData/LocalizedData.json</c>:
/// <c>[{"id":"KEY","vietnamese":"...","english":"...","chinese":"...","thai":"...","indonesian":"..."}]</c>.
/// Any extra column is a language. The source of truth is the "NTGH Localization" Claude Sheet (see docs/Localization).
/// </summary>
public static class Localizes
{
    public const string RESOURCE_PATH = "MasterData/LocalizedData";
    const string ID_COLUMN = "id";

    /// <summary>Raised after <see cref="SetLanguage"/> changes the language. <see cref="LocalizeElements"/> listen to it.</summary>
    public static event Action OnLanguageChanged;

    static Dictionary<string, Dictionary<string, string>> languageDictionary;

    static void EnsureTableLoaded()
    {
        if (languageDictionary == null)
            Reload();
    }

    /// <summary>Reloads the JSON table (editor tools call it after editing the file).</summary>
    public static void Reload()
    {
        languageDictionary = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);

        TextAsset asset = Resources.Load<TextAsset>(RESOURCE_PATH);
        if (asset == null)
        {
            Debug.LogError("[Localizes] Missing Resources/" + RESOURCE_PATH + ".json");
            return;
        }

        List<Dictionary<string, string>> rows;
        try
        {
            rows = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(asset.text);
        }
        catch (Exception e)
        {
            Debug.LogError("[Localizes] Cannot parse " + RESOURCE_PATH + ": " + e.Message);
            return;
        }

        if (rows == null)
            return;

        foreach (var row in rows)
        {
            if (row == null || !row.TryGetValue(ID_COLUMN, out string id) || string.IsNullOrEmpty(id))
                continue;

            if (languageDictionary.ContainsKey(id))
            {
                Debug.LogWarning("[Localizes] Duplicate id: " + id);
                continue;
            }

            var texts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var pair in row)
            {
                if (pair.Key != ID_COLUMN)
                    texts[pair.Key] = pair.Value;
            }

            languageDictionary.Add(id, texts);
        }
    }

    public static bool HasKey(string id)
    {
        EnsureTableLoaded();
        return !string.IsNullOrEmpty(id) && languageDictionary.ContainsKey(id);
    }

    public static IEnumerable<string> AllKeys()
    {
        EnsureTableLoaded();
        return languageDictionary.Keys;
    }

    public static string GetString(string id, string language)
    {
        if (string.IsNullOrEmpty(id))
            return string.Empty;

        EnsureTableLoaded();

        if (!languageDictionary.TryGetValue(id, out var texts))
        {
            Debug.LogWarning("[Localizes] Language dictionary does not contain id: " + id);
            return id;
        }

        if (!string.IsNullOrEmpty(language)
            && texts.TryGetValue(language, out string localizedText)
            && !string.IsNullOrEmpty(localizedText))
        {
            return Unescape(localizedText);
        }

        if (texts.TryGetValue(SupportedLanguage.Default, out string fallback) && !string.IsNullOrEmpty(fallback))
        {
            Debug.LogWarning(string.Format("[Localizes] Missing {0} text for {1}", language, id));
            return Unescape(fallback);
        }

        return id;
    }

    public static string GetString(string id)
    {
        return GetString(id, CurrentLanguage());
    }

    public static string GetString(LocalizedKey id)
    {
        return GetString(id.ToString(), CurrentLanguage());
    }

    /// <summary><c>string.Format</c> over the localized text, e.g. <c>Format(LocalizedKey.LEVEL_NUMBER_FORMAT, 3)</c>.</summary>
    public static string Format(LocalizedKey id, params object[] args)
    {
        string format = GetString(id);
        if (args == null || args.Length == 0)
            return format;

        try
        {
            return string.Format(format, args);
        }
        catch (FormatException)
        {
            Debug.LogWarning("[Localizes] Bad format string for " + id + ": " + format);
            return format;
        }
    }

    public static void SetLanguage(string language)
    {
        if (!SupportedLanguage.IsSupported(language))
        {
            Debug.LogWarning("[Localizes] Unsupported language: " + language);
            return;
        }

        User.EnsureLoaded();
        bool changed = !string.Equals(User.data.user_language, language, StringComparison.Ordinal);
        User.data.user_language = language;
        User.Save();

        if (changed)
            OnLanguageChanged?.Invoke();
    }

    public static string CurrentLanguage()
    {
        User.EnsureLoaded();
        string language = User.data != null ? User.data.user_language : null;

        if (!SupportedLanguage.IsSupported(language))
        {
            language = DetectDeviceLanguage();
            if (User.data != null)
            {
                User.data.user_language = language;
                User.Save();
            }
        }

        return language;
    }

    /// <summary>The language after the current one in <see cref="SupportedLanguage.All"/> (wraps around).</summary>
    public static string NextLanguage()
    {
        string current = CurrentLanguage();
        int index = Array.FindIndex(SupportedLanguage.All, l => string.Equals(l, current, StringComparison.OrdinalIgnoreCase));
        return SupportedLanguage.All[(index + 1) % SupportedLanguage.All.Length];
    }

    /// <summary>Native name of a language (row <c>LANGUAGE_NAME_&lt;LANGUAGE&gt;</c>).</summary>
    public static string GetLanguageDisplayName(string language)
    {
        return GetString("LANGUAGE_NAME_" + language.ToUpperInvariant());
    }

    /// <summary>
    /// First-run language: the device country decides (VN, CN/TW/HK/MO/SG, TH, ID); any other known
    /// country gets English. Only when the country cannot be read does the system language decide.
    /// </summary>
    public static string DetectDeviceLanguage()
    {
        string country = DeviceCountry.GetCountryCode();
        if (!string.IsNullOrEmpty(country))
        {
            string byCountry = LanguageForCountry(country);
            Debug.Log(string.Format("[Localizes] Device country {0} -> {1}", country, byCountry));
            return byCountry;
        }

        string bySystem = LanguageForSystemLanguage(Application.systemLanguage);
        Debug.Log(string.Format("[Localizes] Device country unknown, system language {0} -> {1}", Application.systemLanguage, bySystem));
        return bySystem;
    }

    /// <summary>Maps an ISO 3166-1 alpha-2 country code to a supported language.</summary>
    public static string LanguageForCountry(string countryCode)
    {
        switch (countryCode.ToUpperInvariant())
        {
            case "VN":
                return SupportedLanguage.vietnamese;
            case "CN":
            case "TW":
            case "HK":
            case "MO":
            case "SG":
                return SupportedLanguage.chinese;
            case "TH":
                return SupportedLanguage.thai;
            case "ID":
                return SupportedLanguage.indonesian;
            default:
                return SupportedLanguage.Default;
        }
    }

    static string LanguageForSystemLanguage(SystemLanguage systemLanguage)
    {
        switch (systemLanguage)
        {
            case SystemLanguage.Vietnamese:
                return SupportedLanguage.vietnamese;
            case SystemLanguage.Chinese:
            case SystemLanguage.ChineseSimplified:
            case SystemLanguage.ChineseTraditional:
                return SupportedLanguage.chinese;
            case SystemLanguage.Thai:
                return SupportedLanguage.thai;
            case SystemLanguage.Indonesian:
                return SupportedLanguage.indonesian;
            default:
                return SupportedLanguage.Default;
        }
    }

    static string Unescape(string text)
    {
        return text.Replace("\\n", "\n");
    }
}

/// <summary>
/// Keys used from code. Every value must have a row in LocalizedData.json
/// (check with NTGH > Localization > Validate Keys).
/// </summary>
public enum LocalizedKey
{
    LANGUAGE_NAME_VIETNAMESE,
    LANGUAGE_NAME_ENGLISH,
    LANGUAGE_NAME_CHINESE,
    LANGUAGE_NAME_THAI,
    LANGUAGE_NAME_INDONESIAN,

    // Common
    BUTTON_OK,
    BUTTON_YES,
    BUTTON_NO,
    BUTTON_CLOSE,
    BUTTON_CONTINUE,
    BUTTON_CLAIM,
    BUTTON_PLAY,
    TAP_TO_CONTINUE,
    LEVEL_NUMBER_FORMAT,
    TEXT_ON,
    TEXT_OFF,

    // Settings popup
    TITLE_SETTINGS,
    LABEL_SFX,
    LABEL_BGM,
    LABEL_LANGUAGE,
    BUTTON_EXIT_GAME,
    TEXT_EXIT_GAME_PENALTY,
    MESSAGE_CONFIRM_EXIT_GAME,
    BUTTON_EXIT,

    // Home character mode
    BUTTON_CHARACTER,
    BUTTON_SELECT_CHARACTER,
    BUTTON_SELECT,
    LABEL_OUTFIT,
    TEXT_ON_HOME,

    // Rewarded-ad unlock (outfits, house upgrades)
    TITLE_AD_UNLOCK,
    TEXT_AD_UNLOCK_REMAINING_FORMAT,
    TEXT_AD_UNLOCK_SAVED,
    TEXT_AD_UNLOCK_DONE,
    TEXT_AD_NOT_READY,
    BUTTON_WATCH_AD_PROGRESS_FORMAT,
    BUTTON_AD_LOADING,
    BUTTON_AD_UNAVAILABLE,
    LABEL_AD_PROGRESS_FORMAT,
    FREE_BATTLE_NO_CARD,
    FREE_BATTLE_LEVEL_FORMAT,
    FREE_BATTLE_EXP_GAIN_FORMAT,
    FREE_BATTLE_LEVEL_UP_FORMAT,
}
