using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>The world slows for a breath; the tick brings it back in real time.</summary>
    internal class StartMomentCommand : Command
    {
        [Inject]       private IRunModel               _runModel        { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            if (!_runModel.IsRunning)
                return;

            _runModel.StartMoment(RunConstants.MomentSeconds);
            if (!_runModel.IsPaused)
                Time.timeScale = _runModel.BaseTimeScale;
            _internalSignals.MomentAudio.Dispatch(true);
        }
    }
}
