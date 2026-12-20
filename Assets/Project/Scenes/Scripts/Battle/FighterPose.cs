namespace NTGH.Battle
{
    public enum FighterPose
    {
        Idle,
        Attack,
        Special,
        Hurt,
        Attack2
    }

    /// <summary>How a fighter's signature attack (the "attack2" pose) moves. Stored in CharacterData: append only.</summary>
    public enum FighterMove
    {
        /// <summary>Same lunge as the default attack.</summary>
        Lunge = 0,
        /// <summary>Three fast hits alternating the attack2 and attack poses.</summary>
        Combo = 1,
        /// <summary>Jumps in, strikes in the air, lands (flying kick, flying punch, flying knee).</summary>
        Leap = 2,
        /// <summary>Turns around once while stepping in, then strikes (spinning or roundhouse kick).</summary>
        Spin = 3,
        /// <summary>Crouches, then strikes upward with a small hop (uppercut).</summary>
        Rise = 4
    }
}
