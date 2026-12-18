using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.Demo
{
    /// <summary>
    /// 2D fighting-game style fighter: pose swap + tween + flash. Art faces RIGHT;
    /// set m_facingRight=false to mirror.
    /// </summary>
    public class FighterView : MonoBehaviour
    {
        private static readonly int FlashColorId = Shader.PropertyToID("_FlashColor");
        private static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");

        [Header("Poses")]
        [SerializeField] private Sprite m_idle;
        [SerializeField] private Sprite m_attack;
        [SerializeField] private Sprite m_special;
        [SerializeField] private Sprite m_hurt;

        [Header("Setup")]
        [SerializeField] private bool m_facingRight = true;
        [SerializeField] private Color m_auraColor = new Color(1f, 0.5f, 0.1f, 1f);
        [SerializeField] private Image m_body;
        [SerializeField] private Shader m_flashShader;
        [SerializeField] private Vector2 m_bodySize = new Vector2(900f, 900f);

        [Header("Distances (px)")]
        [SerializeField] private float m_attackDash = 220f;
        [SerializeField] private float m_specialDash = 320f;

        [Header("Weapon")]
        [SerializeField] private WeaponSocket m_socketIdle = new WeaponSocket();
        [SerializeField] private WeaponSocket m_socketAttack = new WeaponSocket();
        [SerializeField] private WeaponSocket m_socketSpecial = new WeaponSocket();
        [SerializeField] private WeaponSocket m_socketHurt = new WeaponSocket();
        [SerializeField] private float m_weaponScale = 0.5f;

        private const float ArtSize = 1024f;
        private const float WeaponGripX = 150f;

        private RectTransform m_rect;
        private RectTransform m_visual;
        private RectTransform m_weaponRect;
        private Image m_weaponImage;
        private FighterWeapon m_weapon;
        private FighterPose m_pose = FighterPose.Idle;
        private Material m_flashMaterial;
        private Tween m_idleTween;
        private Sequence m_actionSeq;
        private Tween m_flashTween;
        private Vector2 m_home;
        private bool m_homeSet;

        public Color AuraColor => m_auraColor;
        public bool FacingRight { get => m_facingRight; set { m_facingRight = value; ApplyFacing(); } }
        public Vector2 HomePosition => m_home;
        public FighterWeapon Weapon => m_weapon;
        public bool HasWeapon => m_weapon != null && m_weapon.Sprite != null;

        private float Dir => m_facingRight ? 1f : -1f;

        /// <summary>World position of the chest (about 60% up the body, slightly toward facing side).</summary>
        public Vector3 HitPoint
        {
            get
            {
                EnsureBuilt();
                float h = m_visual.rect.height;
                return m_visual.TransformPoint(new Vector3(60f, h * 0.6f, 0f));
            }
        }

        private void Awake()
        {
            EnsureBuilt();
        }

        private void Start()
        {
            CaptureHome();
            StartIdle();
        }

        private void OnDisable()
        {
            KillAll();
        }

        private void OnDestroy()
        {
            KillAll();
            if (m_flashMaterial != null)
            {
                Destroy(m_flashMaterial);
            }
        }

        /// <summary>Sets the pose sprites (used by the director when building at runtime).</summary>
        public void Configure(Sprite idle, Sprite attack, Sprite special, Sprite hurt, bool facingRight, Color aura, Shader flashShader)
        {
            m_idle = idle;
            m_attack = attack;
            m_special = special;
            m_hurt = hurt;
            m_facingRight = facingRight;
            m_auraColor = aura;
            m_flashShader = flashShader;
            m_flashMaterial = null;
            EnsureBuilt();
            ApplyFacing();
            SetPose(FighterPose.Idle);
        }

        /// <summary>Body size and dash distances; call before Configure so the Visual is built at this size.</summary>
        public void SetMetrics(Vector2 bodySize, float attackDash, float specialDash)
        {
            m_bodySize = bodySize;
            m_attackDash = attackDash;
            m_specialDash = specialDash;
            if (m_visual != null) m_visual.sizeDelta = bodySize;
            if (m_weaponRect != null) LayoutWeapon();
        }

        public void ConfigureSockets(WeaponSocket idle, WeaponSocket attack, WeaponSocket special, WeaponSocket hurt, float weaponScale)
        {
            m_socketIdle = idle ?? new WeaponSocket();
            m_socketAttack = attack ?? new WeaponSocket();
            m_socketSpecial = special ?? new WeaponSocket();
            m_socketHurt = hurt ?? new WeaponSocket();
            m_weaponScale = weaponScale;
            EnsureBuilt();
            LayoutWeapon();
            SetPose(m_pose);
        }

        /// <summary>Equips a weapon (null or empty sprite hides it).</summary>
        public void SetWeapon(FighterWeapon weapon)
        {
            EnsureBuilt();
            m_weapon = weapon;
            m_weaponImage.sprite = HasWeapon ? weapon.Sprite : null;
            LayoutWeapon();
            SetPose(m_pose);
        }

        private WeaponSocket SocketFor(FighterPose pose)
        {
            switch (pose)
            {
                case FighterPose.Attack: return m_socketAttack;
                case FighterPose.Special: return m_socketSpecial;
                case FighterPose.Hurt: return m_socketHurt;
                default: return m_socketIdle;
            }
        }

        private void LayoutWeapon()
        {
            if (m_weaponRect == null) return;
            float k = m_bodySize.x / ArtSize;
            m_weaponRect.sizeDelta = new Vector2(1024f, 256f) * (m_weaponScale * k);
        }

        private Vector2 PixelToLocal(Vector2 px)
        {
            return new Vector2((px.x - ArtSize * 0.5f) / ArtSize * m_bodySize.x, (ArtSize - px.y) / ArtSize * m_bodySize.y);
        }

        private void SnapWeapon(FighterPose pose, float extraAngle = 0f)
        {
            if (m_weaponRect == null) return;
            bool show = HasWeapon;
            if (m_weaponImage.enabled != show) m_weaponImage.enabled = show;
            if (!show) return;
            WeaponSocket sock = SocketFor(pose);
            m_weaponRect.anchoredPosition = PixelToLocal(sock.GripPx);
            m_weaponRect.localRotation = Quaternion.Euler(0f, 0f, sock.Angle + extraAngle);
        }

        private Tween WeaponAngleTween(float from, float to, float duration, Ease ease)
        {
            return DOVirtual.Float(from, to, duration, a => m_weaponRect.localRotation = Quaternion.Euler(0f, 0f, a))
                .SetEase(ease).SetTarget(m_weaponRect);
        }

        public void CaptureHome()
        {
            if (m_rect == null) m_rect = (RectTransform)transform;
            m_home = m_rect.anchoredPosition;
            m_homeSet = true;
        }

        /// <summary>Kills any running action and returns to the home position in idle.</summary>
        public void ResetState()
        {
            BeginAction();
            EndAction();
        }

        public void SetPose(FighterPose pose)
        {
            EnsureBuilt();
            m_pose = pose;
            Sprite s = pose switch
            {
                FighterPose.Attack => m_attack,
                FighterPose.Special => m_special,
                FighterPose.Hurt => m_hurt,
                _ => m_idle
            };
            if (s == null) s = m_idle;
            m_body.sprite = s;
            SnapWeapon(pose);
        }

        // ---------------------------------------------------------------- Actions

        public Sequence PlayAttack(FighterView target, Action onImpact)
        {
            return BuildStrike(m_attack, FighterPose.Attack, m_attackDash, 0.09f, 0.12f, 0.18f, 0.25f, false, onImpact);
        }

        public Sequence PlaySpecial(FighterView target, Action onImpact)
        {
            return BuildStrike(m_special, FighterPose.Special, m_specialDash, 0.10f, 0.6f, 0.35f, 0.30f, true, onImpact);
        }

        public Sequence PlayHurt(bool heavy)
        {
            BeginAction();
            float dir = Dir;
            float knock = heavy ? 90f : 45f;
            float total = heavy ? 0.9f : 0.6f;
            float returnT = 0.3f;
            float hold = total - 0.12f - returnT;

            var seq = DOTween.Sequence().SetLink(gameObject);
            seq.AppendCallback(() =>
            {
                SetPose(FighterPose.Hurt);
                m_flashTween?.Kill();
                SetFlash(Color.white, 1f);
                m_flashTween = DOVirtual.Float(1f, 0f, 0.15f, v => SetFlash(Color.white, v)).SetLink(gameObject);
            });
            seq.Append(m_rect.DOAnchorPos(m_home + new Vector2(-dir * knock, 0f), 0.12f).SetEase(Ease.OutQuad));
            seq.Join(m_visual.DOShakeAnchorPos(heavy ? 0.5f : 0.3f, heavy ? 28f : 14f, heavy ? 40 : 30, 90f, false, true));
            seq.AppendInterval(Mathf.Max(0f, hold));
            seq.Append(m_rect.DOAnchorPos(m_home, returnT).SetEase(Ease.OutQuad));
            seq.AppendCallback(EndAction);
            m_actionSeq = seq;
            return seq;
        }

        private Sequence BuildStrike(Sprite strikeSprite, FighterPose pose, float dash, float dashTime,
            float windUp, float hold, float returnTime, bool special, Action onImpact)
        {
            BeginAction();
            float dir = Dir;
            float baseX = dir; // visual scale x sign
            var seq = DOTween.Sequence().SetLink(gameObject);
            bool armed = HasWeapon;
            WeaponSocket strikeSock = SocketFor(pose);
            float idleAngle = m_socketIdle.Angle;

            if (!special)
            {
                // wind-up: back off + squash
                seq.Append(m_rect.DOAnchorPos(m_home + new Vector2(-dir * 25f, 0f), windUp).SetEase(Ease.OutQuad));
                seq.Join(m_visual.DOScale(new Vector3(baseX * 1.04f, 0.96f, 1f), windUp));
                if (armed) seq.Join(WeaponAngleTween(idleAngle, idleAngle + 15f, windUp, Ease.OutQuad));
            }
            else
            {
                // charge: aura pulses + shake + scale up
                seq.AppendCallback(() => SetFlash(m_auraColor, 0f));
                seq.Append(DOVirtual.Float(0f, 1f, windUp, t =>
                {
                    // 3 pulses 0 -> 0.6
                    float p = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f));
                    SetFlash(m_auraColor, p * 0.6f);
                }));
                seq.Join(m_visual.DOScale(new Vector3(baseX * 1.05f, 1.05f, 1f), windUp).SetEase(Ease.InOutSine));
                seq.Join(m_visual.DOShakeAnchorPos(windUp, 9f, 40, 90f, false, true));
                seq.Join(m_rect.DOAnchorPos(m_home + new Vector2(-dir * 15f, 0f), windUp).SetEase(Ease.OutQuad));
                if (armed) seq.Join(WeaponAngleTween(idleAngle, idleAngle + 15f, windUp, Ease.InOutSine));
                seq.AppendCallback(() => SetFlash(m_auraColor, 0f));
            }

            seq.AppendCallback(() => SetPose(pose));
            seq.Append(m_rect.DOAnchorPos(m_home + new Vector2(dir * dash, 0f), dashTime).SetEase(Ease.OutQuad));
            seq.Join(m_visual.DOScale(new Vector3(baseX, 1f, 1f), dashTime));
            if (armed && strikeSock.HasSwing)
            {
                seq.Join(WeaponAngleTween(strikeSock.Angle, strikeSock.SwingTo, dashTime + 0.06f, Ease.OutCubic));
            }
            seq.AppendCallback(() => onImpact?.Invoke());
            seq.AppendInterval(hold);
            seq.AppendCallback(() => SetPose(FighterPose.Idle));
            seq.Append(m_rect.DOAnchorPos(m_home, returnTime).SetEase(Ease.OutQuad));
            seq.AppendCallback(EndAction);
            m_actionSeq = seq;
            return seq;
        }

        // ---------------------------------------------------------------- Internals

        private void BeginAction()
        {
            EnsureBuilt();
            if (!m_homeSet) CaptureHome();
            m_idleTween?.Kill();
            m_idleTween = null;
            if (m_actionSeq != null && m_actionSeq.IsActive())
            {
                m_actionSeq.Kill();
            }
            m_flashTween?.Kill();
            m_visual.DOKill();
            m_rect.DOKill();
            if (m_weaponRect != null) m_weaponRect.DOKill();
            m_visual.anchoredPosition = Vector2.zero;
            m_visual.localScale = new Vector3(Dir, 1f, 1f);
            SetFlash(Color.white, 0f);
            SnapWeapon(m_pose);
        }

        private void EndAction()
        {
            m_rect.anchoredPosition = m_home;
            m_visual.anchoredPosition = Vector2.zero;
            m_visual.localScale = new Vector3(Dir, 1f, 1f);
            SetFlash(Color.white, 0f);
            SetPose(FighterPose.Idle);
            StartIdle();
        }

        private void StartIdle()
        {
            EnsureBuilt();
            m_idleTween?.Kill();
            float s = Dir;
            m_visual.localScale = new Vector3(s, 1f, 1f);
            m_idleTween = m_visual.DOScale(new Vector3(s * 1.01f, 1.02f, 1f), 1.2f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject);
        }

        private void KillAll()
        {
            m_idleTween?.Kill();
            m_actionSeq?.Kill();
            m_flashTween?.Kill();
            if (m_visual != null) m_visual.DOKill();
            if (m_rect != null) m_rect.DOKill();
            if (m_weaponRect != null) m_weaponRect.DOKill();
        }

        private void SetFlash(Color color, float amount)
        {
            if (m_flashMaterial == null) return;
            m_flashMaterial.SetColor(FlashColorId, color);
            m_flashMaterial.SetFloat(FlashAmountId, amount);
        }

        private void ApplyFacing()
        {
            if (m_visual == null) return;
            m_visual.localScale = new Vector3(Dir, 1f, 1f);
        }

        private void EnsureBuilt()
        {
            if (m_rect == null) m_rect = (RectTransform)transform;

            if (m_visual == null)
            {
                Transform existing = m_body != null ? m_body.transform.parent : transform.Find("Visual");
                if (existing != null && existing != transform)
                {
                    m_visual = (RectTransform)existing;
                }
                else
                {
                    var go = new GameObject("Visual", typeof(RectTransform));
                    m_visual = (RectTransform)go.transform;
                    m_visual.SetParent(m_rect, false);
                    m_visual.anchorMin = m_visual.anchorMax = new Vector2(0.5f, 0.5f);
                    m_visual.pivot = new Vector2(0.5f, 0f);
                    m_visual.sizeDelta = m_bodySize;
                    m_visual.anchoredPosition = Vector2.zero;
                }
            }

            if (m_body == null)
            {
                var go = new GameObject("Body", typeof(RectTransform), typeof(Image));
                var rt = (RectTransform)go.transform;
                rt.SetParent(m_visual, false);
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = rt.offsetMax = Vector2.zero;
                m_body = go.GetComponent<Image>();
                m_body.preserveAspect = true;
                m_body.raycastTarget = false;
                m_body.sprite = m_idle;
            }

            if (m_weaponRect == null)
            {
                Transform w = m_visual.Find("Weapon");
                if (w == null)
                {
                    var go = new GameObject("Weapon", typeof(RectTransform), typeof(Image));
                    w = go.transform;
                    w.SetParent(m_visual, false);
                }
                w.SetAsFirstSibling();
                m_weaponRect = (RectTransform)w;
                m_weaponRect.anchorMin = m_weaponRect.anchorMax = new Vector2(0.5f, 0f);
                m_weaponRect.pivot = new Vector2(WeaponGripX / ArtSize, 0.5f);
                m_weaponImage = w.GetComponent<Image>();
                m_weaponImage.raycastTarget = false;
                m_weaponImage.preserveAspect = false;
                m_weaponImage.enabled = false;
                LayoutWeapon();
            }

            if (m_flashMaterial == null)
            {
                Shader sh = m_flashShader != null ? m_flashShader : Shader.Find("NTGH/UIFlash");
                if (sh != null)
                {
                    m_flashMaterial = new Material(sh) { name = "FighterFlash (Instance)" };
                    m_body.material = m_flashMaterial;
                    SetFlash(Color.white, 0f);
                }
            }
        }
    }
}
