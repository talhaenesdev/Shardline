using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// Ends the run where it stands, with no result: the player chose to leave. The frame tick stops
    /// and the balls in flight are cleared through RunEnded, like any other end of a run.
    /// </summary>
    internal class QuitRunCommand : Command
    {
        [Inject]       private IRunModel       _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }

        public override void Execute()
        {
            _runModel.End();
            _runModel.IsTicking = false;
            _signals.Outgoing.RunEnded.Dispatch();
        }
    }
}
