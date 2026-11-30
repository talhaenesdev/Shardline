using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// Whatever froze before - a pause the player left by restarting or quitting - does not carry
    /// into what comes next: time and sound run again.
    /// </summary>
    internal class ClearPauseCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }

        public override void Execute()
        {
            _runModel.SetPaused(false);
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
}
