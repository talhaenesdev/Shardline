using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.PlayGamesModule.Services;

namespace Modules.GameplayModule.Controllers
{
    internal class ShowAchievementsCommand : Command
    {
        [Inject] private IPlayGamesService _playGames { get; set; }

        public override void Execute() => _playGames.ShowAchievements();
    }
}
