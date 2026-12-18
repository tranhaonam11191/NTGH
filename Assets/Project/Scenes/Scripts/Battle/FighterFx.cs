using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.Battle
{
    /// <summary>Hit sparks, bursts, damage numbers, screen shake/flash and hit-stop. Put on a full-screen RectTransform.</summary>
    public class FighterFx : MonoBehaviour
    {
        [SerializeField] private Sprite m_hitSpark;
        [SerializeField] private Sprite m_specialBurst;
        [SerializeField] private Sprite m_slash;

        private RectTransform m_rect;
        private Image m_flashOverlay;
        private Coroutine m_hitStopRoutine;

        /// <summary>Font for damage numbers; null keeps the TMP default.</summary>
        public TMP_FontAsset Font { get; set; }

        public Sprite Slash { get => m_slash; set => m_slash = value; }

        public void Configure(Sprite hitSpark, Sprite specialBurst)
        {
            m_hitSpark = hitSpark;
            m_specialBurst = specialBurst;
        }

        public void Configure(Sprite hitSpark, Sprite specialBurst, Sprite slash)
        {
            Configure(hitSpark, specialBurst);
            m_slash = slash;
        }

        private RectTransform Rect
        {
            get
            {
                if (m_rect == null) m_rect = (RectTransform)transform;
                return m_rect;
            }
        }

        private void OnDisable()
        {
            RestoreTweenTime();
        }

        private void OnDestroy()
        {
            RestoreTweenTime();
        }

        private void RestoreTweenTime()
        {
            m_hitStopRoutine = null;
            DOTween.timeScale = 1f;
        }

        private RectTransform NewFxObject(string name, Vector3 worldPos, Vector2 size, out Image image)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(Rect, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.position = worldPos;
            image = go.GetComponent<Image>();
            image.raycastTarget = false;
            image.preserveAspect = true;
            return rt;
        }

        public void SpawnHitSpark(Vector3 worldPos, bool heavy)
        {
            var rt = NewFxObject("HitSpark", worldPos, new Vector2(400f, 400f), out Image img);
            img.sprite = m_hitSpark;
            rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            rt.localScale = Vector3.one * 0.3f;
            float end = heavy ? 1.6f : 1.0f;
            var seq = DOTween.Sequence().SetLink(rt.gameObject);
            seq.Append(rt.DOScale(end, 0.12f).SetEase(Ease.OutBack));
            seq.Append(img.DOFade(0f, 0.15f));
            seq.OnComplete(() => Destroy(rt.gameObject));
        }

        public void SpawnSlash(Vector3 worldPos, Color tint, bool mirrored, bool heavy)
        {
            if (m_slash == null) return;
            Vector2 size = new Vector2(520f, 260f) * (heavy ? 1.5f : 1f);
            var rt = NewFxObject("Slash", worldPos, size, out Image img);
            img.sprite = m_slash;
            img.color = tint;
            float sx = mirrored ? -1f : 1f;
            float rot = Random.Range(-12f, 12f);
            rt.localRotation = Quaternion.Euler(0f, 0f, rot);
            rt.localScale = new Vector3(sx * 0.6f, 0.6f, 1f);
            var seq = DOTween.Sequence().SetLink(rt.gameObject);
            seq.Append(rt.DOScale(new Vector3(sx * 1.1f, 1.1f, 1f), 0.08f).SetEase(Ease.OutQuad));
            seq.Join(rt.DOLocalRotate(new Vector3(0f, 0f, rot + (mirrored ? 8f : -8f)), 0.08f));
            seq.Append(img.DOFade(0f, 0.18f));
            seq.OnComplete(() => Destroy(rt.gameObject));
        }

        public void SpawnSpecialBurst(Vector3 worldPos, Color tint)
        {
            var rt = NewFxObject("SpecialBurst", worldPos, new Vector2(500f, 500f), out Image img);
            img.sprite = m_specialBurst;
            img.color = tint;
            rt.localScale = Vector3.one * 0.2f;
            var seq = DOTween.Sequence().SetLink(rt.gameObject);
            seq.Append(rt.DOScale(2.2f, 0.45f).SetEase(Ease.OutCubic));
            seq.Join(rt.DORotate(new Vector3(0f, 0f, 90f), 0.45f, RotateMode.FastBeyond360).SetEase(Ease.OutQuad));
            seq.Join(img.DOFade(0f, 0.2f).SetDelay(0.25f));
            seq.OnComplete(() => Destroy(rt.gameObject));
        }

        public void ShowDamage(Vector3 worldPos, int amount, bool heavy)
        {
            var go = new GameObject("Damage", typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(Rect, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(500f, 160f);
            rt.position = worldPos;

            var tmp = go.AddComponent<TextMeshProUGUI>();
            if (Font != null) tmp.font = Font;
            tmp.raycastTarget = false;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontStyle = FontStyles.Bold;
            tmp.text = heavy ? amount + "!" : amount.ToString();
            tmp.fontSize = heavy ? 120f : 80f;
            tmp.color = heavy ? new Color(1f, 0.9f, 0.1f, 1f) : Color.white;
            tmp.outlineColor = new Color32(220, 20, 20, 255);
            tmp.outlineWidth = 0.25f;

            rt.localScale = Vector3.one * 0.3f;
            var seq = DOTween.Sequence().SetLink(go);
            seq.Append(rt.DOScale(1.25f, 0.12f).SetEase(Ease.OutBack));
            seq.Append(rt.DOScale(1f, 0.08f));
            seq.Join(rt.DOAnchorPosY(rt.anchoredPosition.y + 120f, 0.8f).SetEase(Ease.OutQuad));
            seq.Insert(0.55f, DOTween.To(() => tmp.alpha, a => tmp.alpha = a, 0f, 0.35f));
            seq.OnComplete(() => Destroy(go));
        }

        public void ScreenShake(RectTransform stage, float strength, float duration)
        {
            if (stage == null) return;
            stage.DOKill(true);
            stage.DOShakeAnchorPos(duration, strength, 30, 90f, false, true).SetLink(stage.gameObject);
        }

        public void FlashScreen(Color color, float duration)
        {
            if (m_flashOverlay == null)
            {
                var go = new GameObject("ScreenFlash", typeof(RectTransform), typeof(Image));
                var rt = (RectTransform)go.transform;
                rt.SetParent(Rect, false);
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                m_flashOverlay = go.GetComponent<Image>();
                m_flashOverlay.raycastTarget = false;
            }
            m_flashOverlay.transform.SetAsLastSibling();
            m_flashOverlay.DOKill();
            Color c = color;
            c.a = 0f;
            m_flashOverlay.color = c;
            var seq = DOTween.Sequence().SetLink(m_flashOverlay.gameObject);
            seq.Append(m_flashOverlay.DOFade(0.5f, duration * 0.3f));
            seq.Append(m_flashOverlay.DOFade(0f, duration * 0.7f));
            seq.SetTarget(m_flashOverlay);
        }

        /// <summary>Fades an overlay in or out (parent it between the background and the fighters).</summary>
        public void Dim(Image overlay, bool on, float duration = 0.25f)
        {
            if (overlay == null) return;
            overlay.DOKill();
            overlay.DOFade(on ? 0.55f : 0f, duration).SetLink(overlay.gameObject);
        }

        /// <summary>Freezes DOTween time briefly (Time.timeScale untouched).</summary>
        public void HitStop(float seconds)
        {
            if (!isActiveAndEnabled) return;
            if (m_hitStopRoutine != null) StopCoroutine(m_hitStopRoutine);
            m_hitStopRoutine = StartCoroutine(HitStopRoutine(seconds));
        }

        private IEnumerator HitStopRoutine(float seconds)
        {
            DOTween.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(seconds);
            DOTween.timeScale = 1f;
            m_hitStopRoutine = null;
        }
    }
}
