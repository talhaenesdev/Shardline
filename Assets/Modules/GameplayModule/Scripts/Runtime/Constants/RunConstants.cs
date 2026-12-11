namespace Modules.GameplayModule.Constants
{
    /// <summary>Tuning for the first prototype. Moves into a CD_Run asset once the numbers settle.</summary>
    internal static class RunConstants
    {
        public const int   StartBalls    = 25;
        public const int   BallsPerShot  = 1;
        public const float StartSpeed    = 8f;

        /// <summary>Balls a shattered pane gives back: a hit pays for its throw, a miss costs one.</summary>
        public const int BallsPerPane = 1;

        /// <summary>Balls a shattered crystal gives.</summary>
        public const int BallsPerCrystal = 3;

        /// <summary>How long a run with no balls left waits for balls still in the air to hit something.</summary>
        public const float LastBallGrace = 1.1f;

        /// <summary>How long after a run ends the next one starts.</summary>
        public const float RestartDelay = 1f;

        /// <summary>How long each power-up lasts, in real seconds. A shield lasts until it is used.</summary>
        /// <summary>Balls paid for reaching a checkpoint.</summary>
        public const int BallsPerCheckpoint = 10;

        /// <summary>
        /// Metres per zone, the same as CD_TrackThemes.ThemeLength in the track module: a run that
        /// starts in a later zone starts this far along per zone skipped.
        /// </summary>
        public const float ZoneLength = 250f;

        /// <summary>Balls paid for breaking a mini boss.</summary>
        public const int BallsPerBoss = 25;

        /// <summary>A slow-motion moment: how slow, how long in real seconds, and every how many combo it plays.</summary>
        public const float MomentScale   = 0.3f;
        public const float MomentSeconds = 0.9f;
        public const int   MomentCombo   = 10;

        /// <summary>The speeds between which the music's pulse layer swells from quiet to full.</summary>
        public const float MusicSlowSpeed = 8f;
        public const float MusicFastSpeed = 18f;

        public const float TripleShotSeconds = 8f;
        public const float SlowMotionSeconds = 6f;

        /// <summary>How fast the world runs during slow motion.</summary>
        public const float SlowMotionScale = 0.55f;
    }
}
