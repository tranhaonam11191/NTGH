using System;
using DG.Tweening;
using NTGH.Teammates;
using NTGH.UI;
using SS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.FreeBattle
{
    /// <summary>
    /// ĐẤU TỰ DO setup screen (docs/concepts/free-mode/concept.md 3.1): ĐỐI THỦ on top, PHE TA below,
    /// VS in between and VÀO TRẬN at the bottom. Opened from the Home TỰ DO button.
    /// </summary>
    [DisallowMultipleComponent]
    public class FreeBattleSetupController : MonoBehaviour, IKeyBack
    {
        public const string ScreenResourceName = "FreeBattleSetup";

        [Header("Top bar")]
        [SerializeField] private Button m_btnBack;
        [SerializeField] private HeartDisplayView m_heartDisplay;
        [SerializeField] private CurrencyDisplayView m_currencyDisplay;
        [SerializeField] private FreeBattleLevelView m_levelView;

        [Header("Sides")]
        [SerializeField] private FreeBattleSidePanel m_enemyPanel;
        [SerializeField] private FreeBattleSidePanel m_playerPanel;

        [Header("Bottom")]
        [SerializeField] private TextMeshProUGUI m_txtStatus;
        [SerializeField] private Button m_btnStart;
        [SerializeField] private NeonButtonStyle m_startStyle;

        const string ReadyNote = "Thưởng tiền như trận thường · Không tiến cốt truyện";
        const string NeedEnemyNote = "Chọn đối thủ để vào trận";

        FreeBattleSetup m_setup;
        Action m_onClosed;
        Canvas m_callerCanvas;
        bool m_closing;
        Tween m_toastTween;

        public static void Open(Canvas callerCanvas = null, Action onClosed = null)
        {
            NeonPopupBase.EnsureSSCanvasAbove(callerCanvas);
            Core.Add<FreeBattleSetupController>(
                ScreenResourceName,
                showAnimation: "ScaleShow",
                hideAnimation: "ScaleHide",
                useExistingScreen: true,
                onScreenLoad: screen => screen.Setup(callerCanvas, onClosed),
                hasShield: true,
                shieldAlpha: 0.9f,
                hideTopScreen: false);
        }

        void Awake()
        {
            if (m_btnBack != null) m_btnBack.onClick.AddListener(Close);
            if (m_btnStart != null) m_btnStart.onClick.AddListener(OnClickStart);
            if (m_heartDisplay != null) m_heartDisplay.Clicked += OnClickHeart;
            WirePanel(m_enemyPanel);
            WirePanel(m_playerPanel);
        }

        void OnDestroy()
        {
            m_toastTween?.Kill();
            if (m_heartDisplay != null) m_heartDisplay.Clicked -= OnClickHeart;
        }

        void WirePanel(FreeBattleSidePanel panel)
        {
            if (panel == null) return;
            bool enemy = panel.IsEnemy;
            if (panel.QuickButton != null) panel.QuickButton.onClick.AddListener(() => OnClickQuick(enemy));
            if (panel.ClearButton != null) panel.ClearButton.onClick.AddListener(() => OnClickClear(enemy));
            if (panel.FighterButton != null) panel.FighterButton.onClick.AddListener(() => OpenFighterPicker(enemy));

            var slots = panel.Slots;
            for (int i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];
                if (slot == null) continue;
                int index = i;
                if (slot.SlotButton != null) slot.SlotButton.onClick.AddListener(() => OpenCardPicker(enemy, index));
                if (slot.RemoveButton != null) slot.RemoveButton.onClick.AddListener(() => OnClickRemove(enemy, index));
            }
        }

        public void Setup(Canvas callerCanvas, Action onClosed)
        {
            m_callerCanvas = callerCanvas;
            m_onClosed = onClosed;
            m_closing = false;

            var db = SOManager.instance != null ? SOManager.instance.TeammateDatabase : null;
            m_setup = new FreeBattleSetup(db, FreeBattleRosterSO.Instance);
            m_setup.LoadFromSave();
            if (FreeBattleRosterSO.Instance == null)
            {
                Debug.LogError("[FreeBattle] Missing Resources/" + FreeBattleRosterSO.ResourcePath + ".asset", this);
            }
            Refresh();
        }

        void Refresh()
        {
            if (m_setup == null) return;
            if (m_enemyPanel != null) m_enemyPanel.Refresh(m_setup);
            if (m_playerPanel != null) m_playerPanel.Refresh(m_setup);
            if (m_heartDisplay != null) m_heartDisplay.RefreshFromUserData();
            if (m_currencyDisplay != null) m_currencyDisplay.RefreshFromUserData();
            if (m_levelView != null) m_levelView.Refresh();

            bool ready = m_setup.IsReady;
            if (m_startStyle != null) m_startStyle.SetPreset(ready ? NeonButtonPreset.CtaRed : NeonButtonPreset.NeutralSlate);
            if (m_toastTween == null || !m_toastTween.IsActive()) ShowStatus(ready ? ReadyNote : NeedEnemyNote);
        }

        void ShowStatus(string text)
        {
            if (m_txtStatus == null) return;
            m_txtStatus.text = text;
            m_txtStatus.alpha = 1f;
        }

        /// <summary>Short message in the status line, then back to the normal note.</summary>
        public void Toast(string message)
        {
            if (m_txtStatus == null) return;
            m_toastTween?.Kill();
            ShowStatus(message);
            m_txtStatus.color = new Color(1f, 0.82f, 0.4f, 1f);
            m_toastTween = DOVirtual.DelayedCall(2.2f, () =>
            {
                m_toastTween = null;
                if (m_txtStatus == null) return;
                m_txtStatus.color = Color.white;
                Refresh();
            }).SetUpdate(true).SetLink(gameObject);
        }

        void OnClickQuick(bool enemy)
        {
            PlayClick();
            if (enemy)
            {
                m_setup.RandomizeEnemy();
                Refresh();
                return;
            }

            int skipped = m_setup.UseHomeSquad();
            Refresh();
            if (skipped > 0) Toast($"Bỏ qua {skipped} thẻ đang được dùng ở chỗ khác");
        }

        void OnClickClear(bool enemy)
        {
            PlayClick();
            m_setup.ClearSide(enemy);
            Refresh();
        }

        void OnClickRemove(bool enemy, int index)
        {
            PlayClick();
            m_setup.GetSide(enemy).RemoveAt(index);
            Refresh();
        }

        void OpenCardPicker(bool enemy, int slot)
        {
            PlayClick();
            FreeBattlePickerController.OpenCards(m_setup, enemy, slot, this, OnPickerChanged);
        }

        void OpenFighterPicker(bool enemy)
        {
            PlayClick();
            FreeBattlePickerController.OpenFighters(m_setup, enemy, this, OnPickerChanged);
        }

        void OnPickerChanged() => Refresh();

        void OnClickHeart()
        {
            BuyHeartPopupController.Open(onHeartsUpdated: Refresh, callerCanvas: m_callerCanvas);
        }

        void OnClickStart()
        {
            if (m_setup == null || m_closing) return;
            PlayClick();
            if (!m_setup.IsReady)
            {
                Toast(NeedEnemyNote);
                return;
            }

            m_setup.Save();
            if (FreeBattleSession.TryStart(m_setup, m_callerCanvas, Refresh))
            {
                m_closing = true;
            }
        }

        public void OnKeyBack() => Close();

        void Close()
        {
            if (m_closing) return;
            m_closing = true;
            PlayClick();
            m_setup?.Save();
            var callback = m_onClosed;
            m_onClosed = null;
            Core.Close(this, () => callback?.Invoke());
        }

        static void PlayClick()
        {
            if (SOManager.instance != null) SOManager.instance.PlayAudio("Click2");
        }

#if UNITY_EDITOR
        public void SetReferences(
            Button back, HeartDisplayView heart, CurrencyDisplayView currency,
            FreeBattleSidePanel enemyPanel, FreeBattleSidePanel playerPanel,
            TextMeshProUGUI status, Button start, NeonButtonStyle startStyle)
        {
            m_btnBack = back;
            m_heartDisplay = heart;
            m_currencyDisplay = currency;
            m_enemyPanel = enemyPanel;
            m_playerPanel = playerPanel;
            m_txtStatus = status;
            m_btnStart = start;
            m_startStyle = startStyle;
        }
#endif
    }
}
