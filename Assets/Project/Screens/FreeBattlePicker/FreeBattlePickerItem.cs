using System;
using NTGH.Teammates;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NTGH.FreeBattle
{
    /// <summary>
    /// A tile in the free battle picker: a teammate card or a fighter portrait, with a corner tag
    /// (ĐANG CHỌN / ĐỐI THỦ / PHE TA / THẺ · …), a selection frame and a dimmed state.
    /// A long press (0.45 s) raises <see cref="LongPressed"/> instead of a click.
    /// </summary>
    [DisallowMultipleComponent]
    public class FreeBattlePickerItem : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler
    {
        public const float LongPressSeconds = 0.45f;

        [SerializeField] private TeammateCardView m_cardView;
        [SerializeField] private Image m_portrait;
        [SerializeField] private TextMeshProUGUI m_txtName;
        [SerializeField] private TextMeshProUGUI m_txtStats;
        [SerializeField] private GameObject m_selectedFrame;
        [SerializeField] private Image m_selectedFrameImage;
        [SerializeField] private GameObject m_tag;
        [SerializeField] private Image m_tagBackground;
        [SerializeField] private TextMeshProUGUI m_txtTag;
        [SerializeField] private GameObject m_dim;
        [SerializeField] private TextMeshProUGUI m_txtDim;

        public event Action Clicked;
        public event Action LongPressed;

        float m_downTime = -1f;
        bool m_longPressFired;

        public void BindCard(CharacterData card, TeammateCardThemeSO theme)
        {
            if (m_cardView != null)
            {
                m_cardView.OpenDetailOnClick = false;
                m_cardView.PassClicksToParent();
                m_cardView.Bind(card, theme);
            }
        }

        /// <summary>The "no card" tile that empties the slot.</summary>
        public void BindNone(string label)
        {
            if (m_cardView == null) return;
            m_cardView.OpenDetailOnClick = false;
            m_cardView.PassClicksToParent();
            m_cardView.Bind(null, null, label);
        }

        public void BindFighter(CharacterData fighter)
        {
            var character = fighter != null ? fighter.Character : null;
            if (m_portrait != null)
            {
                m_portrait.sprite = character != null ? character.avatar : null;
                m_portrait.enabled = m_portrait.sprite != null;
            }
            if (m_txtName != null) m_txtName.text = character != null ? character.Name.ToUpperInvariant() : string.Empty;
            if (m_txtStats != null)
            {
                m_txtStats.text = character != null
                    ? $"<color=#FF6B78>{character.health} MÁU</color> · <color=#FFB347>{character.attack} CÔNG</color>"
                    : string.Empty;
            }
        }

        /// <summary>Corner tag; null hides it.</summary>
        public void SetTag(string text, Color color)
        {
            if (m_tag != null) m_tag.SetActive(!string.IsNullOrEmpty(text));
            if (m_txtTag != null) m_txtTag.text = text ?? string.Empty;
            if (m_tagBackground != null) m_tagBackground.color = color;
        }

        public void SetSelected(bool selected, Color color)
        {
            if (m_selectedFrame != null) m_selectedFrame.SetActive(selected);
            if (m_selectedFrameImage != null)
            {
                // Outline only: a filled sliced frame would hide the card art underneath.
                m_selectedFrameImage.fillCenter = false;
                m_selectedFrameImage.color = color;
            }
        }

        /// <summary>Greys the tile out with a band label (ĐẤU THỦ) in the middle; null clears it.</summary>
        public void SetDimmed(string bandText)
        {
            bool dimmed = !string.IsNullOrEmpty(bandText);
            if (m_dim != null) m_dim.SetActive(dimmed);
            if (m_txtDim != null) m_txtDim.text = bandText ?? string.Empty;
        }

        void Update()
        {
            if (m_downTime < 0f || m_longPressFired) return;
            if (Time.unscaledTime - m_downTime < LongPressSeconds) return;
            m_longPressFired = true;
            LongPressed?.Invoke();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            m_downTime = Time.unscaledTime;
            m_longPressFired = false;
        }

        public void OnPointerUp(PointerEventData eventData) => m_downTime = -1f;

        public void OnPointerExit(PointerEventData eventData) => m_downTime = -1f;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData != null && eventData.dragging) return;
            if (m_longPressFired)
            {
                m_longPressFired = false;
                return;
            }
            Clicked?.Invoke();
        }

#if UNITY_EDITOR
        public void SetReferences(
            TeammateCardView cardView, Image portrait, TextMeshProUGUI name, TextMeshProUGUI stats,
            GameObject selectedFrame, Image selectedFrameImage,
            GameObject tag, Image tagBackground, TextMeshProUGUI tagText,
            GameObject dim, TextMeshProUGUI dimText)
        {
            m_cardView = cardView;
            m_portrait = portrait;
            m_txtName = name;
            m_txtStats = stats;
            m_selectedFrame = selectedFrame;
            m_selectedFrameImage = selectedFrameImage;
            m_tag = tag;
            m_tagBackground = tagBackground;
            m_txtTag = tagText;
            m_dim = dim;
            m_txtDim = dimText;
        }
#endif
    }
}
