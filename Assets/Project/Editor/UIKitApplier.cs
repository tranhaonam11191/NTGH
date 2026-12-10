using System.Collections.Generic;
using NTGH.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.Editor
{
    /// <summary>
    /// UI redesign wave 2 (docs/concepts/ui-redesign/concept.md, section 5.3): swaps the white neon
    /// 9-slice frames for the lacquer + antique bronze UI kit. Every step finds its targets by the old
    /// sprite names and object names, so running it again changes nothing.
    /// Builders that regenerate a popup should call <see cref="ApplyToPrefab"/> afterwards.
    /// </summary>
    public static class UIKitApplier
    {
        private const string CommonDir = "Assets/Project/Textures/UI/Common/";
        private const string BattleDir = "Assets/Project/Textures/UI/Battle/";
        private const string SkinAssetPath = "Assets/Resources/UIKitSkin.asset";
        private const string FontPath = "Assets/Project/Font/NotoSans/NotoSans-Bold SDF.asset";

        private const string CornersName = "UIKitCorners";
        private const string HeaderName = "HeaderLightbox";

        private static readonly Color Cream = new Color(1f, 0.97f, 0.88f, 1f);
        private static readonly Color Bronze = new Color(0.84f, 0.66f, 0.34f, 1f);

        // name, L, R, T, B (concept order). Unity's spriteBorder is (L, B, R, T).
        private static readonly (string name, float l, float r, float t, float b)[] KitSprites =
        {
            ("ui_panel_lacquer_bronze", 44, 44, 44, 44),
            ("ui_header_lightbox_jade", 64, 64, 28, 28),
            ("ui_header_lightbox_amber", 64, 64, 28, 28),
            ("ui_header_lightbox_red", 64, 64, 28, 28),
            ("btn_cta_red_normal", 32, 32, 24, 28),
            ("btn_cta_red_pressed", 32, 32, 24, 28),
            ("btn_confirm_jade_normal", 32, 32, 24, 28),
            ("btn_confirm_jade_pressed", 32, 32, 24, 28),
            ("btn_buy_amber_normal", 32, 32, 24, 28),
            ("btn_buy_amber_pressed", 32, 32, 24, 28),
            ("btn_ad_violet_normal", 32, 32, 24, 28),
            ("btn_ad_violet_pressed", 32, 32, 24, 28),
            ("btn_neutral_slate_normal", 32, 32, 24, 28),
            ("btn_neutral_slate_pressed", 32, 32, 24, 28),
            ("ui_feature_frame_bronze", 28, 28, 28, 28),
            ("ui_corner_mini", 0, 0, 0, 0),
            ("ui_stage_ribbon", 24, 24, 12, 12),
            ("ui_hud_pill", 38, 38, 20, 20),
            ("btn_circle_close", 0, 0, 0, 0),
            ("btn_circle_plus_jade", 0, 0, 0, 0),
            ("btn_circle_plus_amber", 0, 0, 0, 0),
            ("btn_circle_minus_red", 0, 0, 0, 0),
            ("icon_feat_settings", 0, 0, 0, 0),
            ("icon_feat_event", 0, 0, 0, 0),
            ("icon_feat_collection", 0, 0, 0, 0),
            ("icon_feat_squad", 0, 0, 0, 0),
            ("icon_feat_outfit", 0, 0, 0, 0),
            ("icon_feat_weapon", 0, 0, 0, 0),
            ("icon_feat_house", 0, 0, 0, 0),
            ("icon_cash_bill", 0, 0, 0, 0),
            ("icon_heart_crystal", 0, 0, 0, 0),
            ("icon_badge_dot", 0, 0, 0, 0),
            ("icon_close", 0, 0, 0, 0),
            ("icon_plus", 0, 0, 0, 0),
            ("icon_ad", 0, 0, 0, 0),
            ("icon_check", 0, 0, 0, 0),
            ("icon_lock", 0, 0, 0, 0),
            ("ui_slider_track", 14, 14, 8, 8),
            ("ui_slider_fill", 14, 14, 8, 8),
            ("ui_slider_knob", 0, 0, 0, 0),
            ("ui_toggle_on", 0, 0, 0, 0),
            ("ui_toggle_off", 0, 0, 0, 0),
            ("ui_toggle_knob", 0, 0, 0, 0),
        };

        private static readonly string[] CornerKeys = { "tl", "tr", "bl", "br" };

        /// <summary>Old neon icon -> kit icon. Colored kit icons are shown untinted.</summary>
        private static readonly Dictionary<string, string> IconSwaps = new Dictionary<string, string>
        {
            { "icon_neon_dollar", "icon_cash_bill" },
            { "icon_gold_coin", "icon_cash_bill" },
            { "icon_neon_heart", "icon_heart_crystal" },
            { "icon_neon_badge_dot", "icon_badge_dot" },
            { "icon_neon_close", "icon_close" },
            { "icon_neon_plus", "icon_plus" },
            { "icon_neon_ad", "icon_ad" },
            { "icon_neon_check", "icon_check" },
            { "icon_neon_lock", "icon_lock" },
        };

        private static readonly HashSet<string> UntintedIcons = new HashSet<string>
        {
            "icon_cash_bill", "icon_heart_crystal", "icon_badge_dot",
        };

        /// <summary>Popups of wave 2 (concept 3.2, 3.5) plus the other screens on the same neon frame.</summary>
        public static readonly (string path, PopupHeaderTone tone)[] Popups =
        {
            ("Assets/Project/Prefabs/UI/CurrencyDisplay.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Prefabs/UI/HeartDisplay.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Prefabs/UI/Buttons/BtnClose.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Prefabs/UI/Popups/NeonPopup_Base.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Screens/ItemSelectPopup/ItemSelectPopup.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Screens/HomeCustomizePopup/CustomizeItemCard.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Screens/HomeCustomizePopup/HomeCustomizePopup.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Screens/SettingsPopup/SettingsPopup.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Screens/BuyHeartPopup/BuyHeartPopup.prefab", PopupHeaderTone.Red),
            ("Assets/Project/Screens/NotEnoughGoldPopup/NotEnoughGoldPopup.prefab", PopupHeaderTone.Amber),
            ("Assets/Project/Screens/GameWin/GameWinPopup.prefab", PopupHeaderTone.Amber),
            ("Assets/Project/Screens/GameLose/GameLosePopup.prefab", PopupHeaderTone.Red),
            ("Assets/Project/Screens/LoseWarning/LoseWarningPopup.prefab", PopupHeaderTone.Red),
            ("Assets/Project/Screens/BuyBoosterPopup/BuyBoosterPopup.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Screens/DialogPopup/NeonDialogPopup.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Screens/TeammateSquadPopup/TeammateSquadPopup.prefab", PopupHeaderTone.Jade),
            ("Assets/Project/Screens/CollectionScreen/CollectionScreen.prefab", PopupHeaderTone.Jade),
        };

        private static Dictionary<string, Sprite> s_sprites;

        /// <summary>Title color for a popup prefab path (Jade when it is not in <see cref="Popups"/>).</summary>
        public static PopupHeaderTone ToneFor(string prefabPath)
        {
            foreach (var p in Popups)
            {
                if (p.path == prefabPath) return p.tone;
            }
            return PopupHeaderTone.Jade;
        }

        // ---------------------------------------------------------------- setup

        [MenuItem("NTGH/UI/UI Kit/1. Setup Sprite Imports + Skin Asset")]
        public static void SetupImportsAndSkin()
        {
            foreach (var k in KitSprites)
            {
                EnsureSprite(CommonDir + k.name + ".png", new Vector4(k.l, k.b, k.r, k.t));
            }

            // Popups reuse the Battle dragon corners. A copy in Common keeps them in Atlas_UI_Common,
            // so Home and popups don't pull Atlas_UI_Battle into memory.
            foreach (var key in CornerKeys)
            {
                string src = BattleDir + "dragon_corner_" + key + ".png";
                string dst = CommonDir + "ui_dragon_corner_" + key + ".png";
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(dst) == null && AssetDatabase.LoadAssetAtPath<Texture2D>(src) != null)
                {
                    AssetDatabase.CopyAsset(src, dst);
                }
                EnsureSprite(dst, Vector4.zero);
            }

            s_sprites = null;
            var skin = AssetDatabase.LoadAssetAtPath<UIKitSkinSO>(SkinAssetPath);
            if (skin == null)
            {
                if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
                skin = ScriptableObject.CreateInstance<UIKitSkinSO>();
                AssetDatabase.CreateAsset(skin, SkinAssetPath);
            }

            skin.Configure(
                ButtonSkin("btn_cta_red"),
                ButtonSkin("btn_confirm_jade"),
                ButtonSkin("btn_buy_amber"),
                ButtonSkin("btn_ad_violet"),
                ButtonSkin("btn_neutral_slate"),
                S("ui_panel_lacquer_bronze"),
                S("ui_header_lightbox_jade"),
                S("ui_header_lightbox_amber"),
                S("ui_header_lightbox_red"),
                S("ui_toggle_on"),
                S("ui_toggle_off"));
            skin.SetTab(S("ui_stage_ribbon"));
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();
        }

        private static UIKitSkinSO.ButtonSkin ButtonSkin(string key)
        {
            return new UIKitSkinSO.ButtonSkin { normal = S(key + "_normal"), pressed = S(key + "_pressed") };
        }

        private static void EnsureSprite(string path, Vector4 border)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning("[UIKitApplier] Missing sprite: " + path);
                return;
            }

            bool changed = importer.textureType != TextureImporterType.Sprite
                || importer.spriteImportMode != SpriteImportMode.Single
                || importer.spriteBorder != border
                || importer.mipmapEnabled
                || !importer.alphaIsTransparency;
            if (!changed) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        private static Sprite S(string name)
        {
            if (s_sprites == null) s_sprites = new Dictionary<string, Sprite>();
            if (!s_sprites.TryGetValue(name, out Sprite sprite) || sprite == null)
            {
                sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CommonDir + name + ".png");
                s_sprites[name] = sprite;
            }
            return sprite;
        }

        // ---------------------------------------------------------------- popups

        [MenuItem("NTGH/UI/UI Kit/2. Apply To Popups")]
        public static void ApplyToPopups()
        {
            foreach (var p in Popups)
            {
                ApplyToPrefab(p.path, p.tone);
            }
            AssetDatabase.SaveAssets();
        }

        public static void ApplyToPrefab(string path, PopupHeaderTone tone)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
            {
                Debug.LogWarning("[UIKitApplier] Missing prefab: " + path);
                return;
            }

            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                ApplyToRoot(root, tone);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>Skins everything under <paramref name="root"/>: HUD pills, buttons, panel frames, title, icons.</summary>
        public static void ApplyToRoot(GameObject root, PopupHeaderTone tone)
        {
            if (S("ui_panel_lacquer_bronze") == null)
            {
                Debug.LogError("[UIKitApplier] UI kit sprites are not imported. Run step 1 first.");
                return;
            }

            foreach (var v in root.GetComponentsInChildren<CurrencyDisplayView>(true)) SkinHudPill(v.gameObject, "btn_circle_plus_amber");
            foreach (var v in root.GetComponentsInChildren<HeartDisplayView>(true)) SkinHudPill(v.gameObject, "btn_circle_plus_jade");

            foreach (var style in root.GetComponentsInChildren<NeonButtonStyle>(true)) SkinStyledButton(style);
            foreach (var button in root.GetComponentsInChildren<Button>(true))
            {
                if (button.GetComponent<NeonButtonStyle>() == null) SkinPlainButton(button);
            }
            foreach (var toggle in root.GetComponentsInChildren<Toggle>(true)) SkinToggle(toggle);

            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                if (image.sprite == null || image.sprite.name != "ui_neon_panel_fill") continue;
                if (image.name == "PanelFill") SkinPanel(image, image.transform.parent as RectTransform);
                else if (image.name == "PanelRoot" || image.name == "Panel") SkinPanel(image, image.rectTransform);
            }

            SkinTitle(root, tone);
            SwapIcons(root);
            SwapSerializedSprites(root);
            TintLooseBorders(root);
        }

        // ---------------------------------------------------------------- buttons

        private static bool IsCloseButton(string name) => name.Contains("Close");
        private static bool IsPlusButton(string name) => name.Contains("BtnAdd") || name.Contains("Plus");

        /// <summary>"Ad" as its own word (BtnWatchAd, BtnAdRevive), "RV" suffix (rewarded video); not "BtnAdd".</summary>
        private static bool IsAdButton(string name)
        {
            if (name.EndsWith("RV") || name.Contains("Rewarded") || name.Contains("Ads")) return true;
            int i = name.IndexOf("Ad", System.StringComparison.Ordinal);
            while (i >= 0)
            {
                int next = i + 2;
                if (next >= name.Length || !char.IsLower(name[next])) return true;
                i = name.IndexOf("Ad", next, System.StringComparison.Ordinal);
            }
            return false;
        }

        private static NeonButtonPreset? PresetFromName(string name)
        {
            if (name.Contains("Tab")) return NeonButtonPreset.None;
            if (IsAdButton(name)) return NeonButtonPreset.AdViolet;
            if (name.Contains("BtnPlay") || name.Contains("BtnRetry") || name.Contains("BtnExitGame") || name.Contains("BtnStart")) return NeonButtonPreset.CtaRed;
            if (name.Contains("BtnBuy")) return NeonButtonPreset.BuyAmber;
            if (name.Contains("BtnCancel") || name.Contains("BtnHome") || name.Contains("BtnBack")) return NeonButtonPreset.NeutralSlate;
            if (name.Contains("BtnNext") || name.Contains("BtnConfirm") || name.Contains("BtnContinue")) return NeonButtonPreset.ConfirmJade;
            return null;
        }

        private static void SkinStyledButton(NeonButtonStyle style)
        {
            var so = new SerializedObject(style);
            var fill = so.FindProperty("m_fill").objectReferenceValue as Image;
            if (fill == null || fill.sprite == null) return;

            string fillName = fill.sprite.name;
            if (IsCloseButton(style.name))
            {
                // Concept: red round X with a bronze rim, whatever the old button looked like.
                so.FindProperty("m_preset").enumValueIndex = (int)NeonButtonPreset.None;
                SkinCircleButton(style, so, fill, "btn_circle_close");
                return;
            }
            if (IsPlusButton(style.name))
            {
                bool currency = style.GetComponentInParent<CurrencyDisplayView>(true) != null;
                so.FindProperty("m_preset").enumValueIndex = (int)NeonButtonPreset.None;
                SkinCircleButton(style, so, fill, currency ? "btn_circle_plus_amber" : "btn_circle_plus_jade");
                return;
            }
            if (fillName.StartsWith("btn_circle")) return;
            if (fillName == "ui_neon_circle_fill")
            {
                if (HasIcon(style.transform, "icon_neon_close", "icon_close")) SkinCircleButton(style, so, fill, "btn_circle_close");
                else if (HasIcon(style.transform, "icon_neon_plus", "icon_plus")) SkinCircleButton(style, so, fill, "btn_circle_plus_jade");
                return;
            }

            bool isPanelFill = fillName == "ui_neon_panel_fill" || fillName.StartsWith("btn_");
            if (!isPanelFill) return;

            NeonButtonPreset preset = PresetFromName(style.name)
                ?? UIKitSkinSO.GuessPreset(so.FindProperty("m_outerBorderColor").colorValue);
            if (preset == NeonButtonPreset.None) return;

            so.FindProperty("m_preset").enumValueIndex = (int)preset;
            so.ApplyModifiedPropertiesWithoutUndo();
            style.ApplyStyle();

            HideNeonBorders(style.transform, fill);
            RecolorContent(style.transform);
            EditorUtility.SetDirty(style);
        }

        private static void SkinCircleButton(NeonButtonStyle style, SerializedObject so, Image fill, string spriteName)
        {
            fill.sprite = S(spriteName);
            fill.type = Image.Type.Simple;
            fill.preserveAspect = true;
            so.FindProperty("m_fillColor").colorValue = Color.white;
            so.FindProperty("m_outerBorderColor").colorValue = Color.clear;
            so.FindProperty("m_innerBorderColor").colorValue = Color.clear;
            so.FindProperty("m_iconColor").colorValue = Color.clear;
            so.ApplyModifiedPropertiesWithoutUndo();
            style.ApplyStyle();

            // The kit sprite already has the ring and glyph.
            foreach (var image in style.GetComponentsInChildren<Image>(true))
            {
                if (image == fill) continue;
                if (image.transform.IsChildOf(style.transform)) image.gameObject.SetActive(false);
            }
            EditorUtility.SetDirty(fill);
        }

        private static void SkinPlainButton(Button button)
        {
            var image = button.GetComponent<Image>();
            if (image == null || image.sprite == null) return;

            if (image.sprite.name == "ui_neon_circle_fill" || IsCloseButton(button.name))
            {
                string sprite = IsCloseButton(button.name) || HasIcon(button.transform, "icon_neon_close", "icon_close") ? "btn_circle_close"
                    : HasIcon(button.transform, "icon_neon_plus", "icon_plus") ? "btn_circle_plus_jade" : null;
                if (sprite == null) return;
                image.sprite = S(sprite);
                image.type = Image.Type.Simple;
                image.preserveAspect = true;
                image.color = Color.white;
                for (int i = 0; i < button.transform.childCount; i++)
                {
                    var child = button.transform.GetChild(i);
                    if (child.GetComponent<Image>() != null) child.gameObject.SetActive(false);
                }
                EditorUtility.SetDirty(image);
                return;
            }

            bool isPanelFill = image.sprite.name == "ui_neon_panel_fill";
            bool isKitButton = image.sprite.name.StartsWith("btn_") && !image.sprite.name.StartsWith("btn_circle");
            if (!isPanelFill && !isKitButton) return;
            // Cards and list rows can be Buttons too; only real buttons get a kit sprite.
            if (!button.name.StartsWith("Btn") && !button.name.Contains("Button")) return;

            NeonButtonPreset? namedPreset = PresetFromName(button.name);
            if (isKitButton && !namedPreset.HasValue) return;

            Color accent = Color.gray;
            var border = FindChildImage(button.transform, "ui_neon_border_outer");
            if (border != null) accent = border.color;
            NeonButtonPreset preset = namedPreset ?? UIKitSkinSO.GuessPreset(accent);
            if (preset == NeonButtonPreset.None) return;
            if (!UIKitSkinSO.ApplyButtonSkin(image, preset)) return;

            HideNeonBorders(button.transform, image);
            RecolorContent(button.transform);
            EditorUtility.SetDirty(image);
        }

        private static void HideNeonBorders(Transform buttonRoot, Image keep)
        {
            foreach (var image in buttonRoot.GetComponentsInChildren<Image>(true))
            {
                if (image == keep || image.sprite == null) continue;
                string n = image.sprite.name;
                if (n == "ui_neon_border_outer" || n == "ui_neon_border_inner") image.enabled = false;
            }
        }

        /// <summary>Text and glyphs on a colored kit button read best in cream.</summary>
        private static void RecolorContent(Transform buttonRoot)
        {
            foreach (var text in buttonRoot.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                text.color = Cream;
                EditorUtility.SetDirty(text);
            }
            foreach (var image in buttonRoot.GetComponentsInChildren<Image>(true))
            {
                if (image.sprite == null) continue;
                string n = image.sprite.name;
                if (!n.StartsWith("icon_")) continue;
                image.color = UntintedIcons.Contains(n) || IconSwaps.ContainsKey(n) && UntintedIcons.Contains(IconSwaps[n]) ? Color.white : Cream;
                EditorUtility.SetDirty(image);
            }
        }

        private static void SkinToggle(Toggle toggle)
        {
            var track = toggle.GetComponent<Image>();
            if (track == null || track.sprite == null || track.sprite.name != "ui_neon_panel_fill") return;

            track.sprite = S(toggle.isOn ? "ui_toggle_on" : "ui_toggle_off");
            track.type = Image.Type.Simple;
            track.color = Color.white;
            foreach (var image in toggle.GetComponentsInChildren<Image>(true))
            {
                if (image == track || image.sprite == null) continue;
                if (image.sprite.name == "ui_neon_border_inner" || image.sprite.name == "ui_neon_border_outer") image.gameObject.SetActive(false);
                else if (image.sprite.name == "ui_neon_circle_fill")
                {
                    image.sprite = S("ui_toggle_knob");
                    image.color = Color.white;
                    image.preserveAspect = true;
                }
            }
            EditorUtility.SetDirty(track);
        }

        // ---------------------------------------------------------------- HUD pills

        private static void SkinHudPill(GameObject pill, string plusSprite)
        {
            // HeartDisplay keeps the fill on its root; CurrencyDisplay has a Fill child.
            Image fill = pill.GetComponent<Image>();
            if (fill == null || fill.sprite == null || fill.sprite.name != "ui_neon_panel_fill")
            {
                fill = FindChildImage(pill.transform, "ui_neon_panel_fill");
            }
            if (fill != null)
            {
                fill.sprite = S("ui_hud_pill");
                fill.type = Image.Type.Sliced;
                fill.color = Color.white;
                EditorUtility.SetDirty(fill);
            }

            for (int i = 0; i < pill.transform.childCount; i++)
            {
                var child = pill.transform.GetChild(i);
                var image = child.GetComponent<Image>();
                if (image == null || image.sprite == null) continue;
                string n = image.sprite.name;
                if (n == "ui_neon_border_outer" || n == "ui_neon_border_inner")
                {
                    child.gameObject.SetActive(false);
                }
                else if (n == "ui_neon_circle_fill" && child.GetComponent<Button>() == null && child.GetComponent<NeonButtonStyle>() == null)
                {
                    // HeartDisplay's PlusBadge: plain image with a ring and a plus glyph.
                    image.sprite = S(plusSprite);
                    image.color = Color.white;
                    image.preserveAspect = true;
                    for (int c = 0; c < child.childCount; c++) child.GetChild(c).gameObject.SetActive(false);
                    EditorUtility.SetDirty(image);
                }
            }

            foreach (var style in pill.GetComponentsInChildren<NeonButtonStyle>(true))
            {
                var so = new SerializedObject(style);
                var styleFill = so.FindProperty("m_fill").objectReferenceValue as Image;
                if (styleFill != null)
                {
                    so.FindProperty("m_preset").enumValueIndex = (int)NeonButtonPreset.None;
                    SkinCircleButton(style, so, styleFill, plusSprite);
                }
            }
        }

        // ---------------------------------------------------------------- panel frame

        private static void SkinPanel(Image fill, RectTransform host)
        {
            if (host == null) return;

            fill.sprite = S("ui_panel_lacquer_bronze");
            fill.type = Image.Type.Sliced;
            fill.color = Color.white;
            EditorUtility.SetDirty(fill);

            // The old outer/inner neon borders sit next to PanelFill or under PanelRoot, stretched over the panel.
            int lastFrameIndex = fill.transform.parent == host ? fill.transform.GetSiblingIndex() : -1;
            for (int i = 0; i < host.childCount; i++)
            {
                var child = host.GetChild(i);
                var image = child.GetComponent<Image>();
                if (image == null || image.sprite == null) continue;
                string n = image.sprite.name;
                if ((n == "ui_neon_border_outer" || n == "ui_neon_border_inner") && IsStretched(child as RectTransform))
                {
                    child.gameObject.SetActive(false);
                    lastFrameIndex = Mathf.Max(lastFrameIndex, i);
                }
            }

            // Concept 5.3: 78x112 on a 720 canvas, sticking out ~13 px past the frame.
            // Above the frame, below the content and the close button.
            EnsureCorners(host, lastFrameIndex + 1, new Vector2(78f, 112f), 13f);

            // The close button sits in the top-right corner: draw it over the dragon.
            for (int i = host.childCount - 1; i >= 0; i--)
            {
                var child = host.GetChild(i);
                if (IsCloseButton(child.name) && child.GetComponent<Button>() != null) child.SetAsLastSibling();
            }
        }

        /// <summary>Adds (or refreshes) the 4 bronze dragon corners on a frame.</summary>
        private static RectTransform EnsureCorners(RectTransform host, int siblingIndex, Vector2 size, float overhang)
        {
            var corners = host.Find(CornersName) as RectTransform;
            if (corners == null)
            {
                var go = new GameObject(CornersName, typeof(RectTransform), typeof(LayoutElement));
                corners = go.GetComponent<RectTransform>();
                corners.SetParent(host, false);
                go.GetComponent<LayoutElement>().ignoreLayout = true;
            }
            corners.anchorMin = Vector2.zero;
            corners.anchorMax = Vector2.one;
            corners.offsetMin = Vector2.zero;
            corners.offsetMax = Vector2.zero;
            corners.pivot = new Vector2(0.5f, 0.5f);
            corners.SetSiblingIndex(Mathf.Clamp(siblingIndex, 0, host.childCount - 1));

            PlaceCorner(corners, "tl", new Vector2(0f, 1f), new Vector2(-overhang, overhang), size);
            PlaceCorner(corners, "tr", new Vector2(1f, 1f), new Vector2(overhang, overhang), size);
            PlaceCorner(corners, "bl", new Vector2(0f, 0f), new Vector2(-overhang, -overhang), size);
            PlaceCorner(corners, "br", new Vector2(1f, 0f), new Vector2(overhang, -overhang), size);
            return corners;
        }

        private static void PlaceCorner(RectTransform parent, string key, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            string name = "Corner_" + key.ToUpperInvariant();
            var rt = parent.Find(name) as RectTransform;
            if (rt == null)
            {
                var go = new GameObject(name, typeof(RectTransform), typeof(Image));
                rt = go.GetComponent<RectTransform>();
                rt.SetParent(parent, false);
            }
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = offset;
            rt.sizeDelta = size;
            var image = rt.GetComponent<Image>();
            image.sprite = S("ui_dragon_corner_" + key);
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.color = Color.white;
        }

        // ---------------------------------------------------------------- title lightbox

        private static void SkinTitle(GameObject root, PopupHeaderTone tone)
        {
            TextMeshProUGUI title = null;
            foreach (var text in root.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (text.name == "TitleText" || text.name == "TxtTitle")
                {
                    title = text;
                    break;
                }
            }
            if (title == null) return;

            var parent = title.transform.parent as RectTransform;
            var header = parent.Find(HeaderName) as RectTransform;
            if (header == null)
            {
                var go = new GameObject(HeaderName, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                header = go.GetComponent<RectTransform>();
                header.SetParent(parent, false);
                go.GetComponent<LayoutElement>().ignoreLayout = true;
            }
            // Keep the box right behind the title (it may already be there from an earlier run).
            if (header.GetSiblingIndex() > title.transform.GetSiblingIndex())
            {
                header.SetSiblingIndex(title.transform.GetSiblingIndex());
            }

            // Same horizontal rect as the title, 96 px tall and centered on it vertically.
            var t = title.rectTransform;
            float midY = (t.anchorMin.y + t.anchorMax.y) * 0.5f;
            header.anchorMin = new Vector2(t.anchorMin.x, midY);
            header.anchorMax = new Vector2(t.anchorMax.x, midY);
            header.pivot = new Vector2(t.pivot.x, 0.5f);
            header.anchoredPosition = new Vector2(t.anchoredPosition.x, ((t.offsetMin + t.offsetMax) * 0.5f).y);
            header.sizeDelta = new Vector2(t.sizeDelta.x, 96f);

            var image = header.GetComponent<Image>();
            image.sprite = UIKitSkin().GetHeader(tone);
            image.type = Image.Type.Sliced;
            image.color = Color.white;
            image.raycastTarget = false;

            title.color = Cream;
            title.alignment = TextAlignmentOptions.Center;
            // Keep the text inside the lightbox's 64 px side borders.
            title.margin = new Vector4(48f, 0f, 48f, 0f);
            title.enableAutoSizing = true;
            title.fontSizeMin = 24f;
            title.fontSizeMax = Mathf.Max(title.fontSizeMax, 40f);
            EditorUtility.SetDirty(title);
        }

        private static UIKitSkinSO UIKitSkin()
        {
            var skin = AssetDatabase.LoadAssetAtPath<UIKitSkinSO>(SkinAssetPath);
            if (skin == null) SetupImportsAndSkin();
            return AssetDatabase.LoadAssetAtPath<UIKitSkinSO>(SkinAssetPath);
        }

        // ---------------------------------------------------------------- icons and leftovers

        private static void SwapIcons(GameObject root)
        {
            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                if (image.sprite == null || !IconSwaps.TryGetValue(image.sprite.name, out string kitName)) continue;
                var kit = S(kitName);
                if (kit == null) continue;
                image.sprite = kit;
                image.preserveAspect = true;
                if (UntintedIcons.Contains(kitName)) image.color = new Color(1f, 1f, 1f, image.color.a);
                EditorUtility.SetDirty(image);
            }
        }

        /// <summary>Sprite fields on scripts (e.g. CustomizeItemCardView.m_spriteDollar) follow the icon swaps.</summary>
        private static void SwapSerializedSprites(GameObject root)
        {
            foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null || behaviour is Graphic) continue;
                var so = new SerializedObject(behaviour);
                var it = so.GetIterator();
                bool changed = false;
                while (it.NextVisible(true))
                {
                    if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                    if (!(it.objectReferenceValue is Sprite sprite)) continue;
                    if (!IconSwaps.TryGetValue(sprite.name, out string kitName)) continue;
                    var kit = S(kitName);
                    if (kit == null) continue;
                    it.objectReferenceValue = kit;
                    changed = true;
                }
                if (changed) so.ApplyModifiedPropertiesWithoutUndo();
            }

            foreach (var style in root.GetComponentsInChildren<NeonButtonStyle>(true))
            {
                // Kit badge dot is already red.
                var so = new SerializedObject(style);
                var badge = so.FindProperty("m_badgeDot").objectReferenceValue as Image;
                if (badge != null && badge.sprite == S("icon_badge_dot"))
                {
                    so.FindProperty("m_badgeColor").colorValue = Color.white;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    style.ApplyStyle();
                }
            }
        }

        /// <summary>Neon borders left on content boxes turn antique bronze (alpha kept).</summary>
        private static void TintLooseBorders(GameObject root)
        {
            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                if (image.sprite == null || !image.enabled) continue;
                string n = image.sprite.name;
                if (n != "ui_neon_border_outer" && n != "ui_neon_border_inner") continue;
                if (image.GetComponentInParent<NeonButtonStyle>(true) != null) continue;
                if (image.GetComponentInParent<Button>(true) != null) continue;
                image.color = new Color(Bronze.r, Bronze.g, Bronze.b, image.color.a);
                EditorUtility.SetDirty(image);
            }
        }

        private static bool HasIcon(Transform root, params string[] names)
        {
            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                if (image.sprite == null) continue;
                foreach (var n in names) if (image.sprite.name == n) return true;
            }
            return false;
        }

        private static Image FindChildImage(Transform parent, string spriteName)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                var image = parent.GetChild(i).GetComponent<Image>();
                if (image != null && image.sprite != null && image.sprite.name == spriteName) return image;
            }
            return null;
        }

        private static bool IsStretched(RectTransform rt)
        {
            return rt != null && rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one;
        }

        // ---------------------------------------------------------------- Home

        private static readonly (string button, string icon)[] LeftColumn =
        {
            ("BtnSettings", "icon_feat_settings"),
            ("BtnEvent", "icon_feat_event"),
            ("BtnCollection", "icon_feat_collection"),
        };

        private static readonly (string button, string icon)[] RightColumn =
        {
            ("BtnTeammates", "icon_feat_squad"),
            ("BtnOutfit", "icon_feat_outfit"),
            ("BtnWeapon", "icon_feat_weapon"),
        };

        /// <summary>
        /// Concept 3.1: 2 columns of 3 icon-only buttons (124x124) in the top half, NHÀ CỬA as a 120x120
        /// icon square on the bottom left, CHƠI fixed at the bottom center with the stage ribbon above it.
        /// </summary>
        [MenuItem("NTGH/UI/UI Kit/3. Apply To Home Scene")]
        public static void ApplyToHomeScene()
        {
            const string scenePath = "Assets/Project/Scenes/Home/Home.unity";
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != scenePath) scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var controller = Object.FindAnyObjectByType<HomeController>(FindObjectsInactive.Include);
            if (controller == null)
            {
                Debug.LogError("[UIKitApplier] HomeController not found in Home.unity");
                return;
            }

            var hud = FindDeep(controller.transform, "HomeHUD") as RectTransform;
            var left = FindDeep(controller.transform, "LeftMenuGroup") as RectTransform;
            if (hud == null || left == null)
            {
                Debug.LogError("[UIKitApplier] HomeHUD / LeftMenuGroup not found");
                return;
            }

            var right = hud.Find("RightMenuGroup") as RectTransform ?? CreateColumn(hud, left, "RightMenuGroup");
            SetupColumn(left, new Vector2(0f, 1f), new Vector2(18f, -142f), TextAnchor.UpperLeft);
            SetupColumn(right, new Vector2(1f, 1f), new Vector2(-18f, -142f), TextAnchor.UpperRight);

            for (int i = 0; i < LeftColumn.Length; i++) SkinFeatureButton(controller.transform, left, i, LeftColumn[i].button, LeftColumn[i].icon, 124f, 94f);
            for (int i = 0; i < RightColumn.Length; i++) SkinFeatureButton(controller.transform, right, i, RightColumn[i].button, RightColumn[i].icon, 124f, 94f);

            var house = FindDeep(controller.transform, "BtnHouse") as RectTransform;
            if (house != null)
            {
                SkinFeatureButton(controller.transform, null, -1, "BtnHouse", "icon_feat_house", 120f, 92f);
                house.anchorMin = house.anchorMax = new Vector2(0f, 0f);
                house.pivot = new Vector2(0.5f, 0.5f);
                house.anchoredPosition = new Vector2(20f + 60f, 225f);
            }

            var play = FindDeep(controller.transform, "BtnPlay") as RectTransform;
            if (play != null) SkinPlayButton(controller, hud, play);

            ApplyToRoot(hud.gameObject, PopupHeaderTone.Jade);

            // The Home canvas raycaster was saved disabled (9482d93), which made every Home button dead.
            var raycaster = controller.GetComponentInChildren<GraphicRaycaster>(true);
            if (raycaster != null) raycaster.enabled = true;

            RecordPrefabOverrides(controller.transform);
            EditorUtility.SetDirty(controller);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        // ---------------------------------------------------------------- battle HUD (Game.unity)

        private const string GameScenePath = "Assets/Project/Scenes/Game.unity";
        private static readonly Color Lacquer = new Color(0.078f, 0.102f, 0.129f, 1f); // #141A21

        [MenuItem("NTGH/UI/UI Kit/4. Apply To Game HUD")]
        public static void ApplyToGameScene()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != GameScenePath) scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

            var gc = Object.FindAnyObjectByType<GameController>(FindObjectsInactive.Include);
            var canvas = gc != null ? gc.transform.Find("Canvas") as RectTransform : null;
            if (canvas == null)
            {
                Debug.LogError("[UIKitApplier] GameController/Canvas not found in Game.unity");
                return;
            }

            ApplyToGameHud(canvas);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        /// <summary>
        /// Lacquer + bronze battle HUD: bronze settings square, lacquer character panels with a red (enemy) /
        /// jade (player) level badge instead of neon outlines, bronze board rim with the Battle dragon corners.
        /// Called by GameUILayoutBuilder too, so re-running the layout keeps the skin.
        /// </summary>
        public static void ApplyToGameHud(RectTransform canvas)
        {
            // Top bar: settings becomes the same bronze icon square as Home, as tall as the HUD pills.
            var settings = canvas.Find("BtnSettings") as RectTransform;
            if (settings != null)
            {
                // Pass the visible button itself: the hidden legacy Header holds another BtnSettings.
                SkinFeatureButton(settings, null, -1, "icon_feat_settings", 74f, 56f);
                settings.anchoredPosition = new Vector2(-24f, -24f);
            }
            var heart = canvas.Find("HeartDisplay") as RectTransform;
            if (heart != null) heart.anchoredPosition = new Vector2(-112f, heart.anchoredPosition.y);

            var debug = canvas.Find("BtnDebug");
            if (debug != null)
            {
                var image = debug.GetComponent<Image>();
                if (image != null) SetSliced(image, "btn_neutral_slate_normal", Color.white, 2f);
                HideChildrenWithSprite(debug, "ui_neon_border_outer", "ui_neon_border_inner");
                foreach (var text in debug.GetComponentsInChildren<TextMeshProUGUI>(true)) text.color = Cream;
            }

            var body = canvas.Find("Body");
            if (body != null)
            {
                SkinCharacterPanel(body.Find("EnemyPanel"), "btn_cta_red_normal");
                SkinCharacterPanel(body.Find("PlayerPanel"), "btn_confirm_jade_normal");
                SkinBoardFrame(body.Find("BoardFrame") as RectTransform);
            }

            // Booster toast / targeting banner: dark plate with a thin bronze rim.
            var footer = canvas.Find("Footer");
            if (footer != null)
            {
                foreach (var name in new[] { "BoosterToast", "BoosterTargetingBanner" })
                {
                    var plate = footer.Find(name);
                    var image = plate != null ? plate.GetComponent<Image>() : null;
                    if (image == null) continue;
                    SetSliced(image, "ui_stage_ribbon", Color.white, 1f);
                    HideChildrenWithSprite(plate, "ui_neon_border_outer", "ui_neon_border_inner");
                }
            }

            RecordPrefabOverrides(canvas);
        }

        private static void SkinCharacterPanel(Transform panel, string badgeSprite)
        {
            if (panel == null) return;

            var image = panel.GetComponent<Image>();
            if (image != null) SetSliced(image, "ui_panel_lacquer_bronze", Color.white, 1f);
            // Side color now lives in the level badge and the HP bar, not in a neon outline.
            HideChildrenWithSprite(panel, "ui_neon_border_outer", "ui_neon_border_inner");

            var avatarFrame = panel.Find("AvatarFrame");
            if (avatarFrame != null)
            {
                var frameImage = avatarFrame.GetComponent<Image>();
                if (frameImage != null) frameImage.color = Lacquer;
                TintBorders(avatarFrame, Bronze);
            }

            var badge = FindDeep(panel, "LevelBadge");
            if (badge != null)
            {
                var badgeImage = badge.GetComponent<Image>();
                if (badgeImage != null) SetSliced(badgeImage, badgeSprite, Color.white, 2.5f);
                HideChildrenWithSprite(badge, "ui_neon_label_border", "ui_neon_border_outer");
                foreach (var text in badge.GetComponentsInChildren<TextMeshProUGUI>(true)) text.color = Cream;
            }

            foreach (var name in new[] { "TxtName", "TxtMPLabel" })
            {
                var text = FindDeep(panel, name)?.GetComponent<TextMeshProUGUI>();
                if (text != null) text.color = Cream;
            }
        }

        private static void SkinBoardFrame(RectTransform board)
        {
            if (board == null) return;

            var image = board.GetComponent<Image>();
            if (image != null) image.color = new Color(Lacquer.r, Lacquer.g, Lacquer.b, 0.9f);

            var outer = board.Find("BorderOuter")?.GetComponent<Image>();
            if (outer != null) outer.color = Bronze;
            var inner = board.Find("BorderInner");
            if (inner != null) inner.gameObject.SetActive(false);

            // board_frame_7x5 look: dragon corners over the board corners, smaller than on popups.
            var corners = EnsureCorners(board, board.childCount, new Vector2(56f, 80f), 10f);
            corners.SetAsLastSibling();
        }

        private static void SetSliced(Image image, string spriteName, Color color, float pixelsPerUnitMultiplier)
        {
            var sprite = S(spriteName);
            if (sprite == null) return;
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.pixelsPerUnitMultiplier = pixelsPerUnitMultiplier;
            EditorUtility.SetDirty(image);
        }

        private static void HideChildrenWithSprite(Transform root, params string[] spriteNames)
        {
            for (int i = 0; i < root.childCount; i++)
            {
                var child = root.GetChild(i);
                var image = child.GetComponent<Image>();
                if (image == null || image.sprite == null) continue;
                if (System.Array.IndexOf(spriteNames, image.sprite.name) >= 0) child.gameObject.SetActive(false);
            }
        }

        private static void TintBorders(Transform root, Color color)
        {
            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                if (image.sprite != null && image.sprite.name == "ui_neon_border_outer") image.color = color;
            }
        }

        /// <summary>
        /// Direct field writes on prefab instances (BtnSettings, BtnHouse, ...) are not saved
        /// unless recorded as overrides, so record every component under the root.
        /// </summary>
        private static void RecordPrefabOverrides(Transform root)
        {
            foreach (var component in root.GetComponentsInChildren<Component>(true))
            {
                if (component == null) continue;
                if (PrefabUtility.IsPartOfPrefabInstance(component))
                {
                    PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                    // SetActive is a GameObject property, so record the object too.
                    if (component is Transform) PrefabUtility.RecordPrefabInstancePropertyModifications(component.gameObject);
                }
                EditorUtility.SetDirty(component);
            }
        }

        private static RectTransform CreateColumn(RectTransform hud, RectTransform template, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(hud, false);
            rt.SetSiblingIndex(template.GetSiblingIndex() + 1);
            var fitter = go.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return rt;
        }

        private static void SetupColumn(RectTransform column, Vector2 corner, Vector2 position, TextAnchor alignment)
        {
            column.anchorMin = column.anchorMax = corner;
            column.pivot = corner;
            column.anchoredPosition = position;
            var layout = column.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 18f;
            layout.childAlignment = alignment;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            layout.padding = new RectOffset(0, 0, 0, 0);
            EditorUtility.SetDirty(layout);
        }

        private static void SkinFeatureButton(Transform searchRoot, RectTransform column, int index, string buttonName, string iconName, float size, float iconSize)
        {
            var button = FindDeep(searchRoot, buttonName) as RectTransform;
            if (button == null)
            {
                Debug.LogWarning("[UIKitApplier] Home button not found: " + buttonName);
                return;
            }
            SkinFeatureButton(button, column, index, iconName, size, iconSize);
        }

        private static void SkinFeatureButton(RectTransform button, RectTransform column, int index, string iconName, float size, float iconSize)
        {

            if (column != null)
            {
                button.SetParent(column, false);
                button.SetSiblingIndex(index);
            }
            button.sizeDelta = new Vector2(size, size);

            var style = button.GetComponent<NeonButtonStyle>();
            var so = style != null ? new SerializedObject(style) : null;
            var fill = so != null ? so.FindProperty("m_fill").objectReferenceValue as Image : button.Find("Fill")?.GetComponent<Image>();
            if (fill != null)
            {
                fill.sprite = S("ui_feature_frame_bronze");
                fill.type = Image.Type.Sliced;
                fill.color = Color.white;
            }

            // Icon only, no label (concept decision 2).
            Image icon = null;
            var iconTf = button.Find("Icon");
            if (iconTf == null)
            {
                var go = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                iconTf = go.transform;
                iconTf.SetParent(button, false);
            }
            icon = iconTf.GetComponent<Image>();
            icon.enabled = true;
            iconTf.gameObject.SetActive(true);
            var iconRt = (RectTransform)iconTf;
            iconRt.anchorMin = Vector2.zero;
            iconRt.anchorMax = Vector2.one;
            iconRt.offsetMin = Vector2.zero;
            iconRt.offsetMax = Vector2.zero;
            iconRt.sizeDelta = new Vector2(iconSize - size, iconSize - size);
            icon.sprite = S(iconName);
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            icon.color = Color.white;

            for (int i = 0; i < button.childCount; i++)
            {
                var child = button.GetChild(i);
                if (child == iconTf || child.name == "BadgeDot" || (fill != null && child == fill.transform)) continue;
                child.gameObject.SetActive(false);
            }

            var badge = button.Find("BadgeDot") as RectTransform;
            if (badge != null)
            {
                badge.anchoredPosition = new Vector2(-8f, -8f);
                badge.sizeDelta = new Vector2(30f, 30f);
                badge.SetAsLastSibling();
            }

            if (so != null)
            {
                so.FindProperty("m_preset").enumValueIndex = (int)NeonButtonPreset.None;
                so.FindProperty("m_icon").objectReferenceValue = icon;
                so.FindProperty("m_fillColor").colorValue = Color.white;
                so.FindProperty("m_outerBorderColor").colorValue = Color.clear;
                so.FindProperty("m_innerBorderColor").colorValue = Color.clear;
                so.FindProperty("m_iconColor").colorValue = Color.white;
                so.FindProperty("m_neonGlowBoost").floatValue = 0f;
                so.FindProperty("m_fillGlowBoost").floatValue = 0f;
                so.ApplyModifiedPropertiesWithoutUndo();
                style.ApplyStyle();
                EditorUtility.SetDirty(style);
            }
        }

        private static void SkinPlayButton(HomeController controller, RectTransform hud, RectTransform play)
        {
            play.anchorMin = play.anchorMax = new Vector2(0.5f, 0f);
            play.pivot = new Vector2(0.5f, 0.5f);
            play.anchoredPosition = new Vector2(0f, 225f);
            play.sizeDelta = new Vector2(392f, 112f);

            var style = play.GetComponent<NeonButtonStyle>();
            if (style != null)
            {
                var so = new SerializedObject(style);
                so.FindProperty("m_preset").enumValueIndex = (int)NeonButtonPreset.CtaRed;
                so.ApplyModifiedPropertiesWithoutUndo();
                style.ApplyStyle();
                var fill = so.FindProperty("m_fill").objectReferenceValue as Image;
                HideNeonBorders(play, fill);
            }

            var label = play.Find("Label")?.GetComponent<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = "CHƠI";
                label.color = Cream;
                label.enableAutoSizing = true;
                label.fontSizeMin = 28f;
                label.fontSizeMax = 52f;
                label.fontStyle = FontStyles.Bold;
                label.transform.SetAsLastSibling();
            }

            // 4 small bronze corners; ui_corner_mini is the top-left one, mirrored for the others.
            for (int i = 0; i < CornerKeys.Length; i++)
            {
                string key = CornerKeys[i];
                string name = "MiniCorner_" + key.ToUpperInvariant();
                var rt = play.Find(name) as RectTransform;
                if (rt == null)
                {
                    rt = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                    rt.SetParent(play, false);
                }
                bool rightSide = key[1] == 'r';
                bool bottom = key[0] == 'b';
                var anchor = new Vector2(rightSide ? 1f : 0f, bottom ? 0f : 1f);
                rt.anchorMin = rt.anchorMax = anchor;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(rightSide ? -10f : 10f, bottom ? 10f : -10f);
                rt.sizeDelta = new Vector2(26f, 26f);
                rt.localScale = new Vector3(rightSide ? -1f : 1f, bottom ? -1f : 1f, 1f);
                var image = rt.GetComponent<Image>();
                image.sprite = S("ui_corner_mini");
                image.raycastTarget = false;
                image.preserveAspect = true;
                if (label != null) rt.SetSiblingIndex(label.transform.GetSiblingIndex());
            }

            // Stage ribbon right above CHƠI (concept decision 3).
            var ribbon = hud.Find("StageRibbon") as RectTransform;
            if (ribbon == null)
            {
                ribbon = new GameObject("StageRibbon", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                ribbon.SetParent(hud, false);
            }
            ribbon.SetSiblingIndex(play.GetSiblingIndex());
            ribbon.anchorMin = ribbon.anchorMax = new Vector2(0.5f, 0f);
            ribbon.pivot = new Vector2(0.5f, 0.5f);
            ribbon.anchoredPosition = new Vector2(0f, 225f + 56f + 30f);
            ribbon.sizeDelta = new Vector2(440f, 50f);
            var ribbonImage = ribbon.GetComponent<Image>();
            ribbonImage.sprite = S("ui_stage_ribbon");
            ribbonImage.type = Image.Type.Sliced;
            ribbonImage.raycastTarget = false;
            ribbonImage.color = Color.white;

            var textTf = ribbon.Find("Text");
            if (textTf == null)
            {
                textTf = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI)).transform;
                textTf.SetParent(ribbon, false);
            }
            var textRt = (RectTransform)textTf;
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(28f, 4f);
            textRt.offsetMax = new Vector2(-28f, -4f);
            var text = textTf.GetComponent<TextMeshProUGUI>();
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (font != null) text.font = font;
            text.text = "MÀN 1";
            text.alignment = TextAlignmentOptions.Center;
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = 24f;
            text.fontStyle = FontStyles.Bold;
            text.color = Cream;
            text.raycastTarget = false;

            var controllerSo = new SerializedObject(controller);
            controllerSo.FindProperty("m_stageRibbonText").objectReferenceValue = text;
            controllerSo.FindProperty("m_playButton").objectReferenceValue = play;
            controllerSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform FindDeep(Transform parent, string name)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (child.name == name) return child;
                var found = FindDeep(child, name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
