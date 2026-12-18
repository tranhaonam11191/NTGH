using UnityEngine;
using UnityEngine.UI;

namespace NTGH.Battle
{
    /// <summary>
    /// Battle stage band: a cropped background plus two fighters whose feet stand on the background's ground line.
    /// Put it on the RectTransform of the stage band; works for any band size.
    /// </summary>
    [DisallowMultipleComponent]
    public class StageView : MonoBehaviour
    {
        [Header("Scene refs (optional, built at runtime when empty)")]
        [SerializeField] private Image m_background;
        [SerializeField] private Image m_leftShadow;
        [SerializeField] private Image m_rightShadow;
        [SerializeField] private Sprite m_shadowSprite;

        [Header("Layout")]
        [SerializeField, Range(0.3f, 1f)] private float m_fighterHeightFraction = 0.85f;
        [SerializeField, Range(0.1f, 0.45f)] private float m_leftX = 0.27f;
        [SerializeField, Range(0.55f, 0.9f)] private float m_rightX = 0.73f;
        [SerializeField, Range(0f, 0.5f)] private float m_attackDashFraction = 0.16f;
        [SerializeField, Range(0f, 0.5f)] private float m_specialDashFraction = 0.24f;

        private static Sprite s_ellipse;

        private RectTransform m_rect;
        private Sprite m_bgSprite;
        private float m_groundY = 0.15f;
        private FighterView m_left;
        private FighterView m_right;
        private Vector2 m_leftDashArt;
        private Vector2 m_rightDashArt;
        private bool m_ready;

        public FighterView Left => m_left;
        public FighterView Right => m_right;
        /// <summary>Ground line height inside the band, in band px from the bottom (valid after Setup).</summary>
        public float GroundLineY { get; private set; }

        /// <param name="leftDashArt">x = attack dash, y = special dash, in 1024-px art scale (0 = default).</param>
        public void Setup(Sprite bg, float groundY, FighterView left, FighterView right,
            Vector2 leftDashArt = default, Vector2 rightDashArt = default)
        {
            m_rect = (RectTransform)transform;
            m_bgSprite = bg;
            m_groundY = Mathf.Clamp01(groundY);
            m_left = left;
            m_right = right;
            m_leftDashArt = leftDashArt;
            m_rightDashArt = rightDashArt;
            EnsureChildren();
            if (GetComponent<RectMask2D>() == null && GetComponent<Mask>() == null) gameObject.AddComponent<RectMask2D>();
            m_ready = true;
            Relayout();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (m_ready) Relayout();
        }

        private void LateUpdate()
        {
            if (!m_ready) return;
            FollowShadow(m_left, m_leftShadow);
            FollowShadow(m_right, m_rightShadow);
        }

        private void FollowShadow(FighterView f, Image shadow)
        {
            if (f == null || shadow == null) return;
            var rt = shadow.rectTransform;
            Vector2 p = rt.anchoredPosition;
            p.x = ((RectTransform)f.transform).anchoredPosition.x;
            rt.anchoredPosition = p;
        }

        private void EnsureChildren()
        {
            if (m_background == null)
            {
                m_background = NewImage("Background");
                m_background.rectTransform.pivot = new Vector2(0.5f, 0f);
                m_background.rectTransform.anchorMin = m_background.rectTransform.anchorMax = new Vector2(0.5f, 0f);
            }
            if (m_shadowSprite == null) m_shadowSprite = GetEllipse();
            if (m_leftShadow == null) m_leftShadow = NewShadow("ShadowLeft");
            if (m_rightShadow == null) m_rightShadow = NewShadow("ShadowRight");

            m_background.transform.SetSiblingIndex(0);
            m_leftShadow.transform.SetSiblingIndex(1);
            m_rightShadow.transform.SetSiblingIndex(2);
            ParentFighter(m_left);
            ParentFighter(m_right);
        }

