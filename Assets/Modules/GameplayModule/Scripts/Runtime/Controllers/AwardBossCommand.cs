using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>A broken boss pays a heap of balls and counts as a pane in the combo.</summary>
    internal class AwardBossCommand : Command
    {
        [Inject]       private IRunModel               _runModel        { get; set; }
        [InjectSignal] private GameplaySignals         _signals         { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            if (!_runModel.IsRunning)
            {
                Retain();
                Stop();
                return;
            }

            _runModel.AddBalls(RunConstants.BallsPerBoss);
            _runModel.RecordPane();
            _runModel.RecordBoss();
            _signals.Outgoing.BallsChanged.Dispatch(_runModel.Balls);
            _signals.Outgoing.ComboChanged.Dispatch(_runModel.Combo);
            _signals.Outgoing.BossDefeated.Dispatch(RunConstants.BallsPerBoss);
            _internalSignals.ImpactFeedback.Dispatch();
            _internalSignals.GlassAudio.Dispatch();
        }
    }
}
