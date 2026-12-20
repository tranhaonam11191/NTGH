using UnityEngine;

namespace NTGH.Battle
{
    /// <summary>The pose sprites of a fighter. Only <see cref="Idle"/> is required; missing poses fall back to idle. <see cref="Attack2"/> is the optional signature attack.</summary>
    public class FighterPoseSet
    {
        public readonly Sprite Idle;
        public readonly Sprite Attack;
        public readonly Sprite Special;
        public readonly Sprite Hurt;
        public readonly Sprite Attack2;

        public FighterPoseSet(Sprite idle, Sprite attack, Sprite special, Sprite hurt, Sprite attack2 = null)
        {
            Idle = idle;
            Attack = attack;
            Special = special;
            Hurt = hurt;
            Attack2 = attack2;
        }

        public bool HasAttack => Attack != null;
        public bool HasSpecial => Special != null;
        public bool HasHurt => Hurt != null;
        public bool HasAttack2 => Attack2 != null;
    }
}
