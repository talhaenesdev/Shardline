using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Enums;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>A power-up is over: the world runs at full speed again and the HUD lets it go.</summary>
    internal class EndPowerUpCommand : Command
    {
        [Inject]       private IRunModel       _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }

        public override void Execute()
        {
            _runModel.ClearPower();
            if (!_runModel.IsPaused)
                Time.timeScale = _runModel.BaseTimeScale;
            _signals.Outgoing.PowerUpChanged.Dispatch((int) PowerUp.None, 0f);
        }
    }
}
