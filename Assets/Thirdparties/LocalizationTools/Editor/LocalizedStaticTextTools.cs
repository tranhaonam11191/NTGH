using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

/// <summary>
/// Static TextMeshPro texts on prefabs and scenes under Assets/Project: finds the ones no script writes (no serialized
/// reference points at them) and gives them a <see cref="LocalizedContentTMP"/> so they go through the UI content table.
/// Prefab instances are handled in their prefab asset, unless the instance overrides the text.
/// </summary>
public static class StaticTexts
{
    const string MenuRoot = "NTGH/Localization/Content/";
    const string Root = "Assets/Project";
    static readonly string[] SkipPaths = { "/Editor/", "/Screens/Debug/" };

    /// <summary>
    /// Keys left alone: placeholders that code fills by name (Find), debug labels and symbols that read the same in
    /// every language.
    /// </summary>
    static readonly HashSet<string> SkipKeys = new HashSet<string>
    {
        "UI_CHARACTERPANEL_RIGHTCOLUMN_STATSTOP_TXTNAME",
        "UI_CHARACTERPANEL_RIGHTCOLUMN_STATSTOP_LEVELBADGE_TXTLEVEL",
        "UI_CHARACTERPANEL_RIGHTCOLUMN_MANAROW_TXTMPLABEL",
        "UI_BOOSTERINTROSCREEN_ICONSCONTAINER_INTROITEMTEMPLATE_TXTNAME",
        "UI_FREEBATTLESETUP_CONTENT_VS_BADGE_TEXT",
        "UI_GAMELOSEPOPUP_PANELROOT_LOSECONTENT_HEALTHEMPTYBADGE_TXTHPZERO",
        "UI_TEAMMATESQUADPOPUP_PANEL_SCROLLVIEW_VIEWPORT_CONTENT_SHOPCARDTEMPLATE_TXTEFFECT",
        "UI_TEAMMATESQUADPOPUP_PANEL_SCROLLVIEW_VIEWPORT_CONTENT_SHOPCARDTEMPLATE_BTNACTION_LABEL",
        "UI_GAME_CANVAS_BODY_PLAYERPANEL_AVATARFRAME_AVATARMASK_AVATAR_TEXT_TMP",
        "UI_GAME_CANVAS_ADBANNERZONE_LABEL",
        "UI_GAME_CANVAS_BTNDEBUG_TXTLABEL",
        "UI_LEVELUP_CANVAS_PANEL_POPUP_TEXTRESULT_1",
        "UI_STORYVIDEO_TEXTTAPTOCONTINUE",
        "UI_NEONBUTTON_TEXT_LABEL",
        "UI_NEONBUTTON_ICONTEXT_LABELPLATE_LABEL",
        "UI_GAMEWINPOPUP_PANELROOT_BOTTOMBUTTONS_BTNNEXT_LABEL",
        "UI_ITEMSELECTPOPUP_PANEL_BODY_CONTENTCONTAINER_GROUPFILTERBAR_GROUPTABTEMPLATE_LABEL",
    };

    public struct Found
    {
        public string Key;
        public string Source;
        public string Context;
    }

    [MenuItem(MenuRoot + "Report Static Prefab Texts")]
    static void Report() => Process(apply: false);

    [MenuItem(MenuRoot + "Localize Static Prefab Texts")]
    static void Apply()
    {
        if (!EditorUtility.DisplayDialog("Localize static texts",
                "Adds LocalizedContentTMP to static texts on prefabs and scenes under Assets/Project and saves them. " +
                "Run Report Static Prefab Texts first and check the list.", "Apply", "Cancel"))
            return;
        Process(apply: true);
    }

    /// <summary>Every <see cref="LocalizedContentTMP"/> in prefabs and scenes, for the exporter.</summary>
    public static List<Found> CollectLocalized()
    {
        var found = new List<Found>();
        foreach (string path in PrefabPaths())
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;
            foreach (var text in prefab.GetComponentsInChildren<LocalizedContentTMP>(true))
            {
                // Inherited from a nested prefab: listed with that prefab.
                if (PrefabUtility.IsPartOfPrefabInstance(text) && !PrefabUtility.IsAddedComponentOverride(text)) continue;
                found.Add(new Found { Key = text.Key, Source = text.Source, Context = Context(path, text.transform) });
            }
        }

