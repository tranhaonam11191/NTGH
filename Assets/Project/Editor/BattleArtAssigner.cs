using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace NTGH.Battle.Editor
{
    /// <summary>
    /// Assigns fighter pose sprites to CharacterData and stage backgrounds to LevelData by file name.
    /// Poses:   Assets/Project/Textures/Fighters/&lt;baseId&gt;/&lt;baseId&gt;_{idle,attack,special,hurt,attack2}.png
    /// Stages:  Assets/Project/Textures/StageBackgrounds/Stage_&lt;LevelXX&gt;.png
    /// See docs/Battle/Fighter.md.
    /// </summary>
    public static class BattleArtAssigner
    {
        private const string FighterRoot = "Assets/Project/Textures/Fighters";
        private const string StageRoot = "Assets/Project/Textures/StageBackgrounds";
        private static readonly string[] PoseNames = { "idle", "attack", "special", "hurt", "attack2" };

        // Dash formula constants (1024-px art scale).
        private const float ReferenceSpacing = 600f;  // distance between the two fighters' art centers at default layout
        private const float FistGap = 40f;            // fist stops this far before the opponent's front
        private const float MaxDash = 500f;
        private const float MinAttack2Dash = 160f;    // the signature move always travels, even when the leg already reaches
        private const float ChestInset = 60f;         // the signature move lands this far before the opponent's center
        private const byte OpaqueAlpha = 40;

        private static readonly Regex VariantSuffix = new Regex(@"_L\d+.*$", RegexOptions.Compiled);

        [MenuItem("NTGH/Battle/Assign Fighter Poses")]
        public static void AssignFighterPoses()
        {
            var sb = new StringBuilder("[BattleArtAssigner] Fighter poses\n");
            sb.AppendLine("asset | baseId | idle atk spc hurt atk2 | attackDash | specialDash | attack2Dash");
            int touched = 0;

            foreach (string guid in AssetDatabase.FindAssets("t:CharacterData"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var cd = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                if (cd == null) continue;

                string baseId = VariantSuffix.Replace(cd.name, "");
                string folder = $"{FighterRoot}/{baseId}";
                if (!AssetDatabase.IsValidFolder(folder)) continue;

                var sprites = new Sprite[PoseNames.Length];
                var files = new string[PoseNames.Length];
                for (int i = 0; i < PoseNames.Length; i++)
                {
                    files[i] = $"{folder}/{baseId}_{PoseNames[i]}.png";
                    sprites[i] = ImportSprite(files[i]);
                }
                if (sprites.All(s => s == null)) continue;

                float idleFront = FrontEdge(files[0]);
                float attackDash = sprites[1] != null ? ComputeDash(idleFront, FrontEdge(files[1])) : 0f;
                float specialDash = sprites[2] != null ? ComputeDash(idleFront, FrontEdge(files[2])) : 0f;
                float attack2Dash = sprites[4] != null ? ComputeAttack2Dash(FrontEdge(files[4])) : 0f;

                var so = new SerializedObject(cd);
                bool changed = false;
                changed |= SetSprite(so, "m_fighterIdle", sprites[0]);
                changed |= SetSprite(so, "m_fighterAttack", sprites[1]);
                changed |= SetSprite(so, "m_fighterSpecial", sprites[2]);
                changed |= SetSprite(so, "m_fighterHurt", sprites[3]);
                changed |= SetSprite(so, "m_fighterAttack2", sprites[4]);
                changed |= SetFloat(so, "m_fighterAttackDash", attackDash);
                changed |= SetFloat(so, "m_fighterSpecialDash", specialDash);
                changed |= SetFloat(so, "m_fighterAttack2Dash", attack2Dash);
                if (changed)
                {
                    Undo.RecordObject(cd, "Assign Fighter Poses");
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(cd);
                    touched++;
                }

                sb.AppendLine($"{cd.name} | {baseId} | {Mark(sprites[0])} {Mark(sprites[1])} {Mark(sprites[2])} {Mark(sprites[3])} {Mark(sprites[4])} | {attackDash:0} | {specialDash:0} | {attack2Dash:0}{(changed ? " (updated)" : "")}");
            }

            AssetDatabase.SaveAssets();
            sb.AppendLine($"Updated {touched} CharacterData.");
            Debug.Log(sb.ToString());
        }

        [MenuItem("NTGH/Battle/Assign Stage Backgrounds")]
        public static void AssignStageBackgrounds()
        {
            var sb = new StringBuilder("[BattleArtAssigner] Stage backgrounds\n");
            int touched = 0, missing = 0;

            foreach (string guid in AssetDatabase.FindAssets("t:LevelData"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var level = AssetDatabase.LoadAssetAtPath<LevelData>(path);
                if (level == null || !Regex.IsMatch(level.name, @"^Level\d+")) continue;

                string file = $"{StageRoot}/Stage_{level.name}.png";
                if (!File.Exists(file))
                {
                    missing++;
                    sb.AppendLine($"{level.name}: (no {file})");
                    continue;
                }
                Sprite bg = ImportSprite(file);
                if (bg == null) continue;

                var so = new SerializedObject(level);
                bool changed = SetSprite(so, "stageBackground", bg);
                var ground = so.FindProperty("stageGroundY");
                if (ground != null && ground.floatValue <= 0f)
                {
                    ground.floatValue = 0.15f;
                    changed = true;
                }
                if (changed)
                {
                    Undo.RecordObject(level, "Assign Stage Background");
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(level);
                    touched++;
                }
                sb.AppendLine($"{level.name}: Stage_{level.name}.png{(changed ? " (updated)" : "")}");
            }

            AssetDatabase.SaveAssets();
            sb.AppendLine($"Updated {touched} LevelData, {missing} without a background file.");
            Debug.Log(sb.ToString());
        }

        // ------------------------------------------------------------------ helpers

        private static string Mark(Sprite s) => s != null ? "Y" : "-";

        private static bool SetSprite(SerializedObject so, string field, Sprite value)
        {
            if (value == null) return false; // never overwrite with null
            var p = so.FindProperty(field);
            if (p == null || p.objectReferenceValue == value) return false;
            p.objectReferenceValue = value;
            return true;
        }

        private static bool SetFloat(SerializedObject so, string field, float value)
        {
            if (value <= 0f) return false;
            var p = so.FindProperty(field);
            if (p == null || Mathf.Approximately(p.floatValue, value)) return false;
            p.floatValue = value;
            return true;
        }

        /// <summary>Imports the PNG as a single full-rect Sprite (no mipmaps, alpha = transparency, max 1024) and returns it.</summary>
        private static Sprite ImportSprite(string assetPath)
        {
            if (!File.Exists(assetPath)) return null;
            if (AssetImporter.GetAtPath(assetPath) == null) AssetDatabase.ImportAsset(assetPath);
            var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return null;

            var settings = new TextureImporterSettings();
            imp.ReadTextureSettings(settings);
            bool dirty = imp.textureType != TextureImporterType.Sprite
                         || settings.spriteMode != (int)SpriteImportMode.Single
                         || settings.spriteMeshType != SpriteMeshType.FullRect
                         || imp.mipmapEnabled
                         || !imp.alphaIsTransparency
                         || imp.maxTextureSize != 1024;
            if (dirty)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.maxTextureSize = 1024;
                imp.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                imp.SetTextureSettings(settings);
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        /// <summary>X (0..1023) of the rightmost opaque pixel (alpha &gt; 40), or 0 if unreadable.</summary>
        private static float FrontEdge(string assetPath)
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!tex.LoadImage(File.ReadAllBytes(assetPath))) return 0f;
                int w = tex.width, h = tex.height;
                Color32[] px = tex.GetPixels32();
                for (int x = w - 1; x >= 0; x--)
                {
                    for (int y = 0; y < h; y++)
                    {
                        if (px[y * w + x].a > OpaqueAlpha) return x * (1024f / w);
                    }
                }
                return 0f;
            }
            finally
            {
                Object.DestroyImmediate(tex);
            }
        }

        /// <summary>
        /// Dash (1024-px art scale) so the striking fist stops FistGap px before the opponent's front at the default spacing:
        /// dash = ReferenceSpacing - (idleFront - 512) - (strikeFront - 512) - FistGap, clamped to [0, MaxDash].
        /// The opponent is assumed to be the mirrored idle pose; both x values are the rightmost opaque pixel.
        /// </summary>
        private static float ComputeDash(float idleFront, float strikeFront)
        {
            if (idleFront <= 0f || strikeFront <= 0f) return 0f;
            float dash = ReferenceSpacing - (idleFront - 512f) - (strikeFront - 512f) - FistGap;
            return Mathf.Clamp(Mathf.Round(dash), 0f, MaxDash);
        }

        /// <summary>Signature move dash (1024-px art scale): the strike reaches the opponent's chest at the default spacing.</summary>
        private static float ComputeAttack2Dash(float strikeFront)
        {
            if (strikeFront <= 0f) return 0f;
            float dash = ReferenceSpacing - ChestInset - (strikeFront - 512f);
            return Mathf.Clamp(Mathf.Round(dash), MinAttack2Dash, MaxDash);
        }
    }
}
