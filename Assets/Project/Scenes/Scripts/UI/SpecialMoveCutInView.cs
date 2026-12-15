using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.UI
{
    /// <summary>
    /// Full-width cut-in banner shown when a combatant's mana is full: speed-line background plus the
    /// character's special-move art sliding in. Swords are launched by GameController at onImpact.
    /// </summary>
    [DisallowMultipleComponent]
    public class SpecialMoveCutInView : MonoBehaviour
    {
        [SerializeField] CanvasGroup m_group;
        [SerializeField] RectTransform m_band;
        [SerializeField] Image m_background;
        [SerializeField] Sprite m_playerBackground;
        [SerializeField] Sprite m_enemyBackground;
        [SerializeField] Image m_character;
        [SerializeField] RectTransform m_characterRect;
        [SerializeField] Image m_flash;
        [SerializeField] TextMeshProUGUI m_txtMoveName;

        [Header("Timing")]
        [SerializeField] float m_bandInDuration = 0.12f;
        [SerializeField] float m_slideDuration = 0.28f;
        [SerializeField] float m_holdDuration = 0.45f;
        [SerializeField] float m_outDuration = 0.18f;
        [SerializeField] float m_slideDistance = 900f;

        const float BackgroundDrift = 40f;
        const float ExitSlide = 120f;

        public bool IsPlaying { get; private set; }

        Sequence m_sequence;
        Action m_pendingImpact;
        Action m_pendingFinished;
        bool m_initialized;
        Vector2 m_characterRest;
        Vector2 m_backgroundRest;
        Vector3 m_bandScale = Vector3.one;
        Vector3 m_nameScale = Vector3.one;
        RectTransform m_backgroundRect;

        /// <summary>
        /// Plays the cut-in. characterArt may be null (banner only). isEnemy picks the enemy background and
        /// mirrors the slide direction. onImpact fires once when the swords should launch; onFinished fires
        /// once at the end (also when the view is disabled or destroyed mid-play).
        /// </summary>
        public void Play(Sprite characterArt, bool isEnemy, Action onImpact, Action onFinished)
        {
            if (IsPlaying) Complete();

            EnsureInit();
            m_pendingImpact = onImpact;
            m_pendingFinished = onFinished;

            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (!isActiveAndEnabled)
            {
                // Cannot tween while disabled: still honour the callback contract.
                ResetIdle();
                FirePending();
                return;
            }

            IsPlaying = true;
            ResetIdle();

            if (m_background != null)
            {
                Sprite bg = isEnemy ? m_enemyBackground : m_playerBackground;
                if (bg != null) m_background.sprite = bg;
            }

            float dir = isEnemy ? -1f : 1f; // direction of travel: player left->right, enemy right->left
            bool hasChar = m_character != null && characterArt != null;
            if (m_character != null)
            {
                m_character.sprite = characterArt;
                m_character.preserveAspect = true;
                m_character.enabled = hasChar;
            }

            RectTransform charRect = m_characterRect;
            if (charRect != null)
            {
                Vector3 s = charRect.localScale;
                s.x = Mathf.Abs(s.x) * (isEnemy ? -1f : 1f);
                charRect.localScale = s;
                charRect.anchoredPosition = new Vector2(m_characterRest.x - dir * m_slideDistance, m_characterRest.y);
            }

            if (m_group != null)
            {
                m_group.alpha = 0f;
                m_group.blocksRaycasts = false;
                m_group.interactable = false;
            }
            if (m_band != null)
            {
                Vector3 bs = m_bandScale;
                bs.y = 0f;
                m_band.localScale = bs;
            }
            if (m_backgroundRect != null)
            {
                m_backgroundRect.anchoredPosition = new Vector2(m_backgroundRest.x - dir * BackgroundDrift * 0.5f, m_backgroundRest.y);
            }

            float bandIn = Mathf.Max(0.01f, m_bandInDuration);
            float slide = Mathf.Max(0.01f, m_slideDuration);
            float hold = Mathf.Max(0.01f, m_holdDuration);
            float outD = Mathf.Max(0.01f, m_outDuration);
            float tImpact = Mathf.Max(bandIn, slide);
            float tOut = tImpact + hold;
            float total = tOut + outD;

            var seq = DOTween.Sequence();

            // Band in.
            if (m_group != null) seq.Insert(0f, m_group.DOFade(1f, bandIn));
            if (m_band != null) seq.Insert(0f, m_band.DOScaleY(m_bandScale.y, bandIn).SetEase(Ease.OutQuad));

            // Character slide in.
            if (charRect != null && hasChar)
            {
                seq.Insert(0f, charRect.DOAnchorPosX(m_characterRest.x, slide).SetEase(Ease.OutCubic));
            }

            // Background drift for the whole sequence.
            if (m_backgroundRect != null)
            {
                seq.Insert(0f, m_backgroundRect.DOAnchorPosX(m_backgroundRest.x + dir * BackgroundDrift * 0.5f, total).SetEase(Ease.Linear));
            }

            // Impact.
            seq.InsertCallback(tImpact, FireImpact);
            if (m_flash != null)
            {
                seq.Insert(tImpact, DOVirtual.Float(0.8f, 0f, 0.15f, v =>
                {
                    if (m_flash != null)
                    {
                        Color c = m_flash.color;
                        c.a = v;
                        m_flash.color = c;
                    }
                }));
            }
            if (charRect != null && hasChar)
            {
                seq.Insert(tImpact, charRect.DOShakeAnchorPos(hold, 12f, 30, 90f, false, true));
                seq.Insert(tImpact, charRect.DOPunchScale(new Vector3(0.06f * dir * (isEnemy ? -1f : 1f), 0.06f, 0f), hold * 0.6f, 6, 0.5f));
            }
            if (m_txtMoveName != null)
            {
                seq.Insert(tImpact, m_txtMoveName.transform.DOPunchScale(Vector3.one * 0.2f, hold * 0.8f, 6, 0.5f));
            }

            // Out.
            if (m_group != null) seq.Insert(tOut, m_group.DOFade(0f, outD));
            if (m_band != null) seq.Insert(tOut, m_band.DOScaleY(0f, outD).SetEase(Ease.InQuad));
            if (charRect != null && hasChar)
            {
                seq.Insert(tOut, charRect.DOAnchorPosX(m_characterRest.x + dir * ExitSlide, outD).SetEase(Ease.InQuad));
            }

            seq.SetLink(gameObject);
            seq.OnComplete(Complete);
            m_sequence = seq;
        }

        void EnsureInit()
        {
            if (m_initialized) return;
            m_initialized = true;
            if (m_characterRect == null && m_character != null) m_characterRect = m_character.rectTransform;
            if (m_characterRect != null) m_characterRest = m_characterRect.anchoredPosition;
            if (m_background != null)
            {
                m_backgroundRect = m_background.rectTransform;
                m_backgroundRest = m_backgroundRect.anchoredPosition;
            }
            if (m_band != null) m_bandScale = m_band.localScale;
            if (m_txtMoveName != null) m_nameScale = m_txtMoveName.transform.localScale;
        }

        void ResetIdle()
        {
            if (m_group != null)
            {
                m_group.alpha = 0f;
                m_group.blocksRaycasts = false;
                m_group.interactable = false;
            }
            if (m_band != null) m_band.localScale = m_bandScale;
            if (m_characterRect != null)
            {
                m_characterRect.anchoredPosition = m_characterRest;
                Vector3 s = m_characterRect.localScale;
                s.x = Mathf.Abs(s.x);
                m_characterRect.localScale = s;
            }
            if (m_backgroundRect != null) m_backgroundRect.anchoredPosition = m_backgroundRest;
            if (m_txtMoveName != null) m_txtMoveName.transform.localScale = m_nameScale;
            if (m_flash != null)
            {
                Color c = m_flash.color;
                c.a = 0f;
                m_flash.color = c;
            }
        }

        void FireImpact()
        {
            Action a = m_pendingImpact;
            m_pendingImpact = null;
            a?.Invoke();
        }

        void FirePending()
        {
            FireImpact();
            Action f = m_pendingFinished;
            m_pendingFinished = null;
            f?.Invoke();
        }

        /// <summary>Ends the current play immediately: kills tweens, resets, fires pending callbacks once.</summary>
        void Complete()
        {
            if (m_sequence != null)
            {
                Sequence s = m_sequence;
                m_sequence = null;
                s.Kill();
            }
            IsPlaying = false;
            ResetIdle();
            FirePending();
        }

        void Awake()
        {
            EnsureInit();
            ResetIdle();
        }

        void OnDisable()
        {
            if (IsPlaying || m_pendingImpact != null || m_pendingFinished != null) Complete();
        }

        void OnDestroy()
        {
            if (m_sequence != null)
            {
                m_sequence.Kill();
                m_sequence = null;
            }
            IsPlaying = false;
            FirePending();
        }
    }
}
