using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using FlowIoC.ConsoleModule;
using FlowIoC.ScreenModule.Service;
using Modules.GameplayModule.CollectionScreenModule.ViewsMediators;
using Modules.GameplayModule.Shared.Data.UnityObjects;

namespace Modules.GameplayModule.CollectionScreenModule.Controllers
{
    /// <summary>Opens the collection and fills it from the published record and skin list before anyone sees it.</summary>
    internal class OpenCollectionScreenCommand : Command
    {
        [Inject] private IScreenService   _screenService { get; set; }
        [Inject] private ISharedDataModel _sharedData    { get; set; }

        public override async void Execute()
        {
            Retain();

            RD_GameplayRecord record = _sharedData.GetScriptable<RD_GameplayRecord>();
            CD_BallSkins skins = _sharedData.GetScriptable<CD_BallSkins>();
            if (record == null || skins == null)
            {
                // The shared data model has already reported the missing filing.
                Stop();
                return;
            }

            try
            {
                CollectionScreenView screen = await _screenService.Open<CollectionScreenView>().Show<CollectionScreenView>();
                if (screen == null)
                {
                    FlowLogger.LogError("OpenCollectionScreenCommand - the screen did not open.");
                    Stop();
                    return;
                }

                screen.ShowSkins(skins.Skins);
                screen.ShowCollection(record);
                Release();
            }
            catch (Exception exception)
            {
                FlowLogger.LogError($"OpenCollectionScreenCommand threw while opening the screen: {exception}");
                Stop();
            }
        }
    }
}
