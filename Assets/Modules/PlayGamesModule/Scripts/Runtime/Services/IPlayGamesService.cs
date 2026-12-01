namespace Modules.PlayGamesModule.Services
{
    /// <summary>
    /// Google Play Games for whoever calls it: a silent sign-in at launch, scores, achievements and
    /// Play Games' own lists. Every call answers quietly where there is no Play Games - the Editor,
    /// a phone without it, a player who declined, or a build before the app id is set up.
    /// </summary>
    public partial interface IPlayGamesService
    {
        bool IsSignedIn { get; }

        /// <summary>Signs in without UI; Play Games does this on launch for a returning player.</summary>
        void SignInSilently();

        void SubmitScore(string leaderboardId, long score);
        void Unlock(string achievementId);

        /// <summary>Shows Play Games' board, signing in first with UI if the player is not.</summary>
        void ShowLeaderboard(string leaderboardId);
        void ShowAchievements();
    }
}
