using System;
using System.Threading.Tasks;
using FlowIoC.BaseModule.Controller;
using FlowIoC.ConsoleModule;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// Holds the sequence for the number of game seconds it is bound with. Game seconds, not real
    /// ones: while the run is paused the wait stands still too, so nothing ends behind the pause panel.
    /// </summary>
    internal class WaitSecondsCommand : Command<float>
    {
        public override async void Execute(float seconds)
        {
            Retain();

            try
            {
                float waited = 0f;
                while (waited < seconds)
                {
                    await Task.Yield();
                    waited += Time.deltaTime;
                }

                Release();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"WaitSecondsCommand threw while waiting: {exception}");
                Stop();
            }
        }
    }
}
