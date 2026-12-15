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

    /// <summary>A text line with a bar under it on a result popup (e.g. free battle EXP).</summary>
    public class PopupProgress
    {
        public readonly string Text;
        public readonly float Fill;

        public PopupProgress(string text, float fill)
        {
            Text = text;
            Fill = fill;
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
        const string ProgressName = "ExtraProgress";
        const float ProgressHeight = 56f;

        /// <summary>Removes a row built earlier (popups are reused with useExistingScreen).</summary>
        public static void Clear(Button template, ref float grownHeight)
        {
            if (template == null) return;
            var buttonRow = template.transform.parent as RectTransform;
            var container = buttonRow != null ? buttonRow.parent as RectTransform : null;
            if (container == null) return;

            var row = container.Find(RowName);
            var progress = container.Find(ProgressName);
            if (progress != null)
            {
                // Destroy is deferred: unparent so the shrink below and the next Build do not see it.
                progress.SetParent(null, false);
                UnityEngine.Object.Destroy(progress.gameObject);
            }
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
        /// An optional <paramref name="progress"/> bar goes between the main button and the new row.
        /// Returns the height the popup grew by.
        /// </summary>
        public static float Build(Button template, IList<PopupExtraAction> actions, Action<PopupExtraAction> onActionClicked, PopupProgress progress = null)
        {
            if (template == null || actions == null || actions.Count == 0) return 0f;
            var buttonRow = template.transform.parent as RectTransform;
            var container = buttonRow != null ? buttonRow.parent as RectTransform : null;
            if (container == null) return 0f;

            var templateRect = (RectTransform)template.transform;
            float buttonHeight = templateRect.rect.height > 0f ? templateRect.rect.height : 96f;
            float grow = buttonHeight + RowSpacing;
            if (progress != null) grow += ProgressHeight + RowSpacing;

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

            if (progress != null) BuildProgress(template, buttonRow, container, progress);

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
                LocalizeElements.StripFrom(clone);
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

        static void BuildProgress(Button template, RectTransform buttonRow, RectTransform container, PopupProgress progress)
        {
            var root = NewRect(ProgressName, container);
            root.SetSiblingIndex(buttonRow.GetSiblingIndex() + 1);
            root.anchorMin = buttonRow.anchorMin;
            root.anchorMax = buttonRow.anchorMax;
            root.pivot = buttonRow.pivot;
            root.sizeDelta = new Vector2(buttonRow.sizeDelta.x, ProgressHeight);
            // Top edge RowSpacing below the bottom edge of the main button row.
            float p = buttonRow.pivot.y;
            root.anchoredPosition = buttonRow.anchoredPosition
                - new Vector2(0f, p * buttonRow.rect.height + RowSpacing + (1f - p) * ProgressHeight);

            var textRect = NewRect("Text", root);
            textRect.anchorMin = new Vector2(0f, 0.36f);
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = textRect.offsetMax = Vector2.zero;
            var text = textRect.gameObject.AddComponent<TextMeshProUGUI>();
            var reference = template.GetComponentInChildren<TextMeshProUGUI>(true);
            if (reference != null) text.font = reference.font;
            text.text = progress.Text;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = 26f;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;

            var bar = NewRect("Bar", root);
            bar.anchorMin = Vector2.zero;
            bar.anchorMax = new Vector2(1f, 0.25f);
            bar.offsetMin = bar.offsetMax = Vector2.zero;
            var back = bar.gameObject.AddComponent<Image>();
            back.color = new Color(0f, 0f, 0f, 0.6f);
            back.raycastTarget = false;

            var fill = NewRect("Fill", bar);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(Mathf.Clamp01(progress.Fill), 1f);
            fill.offsetMin = fill.offsetMax = Vector2.zero;
            var fillImage = fill.gameObject.AddComponent<Image>();
            fillImage.color = new Color(0.18f, 0.90f, 0.72f, 1f);
            fillImage.raycastTarget = false;
        }

        static RectTransform NewRect(string name, RectTransform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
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