        string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(MonoScript.FromMonoBehaviour(CreateProbe())));
        foreach (string path in ScenePaths())
        {
            if (!File.ReadAllText(path).Contains(guid)) continue;
            WithScene(path, scene =>
            {
                foreach (var root in scene.GetRootGameObjects())
                foreach (var text in root.GetComponentsInChildren<LocalizedContentTMP>(true))
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(text) && !PrefabUtility.IsAddedComponentOverride(text)) continue;
                    found.Add(new Found { Key = text.Key, Source = text.Source, Context = Context(path, text.transform) });
                }
                return false;
            });
        }
        return found;
    }

    static LocalizedContentTMP s_probe;

    static LocalizedContentTMP CreateProbe()
    {
        if (s_probe == null)
        {
            var go = new GameObject("probe") { hideFlags = HideFlags.HideAndDontSave };
            go.AddComponent<TextMeshProUGUI>();
            s_probe = go.AddComponent<LocalizedContentTMP>();
        }
        return s_probe;
    }

    static void Process(bool apply)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("[StaticTexts] Exit Play Mode first: scenes are opened in the editor.");
            return;
        }

        var report = new StringBuilder();
        var usedKeys = new HashSet<string>(CollectLocalized().Select(f => f.Key));
        int count = 0;

        foreach (string path in PrefabPaths())
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                int added = Handle(root, path, apply, usedKeys, report);
                count += added;
                if (apply && added > 0) PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        foreach (string path in ScenePaths())
        {
            WithScene(path, scene =>
            {
                int added = 0;
                foreach (var root in scene.GetRootGameObjects())
                    added += Handle(root, path, apply, usedKeys, report);
                count += added;
                return apply && added > 0;
            });
        }

        string verb = apply ? "Localized" : "Would localize";
        Debug.Log($"[StaticTexts] {verb} {count} static texts:\n{report}");
    }

    static int Handle(GameObject root, string assetPath, bool apply, HashSet<string> usedKeys, StringBuilder report)
    {
        var referenced = ReferencedTexts(root);
        int added = 0;
        foreach (var tmp in root.GetComponentsInChildren<TMP_Text>(true))
        {
            if (tmp.GetComponent<LocalizeElements>() != null) continue;
            if (referenced.Contains(tmp)) continue;
            if (!HasWords(tmp.text)) continue;

            if (PrefabUtility.IsPartOfPrefabInstance(tmp))
            {
                // Only an overridden text belongs to this asset; otherwise the nested prefab owns it.
                var source = PrefabUtility.GetCorrespondingObjectFromSource(tmp);
                if (source != null && source.text == tmp.text) continue;
            }

            string baseKey = "UI_" + LocalizedContent.Slug(Path.GetFileNameWithoutExtension(assetPath)) + "_" +
                             LocalizedContent.Slug(RelativePath(root.transform, tmp.transform));
            if (SkipKeys.Contains(baseKey)) continue;
            string key = UniqueKey(baseKey, usedKeys);
            report.AppendLine($"  {key} = \"{tmp.text.Replace("\n", "\\n")}\"  ({Context(assetPath, tmp.transform)})");
            if (apply)
            {
                var component = tmp.gameObject.AddComponent<LocalizedContentTMP>();
                component.Setup(key, tmp.text);
                EditorUtility.SetDirty(tmp.gameObject);
            }
            added++;
        }
        return added;
    }

    /// <summary>Texts some script points at: code writes them, so they stay as they are.</summary>
    static HashSet<TMP_Text> ReferencedTexts(GameObject root)
    {
        var set = new HashSet<TMP_Text>();
        foreach (var component in root.GetComponentsInChildren<Component>(true))
        {
            if (component == null || component is TMP_Text || component is Transform || component is CanvasRenderer) continue;
            // NeonButtonStyle only styles its label; SetLabel is used on buttons built at runtime.
            if (component.GetType().Name == "NeonButtonStyle") continue;
            var so = new SerializedObject(component);
            var property = so.GetIterator();
            while (property.Next(true))
            {
                if (property.propertyType != SerializedPropertyType.ObjectReference || property.objectReferenceValue == null) continue;
                var value = property.objectReferenceValue;
                if (value is TMP_Text text) set.Add(text);
                else if (value is GameObject go && go.GetComponent<TMP_Text>() is TMP_Text onObject && !(component is UnityEngine.UI.Button)) set.Add(onObject);
            }
        }
        return set;
    }

    static bool HasWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        string plain = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]+>", string.Empty);
        return plain.Count(char.IsLetter) >= 2;
    }

    static string UniqueKey(string key, HashSet<string> used)
    {
        string result = key;
        for (int i = 2; used.Contains(result); i++) result = key + "_" + i;
        used.Add(result);
        return result;
    }

    static string RelativePath(Transform root, Transform t)
    {
        var parts = new List<string>();
        for (var current = t; current != null && current != root; current = current.parent) parts.Add(current.name);
        parts.Reverse();
        return parts.Count == 0 ? root.name : string.Join("_", parts);
    }

    static string Context(string assetPath, Transform t)
    {
        var parts = new List<string>();
        for (var current = t; current != null; current = current.parent) parts.Add(current.name);
        parts.Reverse();
        return $"{Path.GetFileNameWithoutExtension(assetPath)} · {string.Join("/", parts)}";
    }

    static IEnumerable<string> PrefabPaths() => AssetDatabase.FindAssets("t:Prefab", new[] { Root })
        .Select(AssetDatabase.GUIDToAssetPath).Where(Keep).OrderBy(p => p, StringComparer.Ordinal);

    static IEnumerable<string> ScenePaths() => AssetDatabase.FindAssets("t:Scene", new[] { Root })
        .Select(AssetDatabase.GUIDToAssetPath).Where(Keep).OrderBy(p => p, StringComparer.Ordinal);

    static bool Keep(string path) => !SkipPaths.Any(path.Contains);

    /// <summary>Runs <paramref name="action"/> on the scene (opened additively if needed); saves when it returns true.</summary>
    static void WithScene(string path, Func<Scene, bool> action)
    {
        var scene = SceneManager.GetSceneByPath(path);
        bool opened = false;
        if (!scene.isLoaded)
        {
            scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            opened = true;
        }

        try
        {
            if (action(scene))
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }
        finally
        {
            if (opened) EditorSceneManager.CloseScene(scene, true);
        }
    }
}
