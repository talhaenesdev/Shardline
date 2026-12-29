using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>A near miss during a run pays a ball. It broke nothing, so the combo stays where it is.</summary>
    internal class AwardNearMissCommand : Command
    {
        [Inject]       private IRunModel       _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }

        public override void Execute()
        {
            if (!_runModel.IsRunning)
                return;

            _runModel.AddBalls(RunConstants.BallsPerNearMiss);
            _signals.Outgoing.BallsChanged.Dispatch(_runModel.Balls);
            _signals.Outgoing.NearMissed.Dispatch(RunConstants.BallsPerNearMiss);
        }
    }
}
