using System;
using System.Threading.Tasks;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using FlowIoC.ConsoleModule;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Briefly slows the world after a pane hit; overlapping hits share the active pause.</summary>
    internal class PlayHitPauseCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }

        public override async void Execute()
        {
            if (Time.timeScale < 0.99f)
                return;

            Retain();
            // Read before the await: the command goes back to its pool while it waits.
            IRunModel runModel = _runModel;
            Time.timeScale = 0.16f;
            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(42));
                // A pause pressed during the slow-down keeps the game frozen.
                Time.timeScale = runModel.IsPaused ? 0f : 1f;
                Release();
            }
            catch (Exception exception)
            {
                Time.timeScale = runModel.IsPaused ? 0f : 1f;
                FlowLogger.LogError($"PlayHitPauseCommand failed: {exception}");
                Stop();
            }
        }
    }
}
