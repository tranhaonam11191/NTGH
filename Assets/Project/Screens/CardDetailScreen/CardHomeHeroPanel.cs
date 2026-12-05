using DG.Tweening;
using NTGH.Teammates;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>
    /// "NHÂN VẬT Ở HOME" box on the card detail screen: one button that puts the character on Home.
    /// Once it stands there the button reads ĐÃ ĐẶT RA HOME and is disabled. Outfits are bought from the
    /// TRANG PHỤC button on Home. Built at runtime by cloning the screen's own detail box and footer button,
    /// so it keeps the prefab's look without a builder. Hidden for cards without outfits.
    /// </summary>
    public class CardHomeHeroPanel : MonoBehaviour
    {
        private static readonly Color ColHint = new Color(1f, 0.82f, 0.36f, 1f);

        private TextMeshProUGUI m_header;
        private TextMeshProUGUI m_body;
        private Button m_button;
        private TextMeshProUGUI m_buttonLabel;
        private Color m_bodyColor;

        private TeammateCardSO m_card;
        private Tween m_pulse;

        /// <summary>Clones <paramref name="boxTemplate"/> (Header + Body) as the first item of the detail list.</summary>
        public static CardHomeHeroPanel Create(RectTransform boxTemplate, Button buttonTemplate)
        {
            if (boxTemplate == null || buttonTemplate == null) return null;

            GameObject box = Instantiate(boxTemplate.gameObject, boxTemplate.parent, false);
            box.name = "BoxHomeHero";
            box.transform.SetSiblingIndex(0);
            var panel = box.AddComponent<CardHomeHeroPanel>();
            panel.Build(buttonTemplate);
            return panel;
        }

        private void Build(Button buttonTemplate)
        {
            Transform header = transform.Find("Header");
            Transform body = transform.Find("Body");
            m_header = header != null ? header.GetComponent<TextMeshProUGUI>() : null;
            m_body = body != null ? body.GetComponent<TextMeshProUGUI>() : null;
            if (m_header != null) m_header.text = "NHÂN VẬT Ở HOME";
            if (m_body != null) m_bodyColor = m_body.color;

            m_button = Instantiate(buttonTemplate, transform, false);
            m_button.name = "BtnHomeHero";
            m_button.onClick = new Button.ButtonClickedEvent();
            m_button.onClick.AddListener(OnButtonClicked);
            var buttonLayout = m_button.gameObject.AddComponent<LayoutElement>();
            float height = ((RectTransform)buttonTemplate.transform).rect.height;
            buttonLayout.preferredHeight = height > 0f ? height : 56f;
            m_buttonLabel = m_button.GetComponentInChildren<TextMeshProUGUI>(true);
        }

        private void OnEnable()
        {
            HomeHero.Changed -= Refresh;
            HomeHero.Changed += Refresh;
        }

        private void OnDisable()
        {
            HomeHero.Changed -= Refresh;
            StopPulse();
        }

        private void OnDestroy()
        {
            HomeHero.Changed -= Refresh;
            StopPulse();
        }

        public void Bind(TeammateCardSO card)
        {
            m_card = card;
            bool show = card != null && card.HasHomeArt;
            gameObject.SetActive(show);
            if (show) Refresh();
        }

        private void Refresh()
        {
            if (m_card == null || !gameObject.activeSelf) return;

            bool owned = HomeHero.CanUse(m_card);
            bool onHome = HomeHero.IsOnHome(m_card);
            bool hint = owned && !onHome && !TutorialDone;

            m_button.interactable = owned && !onHome;
            if (m_buttonLabel != null)
            {
                m_buttonLabel.text = !owned ? "CHƯA SỞ HỮU"
                    : onHome ? "ĐÃ ĐẶT RA HOME"
                    : "ĐẶT RA HOME";
            }

            if (m_body != null)
            {
                m_body.color = hint ? ColHint : m_bodyColor;
                m_body.text = !owned
                    ? "Sở hữu thẻ này để đưa nhân vật ra đứng ở màn hình chính."
                    : hint
                        ? "MỚI! Bấm ĐẶT RA HOME để nhân vật này đứng ở màn hình chính, rồi mua trang phục ở nút TRANG PHỤC."
                        : onHome
                            ? "Nhân vật đang đứng ở Home. Đổi trang phục ở nút TRANG PHỤC trên Home."
                            : "Bấm ĐẶT RA HOME để nhân vật này đứng ở màn hình chính.";
            }

            if (hint) StartPulse();
            else StopPulse();
        }

        private void OnButtonClicked()
        {
            if (m_card == null || !HomeHero.CanUse(m_card) || HomeHero.IsOnHome(m_card)) return;
            if (SOManager.instance != null) SOManager.instance.PlayAudio("Click2");
            MarkTutorialDone();
            HomeHero.SetCard(m_card); // Raises Changed → Refresh.
            Refresh();
        }

        private static bool TutorialDone
        {
            get
            {
                User.EnsureLoaded();
                return User.data == null || User.data.home_hero_tutorial_done;
            }
        }

        private static void MarkTutorialDone()
        {
            if (TutorialDone) return;
            User.data.home_hero_tutorial_done = true;
            User.Save();
        }

        private void StartPulse()
        {
            if (m_pulse != null && m_pulse.IsActive()) return;
            Transform t = m_button.transform;
            t.localScale = Vector3.one;
            m_pulse = t.DOScale(1.06f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
        }

        private void StopPulse()
        {
            m_pulse?.Kill();
            m_pulse = null;
            if (m_button != null) m_button.transform.localScale = Vector3.one;
        }
    }
}
