using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Counts a slow-motion moment down in real time and restores the speed when it ends.</summary>
    internal class TickMomentCommand : Command
    {
        [Inject]       private IRunModel               _runModel        { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            if (!_runModel.TickMoment(Mathf.Min(Time.unscaledDeltaTime, 0.1f)))
                return;

            Time.timeScale = _runModel.BaseTimeScale;
            _internalSignals.MomentAudio.Dispatch(false);
        }
    }
}
