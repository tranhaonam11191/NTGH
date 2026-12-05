using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>An extra button a result popup can show under its main button (e.g. free battle ĐỔI ĐỘI HÌNH).</summary>
    public readonly struct PopupExtraAction
    {
        public readonly string Label;
        public readonly NeonButtonPreset Preset;
        public readonly Action OnClick;

        public PopupExtraAction(string label, NeonButtonPreset preset, Action onClick)
        {
            Label = label;
            Preset = preset;
            OnClick = onClick;
        }
    }

    /// <summary>
    /// Builds a row of extra buttons under a popup's main button by cloning it, so the popup prefabs
    /// (and their builders) stay untouched. The row sits one button height below the main button's row
    /// and the popup panel grows by the same amount.
    /// </summary>
    public static class PopupExtraActionRow
    {
        public const float RowSpacing = 18f;
        const string RowName = "ExtraActionRow";

        /// <summary>Removes a row built earlier (popups are reused with useExistingScreen).</summary>
        public static void Clear(Button template, ref float grownHeight)
        {
            if (template == null) return;
            var buttonRow = template.transform.parent as RectTransform;
            var container = buttonRow != null ? buttonRow.parent as RectTransform : null;
            if (container == null) return;

            var row = container.Find(RowName);
            if (grownHeight > 0f)
            {
                GrowDownward(container, -grownHeight, row);
                grownHeight = 0f;
            }
            if (row != null) UnityEngine.Object.Destroy(row.gameObject);
        }

        /// <summary>
        /// Clones <paramref name="template"/> once per action into a new row. Each click runs
        /// <paramref name="onActionClicked"/> with that action (the popup closes itself, then invokes it).
        /// Returns the height the popup grew by.
        /// </summary>
        public static float Build(Button template, IList<PopupExtraAction> actions, Action<PopupExtraAction> onActionClicked)
        {
            if (template == null || actions == null || actions.Count == 0) return 0f;
            var buttonRow = template.transform.parent as RectTransform;
            var container = buttonRow != null ? buttonRow.parent as RectTransform : null;
            if (container == null) return 0f;

            var templateRect = (RectTransform)template.transform;
            float buttonHeight = templateRect.rect.height > 0f ? templateRect.rect.height : 96f;
            float grow = buttonHeight + RowSpacing;

            var rowGo = new GameObject(RowName, typeof(RectTransform));
            var row = (RectTransform)rowGo.transform;
            row.SetParent(container, false);
            row.SetSiblingIndex(buttonRow.GetSiblingIndex() + 1);
            row.anchorMin = buttonRow.anchorMin;
            row.anchorMax = buttonRow.anchorMax;
            row.pivot = buttonRow.pivot;
            row.sizeDelta = new Vector2(buttonRow.sizeDelta.x, buttonHeight);

            // Grow the panel downward only (the title above it stays clear) and keep every existing child
            // where it was on screen; the new row then sits one step below the main row.
            GrowDownward(container, grow, row);
            row.anchoredPosition = buttonRow.anchoredPosition - new Vector2(0f, grow);

            var layout = rowGo.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = RowSpacing;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            for (int i = 0; i < actions.Count; i++)
            {
                var action = actions[i];
                var clone = UnityEngine.Object.Instantiate(template.gameObject, row);
                clone.name = "Btn_" + i;
                clone.SetActive(true);

                var element = clone.GetComponent<LayoutElement>() ?? clone.AddComponent<LayoutElement>();
                element.ignoreLayout = false;
                element.flexibleWidth = 1f;
                element.preferredHeight = buttonHeight;

                var style = clone.GetComponent<NeonButtonStyle>();
                if (style != null)
                {
                    style.SetPreset(action.Preset);
                    style.SetLabel(action.Label);
                }
                else
                {
                    var label = clone.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (label != null) label.text = action.Label;
                }

                var button = clone.GetComponent<Button>();
                button.onClick = new Button.ButtonClickedEvent();
                button.interactable = true;
                button.onClick.AddListener(() => onActionClicked?.Invoke(action));
            }

            return grow;
        }

        /// <summary>
        /// Moves the bottom edge of <paramref name="panel"/> down by <paramref name="delta"/> (negative shrinks)
        /// while its top edge stays put. Children with a fixed vertical anchor are moved back so they keep
        /// their place on screen; vertically stretched children (frames, corners) follow the new size.
        /// </summary>
        static void GrowDownward(RectTransform panel, float delta, Transform skip)
        {
            if (panel == null || Mathf.Approximately(delta, 0f)) return;
            panel.sizeDelta += new Vector2(0f, delta);
            panel.anchoredPosition -= new Vector2(0f, delta * (1f - panel.pivot.y));

            foreach (Transform child in panel)
            {
                if (child == skip || !(child is RectTransform rect)) continue;
                if (!Mathf.Approximately(rect.anchorMin.y, rect.anchorMax.y)) continue;
                // The anchor point at height a moved down by delta * (1 - a).
                rect.anchoredPosition += new Vector2(0f, delta * (1f - rect.anchorMin.y));
            }
        }
    }
}
