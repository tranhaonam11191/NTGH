using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>
    /// Dark cover with an "ads unavailable" text on a watch-ad button, shown while no rewarded ad is loaded.
    /// Built at runtime the first time it is needed, so popup prefabs and their builders stay unchanged.
    /// </summary>
    [DisallowMultipleComponent]
    public class RewardedAdButtonState : MonoBehaviour
    {
        private static readonly Color ColCover = new Color(0.04f, 0.04f, 0.06f, 0.94f);
        private static readonly Color ColText = new Color(0.86f, 0.86f, 0.90f, 1f);

        private Image m_cover;
        private TextMeshProUGUI m_text;

        /// <summary>Shows or hides the cover. The caller still sets <c>button.interactable</c>.</summary>
        public static void Apply(Button button, bool unavailable)
        {
            if (button == null) return;

            var state = button.GetComponent<RewardedAdButtonState>();
            if (state == null)
            {
                if (!unavailable) return;
                state = button.gameObject.AddComponent<RewardedAdButtonState>();
            }

            state.SetUnavailable(button, unavailable);
        }

        private void SetUnavailable(Button button, bool unavailable)
        {
            if (!unavailable)
            {
                if (m_cover != null) m_cover.gameObject.SetActive(false);
                return;
            }

            if (m_cover == null) Build(button);

            // The button sprite can change with its skin preset; the cover keeps the same shape.
            Image source = SourceImage(button);
            if (source != null)
            {
                m_cover.sprite = source.sprite;
                m_cover.type = source.type;
                m_cover.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
            }

            string message = Localizes.GetString(LocalizedKey.BUTTON_AD_UNAVAILABLE);
            int? errorCode = AdsController.LastRewardedErrorCode;
            m_text.text = errorCode.HasValue ? $"{message} ({errorCode.Value})" : message;
            m_cover.transform.SetAsLastSibling();
            m_cover.gameObject.SetActive(true);
        }

        private static Image SourceImage(Button button)
        {
            var style = button.GetComponent<NeonButtonStyle>();
            if (style != null && style.FillImage != null) return style.FillImage;
            return button.image != null ? button.image : button.GetComponent<Image>();
        }

        private void Build(Button button)
        {
            var coverGo = new GameObject("AdUnavailable", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
            coverGo.layer = gameObject.layer;
            var coverRt = (RectTransform)coverGo.transform;
            coverRt.SetParent(transform, false);
            Stretch(coverRt, 0f, 0f);
            // Buttons often lay out icon + label with a LayoutGroup.
            coverGo.GetComponent<LayoutElement>().ignoreLayout = true;
            m_cover = coverGo.GetComponent<Image>();
            m_cover.color = ColCover;
            m_cover.raycastTarget = false;

            var label = GetComponentInChildren<TextMeshProUGUI>(true);
            var textGo = new GameObject("Text", typeof(RectTransform));
            textGo.layer = gameObject.layer;
            var textRt = (RectTransform)textGo.transform;
            textRt.SetParent(coverRt, false);
            Stretch(textRt, 14f, 6f);
            m_text = textGo.AddComponent<TextMeshProUGUI>();
            if (label != null) m_text.font = label.font;
            m_text.color = ColText;
            m_text.alignment = TextAlignmentOptions.Center;
            m_text.textWrappingMode = TextWrappingModes.Normal;
            m_text.enableAutoSizing = true;
            m_text.fontSizeMin = 10f;
            m_text.fontSizeMax = 30f;
            m_text.raycastTarget = false;
        }

        private static void Stretch(RectTransform rt, float padX, float padY)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);
        }
    }
}
