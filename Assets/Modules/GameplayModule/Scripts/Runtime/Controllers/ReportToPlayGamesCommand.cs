using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Data.UnityObjects;
using Modules.PlayGamesModule.Services;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Sends the saved best to the leaderboard and unlocks every achievement the totals reached.</summary>
    internal class ReportToPlayGamesCommand : Command
    {
        [Inject] private IPlayGamesService _playGames  { get; set; }
        [Inject] private ISharedDataModel  _sharedData { get; set; }

        public override void Execute()
        {
            if (!_playGames.IsSignedIn)
                return;

            var ids      = _sharedData.GetScriptable<CD_PlayGamesIds>();
            var progress = _sharedData.GetScriptable<SD_ShardlineProgress>();

            _playGames.SubmitScore(ids.LongestRun, (long)progress.BestDistance);

            if (progress.BestDistance >= 100f)  _playGames.Unlock(ids.Reach100m);
            if (progress.BestDistance >= 500f)  _playGames.Unlock(ids.Reach500m);
            if (progress.BestDistance >= 1000f) _playGames.Unlock(ids.Reach1000m);
            if (progress.BestCombo     >= 20)   _playGames.Unlock(ids.Combo20);
            if (progress.TotalPanes    >= 1000) _playGames.Unlock(ids.Panes1000);
            if (progress.TotalCrystals >= 50)   _playGames.Unlock(ids.Crystals50);
            if (progress.TotalRuns     >= 100)  _playGames.Unlock(ids.Runs100);
        }
    }
}
