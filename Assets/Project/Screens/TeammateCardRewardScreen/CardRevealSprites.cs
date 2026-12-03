using System;
using UnityEngine;

namespace NTGH.UI
{
    /// <summary>
    /// Procedural sprites for the teammate card flip reveal: the neon card back, the soft edge glow,
    /// the light sweep and the burst particles. Built once on first use, so the reveal needs no art assets.
    /// Swap in authored sprites later by replacing these properties.
    /// </summary>
    internal static class CardRevealSprites
    {
        private static Sprite s_cardBack;
        private static Sprite s_softRect;
        private static Sprite s_shine;
        private static Sprite s_ring;
        private static Sprite s_ray;
        private static Sprite s_dot;

        public static Sprite CardBack => s_cardBack != null ? s_cardBack : (s_cardBack = BuildCardBack());

        /// <summary>White soft-edged frame, 9-sliced (border 24px). Hollow in the middle.</summary>
        public static Sprite SoftRect => s_softRect != null ? s_softRect : (s_softRect = BuildSoftRect());

        public static Sprite Shine => s_shine != null ? s_shine : (s_shine = BuildShine());
        public static Sprite Ring => s_ring != null ? s_ring : (s_ring = BuildRing());

        /// <summary>Beam that is bright at its left edge and fades to the right; use a left pivot.</summary>
        public static Sprite Ray => s_ray != null ? s_ray : (s_ray = BuildRay());

        public static Sprite Dot => s_dot != null ? s_dot : (s_dot = BuildDot());

        private static Sprite BuildCardBack()
        {
            const int w = 192;
            const int h = 280;
            const float radius = 16f;
            var cyan = new Color(0.30f, 0.88f, 1f);
            var violet = new Color(0.55f, 0.36f, 0.96f);
            var bright = new Color(0.62f, 0.96f, 1f);
            var inner = new Color(0.106f, 0.157f, 0.302f);
            var outer = new Color(0.027f, 0.043f, 0.086f);
            float emblemR = w * 0.30f;

            return Build("CardRevealBack", w, h, (x, y) =>
            {
                var p = new Vector2(x - w * 0.5f, y - h * 0.5f);
                float d = SdRoundBox(p, new Vector2(w * 0.5f, h * 0.5f), radius);
                float coverage = Mathf.Clamp01(0.5f - d);
                if (coverage <= 0f) return Color.clear;
                float depth = -d;

                float t = Mathf.Clamp01(new Vector2(p.x / (w * 0.5f), (p.y - h * 0.06f) / (h * 0.5f)).magnitude / 1.2f);
                Color col = Color.Lerp(inner, outer, t);

                if (Frac((p.x + p.y) / 12f) < 0.09f) col += cyan * 0.05f;
                if (Frac((p.x - p.y) / 12f) < 0.09f) col += violet * 0.05f;

                col += cyan * (Mathf.Exp(-depth / 7f) * 0.35f);
                col = Color.Lerp(col, cyan, LineMask(depth - 9f, 0.8f) * 0.4f);

                // Emblem: double hexagon, four-point star, core.
                var hp = new Vector2(p.y, p.x);
                float hex = SdHexagon(hp, emblemR);
                col += cyan * (Mathf.Exp(-Mathf.Abs(hex) / 9f) * 0.22f);
                col = Color.Lerp(col, bright, LineMask(hex, 1.4f));
                col = Color.Lerp(col, cyan, LineMask(SdHexagon(hp, emblemR * 0.82f), 0.7f) * 0.45f);

                float star = Mathf.Min(SdDiamond(p, w * 0.07f, w * 0.25f), SdDiamond(p, w * 0.25f, w * 0.07f));
                if (star < 0f) col = Color.Lerp(col, cyan, 0.22f);
                col = Color.Lerp(col, bright, LineMask(star, 1.1f));

                float core = p.magnitude - w * 0.065f;
                if (core < 0f) col = new Color(0.04f, 0.075f, 0.157f);
                col = Color.Lerp(col, bright, LineMask(core, 1.2f));
                if (p.magnitude < w * 0.026f) col = new Color(0.91f, 0.99f, 1f);

                // Neon outer border.
                col = Color.Lerp(col, cyan, Mathf.Clamp01(1f - (depth - 2.5f)));
                col.a = coverage;
                return col;
            });
        }

