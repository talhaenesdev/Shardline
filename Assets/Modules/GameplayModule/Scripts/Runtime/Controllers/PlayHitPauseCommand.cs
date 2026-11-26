using System;
using System.Threading.Tasks;
using FlowIoC.BaseModule.Controller;
using FlowIoC.ConsoleModule;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Briefly slows the world after a pane hit; overlapping hits share the active pause.</summary>
    internal class PlayHitPauseCommand : Command
    {
        public override async void Execute()
        {
            if (Time.timeScale < 0.99f)
                return;

            Retain();
            Time.timeScale = 0.16f;
            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(42));
                Time.timeScale = 1f;
                Release();
            }
            catch (Exception exception)
            {
                Time.timeScale = 1f;
                FlowLogger.LogError($"PlayHitPauseCommand failed: {exception}");
                Stop();
            }
        }
    }
}
