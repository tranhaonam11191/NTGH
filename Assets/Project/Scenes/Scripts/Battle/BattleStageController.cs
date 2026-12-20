using System;
using UnityEngine;

namespace NTGH.Battle
{
    /// <summary>
    /// Glue between <see cref="GameController"/> and the stage: configures the two fighters and the background at
    /// battle start, then plays attack / special / hurt animations with sparks, shake and hit-stop.
    /// Every entry point is null-safe: without views in the scene the battle runs as before.
    /// </summary>
    public class BattleStageController : MonoBehaviour
    {
        [Header("Scene refs")]
        [SerializeField] private StageView m_stage;
        [SerializeField] private FighterView m_playerFighter;
        [SerializeField] private FighterView m_enemyFighter;
        [SerializeField] private FighterFx m_fx;
        [Tooltip("Rect shaken on heavy hits (usually the stage band).")]
        [SerializeField] private RectTransform m_shakeTarget;

        [Header("Assets")]
        [SerializeField] private Shader m_flashShader;
        [SerializeField] private Sprite m_hitSpark;
        [SerializeField] private Sprite m_specialBurst;
        [SerializeField] private Sprite m_slash;
        [Tooltip("Used when the level has no stageBackground.")]
        [SerializeField] private Sprite m_defaultBackground;
        [SerializeField, Range(0f, 1f)] private float m_defaultGroundY = 0.05f;

        [Header("Feel")]
        [SerializeField] private float m_weaponHitMinInterval = 0.25f;
        [Tooltip("Chance that a normal attack uses the fighter's signature move instead of the default one.")]
        [SerializeField, Range(0f, 1f)] private float m_signatureChance = 0.5f;

        private float m_lastWeaponHitTime = -10f;
        private bool m_ready;

        public bool IsReady => m_ready;
        public StageView Stage => m_stage;

        /// <summary>World rect of a fighter (for aiming effects), or null.</summary>
        public RectTransform GetFighterRect(bool player)
        {
            FighterView f = player ? m_playerFighter : m_enemyFighter;
            return f != null ? (RectTransform)f.transform : null;
        }

        /// <summary>Configures the stage for a battle. Missing poses fall back to the avatar as an idle-only sprite.</summary>
        public void Begin(LevelData level, CharacterData player, CharacterData enemy, Sprite playerAvatar, Sprite enemyAvatar)
        {
            if (m_stage == null || m_playerFighter == null || m_enemyFighter == null) return;

            Sprite bg = level != null && level.stageBackground != null ? level.stageBackground : m_defaultBackground;
            float groundY = level != null && level.stageBackground != null ? level.stageGroundY : m_defaultGroundY;

            m_playerFighter.Configure(BuildPoses(player, playerAvatar), true, AuraOf(player), m_flashShader, !HasPoseArt(player));
            m_enemyFighter.Configure(BuildPoses(enemy, enemyAvatar), false, AuraOf(enemy), m_flashShader, !HasPoseArt(enemy));

            if (m_fx != null) m_fx.Configure(m_hitSpark, m_specialBurst, m_slash);

            m_stage.Setup(bg, groundY, m_playerFighter, m_enemyFighter, DashOf(player), DashOf(enemy));
            SetSignature(m_playerFighter, player);
            SetSignature(m_enemyFighter, enemy);
            m_playerFighter.ResetState();
            m_enemyFighter.ResetState();
            m_ready = true;
        }

        private static bool HasPoseArt(CharacterData data)
        {
            FighterPoseSet poses = data != null ? data.FighterPoses : null;
            return poses != null && poses.Idle != null;
        }

        private static FighterPoseSet BuildPoses(CharacterData data, Sprite avatar)
        {
            FighterPoseSet poses = data != null ? data.FighterPoses : null;
            if (poses != null && poses.Idle != null) return poses;
            return avatar != null ? new FighterPoseSet(avatar, null, null, null) : null;
        }

        private static Color AuraOf(CharacterData data)
        {
            return data != null ? data.FighterAuraColor : new Color(1f, 0.5f, 0.1f, 1f);
        }

        private static Vector2 DashOf(CharacterData data)
        {
            return data != null ? new Vector2(data.FighterAttackDash, data.FighterSpecialDash) : Vector2.zero;
        }

        private static void SetSignature(FighterView fighter, CharacterData data)
        {
            if (data == null) return;
            fighter.SetSignature(data.FighterAttack2Move, data.FighterAttack2Dash);
        }

        /// <summary>
        /// Normal attack: plays the default move or the fighter's signature move at random; the target is hurt at impact.
        /// Visual only: damage is applied once by <see cref="GameController"/>, even when the move has several hits.
        /// </summary>
        public void PlayAttack(bool attackerIsPlayer)
        {
            if (!m_ready) return;
            FighterView attacker = attackerIsPlayer ? m_playerFighter : m_enemyFighter;
            FighterView target = attackerIsPlayer ? m_enemyFighter : m_playerFighter;
            attacker.transform.SetAsLastSibling();
            Action onImpact = () => Impact(attacker, target, false);
            if (attacker.HasSignatureAttack && UnityEngine.Random.value < m_signatureChance)
                attacker.PlaySignatureAttack(target, onImpact);
            else
                attacker.PlayAttack(target, onImpact);
        }

        /// <summary>Special move: the attacker plays the special pose, the target takes a heavy hit.</summary>
        public void PlaySpecial(bool attackerIsPlayer)
        {
            if (!m_ready) return;
            FighterView attacker = attackerIsPlayer ? m_playerFighter : m_enemyFighter;
            FighterView target = attackerIsPlayer ? m_enemyFighter : m_playerFighter;
            attacker.transform.SetAsLastSibling();
            attacker.PlaySpecial(target, () => Impact(attacker, target, true));
        }

        /// <summary>A flying weapon sword landed: light hurt on the target, throttled so volleys do not stutter.</summary>
        public void PlayWeaponHit(bool targetIsPlayer)
        {
            if (!m_ready || Time.unscaledTime - m_lastWeaponHitTime < m_weaponHitMinInterval) return;
            m_lastWeaponHitTime = Time.unscaledTime;
            FighterView target = targetIsPlayer ? m_playerFighter : m_enemyFighter;
            target.PlayHurt(false);
            if (m_fx != null) m_fx.SpawnHitSpark(target.HitPoint, false);
        }

        private void Impact(FighterView attacker, FighterView target, bool heavy)
        {
            if (target == null) return;
            target.PlayHurt(heavy);
            if (m_fx == null) return;
            Vector3 p = target.HitPoint;
            if (heavy)
            {
                m_fx.SpawnSpecialBurst(p, attacker.AuraColor);
                m_fx.SpawnHitSpark(p, true);
                m_fx.FlashScreen(Color.white, 0.15f);
                m_fx.ScreenShake(ShakeRect, 30f, 0.4f);
                m_fx.HitStop(0.12f);
            }
            else
            {
                m_fx.SpawnHitSpark(p, false);
                m_fx.ScreenShake(ShakeRect, 12f, 0.2f);
                m_fx.HitStop(0.06f);
            }
        }

        private RectTransform ShakeRect => m_shakeTarget != null ? m_shakeTarget : (m_stage != null ? (RectTransform)m_stage.transform : null);
    }
}
