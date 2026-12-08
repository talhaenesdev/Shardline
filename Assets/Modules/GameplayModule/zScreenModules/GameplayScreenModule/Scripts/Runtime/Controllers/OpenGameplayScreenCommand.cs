using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Shared.Data.UnityObjects;
using FlowIoC.ConsoleModule;
using FlowIoC.ScreenModule.Service;
using Modules.GameplayModule.GameplayScreenModule.ViewsMediators;

namespace Modules.GameplayModule.GameplayScreenModule.Controllers
{
    internal class OpenGameplayScreenCommand : Command
    {
        [Inject]      private IScreenService   _screenService { get; set; }
        [Inject]      private ISharedDataModel _sharedData    { get; set; }
        [SignalParam] private int              _balls         { get; set; }

        /// <summary>
        /// Three ways out, and every one of them resolves the retain: the screen opened, the screen
        /// came back null, and the await threw. A retain nobody resolves hangs the group for ever,
        /// with no timeout and nothing logged.
        /// </summary>
        public override async void Execute()
        {
            Retain();

            FlowLogger.Log("Execute - OpenGameplayScreenCommand");
            int balls = _balls;
            RD_GameplayRecord record = _sharedData.GetScriptable<RD_GameplayRecord>();

            try
            {
                GameplayScreenView screen = await _screenService.Open<GameplayScreenView>().Show<GameplayScreenView>();

                if (screen == null)
                {
                    FlowLogger.LogError("OpenGameplayScreenCommand - the screen did not open.");
                    Stop();
                    return;
                }

                screen.ShowBalls(balls);
                if (record != null)
                {
                    screen.ShowMuted(record.IsMuted);
                    screen.ShowGraphicsQuality(record.GraphicsQuality);
                    screen.ShowLifeSlots(record.StartLives);
                }

                Release();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"OpenGameplayScreenCommand threw while opening the screen: {exception}");
                Stop();
            }
        }
    }
}
