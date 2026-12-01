using System;
using FlowIoC.ConsoleModule;
#if UNITY_ANDROID && !UNITY_EDITOR
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif

namespace Modules.PlayGamesModule.Services
{
    internal sealed class PlayGamesService : IPlayGamesService
    {
        public bool IsSignedIn { get; private set; }

#if UNITY_ANDROID && !UNITY_EDITOR
        private bool _activated;

        private bool Activate()
        {
            if (string.IsNullOrEmpty(GameInfo.ApplicationId))
                return false;
            if (!_activated)
            {
                PlayGamesPlatform.Activate();
                _activated = true;
            }
            return true;
        }

        public void SignInSilently()
        {
            if (Activate())
                PlayGamesPlatform.Instance.Authenticate(status => IsSignedIn = status == SignInStatus.Success);
        }

        private void SignInThen(Action then)
        {
            if (!Activate())
                return;
            if (IsSignedIn)
            {
                then();
                return;
            }
            PlayGamesPlatform.Instance.ManuallyAuthenticate(status =>
            {
                IsSignedIn = status == SignInStatus.Success;
                if (IsSignedIn)
                    then();
            });
        }

        public void SubmitScore(string leaderboardId, long score)
        {
            if (IsSignedIn && !string.IsNullOrEmpty(leaderboardId))
                PlayGamesPlatform.Instance.ReportScore(score, leaderboardId, _ => { });
        }

        public void Unlock(string achievementId)
        {
            if (IsSignedIn && !string.IsNullOrEmpty(achievementId))
                PlayGamesPlatform.Instance.UnlockAchievement(achievementId, _ => { });
        }

        public void ShowLeaderboard(string leaderboardId) =>
            SignInThen(() => PlayGamesPlatform.Instance.ShowLeaderboardUI(leaderboardId));

        public void ShowAchievements() =>
            SignInThen(() => PlayGamesPlatform.Instance.ShowAchievementsUI());
#else
        public void SignInSilently() => FlowLogger.Log("Play Games is Android only - sign-in skipped");
        public void SubmitScore(string leaderboardId, long score) => FlowLogger.Log($"Play Games score {score} for {leaderboardId} skipped");
        public void Unlock(string achievementId) => FlowLogger.Log($"Play Games achievement {achievementId} skipped");
        public void ShowLeaderboard(string leaderboardId) => FlowLogger.Log("Play Games leaderboard skipped");
        public void ShowAchievements() => FlowLogger.Log("Play Games achievements skipped");
#endif
    }
}
