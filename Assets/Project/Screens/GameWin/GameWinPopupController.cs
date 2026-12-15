using System;
using DG.Tweening;
using SS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>
    /// SS.UI popup shown on battle victory.
    /// Grants Gold reward once on open and offers horizontal Watch Ad (x2) + Next buttons.
    /// </summary>
    [DisallowMultipleComponent]
    public class GameWinPopupController : MonoBehaviour, IKeyBack
    {
        public const string ScreenResourceName = "GameWinPopup";

        [Header("Header")]
        [SerializeField] private TextMeshProUGUI m_titleText;

        [Header("Reward Content")]
        [SerializeField] private RectTransform m_rewardIconBox;
        [SerializeField] private TextMeshProUGUI m_rewardAmountText;
        [SerializeField] private GameObject m_multiplierBadge;

        [Header("Bottom Buttons (Horizontal)")]
        [SerializeField] private Button m_watchAdX2Button;
        [SerializeField] private Button m_nextButton;

        private int m_baseRewardGold;
        private bool m_hasDoubled;
        private bool m_isResolved;
        private Action m_onNext;
        private Tween m_rewardPopTween;
        private bool m_elevatedGameHeart;
        private string m_defaultNextLabel;
        private float m_extraRowHeight;

        /// <param name="nextLabel">Main button label; null keeps the prefab's (TIẾP TỤC).</param>
        /// <param name="extraActions">Optional second row of buttons (free battle: ĐỔI ĐỘI HÌNH / VỀ HOME).</param>
        public static void Open(
            int rewardGold,
            Action onNext,
            Canvas callerCanvas = null,
            string nextLabel = null,
            System.Collections.Generic.IList<PopupExtraAction> extraActions = null,
            PopupProgress progress = null)
        {
            NeonPopupBase.EnsureSSCanvasAbove(callerCanvas);

            Core.Add<GameWinPopupController>(
                ScreenResourceName,
                showAnimation: "ScaleShow",
                hideAnimation: "ScaleHide",
                useExistingScreen: true,
                onScreenLoad: popup =>
                {
                    popup.Setup(rewardGold, onNext);
                    popup.SetActions(nextLabel, extraActions, progress);
                },
                hasShield: true,
                shieldAlpha: 0.78f,
                hideTopScreen: false);
        }

        private void Awake()
        {
            if (m_watchAdX2Button != null)
                m_watchAdX2Button.onClick.AddListener(OnClickWatchAdX2);

            if (m_nextButton != null)
                m_nextButton.onClick.AddListener(OnClickNext);
        }

        private void OnEnable()
        {
            AdsController.RewardedAvailabilityChanged += RefreshWatchAdButton;
        }

        private void OnDisable()
        {
            AdsController.RewardedAvailabilityChanged -= RefreshWatchAdButton;
        }

        private void RefreshWatchAdButton()
        {
            if (m_watchAdX2Button == null) return;

            m_watchAdX2Button.gameObject.SetActive(m_baseRewardGold > 0 && !m_hasDoubled);
            // Visible but disabled while no rewarded ad is loaded.
            m_watchAdX2Button.interactable = !m_isResolved && AdsController.IsRewardedReady;
            RewardedAdButtonState.Apply(m_watchAdX2Button, !AdsController.IsRewardedReady);
        }

        private void OnDestroy()
        {
            ReleaseGameHeartDisplay();

            m_rewardPopTween?.Kill();
            m_rewardPopTween = null;

            if (m_watchAdX2Button != null)
                m_watchAdX2Button.onClick.RemoveListener(OnClickWatchAdX2);

            if (m_nextButton != null)
                m_nextButton.onClick.RemoveListener(OnClickNext);
        }

        public void Setup(int rewardGold, Action onNext)
        {
            m_baseRewardGold = Mathf.Max(0, rewardGold);
            m_hasDoubled = false;
            m_isResolved = false;
            m_onNext = onNext;

            // Grant base reward immediately once (safe against double-claim).
            if (m_baseRewardGold > 0)
            {
                User.EnsureLoaded();
                User.data.AddGold(m_baseRewardGold);
                User.Save();
            }

            ElevateGameHeartDisplay();

            if (m_titleText != null)
                m_titleText.text = UITexts.Victory.Get();

            if (m_multiplierBadge != null)
                m_multiplierBadge.SetActive(false);

            UpdateRewardDisplay(m_baseRewardGold, animate: true);

            RefreshWatchAdButton();
        }

        /// <summary>Relabels the main button and adds the optional second row (rebuilt on every open).</summary>
        public void SetActions(string nextLabel, System.Collections.Generic.IList<PopupExtraAction> extraActions, PopupProgress progress = null)
        {
            var nextStyle = m_nextButton != null ? m_nextButton.GetComponent<NeonButtonStyle>() : null;
            var nextText = nextStyle != null ? nextStyle.LabelText : (m_nextButton != null ? m_nextButton.GetComponentInChildren<TextMeshProUGUI>(true) : null);
            if (nextText != null)
            {
                if (m_defaultNextLabel == null) m_defaultNextLabel = nextText.text;
                nextText.text = string.IsNullOrEmpty(nextLabel) ? m_defaultNextLabel : nextLabel;
            }

            PopupExtraActionRow.Clear(m_nextButton, ref m_extraRowHeight);
            m_extraRowHeight = PopupExtraActionRow.Build(m_nextButton, extraActions, OnClickExtra, progress);
        }

        private void OnClickExtra(PopupExtraAction action)
        {
            if (m_isResolved) return;
            m_isResolved = true;

            PlayClickSfx();
            m_onNext = null;
            Core.Close(this, () => action.OnClick?.Invoke());
        }

        public void OnKeyBack()
        {
            OnClickNext();
        }

        private void OnClickWatchAdX2()
        {
            if (m_isResolved || m_hasDoubled || m_baseRewardGold <= 0) return;

            PlayClickSfx();
            if (AdsController.IsRewardedReady)
            {
                AdsController.instance.UserChoseToWatchAd(GrantDoubleReward);
                return;
            }

            RefreshWatchAdButton();
        }

        private void GrantDoubleReward()
        {
            if (m_hasDoubled) return;
            m_hasDoubled = true;

            User.EnsureLoaded();
            User.data.AddGold(m_baseRewardGold);
            User.Save();

            if (m_multiplierBadge != null)
                m_multiplierBadge.SetActive(true);

            if (m_watchAdX2Button != null)
                m_watchAdX2Button.gameObject.SetActive(false);

            UpdateRewardDisplay(m_baseRewardGold * 2, animate: true);
        }

        public void OnClickNext()
        {
            if (m_isResolved) return;
            m_isResolved = true;

            PlayClickSfx();
            Action callback = m_onNext;
            m_onNext = null;

            Core.Close(this, () =>
            {
                if (callback != null)
                    callback.Invoke();
                else if (SOManager.instance != null)
                    SOManager.instance.PlayCurrentLevel();
            });
        }

        private void UpdateRewardDisplay(int displayGold, bool animate)
        {
            if (m_rewardAmountText != null)
                m_rewardAmountText.text = $"+{displayGold:N0}";

            if (animate && m_rewardIconBox != null)
            {
                m_rewardPopTween?.Kill();
                m_rewardIconBox.localScale = Vector3.one * 0.72f;
                m_rewardPopTween = m_rewardIconBox
                    .DOScale(Vector3.one, 0.28f)
                    .SetEase(Ease.OutBack)
                    .SetUpdate(true);
            }
        }

        private static void PlayClickSfx()
        {
            if (SOManager.instance != null)
                SOManager.instance.PlayAudio("Click2");
        }

        private void ElevateGameHeartDisplay()
        {
            if (m_elevatedGameHeart)
            {
                GameController.instance?.GetGameCurrencyDisplay()?.RefreshFromUserData();
                GameController.instance?.GetGameHeartDisplay()?.RefreshFromUserData();
                return;
            }

            if (GameController.instance != null)
            {
                GameController.instance.PushBattleHudOverShield();
                m_elevatedGameHeart = true;
            }
        }

        private void ReleaseGameHeartDisplay()
        {
            if (!m_elevatedGameHeart)
                return;

            m_elevatedGameHeart = false;
            GameController.instance?.PopBattleHudOverShield();
        }

        public void SetEditorReferences(
            TextMeshProUGUI titleText,
            RectTransform rewardIconBox,
            TextMeshProUGUI rewardAmountText,
            GameObject multiplierBadge,
            Button watchAdX2Button,
            Button nextButton)
        {
            m_titleText = titleText;
            m_rewardIconBox = rewardIconBox;
            m_rewardAmountText = rewardAmountText;
            m_multiplierBadge = multiplierBadge;
            m_watchAdX2Button = watchAdX2Button;
            m_nextButton = nextButton;
        }
    }
}
