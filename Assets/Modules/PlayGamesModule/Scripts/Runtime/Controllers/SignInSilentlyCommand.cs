using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.PlayGamesModule.Services;

namespace Modules.PlayGamesModule.Controllers
{
    internal class SignInSilentlyCommand : Command
    {
        [Inject] private IPlayGamesService _playGames { get; set; }

        public override void Execute() => _playGames.SignInSilently();
    }
}
