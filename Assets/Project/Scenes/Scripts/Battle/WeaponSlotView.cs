using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.Battle
{
    /// <summary>
    /// Weapon support slot: charges over time (seconds), becomes ready, then GameController launches a sword volley
    /// and calls <see cref="ResetCharge"/>. Only advances when <see cref="Tick"/> is called.
    /// </summary>
    public class WeaponSlotView : MonoBehaviour
    {
        [SerializeField] Image m_icon;
        [Tooltip("Radial fill (Image Type = Filled, Radial 360) showing the charge.")]
        [SerializeField] Image m_cooldownRing;
        [SerializeField] TextMeshProUGUI m_txtRemaining;
        [SerializeField] float m_readyPulseScale = 1.12f;

        float m_cooldown;
        float m_elapsed;
        bool m_hasWeapon;
        bool m_readyShown;
        int m_lastShownSeconds = -1;
        Tween m_pulse;
        Vector3 m_baseScale = Vector3.one;
        bool m_scaleCached;

        /// <summary>Raised once each time the charge reaches full (before the owner resets it).</summary>
        public event Action Fired;

        public bool HasWeapon => m_hasWeapon;
        public bool IsReady => m_hasWeapon && m_elapsed >= m_cooldown;
        public float Progress => m_hasWeapon && m_cooldown > 0f ? Mathf.Clamp01(m_elapsed / m_cooldown) : 0f;

        public void Setup(Sprite icon, float cooldownSeconds)
        {
            CacheScale();
            if (cooldownSeconds <= 0f)
            {
                SetEmpty();
                return;
            }
            m_hasWeapon = true;
            m_cooldown = cooldownSeconds;
            gameObject.SetActive(true);
            if (m_icon != null)
            {
                m_icon.sprite = icon;
                m_icon.enabled = icon != null;
            }
            ResetCharge();
        }

        public void SetEmpty()
        {
            CacheScale();
            m_hasWeapon = false;
            m_cooldown = 0f;
            m_elapsed = 0f;
            StopPulse();
            if (m_cooldownRing != null) m_cooldownRing.fillAmount = 0f;
            if (m_txtRemaining != null) m_txtRemaining.text = string.Empty;
            gameObject.SetActive(false);
        }

        public void ResetCharge()
        {
            m_elapsed = 0f;
            m_readyShown = false;
            m_lastShownSeconds = -1;
            StopPulse();
            Refresh();
        }

        /// <summary>Short punch when the weapon attacks. Call after <see cref="ResetCharge"/>.</summary>
        public void PlayFire()
        {
            StopPulse();
            CacheScale();
            m_pulse = transform.DOPunchScale(m_baseScale * 0.35f, 0.3f, 6, 0.6f).SetLink(gameObject);
        }

        /// <summary>Advances the charge. Call every frame while the battle is running.</summary>
        public void Tick(float dt)
        {
            if (!m_hasWeapon || dt <= 0f) return;
            if (m_elapsed < m_cooldown)
            {
                m_elapsed = Mathf.Min(m_cooldown, m_elapsed + dt);
                if (m_elapsed >= m_cooldown && !m_readyShown)
                {
                    m_readyShown = true;
                    StartPulse();
                    Fired?.Invoke();
                }
            }
            Refresh();
        }

        void Refresh()
        {
            if (m_cooldownRing != null) m_cooldownRing.fillAmount = Progress;
            if (m_txtRemaining != null)
            {
                int remaining = m_hasWeapon ? Mathf.CeilToInt(Mathf.Max(0f, m_cooldown - m_elapsed)) : 0;
                if (remaining != m_lastShownSeconds)
                {
                    m_lastShownSeconds = remaining;
                    m_txtRemaining.text = remaining > 0 ? remaining.ToString() : string.Empty;
                }
            }
        }

        void CacheScale()
        {
            if (m_scaleCached) return;
            m_baseScale = transform.localScale;
            m_scaleCached = true;
        }

        void StartPulse()
        {
            StopPulse();
            CacheScale();
            m_pulse = transform.DOScale(m_baseScale * m_readyPulseScale, 0.35f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject);
        }

        void StopPulse()
        {
            if (m_pulse != null && m_pulse.IsActive()) m_pulse.Kill();
            m_pulse = null;
            if (m_scaleCached) transform.localScale = m_baseScale;
        }

        void OnDisable()
        {
            StopPulse();
        }

        void OnDestroy()
        {
            StopPulse();
        }
    }
}
