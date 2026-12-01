using TMPro;
using UnityEditor;
using UnityEngine;

namespace NTGH.Editor
{
    /// <summary>
    /// Adds (or rebuilds) the inline cutscene video overlay inside Story.prefab and wires
    /// StoryController.m_InlineVideo. Keeps the prefab root, RectTransform and ScreenReference intact.
    /// </summary>
    public static class StoryInlineVideoBuilder
    {
        public const string StoryPrefabPath = "Assets/Project/Scenes/Story/Story.prefab";
        const string FontPath = "Assets/Project/Font/NotoSans/NotoSans-Bold SDF.asset";

        [MenuItem("NTGH/UI/Story Inline Video Overlay")]
        public static void BuildMenu()
        {
            bool ok = Build();
            EditorUtility.DisplayDialog("Story Inline Video",
                ok ? "Đã thêm InlineVideoOverlay vào Story.prefab." : "Không build được, xem Console.", "OK");
        }

        public static bool Build()
        {
            var root = PrefabUtility.LoadPrefabContents(StoryPrefabPath);
            if (root == null)
            {
                Debug.LogError($"[StoryInlineVideoBuilder] Không mở được {StoryPrefabPath}");
                return false;
            }

            try
            {
                var controller = root.GetComponent<StoryController>();
                if (controller == null)
                {
                    Debug.LogError("[StoryInlineVideoBuilder] Root Story.prefab không có StoryController.");
                    return false;
                }

                var existing = root.transform.Find(StoryInlineVideoView.ObjectName);
                if (existing != null) Object.DestroyImmediate(existing.gameObject);

                var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
                var view = StoryInlineVideoView.Build(root.transform, font);
                view.transform.SetAsLastSibling();

                var so = new SerializedObject(controller);
                so.FindProperty("m_InlineVideo").objectReferenceValue = view;
                so.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, StoryPrefabPath);
                Debug.Log("[StoryInlineVideoBuilder] Story.prefab: InlineVideoOverlay built & wired.");
                return true;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
