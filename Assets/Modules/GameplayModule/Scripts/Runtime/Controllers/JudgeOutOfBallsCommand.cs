using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Balls left: the run goes on and the sequence ends here.</summary>
    internal class JudgeOutOfBallsCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }

        public override void Execute()
        {
            if (_runModel.Balls <= 0)
                return;

            Retain();
            Stop();
        }
    }
}
