using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>A throw costs one ball, however many balls leave in it.</summary>
    internal class SpendShotCommand : Command
    {
        [Inject]       private IRunModel       _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            _runModel.SpendBall();
            if (_runModel.RegisterShot())
                _signals.Outgoing.ComboChanged.Dispatch(_runModel.Combo);
            _signals.Outgoing.BallsChanged.Dispatch(_runModel.Balls);
            _signals.Outgoing.ShotGranted.Dispatch(_runModel.BallsPerShot);
            _internalSignals.ShotAudio.Dispatch();
        }
    }
}
