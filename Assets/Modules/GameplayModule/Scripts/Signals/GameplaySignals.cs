using Modules.GameplayModule.Shared.Data.UnityObjects;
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

        /// <summary>Start the next run one zone earlier or one zone later, within the zones reached.</summary>
        public Signal PreviousStartZone = new();
        public Signal NextStartZone = new();

        /// <summary>The player wants to throw. The run decides whether there is a ball to spend.</summary>
        public Signal RequestShot = new();

        /// <summary>A pane broke: the run pays balls for it.</summary>
        public Signal AwardPaneBalls = new();

        /// <summary>A ball cracked armoured glass without breaking it.</summary>
        public Signal PaneCracked = new();

        /// <summary>A ball bounced off metal.</summary>
        public Signal MetalClanged = new();

        /// <summary>The mini boss was broken.</summary>
        public Signal DefeatBoss = new();

        /// <summary>Explosive glass went off: a jolt and a crack, the broken glass pays on its own.</summary>
        public Signal Explosion = new();

        /// <summary>The player tapped this skin in the collection: wear it, or buy it first.</summary>
        public Signal<int> ChooseBallSkin = new();

        /// <summary>The player tapped this upgrade (an Upgrade number): buy its next level if the shards cover it.</summary>
        public Signal<int> BuyUpgrade = new();
        public Signal ToggleAudio = new();
        public Signal ToggleVibration = new();
        public Signal ToggleCameraMotion = new();
        public Signal ShowLeaderboard = new();
        public Signal ShowAchievements = new();
        public Signal CycleGraphicsQuality = new();

        /// <summary>Freeze the run where it is.</summary>
        public Signal PauseRun = new();

        /// <summary>Carry on from where the run was frozen.</summary>
        public Signal ResumeRun = new();

        /// <summary>Leave the run for the main menu without a result.</summary>
        public Signal QuitRun = new();

        /// <summary>The camera flew into an unbroken pane in its path.</summary>
        public Signal Crash = new();

        /// <summary>The camera slipped past standing glass by a hair: the run pays for the nerve.</summary>
        public Signal AwardNearMiss = new();

        /// <summary>A crystal broke: the run pays extra balls for it.</summary>
        public Signal AwardCrystalBalls = new();

        /// <summary>A power crystal broke: 1 triple shot, 2 slow motion, 3 shield.</summary>
        public Signal<int> ActivatePowerUp = new();

        /// <summary>The run crossed into this zone, counted from zero and named: a checkpoint.</summary>
        public Signal<int, string> ReachZone = new();
    }

    public class GameplaySignalsOutgoing
    {
        /// <summary>A run has begun with this many balls.</summary>
        public Signal<int> RunStarted = new();

        /// <summary>The run was frozen (true) or carries on (false).</summary>
        public Signal<bool> RunPaused = new();

        /// <summary>The player left the run for the main menu.</summary>
        public Signal RunQuit = new();

        /// <summary>A shot was allowed: this many balls leave in one throw.</summary>
        public Signal<int> ShotGranted = new();

        /// <summary>The number of balls the player has left.</summary>
        public Signal<int> BallsChanged = new();

        /// <summary>How far along the run the camera is. Sent every frame of a run.</summary>
        public Signal<float> DistanceChanged = new(hideCommandLog: true);

        /// <summary>How far this run has gone from where it started - the score the HUD shows.</summary>
        public Signal<float> ScoreChanged = new(hideCommandLog: true);

        /// <summary>Consecutive panes broken in the current run.</summary>
        public Signal<int> ComboChanged = new();

        /// <summary>Lives left in the run changed.</summary>
        public Signal<int> LivesChanged = new();

        /// <summary>The active power-up and its seconds; 0 when none is active. A shield has no clock (0 seconds).</summary>
        public Signal<int, float> PowerUpChanged = new();

        /// <summary>A checkpoint was reached: the zone number shown to the player, from 1, and the zone's name.</summary>
        public Signal<int, string, bool> CheckpointReached = new();

        /// <summary>The mini boss fell; the value is the balls it paid.</summary>
        public Signal<int> BossDefeated = new();

        /// <summary>A near miss was paid; the value is the balls it paid.</summary>
        public Signal<int> NearMissed = new();

        /// <summary>Shards, missions or skins changed; the published record holds the new values.</summary>
        public Signal<RD_GameplayRecord> CollectionChanged = new();

        /// <summary>The balls now wear these colours: the ball and its trail.</summary>
        public Signal<UnityEngine.Color, UnityEngine.Color> BallSkinChanged = new();
        public Signal<bool> AudioMuteChanged = new();
        public Signal<bool> VibrationChanged = new();
        public Signal<bool> CameraMotionChanged = new();
        public Signal<int> GraphicsQualityChanged = new();

        /// <summary>The zone the next run starts in and the furthest one unlocked, both from zero.</summary>
        public Signal<int, int> StartZoneChanged = new();

        /// <summary>The run is over: the player ran out of balls.</summary>
        public Signal RunEnded = new();

        /// <summary>Final distance, previous/best distance, panes, max combo and new-best state.</summary>
        public Signal<RunResultVO> RunResultReady = new();
    }
}
