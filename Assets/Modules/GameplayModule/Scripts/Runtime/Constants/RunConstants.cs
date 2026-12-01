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
    }
}
