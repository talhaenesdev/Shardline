using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>A pane broken during a run pays out; one broken after the run ended pays nothing.</summary>
    internal class AwardPaneBallsCommand : Command
    {
        [Inject]       private IRunModel       _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            if (!_runModel.IsRunning)
                return;

            _runModel.AddBalls(RunConstants.BallsPerPane);
            _runModel.RecordPane();
            _signals.Outgoing.BallsChanged.Dispatch(_runModel.Balls);
            _signals.Outgoing.ComboChanged.Dispatch(_runModel.Combo);
            _internalSignals.ImpactFeedback.Dispatch();
            _internalSignals.GlassAudio.Dispatch();
        }
    }
}
