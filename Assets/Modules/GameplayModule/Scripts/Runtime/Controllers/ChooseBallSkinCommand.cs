using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Shared.Data.UnityObjects;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// A tapped skin is worn if it is owned, bought and worn if the shards cover it, and otherwise
    /// nothing changes and the sequence ends here.
    /// </summary>
    internal class ChooseBallSkinCommand : Command
    {
        [Inject]      private ICollectionModel _collectionModel { get; set; }
        [Inject]      private ISharedDataModel _sharedData      { get; set; }
        [SignalParam] private int              _skin            { get; set; }

        public override void Execute()
        {
            CD_BallSkins skins = _sharedData.GetScriptable<CD_BallSkins>();
            bool known = skins != null && _skin >= 0 && _skin < skins.Skins.Count;
            bool chosen = known && (_collectionModel.Owns(_skin) || _collectionModel.TrySpend(skins.Skins[_skin].Price));
            if (!chosen)
            {
                Retain();
                Stop();
                return;
            }

            _collectionModel.Own(_skin);
            _collectionModel.Select(_skin);
        }
    }
}
