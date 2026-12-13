using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    internal class ReportDistanceCommand : Command
    {
        [Inject]       private IRunModel       _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }

        public override void Execute()
        {
            // The world follows the camera's real distance; the HUD shows what this run has covered.
            _signals.Outgoing.DistanceChanged.Dispatch(_runModel.Distance);
            _signals.Outgoing.ScoreChanged.Dispatch(_runModel.RunDistance);
        }
    }
}
