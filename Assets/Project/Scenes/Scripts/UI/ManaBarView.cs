using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>Mana bar under a combatant's health bar. Fills per match (player) or per attack (enemy).</summary>
    [DisallowMultipleComponent]
    public class ManaBarView : MonoBehaviour
    {
        [SerializeField] Image m_fill;
        [SerializeField] Image m_glow;
        [SerializeField] TextMeshProUGUI m_txtValue;
        [SerializeField] float m_fillDuration = 0.25f;
        [SerializeField] Color m_normalColor = new Color(0.247f, 0.722f, 1f, 1f);
        [SerializeField] Color m_fullColor = new Color(0.561f, 0.91f, 1f, 1f);

        Tween m_fillTween;
        Tween m_pulseTween;
        bool m_isFull;
        Vector3 m_pulseBaseScale = Vector3.one;
        Transform m_pulseTarget;
        Color m_glowBaseColor = Color.white;
        bool m_glowCached;

        /// <summary>Shows current/max mana. animate = tween the fill instead of snapping.</summary>
        public void SetMana(float current, float max, bool animate = true)
        {
            float target = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            bool full = max > 0f && current >= max;

            if (m_txtValue != null)
            {
                m_txtValue.text = Mathf.RoundToInt(Mathf.Max(0f, current)) + "/" + Mathf.RoundToInt(Mathf.Max(0f, max));
            }

            if (m_fill != null)
            {
                m_fillTween?.Kill();
                m_fillTween = null;
                if (animate && isActiveAndEnabled && m_fillDuration > 0f)
                {
                    m_fillTween = DOTween.To(() => m_fill.fillAmount, v => m_fill.fillAmount = v, target, m_fillDuration)
                        .SetEase(Ease.OutQuad)
                        .SetLink(gameObject);
                }
                else
                {
                    m_fill.fillAmount = target;
                }
            }

            SetFull(full);
        }

        void SetFull(bool full)
        {
            if (m_fill != null) m_fill.color = full ? m_fullColor : m_normalColor;
            if (full == m_isFull && (!full || m_pulseTween != null)) return;
            m_isFull = full;

            StopPulse();
            if (m_glow != null) m_glow.gameObject.SetActive(full);
            if (full && isActiveAndEnabled) StartPulse();
        }

        void StartPulse()
        {
            if (m_glow != null)
            {
                CacheGlow();
                m_glow.color = m_glowBaseColor;
                m_pulseTarget = m_glow.transform;
                m_pulseBaseScale = m_pulseTarget.localScale;
                var seq = DOTween.Sequence();
                seq.Join(m_glow.DOFade(m_glowBaseColor.a * 0.35f, 0.5f));
                seq.Join(m_pulseTarget.DOScale(m_pulseBaseScale * 1.08f, 0.5f));
                seq.SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
                m_pulseTween = seq;
            }
            else if (m_fill != null)
            {
                m_pulseTween = m_fill.DOColor(Color.white, 0.4f)
                    .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
            }
        }

        void StopPulse()
        {
            if (m_pulseTween != null)
            {
                m_pulseTween.Kill();
                m_pulseTween = null;
            }
            if (m_glow != null && m_glowCached)
            {
                m_glow.color = m_glowBaseColor;
                if (m_pulseTarget != null) m_pulseTarget.localScale = m_pulseBaseScale;
            }
            if (m_fill != null) m_fill.color = m_isFull ? m_fullColor : m_normalColor;
        }

        void CacheGlow()
        {
            if (m_glowCached || m_glow == null) return;
            m_glowBaseColor = m_glow.color;
            m_glowCached = true;
        }

        void Awake()
        {
            CacheGlow();
            if (m_glow != null) m_glow.gameObject.SetActive(false);
        }

        void OnDisable()
        {
            m_fillTween?.Kill();
            m_fillTween = null;
            StopPulse();
        }

        void OnDestroy()
        {
            m_fillTween?.Kill();
            m_pulseTween?.Kill();
        }

        void OnEnable()
        {
            // Resume the pulse if we were disabled while full.
            if (m_isFull && m_pulseTween == null)
            {
                if (m_glow != null) m_glow.gameObject.SetActive(true);
                StartPulse();
            }
        }
    }
}
