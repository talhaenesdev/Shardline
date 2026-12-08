using FlowIoC.BaseModule.Signals;
using Modules.GameplayModule.Shared.Data.UnityObjects;

namespace Modules.GameplayModule.CollectionScreenModule.Signals
{
    public class CollectionScreenSignals : ISignalHolder
    {
        public CollectionScreenSignalsIncoming Incoming = new();
        public CollectionScreenSignalsOutgoing Outgoing = new();
    }

    public class CollectionScreenSignalsIncoming
    {
        public Signal OpenCollectionScreen = new();

        /// <summary>Shards, missions or skins changed while the screen is up: show the record again.</summary>
        public Signal<RD_GameplayRecord> ShowCollection = new();
    }

    public class CollectionScreenSignalsOutgoing
    {
        /// <summary>The player tapped this skin: wear it, or buy it first.</summary>
        public Signal<int> SkinClicked = new();

        /// <summary>The player tapped this upgrade: buy its next level.</summary>
        public Signal<int> UpgradeClicked = new();
    }
}
