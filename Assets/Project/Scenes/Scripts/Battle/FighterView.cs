using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace NTGH.Battle
{
    /// <summary>
    /// 2D fighting-game style fighter: pose swap + tween + flash. Art faces RIGHT;
    /// facingRight=false mirrors it. The RectTransform pivot is the point between the feet:
    /// the body is built upward from it. Missing attack/special/hurt sprites fall back to idle.
    /// </summary>
    public class FighterView : MonoBehaviour
    {
        /// <summary>Pose art is 1024 x 1024 with the feet on this row (from the top).</summary>
        public const float ArtSize = 1024f;
        public const float ArtFeetY = 990f;

        private static readonly int FlashColorId = Shader.PropertyToID("_FlashColor");
        private static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");
        private static readonly int FadeBottomId = Shader.PropertyToID("_FadeBottom");

        /// <summary>Fraction of the sprite height that fades out at the bottom for the square-portrait fallback.</summary>
        private const float FallbackFadeSize = 0.35f;

        [Header("Setup")]
        [SerializeField] private bool m_facingRight = true;
        [SerializeField] private Color m_auraColor = new Color(1f, 0.5f, 0.1f, 1f);
        [SerializeField] private Image m_body;
        [SerializeField] private Shader m_flashShader;
        [SerializeField] private Vector2 m_bodySize = new Vector2(900f, 900f);

        [Header("Distances (px)")]
        [SerializeField] private float m_attackDash = 220f;
        [SerializeField] private float m_specialDash = 320f;

        private FighterPoseSet m_poses;
        private FighterMove m_move = FighterMove.Lunge;
        private float m_attack2DashArt = 220f;
        private RectTransform m_rect;
        private RectTransform m_visual;
        private FighterPose m_pose = FighterPose.Idle;
        private Material m_flashMaterial;
        private Tween m_idleTween;
        private Sequence m_actionSeq;
        private Tween m_flashTween;
        private Vector2 m_home;
        private bool m_homeSet;
        private bool m_softBottom;

        public Color AuraColor => m_auraColor;
        public bool FacingRight { get => m_facingRight; set { m_facingRight = value; ApplyFacing(); } }
        public Vector2 HomePosition => m_home;
        public Vector2 BodySize => m_bodySize;
        public bool HasSignatureAttack => m_poses != null && m_poses.HasAttack2;
        public bool HasPoses => m_poses != null && m_poses.Idle != null;

        /// <summary>Distance from the bottom of the body rect to the feet line, at the current body size.</summary>
        public float FeetInset => (ArtSize - ArtFeetY) / ArtSize * m_bodySize.y;

        /// <summary>Signature dash at the current body size, so it follows stage relayouts.</summary>
        private float Attack2Dash => m_attack2DashArt * m_bodySize.y / ArtSize;

        private float Dir => m_facingRight ? 1f : -1f;

        /// <summary>World position of the chest (about 60% up the body, slightly toward the facing side).</summary>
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
            if (!m_homeSet) CaptureHome();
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

        /// <summary>Sets the poses (null set hides the body) and facing.</summary>
        public void Configure(FighterPoseSet poses, bool facingRight, Color aura, Shader flashShader, bool softBottom = false)
        {
            m_poses = poses;
            m_softBottom = softBottom;
            m_facingRight = facingRight;
            m_auraColor = aura;
            m_flashShader = flashShader;
            if (m_flashMaterial != null)
            {
                Destroy(m_flashMaterial);
                m_flashMaterial = null;
            }
            EnsureBuilt();
            ApplyFacing();
            SetPose(FighterPose.Idle);
            if (isActiveAndEnabled && m_idleTween == null && (m_actionSeq == null || !m_actionSeq.IsActive())) StartIdle();
        }

        /// <summary>Body size and dash distances (already in screen px); the visual is resized at once.</summary>
        public void SetMetrics(Vector2 bodySize, float attackDash, float specialDash)
        {
            m_bodySize = bodySize;
            m_attackDash = attackDash;
            m_specialDash = specialDash;
            if (m_visual != null) m_visual.sizeDelta = bodySize;
        }

        public void SetMetrics(float bodySize, float attackDash, float specialDash)
        {
            SetMetrics(new Vector2(bodySize, bodySize), attackDash, specialDash);
        }

        /// <summary>Movement and dash distance (1024-px art scale) of the signature attack.</summary>
        public void SetSignature(FighterMove move, float dashArt)
        {
            m_move = move;
            m_attack2DashArt = dashArt;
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
            Sprite idle = m_poses != null ? m_poses.Idle : null;
            Sprite s = idle;
            if (m_poses != null)
            {
                switch (pose)
                {
                    case FighterPose.Attack: s = m_poses.Attack; break;
                    case FighterPose.Special: s = m_poses.Special; break;
                    case FighterPose.Hurt: s = m_poses.Hurt; break;
                    case FighterPose.Attack2: s = m_poses.Attack2; break;
                }
            }
            if (s == null) s = idle;
            m_body.sprite = s;
            m_body.enabled = s != null;
            ApplySoftBottom(s);
        }

        /// <summary>Fades the bottom of a fallback portrait into transparency so it does not end in a hard line mid-body.</summary>
        private void ApplySoftBottom(Sprite s)
        {
            if (m_flashMaterial == null || !m_flashMaterial.HasProperty(FadeBottomId)) return;
            if (!m_softBottom || s == null || s.texture == null)
            {
                m_flashMaterial.SetVector(FadeBottomId, new Vector4(0f, 1f, 0f, 0f));
                return;
            }
            Rect r = s.textureRect;
            float h = Mathf.Max(1f, s.texture.height);
            m_flashMaterial.SetVector(FadeBottomId, new Vector4(r.yMin / h, r.yMax / h, FallbackFadeSize, 0f));
        }

        // ---------------------------------------------------------------- Actions

        public Sequence PlayAttack(FighterView target, Action onImpact)
        {
            return BuildStrike(FighterPose.Attack, m_attackDash, 0.09f, 0.12f, 0.18f, 0.25f, false, onImpact);
        }

        /// <summary>
        /// Signature attack (attack2 pose). <paramref name="onImpact"/> runs once per hit: three times for
        /// <see cref="FighterMove.Combo"/>, once for the others. Without the pose it plays the default attack.
        /// </summary>
        public Sequence PlaySignatureAttack(FighterView target, Action onImpact)
        {
            if (!HasSignatureAttack) return PlayAttack(target, onImpact);
            switch (m_move)
            {
                case FighterMove.Combo: return BuildCombo(onImpact);
                case FighterMove.Leap: return BuildLeap(onImpact);
                case FighterMove.Spin: return BuildSpin(onImpact);
                case FighterMove.Rise: return BuildRise(onImpact);
                default: return BuildStrike(FighterPose.Attack2, Attack2Dash, 0.09f, 0.12f, 0.18f, 0.25f, false, onImpact);
            }
        }

        public Sequence PlaySpecial(FighterView target, Action onImpact)
        {
            return BuildStrike(FighterPose.Special, m_specialDash, 0.10f, 0.6f, 0.35f, 0.30f, true, onImpact);
        }

        public Sequence PlayHurt(bool heavy)
        {
            BeginAction();
            float dir = Dir;
            float knock = heavy ? 90f : 45f;
            float total = heavy ? 0.9f : 0.6f;
            float returnT = 0.3f;
            float hold = total - 0.12f - returnT;
            bool noHurtSprite = m_poses == null || m_poses.Hurt == null;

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
            if (noHurtSprite)
            {
                // only an idle sprite: lean back so the hit still reads
                seq.Join(m_visual.DOLocalRotate(new Vector3(0f, 0f, dir * -(heavy ? 9f : 5f)), 0.12f).SetEase(Ease.OutQuad));
            }
            seq.AppendInterval(Mathf.Max(0f, hold));
            seq.Append(m_rect.DOAnchorPos(m_home, returnT).SetEase(Ease.OutQuad));
            if (noHurtSprite) seq.Join(m_visual.DOLocalRotate(Vector3.zero, returnT));
            seq.AppendCallback(EndAction);
            m_actionSeq = seq;
            return seq;
        }

        private Sequence BuildStrike(FighterPose pose, float dash, float dashTime,
            float windUp, float hold, float returnTime, bool special, Action onImpact)
        {
            BeginAction();
            float dir = Dir;
            float baseX = dir; // visual scale x sign
            var seq = DOTween.Sequence().SetLink(gameObject);

            if (!special)
            {
                // wind-up: back off + squash
                seq.Append(m_rect.DOAnchorPos(m_home + new Vector2(-dir * 25f, 0f), windUp).SetEase(Ease.OutQuad));
                seq.Join(m_visual.DOScale(new Vector3(baseX * 1.04f, 0.96f, 1f), windUp));
            }
            else
            {
                // charge: aura pulses + shake + scale up
                seq.AppendCallback(() => SetFlash(m_auraColor, 0f));
                seq.Append(DOVirtual.Float(0f, 1f, windUp, t =>
                {
                    float p = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f));
                    SetFlash(m_auraColor, p * 0.6f);
                }));
                seq.Join(m_visual.DOScale(new Vector3(baseX * 1.05f, 1.05f, 1f), windUp).SetEase(Ease.InOutSine));
                seq.Join(m_visual.DOShakeAnchorPos(windUp, 9f, 40, 90f, false, true));
                seq.Join(m_rect.DOAnchorPos(m_home + new Vector2(-dir * 15f, 0f), windUp).SetEase(Ease.OutQuad));
                seq.AppendCallback(() => SetFlash(m_auraColor, 0f));
            }

            seq.AppendCallback(() => SetPose(pose));
            seq.Append(m_rect.DOAnchorPos(m_home + new Vector2(dir * dash, 0f), dashTime).SetEase(Ease.OutQuad));
            seq.Join(m_visual.DOScale(new Vector3(baseX, 1f, 1f), dashTime));
            seq.AppendCallback(() => onImpact?.Invoke());
            seq.AppendInterval(hold);
            seq.AppendCallback(() => SetPose(FighterPose.Idle));
            seq.Append(m_rect.DOAnchorPos(m_home, returnTime).SetEase(Ease.OutQuad));
            seq.AppendCallback(EndAction);
            m_actionSeq = seq;
            return seq;
        }

        /// <summary>Crouch before a signature attack: back off and squash.</summary>
        private Sequence BeginSignature(float backOff, float squash, float time)
        {
            BeginAction();
            float dir = Dir;
            var seq = DOTween.Sequence().SetLink(gameObject);
            seq.Append(m_rect.DOAnchorPos(m_home + new Vector2(-dir * backOff, 0f), time).SetEase(Ease.OutQuad));
            seq.Join(m_visual.DOScale(new Vector3(dir * (2f - squash), squash, 1f), time).SetEase(Ease.OutQuad));
            return seq;
        }

        /// <summary>Back to idle and to the home position.</summary>
        private Sequence FinishSignature(Sequence seq, float returnTime)
        {
            seq.AppendCallback(() => SetPose(FighterPose.Idle));
            seq.Append(m_rect.DOAnchorPos(m_home, returnTime).SetEase(Ease.OutQuad));
            seq.AppendCallback(EndAction);
            m_actionSeq = seq;
            return seq;
        }

        private Sequence BuildCombo(Action onImpact)
        {
            const int hits = 3;
            float dir = Dir;
            Sequence seq = BeginSignature(25f, 0.96f, 0.1f);
            for (int i = 0; i < hits; i++)
            {
                bool last = i == hits - 1;
                FighterPose pose = i % 2 == 0 ? FighterPose.Attack2 : FighterPose.Attack;
                float reach = Attack2Dash * (0.8f + 0.1f * i);
                if (i > 0)
                {
                    // pull back a little between punches so each one reads as a new hit
                    seq.Append(m_rect.DOAnchorPos(m_home + new Vector2(dir * (reach - Attack2Dash * 0.25f), 0f), 0.05f).SetEase(Ease.OutQuad));
                }
                seq.AppendCallback(() => SetPose(pose));
                seq.Append(m_rect.DOAnchorPos(m_home + new Vector2(dir * reach, 0f), i == 0 ? 0.09f : 0.05f).SetEase(Ease.OutQuad));
                seq.Join(m_visual.DOScale(new Vector3(dir, 1f, 1f), 0.05f));
                seq.AppendCallback(() => onImpact?.Invoke());
                seq.AppendInterval(last ? 0.16f : 0.06f);
            }
            return FinishSignature(seq, 0.25f);
        }

        private Sequence BuildLeap(Action onImpact)
        {
            float dir = Dir;
            float height = m_bodySize.y * 0.14f;
            Sequence seq = BeginSignature(35f, 0.9f, 0.12f);
            seq.AppendCallback(() => SetPose(FighterPose.Attack2));
            // up and forward, hit near the top, then drop to the ground
            seq.Append(m_rect.DOAnchorPosX(m_home.x + dir * Attack2Dash, 0.2f).SetEase(Ease.OutSine));
            seq.Join(m_visual.DOAnchorPosY(height, 0.2f).SetEase(Ease.OutQuad));
            seq.Join(m_visual.DOScale(new Vector3(dir, 1f, 1f), 0.1f));
            seq.Join(m_visual.DOLocalRotate(new Vector3(0f, 0f, -dir * 6f), 0.2f).SetEase(Ease.OutQuad));
            seq.AppendCallback(() => onImpact?.Invoke());
            seq.AppendInterval(0.1f);
            seq.Append(m_visual.DOAnchorPosY(0f, 0.14f).SetEase(Ease.InQuad));
            seq.Join(m_visual.DOLocalRotate(Vector3.zero, 0.14f));
            return FinishSignature(seq, 0.25f);
        }

        private Sequence BuildSpin(Action onImpact)
        {
            const float spinTime = 0.24f;
            float dir = Dir;
            Sequence seq = BeginSignature(20f, 0.95f, 0.1f);
            // a flat sprite turns around by squeezing its width: front, edge, back, edge, front
            bool struck = false;
            seq.Append(DOVirtual.Float(0f, 1f, spinTime, t =>
            {
                float c = Mathf.Cos(t * Mathf.PI * 2f);
                float width = Mathf.Max(0.12f, Mathf.Abs(c)) * (c < 0f ? -1f : 1f);
                m_visual.localScale = new Vector3(dir * width, 1f, 1f);
                if (!struck && t >= 0.75f)
                {
                    struck = true;
                    SetPose(FighterPose.Attack2);
                }
            }).SetEase(Ease.InOutSine));
            seq.Join(m_rect.DOAnchorPos(m_home + new Vector2(dir * Attack2Dash, 0f), spinTime).SetEase(Ease.InQuad));
            seq.AppendCallback(() =>
            {
                m_visual.localScale = new Vector3(dir, 1f, 1f);
                SetPose(FighterPose.Attack2);
                onImpact?.Invoke();
            });
            seq.AppendInterval(0.2f);
            return FinishSignature(seq, 0.25f);
        }

        private Sequence BuildRise(Action onImpact)
        {
            float dir = Dir;
            float height = m_bodySize.y * 0.06f;
            Sequence seq = BeginSignature(15f, 0.88f, 0.14f);
            // slide in low, then stretch upward into the punch
            seq.Append(m_rect.DOAnchorPos(m_home + new Vector2(dir * Attack2Dash, 0f), 0.09f).SetEase(Ease.OutQuad));
            seq.AppendCallback(() => SetPose(FighterPose.Attack2));
            seq.Append(m_visual.DOScale(new Vector3(dir * 0.97f, 1.05f, 1f), 0.07f).SetEase(Ease.OutQuad));
            seq.Join(m_visual.DOAnchorPosY(height, 0.07f).SetEase(Ease.OutQuad));
            seq.AppendCallback(() => onImpact?.Invoke());
            seq.AppendInterval(0.14f);
            seq.Append(m_visual.DOAnchorPosY(0f, 0.1f).SetEase(Ease.InQuad));
            seq.Join(m_visual.DOScale(new Vector3(dir, 1f, 1f), 0.1f));
            return FinishSignature(seq, 0.25f);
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
            m_visual.anchoredPosition = Vector2.zero;
            m_visual.localRotation = Quaternion.identity;
            m_visual.localScale = new Vector3(Dir, 1f, 1f);
            SetFlash(Color.white, 0f);
        }

        private void EndAction()
        {
            m_rect.anchoredPosition = m_home;
            m_visual.anchoredPosition = Vector2.zero;
            m_visual.localRotation = Quaternion.identity;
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
            m_idleTween = null;
            m_actionSeq?.Kill();
            m_flashTween?.Kill();
            if (m_visual != null) m_visual.DOKill();
            if (m_rect != null) m_rect.DOKill();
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
                m_body.sprite = m_poses != null ? m_poses.Idle : null;
                m_body.enabled = m_body.sprite != null;
            }

            if (m_flashMaterial == null)
            {
                Shader sh = m_flashShader != null ? m_flashShader : Shader.Find("NTGH/BattleUIFlash");
                if (sh != null)
                {
                    m_flashMaterial = new Material(sh) { name = "FighterFlash (Instance)" };
                    m_body.material = m_flashMaterial;
                    SetFlash(Color.white, 0f);
                    ApplySoftBottom(m_body.sprite);
                }
            }
        }
    }
}
