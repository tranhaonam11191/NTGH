using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.Demo
{
    /// <summary>Builds the demo UI at runtime and runs the scripted fight (option B demo).</summary>
    public class FighterDemoDirector : MonoBehaviour
    {
        [Header("Art")]
        [SerializeField] private Sprite m_background;
        [SerializeField] private Sprite m_dbIdle;
        [SerializeField] private Sprite m_dbAttack;
        [SerializeField] private Sprite m_dbSpecial;
        [SerializeField] private Sprite m_dbHurt;
        [SerializeField] private Sprite m_thnIdle;
        [SerializeField] private Sprite m_thnAttack;
        [SerializeField] private Sprite m_thnSpecial;
        [SerializeField] private Sprite m_thnHurt;
        [SerializeField] private Sprite m_hitSpark;
        [SerializeField] private Sprite m_specialBurst;
        [SerializeField] private Sprite m_slash;
        [SerializeField] private Shader m_flashShader;
        [SerializeField] private TMP_FontAsset m_font;

        [Header("Stage")]
        [SerializeField] private float m_bodySize = 700f;
        [SerializeField] private float m_fighterX = 260f;
        [SerializeField] private float m_dbAttackDash = 150f;
        [SerializeField] private float m_dbSpecialDash = 230f;
        [SerializeField] private float m_thnAttackDash = 90f;
        [SerializeField] private float m_thnSpecialDash = 170f;

        [Header("Weapons (Đầu Bự)")]
        [SerializeField] private FighterWeapon[] m_dbWeapons;
        [SerializeField] private bool m_cycleWeapons = true;
        [SerializeField] private int m_startWeaponIndex = 0;

        [Header("Flow")]
        [SerializeField] private float m_startDelay = 1.0f;
        [SerializeField] private bool m_loop = true;

        private static readonly Color DbAura = new Color(1f, 0.5f, 0.1f, 1f);
        private static readonly Color ThnAura = new Color(0.4f, 0.5f, 1f, 1f);

        private RectTransform m_stage;
        private Image m_dim;
        private FighterView m_db;
        private FighterView m_thn;
        private FighterFx m_fx;
        private TextMeshProUGUI m_caption;
        private Coroutine m_run;
        private TextMeshProUGUI m_weaponLabel;
        private int m_weaponIndex = -1;

        private void Awake()
        {
            if (GetComponentInChildren<Canvas>(true) == null)
            {
                Build();
            }
        }

        private void Start()
        {
            int n = m_dbWeapons != null ? m_dbWeapons.Length : 0;
            m_weaponIndex = m_startWeaponIndex >= 0 && m_startWeaponIndex < n ? m_startWeaponIndex : -1;
            ApplyWeapon();
            Replay();
        }

        private void OnDestroy()
        {
            DOTween.timeScale = 1f;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Replay();
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
                int n = m_dbWeapons != null ? m_dbWeapons.Length : 0;
                m_weaponIndex = m_weaponIndex + 1 < n ? m_weaponIndex + 1 : -1;
                ApplyWeapon();
            }
        }

        public void Replay()
        {
            if (m_db == null || m_thn == null) return;
            if (m_run != null) StopCoroutine(m_run);
            DOTween.timeScale = 1f;
            m_db.ResetState();
            m_thn.ResetState();
            m_fx.Dim(m_dim, false, 0f);
            m_run = StartCoroutine(RunDemo());
        }

        // ---------------------------------------------------------------- Weapon

        private FighterWeapon CurrentWeapon =>
            m_dbWeapons != null && m_weaponIndex >= 0 && m_weaponIndex < m_dbWeapons.Length ? m_dbWeapons[m_weaponIndex] : null;

        private string WeaponName
        {
            get
            {
                FighterWeapon w = CurrentWeapon;
                return w != null && w.Sprite != null ? w.Name : null;
            }
        }

        private void ApplyWeapon()
        {
            if (m_db != null) m_db.SetWeapon(CurrentWeapon);
            if (m_weaponLabel != null)
            {
                string n = WeaponName;
                m_weaponLabel.text = string.IsNullOrEmpty(n) ? "Vũ khí: không" : "Vũ khí: " + n;
            }
        }

        private string Armed(string caption)
        {
            string n = WeaponName;
            return string.IsNullOrEmpty(n) ? caption : caption + " (" + n + ")";
        }

        // ---------------------------------------------------------------- Script

        private IEnumerator RunDemo()
        {
            SetCaption("");
            yield return new WaitForSeconds(m_startDelay);

            bool first = true;
            do
            {
                int wn = m_dbWeapons != null ? m_dbWeapons.Length : 0;
                if (!first && m_cycleWeapons && wn > 0)
                {
                    m_weaponIndex = (m_weaponIndex + 1) % wn;
                    ApplyWeapon();
                }
                first = false;

                SetCaption(Armed("1/4  Đầu Bự tấn công"));
                yield return DoAttack(m_db, m_thn, 120, DbAura);
                yield return new WaitForSeconds(0.6f);

                SetCaption("2/4  Trần Hạo Nam phản đòn");
                yield return DoAttack(m_thn, m_db, 120, ThnAura);
                yield return new WaitForSeconds(0.6f);

                SetCaption(Armed("3/4  Đầu Bự – đòn đặc biệt"));
                yield return DoSpecial(m_db, m_thn, 480, new Color(1f, 0.55f, 0.1f, 1f));
                yield return new WaitForSeconds(0.6f);

                SetCaption("4/4  Trần Hạo Nam – đòn đặc biệt");
                yield return DoSpecial(m_thn, m_db, 480, new Color(0.45f, 0.55f, 1f, 1f));
                yield return new WaitForSeconds(1.5f);
            }
            while (m_loop);

            SetCaption("HẾT DEMO");
        }

        private IEnumerator DoAttack(FighterView attacker, FighterView defender, int damage, Color tint)
        {
            attacker.transform.SetAsLastSibling();
            bool armed = attacker == m_db && m_db.HasWeapon;
            if (armed) damage += m_db.Weapon.BonusDamage;
            Sequence hurt = null;
            Sequence atk = attacker.PlayAttack(defender, () =>
            {
                hurt = defender.PlayHurt(false);
                Vector3 p = defender.HitPoint;
                if (armed) m_fx.SpawnSlash(p, m_db.Weapon.SlashColor, !attacker.FacingRight, false);
                m_fx.SpawnHitSpark(p, false);
                m_fx.ShowDamage(p + new Vector3(0f, 60f, 0f), damage, false);
                m_fx.ScreenShake(m_stage, 12f, 0.2f);
                m_fx.HitStop(0.06f);
            });
            yield return atk.WaitForCompletion();
            if (hurt != null && hurt.IsActive()) yield return hurt.WaitForCompletion();
        }

        private IEnumerator DoSpecial(FighterView attacker, FighterView defender, int damage, Color tint)
        {
            attacker.transform.SetAsLastSibling();
            m_fx.Dim(m_dim, true);
            bool armed = attacker == m_db && m_db.HasWeapon;
            if (armed) damage += m_db.Weapon.BonusDamage;
            Sequence hurt = null;
            Sequence sp = attacker.PlaySpecial(defender, () =>
            {
                hurt = defender.PlayHurt(true);
                Vector3 p = defender.HitPoint;
                if (armed) m_fx.SpawnSlash(p, m_db.Weapon.SlashColor, !attacker.FacingRight, true);
                m_fx.SpawnSpecialBurst(p, tint);
                m_fx.SpawnHitSpark(p, true);
                m_fx.ShowDamage(p + new Vector3(0f, 80f, 0f), damage, true);
                m_fx.FlashScreen(Color.white, 0.15f);
                m_fx.ScreenShake(m_stage, 30f, 0.4f);
                m_fx.HitStop(0.12f);
                m_fx.Dim(m_dim, false);
            });
            yield return sp.WaitForCompletion();
            if (hurt != null && hurt.IsActive()) yield return hurt.WaitForCompletion();
        }

        private void SetCaption(string text)
        {
            if (m_caption == null) return;
            m_caption.text = text;
            m_caption.DOKill();
            m_caption.rectTransform.localScale = Vector3.one * 1.15f;
            m_caption.rectTransform.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetTarget(m_caption).SetLink(m_caption.gameObject);
        }

        // ---------------------------------------------------------------- Build

        private static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private void Build()
        {
            var canvasGo = new GameObject("DemoCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            var root = (RectTransform)canvasGo.transform;

            // Background (envelope the screen, keep aspect)
            var bgRt = NewRect("Background", root);
            bgRt.anchorMin = bgRt.anchorMax = new Vector2(0.5f, 0.5f);
            bgRt.pivot = new Vector2(0.5f, 0.5f);
            var bg = bgRt.gameObject.AddComponent<Image>();
            bg.sprite = m_background;
            bg.color = m_background != null ? Color.white : new Color(0.12f, 0.1f, 0.18f, 1f);
            bg.raycastTarget = false;
            var fitter = bgRt.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = m_background != null ? m_background.rect.width / m_background.rect.height : 9f / 16f;

            // Stage (shakes)
            m_stage = NewRect("Stage", root);
            Stretch(m_stage);

            var dimRt = NewRect("Dim", m_stage);
            Stretch(dimRt);
            m_dim = dimRt.gameObject.AddComponent<Image>();
            m_dim.color = new Color(0f, 0f, 0f, 0f);
            m_dim.raycastTarget = false;

            m_db = BuildFighter("DauBu", m_stage, -m_fighterX, true, DbAura, m_dbIdle, m_dbAttack, m_dbSpecial, m_dbHurt,
                m_dbAttackDash, m_dbSpecialDash);
            m_thn = BuildFighter("TranHaoNam", m_stage, m_fighterX, false, ThnAura, m_thnIdle, m_thnAttack, m_thnSpecial, m_thnHurt,
                m_thnAttackDash, m_thnSpecialDash);

            // FX layer
            var fxRt = NewRect("FxLayer", root);
            Stretch(fxRt);
            m_fx = fxRt.gameObject.AddComponent<FighterFx>();
            m_fx.Configure(m_hitSpark, m_specialBurst, m_slash);
            m_fx.Font = m_font;

            // Caption
            var capRt = NewRect("Caption", root);
            capRt.anchorMin = new Vector2(0f, 1f);
            capRt.anchorMax = new Vector2(1f, 1f);
            capRt.pivot = new Vector2(0.5f, 1f);
            capRt.anchoredPosition = new Vector2(0f, -140f);
            capRt.sizeDelta = new Vector2(0f, 140f);
            m_caption = capRt.gameObject.AddComponent<TextMeshProUGUI>();
            if (m_font != null) m_caption.font = m_font;
            m_caption.alignment = TextAlignmentOptions.Center;
            m_caption.fontStyle = FontStyles.Bold;
            m_caption.fontSize = 64f;
            m_caption.color = Color.white;
            m_caption.outlineColor = new Color32(0, 0, 0, 255);
            m_caption.outlineWidth = 0.25f;
            m_caption.raycastTarget = false;

            // Label
            var lblRt = NewRect("Label", root);
            lblRt.anchorMin = new Vector2(0f, 1f);
            lblRt.anchorMax = new Vector2(1f, 1f);
            lblRt.pivot = new Vector2(0.5f, 1f);
            lblRt.anchoredPosition = new Vector2(0f, -50f);
            lblRt.sizeDelta = new Vector2(0f, 60f);
            var lbl = lblRt.gameObject.AddComponent<TextMeshProUGUI>();
            if (m_font != null) lbl.font = m_font;
            lbl.alignment = TextAlignmentOptions.Center;
            lbl.fontSize = 34f;
            lbl.color = new Color(1f, 1f, 1f, 0.7f);
            lbl.text = "PHƯƠNG ÁN B – DEMO";
            lbl.raycastTarget = false;

            // Weapon label
            var wlRt = NewRect("WeaponLabel", root);
            wlRt.anchorMin = new Vector2(0f, 1f);
            wlRt.anchorMax = new Vector2(1f, 1f);
            wlRt.pivot = new Vector2(0.5f, 1f);
            wlRt.anchoredPosition = new Vector2(0f, -95f);
            wlRt.sizeDelta = new Vector2(0f, 44f);
            m_weaponLabel = wlRt.gameObject.AddComponent<TextMeshProUGUI>();
            if (m_font != null) m_weaponLabel.font = m_font;
            m_weaponLabel.alignment = TextAlignmentOptions.Center;
            m_weaponLabel.fontSize = 30f;
            m_weaponLabel.color = new Color(1f, 0.9f, 0.5f, 0.85f);
            m_weaponLabel.text = "Vũ khí: không";
            m_weaponLabel.raycastTarget = false;
        }

        private FighterView BuildFighter(string name, Transform parent, float x, bool facingRight, Color aura,
            Sprite idle, Sprite attack, Sprite special, Sprite hurt, float attackDash, float specialDash)
        {
            var rt = NewRect(name, parent);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.3f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = Vector2.zero;
            rt.anchoredPosition = new Vector2(x, 0f);
            var view = rt.gameObject.AddComponent<FighterView>();
            view.SetMetrics(new Vector2(m_bodySize, m_bodySize), attackDash, specialDash);
            view.Configure(idle, attack, special, hurt, facingRight, aura, m_flashShader);
            if (name == "DauBu")
            {
                view.ConfigureSockets(
                    new WeaponSocket(new Vector2(660f, 305f), 75f),
                    new WeaponSocket(new Vector2(850f, 285f), 110f, -40f, true),
                    new WeaponSocket(new Vector2(815f, 245f), 120f, -60f, true),
                    new WeaponSocket(new Vector2(205f, 540f), -100f),
                    0.5f);
            }
            view.CaptureHome();
            return view;
        }
    }
}
