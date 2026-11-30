using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// Freezes a running run: time stops, so the camera, the balls in flight and the shards all hold
    /// where they are, and the sound pauses with them. A run that is over or already frozen stays as it is.
    /// </summary>
    internal class PauseRunCommand : Command
    {
        [Inject]       private IRunModel       _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }

        public override void Execute()
        {
            if (!_runModel.IsRunning || _runModel.IsPaused)
                return;

            _runModel.SetPaused(true);
            Time.timeScale = 0f;
            AudioListener.pause = true;
            _signals.Outgoing.RunPaused.Dispatch(true);
        }
    }
}
