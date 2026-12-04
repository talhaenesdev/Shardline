using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Tells the music how fast the run goes and how long the combo is, so its layers can follow.</summary>
    internal class DrawMusicCommand : Command
    {
        [Inject]       private IRunModel               _runModel        { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            float pace = Mathf.InverseLerp(RunConstants.MusicSlowSpeed, RunConstants.MusicFastSpeed, _runModel.Speed);
            _internalSignals.DrawMusic.Dispatch(pace, _runModel.Combo);
        }
    }
}
