using FlowIoC.BaseModule.Signals;
using Modules.GameplayModule.Shared.Data.ValueObjects;

namespace Modules.GameplayModule.Signals
{
    public class GameplaySignals : ISignalHolder
    {
        public GameplaySignalsIncoming Incoming = new();
        public GameplaySignalsOutgoing Outgoing = new();
    }

    public class GameplaySignalsIncoming
    {
        /// <summary>Begin a fresh run: full ball count, camera back at the start.</summary>
        public Signal StartRun = new();

        /// <summary>The player wants to throw. The run decides whether there is a ball to spend.</summary>
        public Signal RequestShot = new();

        /// <summary>A pane broke: the run pays balls for it.</summary>
        public Signal AwardPaneBalls = new();
        public Signal ToggleAudio = new();
        public Signal CycleGraphicsQuality = new();
    }

    public class GameplaySignalsOutgoing
    {
        /// <summary>A run has begun with this many balls.</summary>
        public Signal<int> RunStarted = new();

        /// <summary>A shot was allowed: this many balls leave in one throw.</summary>
        public Signal<int> ShotGranted = new();

        /// <summary>The number of balls the player has left.</summary>
        public Signal<int> BallsChanged = new();

        /// <summary>How far along the run the camera is. Sent every frame of a run.</summary>
        public Signal<float> DistanceChanged = new(hideCommandLog: true);

        /// <summary>Consecutive panes broken in the current run.</summary>
        public Signal<int> ComboChanged = new();
        public Signal<bool> AudioMuteChanged = new();
        public Signal<int> GraphicsQualityChanged = new();

        /// <summary>The run is over: the player ran out of balls.</summary>
        public Signal RunEnded = new();

        /// <summary>Final distance, previous/best distance, panes, max combo and new-best state.</summary>
        public Signal<RunResultVO> RunResultReady = new();
    }
}
