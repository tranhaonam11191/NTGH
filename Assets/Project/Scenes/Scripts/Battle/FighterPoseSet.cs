using UnityEngine;

namespace NTGH.Battle
{
    /// <summary>The four pose sprites of a fighter. Only <see cref="Idle"/> is required; missing poses fall back to idle.</summary>
    public class FighterPoseSet
    {
        public readonly Sprite Idle;
        public readonly Sprite Attack;
        public readonly Sprite Special;
        public readonly Sprite Hurt;

        public FighterPoseSet(Sprite idle, Sprite attack, Sprite special, Sprite hurt)
        {
            Idle = idle;
            Attack = attack;
            Special = special;
            Hurt = hurt;
        }

        public bool HasAttack => Attack != null;
        public bool HasSpecial => Special != null;
        public bool HasHurt => Hurt != null;
    }
}
