using System;
using System.Threading.Tasks;
using FlowIoC.BaseModule.Controller;
using FlowIoC.ConsoleModule;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Holds the sequence for the number of seconds it is bound with.</summary>
    internal class WaitSecondsCommand : Command<float>
    {
        public override async void Execute(float seconds)
        {
            Retain();

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(seconds));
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
