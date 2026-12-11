using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using FlowIoC.ConsoleModule;
using FlowIoC.ScreenModule.Service;
using Modules.GameplayModule.Shared.Data.UnityObjects;
using Modules.MainModule.MainScreenModule.ViewsMediators;

namespace Modules.MainModule.MainScreenModule.Controllers
{
    /// <summary>Opens the menu already showing the best distance, sound and quality Gameplay published.</summary>
    internal class OpenMainScreenCommand : Command
    {
        [Inject] private IScreenService   _screenService { get; set; }
        [Inject] private ISharedDataModel _sharedData    { get; set; }

        public override async void Execute()
        {
            Retain();

            FlowLogger.Log("Execute - OpenMainScreenCommand");
            RD_GameplayRecord record = _sharedData.GetScriptable<RD_GameplayRecord>();

            try
            {
                MainScreenView screen = await _screenService.Open<MainScreenView>().Show<MainScreenView>();

                if (screen == null)
                {
                    FlowLogger.LogError("OpenMainScreenCommand - the screen did not open.");
                    Stop();
                    return;
                }

                if (record != null)
                {
                    screen.ShowBest(record.BestDistance);
                    screen.ShowMuted(record.IsMuted);
                    screen.ShowVibration(record.IsVibrationOn);
                    screen.ShowCameraMotion(record.IsCameraMotionOn);
                    screen.ShowGraphicsQuality(record.GraphicsQuality);
                    screen.ShowStartZone(record.StartZone, record.BestZone);
                }

                Release();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"OpenMainScreenCommand threw while opening the screen: {exception}");
                Stop();
            }
        }
    }
}
