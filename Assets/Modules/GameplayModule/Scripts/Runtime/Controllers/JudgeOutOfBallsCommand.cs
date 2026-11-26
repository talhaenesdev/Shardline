using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// Balls left, or the run already ended by another throw: nothing to end here, and the
    /// sequence stops.
    /// </summary>
    internal class JudgeOutOfBallsCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }

        public override void Execute()
        {
            if (_runModel.IsRunning && _runModel.Balls <= 0)
                return;

            Retain();
            Stop();
        }
    }
}
