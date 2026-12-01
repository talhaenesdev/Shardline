using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Lives left, or the run already over: nothing to end, and the sequence stops.</summary>
    internal class JudgeLivesGoneCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }

        public override void Execute()
        {
            if (_runModel.IsRunning && _runModel.Lives <= 0)
                return;

            Retain();
            Stop();
        }
    }
}