        private void ParentFighter(FighterView f)
        {
            if (f == null) return;
            if (f.transform.parent != m_rect) f.transform.SetParent(m_rect, false);
            var rt = (RectTransform)f.transform;
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = Vector2.zero;
            rt.SetAsLastSibling();
        }

        private Image NewImage(string childName)
        {
            Transform existing = transform.Find(childName);
            GameObject go = existing != null ? existing.gameObject : new GameObject(childName, typeof(RectTransform));
            var img = go.GetComponent<Image>() ?? go.AddComponent<Image>();
            go.transform.SetParent(transform, false);
            img.raycastTarget = false;
            return img;
        }

        private Image NewShadow(string childName)
        {
            Image img = NewImage(childName);
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
            img.sprite = m_shadowSprite;
            img.color = new Color(0f, 0f, 0f, 0.55f);
            return img;
        }

        /// <summary>Recomputes background crop, ground line, fighter size/position and shadows from the band size.</summary>
        public void Relayout()
        {
            if (m_rect == null) m_rect = (RectTransform)transform;
            float w = m_rect.rect.width;
            float h = m_rect.rect.height;
            if (w < 1f || h < 1f) return;

            // Background: "envelope" crop (cover), bottom-aligned so the ground line is never cropped away.
            float bgH = h;
            bool hasBg = m_bgSprite != null && m_bgSprite.rect.width > 0f;
            m_background.sprite = m_bgSprite;
            m_background.enabled = hasBg;
            m_background.preserveAspect = false;
            if (hasBg)
            {
                float bw = m_bgSprite.rect.width;
                float bh = m_bgSprite.rect.height;
                float scale = Mathf.Max(w / bw, h / bh);
                bgH = bh * scale;
                var brt = m_background.rectTransform;
                brt.sizeDelta = new Vector2(bw * scale, bgH);
                brt.anchoredPosition = Vector2.zero; // anchor is already the band center
            }
            float ground = m_groundY * bgH;
            GroundLineY = ground;

            // Fighter size: ~85% of the band, but the head must stay inside and the pair must fit the width.
            float size = h * m_fighterHeightFraction;
            size = Mathf.Min(size, Mathf.Max(1f, (h - ground)) * FighterView.ArtSize / FighterView.ArtFeetY);
            size = Mathf.Min(size, w * 0.8f);
            size = Mathf.Max(size, 1f);

            PlaceFighter(m_left, m_leftShadow, w * m_leftX, ground, size, m_leftDashArt, w);
            PlaceFighter(m_right, m_rightShadow, w * m_rightX, ground, size, m_rightDashArt, w);
        }

        private void PlaceFighter(FighterView f, Image shadow, float x, float ground, float size, Vector2 dashArt, float bandW)
        {
            float k = size / FighterView.ArtSize;
            if (f != null)
            {
                float atk = dashArt.x > 0f ? dashArt.x * k : bandW * m_attackDashFraction;
                float spc = dashArt.y > 0f ? dashArt.y * k : bandW * m_specialDashFraction;
                f.SetMetrics(new Vector2(size, size), atk, spc);
                var rt = (RectTransform)f.transform;
                rt.anchoredPosition = new Vector2(x, ground - f.FeetInset);
                f.CaptureHome();
            }
            if (shadow != null)
            {
                var srt = shadow.rectTransform;
                srt.sizeDelta = new Vector2(size * 0.5f, size * 0.07f);
                srt.anchoredPosition = new Vector2(x, ground);
            }
        }

        private static Sprite GetEllipse()
        {
            if (s_ellipse != null) return s_ellipse;
            const int W = 128, H = 64;
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false)
            {
                name = "StageShadowEllipse",
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    float nx = (x + 0.5f) / W * 2f - 1f;
                    float ny = (y + 0.5f) / H * 2f - 1f;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * (3f - 2f * a);
                    px[y * W + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            s_ellipse = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), 100f);
            s_ellipse.hideFlags = HideFlags.HideAndDontSave;
            return s_ellipse;
        }
    }
}
