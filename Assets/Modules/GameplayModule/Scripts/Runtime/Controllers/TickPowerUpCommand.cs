using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Counts the power-up down in real time, so slow motion does not stretch its own clock.</summary>
    internal class TickPowerUpCommand : Command
    {
        [Inject]       private IRunModel               _runModel        { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            if (_runModel.TickPower(Time.unscaledDeltaTime))
                _internalSignals.PowerUpExpired.Dispatch();
        }
    }
}
