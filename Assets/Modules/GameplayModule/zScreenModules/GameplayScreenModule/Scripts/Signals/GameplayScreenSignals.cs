using FlowIoC.BaseModule.Signals;
using Modules.GameplayModule.Shared.Data.ValueObjects;

namespace Modules.GameplayModule.GameplayScreenModule.Signals
{
    public class GameplayScreenSignals : ISignalHolder
    {
        public GameplayScreenSignalsIncoming Incoming = new();
        public GameplayScreenSignalsOutgoing Outgoing = new();
    }

    public class GameplayScreenSignalsIncoming
    {
        /// <summary>Open the run screen, showing this many balls from its first frame.</summary>
        public Signal<int> OpenGameplayScreen = new();

        /// <summary>The ball count changed while the screen is up.</summary>
        public Signal<int> ShowBalls = new();
        public Signal<float> ShowDistance = new();
        public Signal<int> ShowCombo = new();
        public Signal<int> ShowGraphicsQuality = new();

        /// <summary>Sound was muted (true) or unmuted while the screen is up.</summary>
        public Signal<bool> ShowMuted = new();
        public Signal<RunResultVO> ShowRunResult = new();
    }

    public class GameplayScreenSignalsOutgoing
    {
        public Signal ToggleAudio = new();
        public Signal CycleGraphicsQuality = new();
        public Signal Retry = new();
        public Signal Menu = new();
    }
}
