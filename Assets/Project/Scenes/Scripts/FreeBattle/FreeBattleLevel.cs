using UnityEngine;

namespace NTGH.FreeBattle
{
    /// <summary>
    /// The player's level in the free battle mode: every finished battle pays EXP, a win more than a loss.
    /// It is a record of play only and never changes battle stats. Saved in UserData_FreeBattle.
    /// </summary>
    public static class FreeBattleLevel
    {
        public const int MaxLevel = 99;
        public const int WinExp = 50;
        public const int LoseExp = 15;

        public struct Gain
        {
            public int Exp;
            public bool LeveledUp;
        }

        /// <summary>EXP needed to leave a level: 100, 150, 200…</summary>
        public static int ExpToNext(int level) => 100 + 50 * (Mathf.Max(1, level) - 1);

        static UserData Data
        {
            get
            {
                User.EnsureLoaded();
                if (User.data != null) User.data.EnsureFreeBattleDefaults();
                return User.data;
            }
        }

        public static int Level => Data != null ? Data.free_battle_level : 1;
        public static bool IsMax => Level >= MaxLevel;
        public static float Progress => IsMax ? 1f : Mathf.Clamp01((float)Data.free_battle_exp / ExpToNext(Level));

        public static string LevelText => Localizes.Format(LocalizedKey.FREE_BATTLE_LEVEL_FORMAT, Level);
        public static string ExpText => IsMax ? "MAX" : $"{Data.free_battle_exp}/{ExpToNext(Level)}";

        /// <summary>Pays the EXP of a finished battle. Call once per battle; the caller saves.</summary>
        public static Gain AddBattleExp(bool win)
        {
            var gain = new Gain();
            var data = Data;
            if (data == null || data.free_battle_level >= MaxLevel) return gain;

            gain.Exp = win ? WinExp : LoseExp;
            data.free_battle_exp += gain.Exp;
            while (data.free_battle_level < MaxLevel && data.free_battle_exp >= ExpToNext(data.free_battle_level))
            {
                data.free_battle_exp -= ExpToNext(data.free_battle_level);
                data.free_battle_level++;
                gain.LeveledUp = true;
            }
            return gain;
        }

        /// <summary>The EXP bar shown on the battle result popups.</summary>
        public static NTGH.UI.PopupProgress ToProgress(Gain gain)
        {
            string level = gain.LeveledUp
                ? Localizes.Format(LocalizedKey.FREE_BATTLE_LEVEL_UP_FORMAT, Level)
                : LevelText;
            string exp = gain.Exp > 0 ? $"   <color=#FFD147>{Localizes.Format(LocalizedKey.FREE_BATTLE_EXP_GAIN_FORMAT, gain.Exp)}</color>" : string.Empty;
            return new NTGH.UI.PopupProgress($"{level}{exp}   {ExpText}", Progress);
        }
    }
}
