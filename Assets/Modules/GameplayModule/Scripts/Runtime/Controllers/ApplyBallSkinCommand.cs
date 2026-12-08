using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Shared.Data.UnityObjects;
using Modules.GameplayModule.Shared.Data.ValueObjects;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Announces the colours of the skin the player wears, so the balls can take them.</summary>
    internal class ApplyBallSkinCommand : Command
    {
        [Inject]       private ICollectionModel _collectionModel { get; set; }
        [Inject]       private ISharedDataModel _sharedData      { get; set; }
        [InjectSignal] private GameplaySignals  _signals         { get; set; }

        public override void Execute()
        {
            CD_BallSkins skins = _sharedData.GetScriptable<CD_BallSkins>();
            if (skins == null || skins.Skins.Count == 0)
                return;

            int index = _collectionModel.SelectedSkin;
            BallSkinCVO skin = skins.Skins[index >= 0 && index < skins.Skins.Count ? index : 0];
            _signals.Outgoing.BallSkinChanged.Dispatch(skin.Ball, skin.Trail);
        }
    }
}
