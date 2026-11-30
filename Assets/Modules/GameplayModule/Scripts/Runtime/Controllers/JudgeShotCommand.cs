using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>No run, or no ball left: the shot is refused and the sequence ends here.</summary>
    internal class JudgeShotCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }

        public override void Execute()
        {
            if (_runModel.IsRunning && !_runModel.IsPaused && _runModel.Balls > 0)
                return;

            Retain();
            Stop();
        }
    }
}
