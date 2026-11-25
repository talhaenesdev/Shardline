using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.ShooterModule.Models;
using Modules.ShooterModule.Signals;

namespace Modules.ShooterModule.Controllers
{
    internal class LaunchBallsCommand : Command
    {
        [Inject]       private IShooterModel          _shooterModel    { get; set; }
        [InjectSignal] private ShooterInternalSignals _internalSignals { get; set; }
        [SignalParam]  private int                    _ballCount       { get; set; }

        public override void Execute() =>
            _internalSignals.LaunchBalls.Dispatch(_shooterModel.AimPoint, _ballCount);
    }
}
