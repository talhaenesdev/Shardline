using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Lets a frozen run carry on. Anything that is not frozen is left alone.</summary>
    internal class ResumeRunCommand : Command
    {
        [Inject]       private IRunModel       _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }

        public override void Execute()
        {
            if (!_runModel.IsPaused)
                return;

            _runModel.SetPaused(false);
            Time.timeScale = _runModel.BaseTimeScale;
            AudioListener.pause = false;
            _signals.Outgoing.RunPaused.Dispatch(false);
        }
    }
}
