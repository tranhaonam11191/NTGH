using NTGH.UI;
using SS.UI;
using UnityEngine;

namespace NTGH.FreeBattle
{
    /// <summary>
    /// Starts free battles and handles the result buttons (ĐẤU LẠI / ĐỔI ĐỘI HÌNH / VỀ HOME).
    /// A free battle costs a heart like a story level, pays the normal win reward and never advances the story.
    /// </summary>
    public static class FreeBattleSession
    {
        static FreeBattleSetup s_lastSetup;
        static bool s_loading;

        /// <summary>The setup of the battle being played (or the last one), kept for ĐẤU LẠI.</summary>
        public static FreeBattleSetup LastSetup => s_lastSetup;

        /// <summary>Saves the setup and loads the battle. Opens the buy-heart popup when the player has no heart.</summary>
        public static bool TryStart(FreeBattleSetup setup, Canvas callerCanvas = null, System.Action onHeartsUpdated = null)
        {
            if (s_loading || setup == null || !setup.IsReady) return false;

            User.RefreshHeartsAndSave();
            if (User.data != null && !User.data.HasHeart())
            {
                BuyHeartPopupController.Open(onHeartsUpdated: onHeartsUpdated, callerCanvas: callerCanvas);
                return false;
            }

            setup.Save();
            var level = setup.CreateBattleLevel();
            var playerLoadout = setup.BuildPlayerLoadout();
            if (level == null || !level.HasCombatants)
            {
                Debug.LogError("[FreeBattle] Both fighters need a character with positive HP.");
                return false;
            }

            s_lastSetup = setup;
            s_loading = true;
            Core.Init();
            Core.Load<GameController>(GameController.SCENE_NAME, onSceneLoaded: game =>
            {
                s_loading = false;
                game.SetupFreeBattle(level, playerLoadout);
            });
            return true;
        }

        /// <summary>ĐẤU LẠI: same teams. Without a heart the player goes back to the setup screen (it can buy hearts).</summary>
        public static void Retry(Canvas callerCanvas = null)
        {
            if (s_lastSetup == null)
            {
                ReturnToSetup();
                return;
            }

            User.RefreshHeartsAndSave();
            if (User.data != null && !User.data.HasHeart())
            {
                ReturnToSetup();
                return;
            }

            TryStart(s_lastSetup, callerCanvas);
        }

        /// <summary>ĐỔI ĐỘI HÌNH: back to Home with the setup screen open on top.</summary>
        public static void ReturnToSetup()
        {
            Core.Init();
            Core.Load<HomeController>("Home", onSceneLoaded: home => FreeBattleSetupController.Open(
                home != null ? home.GetComponentInChildren<Canvas>() : null));
        }

        public static void GoHome()
        {
            SOManager.LoadHome();
        }
    }
}
