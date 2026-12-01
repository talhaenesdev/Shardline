using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Data.UnityObjects;
using Modules.PlayGamesModule.Services;

namespace Modules.GameplayModule.Controllers
{
    internal class ShowLeaderboardCommand : Command
    {
        [Inject] private IPlayGamesService _playGames  { get; set; }
        [Inject] private ISharedDataModel  _sharedData { get; set; }

        public override void Execute() =>
            _playGames.ShowLeaderboard(_sharedData.GetScriptable<CD_PlayGamesIds>().LongestRun);
    }
}
