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

        /// <summary>The run was frozen (true) or carries on (false): show or hide the pause panel.</summary>
        public Signal<bool> ShowPaused = new();

        /// <summary>Lives left in the run: a drop flashes the screen.</summary>
        public Signal<int> ShowLives = new();

        /// <summary>The active power-up (0 none, 1 triple shot, 2 slow motion, 3 shield) and its seconds.</summary>
        public Signal<int, float> ShowPowerUp = new();

        /// <summary>Flash the banner for this checkpoint, counted from 1, under the zone's name.</summary>
        public Signal<int, string, bool> ShowCheckpoint = new();

        /// <summary>Flash the boss-down banner with the balls it paid.</summary>
        public Signal<int> ShowBossDefeated = new();

        /// <summary>Pop CLOSE! with the balls the near miss paid.</summary>
        public Signal<int> ShowNearMiss = new();
        public Signal<RunResultVO> ShowRunResult = new();
    }

    public class GameplayScreenSignalsOutgoing
    {
        public Signal ToggleAudio = new();
        public Signal CycleGraphicsQuality = new();
        public Signal Retry = new();
        public Signal Menu = new();

        /// <summary>The player pressed the pause button.</summary>
        public Signal Pause = new();

        /// <summary>The player pressed Resume on the pause panel.</summary>
        public Signal Resume = new();

        /// <summary>The player left a paused run for the main menu.</summary>
        public Signal QuitToMenu = new();
    }
}
