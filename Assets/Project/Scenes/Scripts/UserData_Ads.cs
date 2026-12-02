using UnityEngine;

/// <summary>
/// Interstitial pacing: instead of showing an interstitial after every eligible win, one is shown
/// every <see cref="InterstitialMinGap"/>–<see cref="InterstitialMaxGap"/> wins (random).
/// </summary>
public partial class UserData
{
    #region Ads
    public const int InterstitialFirstLevelNumber = 4;
    public const int InterstitialMinGap = 2;
    public const int InterstitialMaxGap = 3;

    /// <summary>Eligible wins left before the next interstitial is due. 0 (default) = due at the next eligible win.</summary>
    public int interstitial_wins_until_next = 0;

    /// <summary>
    /// Counts one eligible win. Returns true when an interstitial is due now.
    /// The counter is not reset here: call <see cref="MarkInterstitialShown"/> only when an ad is actually shown,
    /// so a not-yet-loaded ad is retried at the next win.
    /// </summary>
    public bool RegisterWinForInterstitial(int completedLevelNumber)
    {
        if (completedLevelNumber < InterstitialFirstLevelNumber) return false;
        interstitial_wins_until_next = Mathf.Max(0, interstitial_wins_until_next - 1);
        return interstitial_wins_until_next == 0;
    }

    public void MarkInterstitialShown()
    {
        interstitial_wins_until_next = Random.Range(InterstitialMinGap, InterstitialMaxGap + 1);
    }
    #endregion
}