        private static Sprite BuildSoftRect()
        {
            const int size = 64;
            return Build("CardRevealSoftRect", size, size, (x, y) =>
            {
                var p = new Vector2(x - size * 0.5f, y - size * 0.5f);
                float d = SdRoundBox(p, new Vector2(8f, 8f), 4f);
                float a = d < 0f ? Mathf.Exp(d / 2.5f) : Mathf.Exp(-d / 7f);
                return new Color(1f, 1f, 1f, a);
            }, new Vector4(24f, 24f, 24f, 24f));
        }

        private static Sprite BuildShine()
        {
            const int w = 64;
            const int h = 128;
            return Build("CardRevealShine", w, h, (x, y) =>
            {
                float u = x / w;
                float v = y / h;
                float band = (u - 0.5f) / 0.17f;
                float a = Mathf.Exp(-band * band) * Mathf.Min(1f, Mathf.Min(v, 1f - v) * 4f);
                return new Color(1f, 1f, 1f, a);
            });
        }

        private static Sprite BuildRing()
        {
            const int size = 128;
            return Build("CardRevealRing", size, size, (x, y) =>
            {
                float r = new Vector2(x - size * 0.5f, y - size * 0.5f).magnitude / (size * 0.5f);
                float k = (r - 0.86f) / 0.06f;
                float a = r > 1f ? 0f : Mathf.Exp(-k * k);
                return new Color(1f, 1f, 1f, a);
            });
        }

        private static Sprite BuildRay()
        {
            const int w = 128;
            const int h = 32;
            return Build("CardRevealRay", w, h, (x, y) =>
            {
                float u = x / w;
                float across = Mathf.Max(0f, 1f - Mathf.Abs(y / h - 0.5f) * 2f);
                float a = Mathf.Pow(1f - u, 1.3f) * Mathf.Pow(across, 1.6f);
                return new Color(1f, 1f, 1f, a);
            });
        }

        private static Sprite BuildDot()
        {
            const int size = 32;
            return Build("CardRevealDot", size, size, (x, y) =>
            {
                float r = new Vector2(x - size * 0.5f, y - size * 0.5f).magnitude / (size * 0.5f);
                return new Color(1f, 1f, 1f, Mathf.Pow(Mathf.Clamp01(1f - r), 1.6f));
            });
        }

        private static Sprite Build(string name, int w, int h, Func<float, float, Color> pixel, Vector4 border = default)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                name = name,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.HideAndDontSave,
            };

            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    pixels[y * w + x] = pixel(x + 0.5f, y + 0.5f);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);

            var sprite = Sprite.Create(tex, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
            sprite.name = name;
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }

        private static float LineMask(float d, float halfWidth) => Mathf.Clamp01(halfWidth + 0.5f - Mathf.Abs(d));

        private static float Frac(float v) => v - Mathf.Floor(v);

        private static float SdRoundBox(Vector2 p, Vector2 half, float r)
        {
            var q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - half + new Vector2(r, r);
            return new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r;
        }

        private static float SdHexagon(Vector2 p, float r)
        {
            const float kx = -0.866025404f;
            const float ky = 0.5f;
            const float kz = 0.577350269f;
            p = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y));
            float dot = Mathf.Min(kx * p.x + ky * p.y, 0f);
            p -= 2f * dot * new Vector2(kx, ky);
            p -= new Vector2(Mathf.Clamp(p.x, -kz * r, kz * r), r);
            return p.magnitude * Mathf.Sign(p.y);
        }

        private static float SdDiamond(Vector2 p, float a, float b)
        {
            return (Mathf.Abs(p.x) / a + Mathf.Abs(p.y) / b - 1f) * (a * b / Mathf.Sqrt(a * a + b * b));
        }
    }
}
