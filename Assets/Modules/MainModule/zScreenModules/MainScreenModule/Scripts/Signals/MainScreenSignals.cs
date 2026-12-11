using FlowIoC.BaseModule.Signals;

namespace Modules.MainModule.MainScreenModule.Signals
{
    public class MainScreenSignals : ISignalHolder
    {
        public MainScreenSignalsIncoming Incoming = new();
        public MainScreenSignalsOutgoing Outgoing = new();
    }

    public class MainScreenSignalsIncoming
    {
        public Signal OpenMainScreen = new();

        /// <summary>Sound was muted (true) or unmuted while the menu is up.</summary>
        public Signal<bool> ShowMuted = new();

        /// <summary>Vibration was turned on (true) or off while the menu is up.</summary>
        public Signal<bool> ShowVibration = new();

        /// <summary>Camera motion was turned on (true) or off while the menu is up.</summary>
        public Signal<bool> ShowCameraMotion = new();

        /// <summary>Graphics quality changed while the menu is up: Battery (0), Balanced (1), Ultra (2).</summary>
        public Signal<int> ShowGraphicsQuality = new();

        /// <summary>The zone the next run starts in and the furthest one reached, both from zero.</summary>
        public Signal<int, int> ShowStartZone = new();
    }

    public class MainScreenSignalsOutgoing
    {
        public Signal PlayClicked = new();
        public Signal ToggleAudioClicked = new();
        public Signal ToggleVibrationClicked = new();
        public Signal ToggleCameraMotionClicked = new();
        public Signal CollectionClicked = new();
        public Signal CycleGraphicsQualityClicked = new();
        public Signal LeaderboardClicked = new();
        public Signal AchievementsClicked = new();
        public Signal PreviousZoneClicked = new();
        public Signal NextZoneClicked = new();
    }
}
