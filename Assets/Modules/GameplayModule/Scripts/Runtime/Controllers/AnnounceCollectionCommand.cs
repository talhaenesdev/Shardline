using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Shared.Data.UnityObjects;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Says the published collection changed, for a collection screen that is open.</summary>
    internal class AnnounceCollectionCommand : Command
    {
        [Inject]       private ISharedDataModel _sharedData { get; set; }
        [InjectSignal] private GameplaySignals  _signals    { get; set; }

        public override void Execute()
        {
            RD_GameplayRecord record = _sharedData.GetScriptable<RD_GameplayRecord>();
            if (record != null)
                _signals.Outgoing.CollectionChanged.Dispatch(record);
        }
    }
}
