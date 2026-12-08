using Modules.GameplayModule.Enums;

namespace Modules.GameplayModule.Constants
{
    /// <summary>The shard upgrades: what each is called, how far it goes, what each level costs and gives.</summary>
    public static class UpgradeConstants
    {
        public static readonly Upgrade[] All = { Upgrade.StartBalls, Upgrade.PowerTime, Upgrade.ExtraLife };

        public const int BallsPerLevel      = 5;
        public const float PowerTimePerLevel = 0.15f;

        public static string Name(Upgrade upgrade) => upgrade switch
        {
            Upgrade.StartBalls => "Start balls",
            Upgrade.PowerTime  => "Power time",
            _                  => "Extra life",
        };

        /// <summary>The price of each level in turn; how many there are is how far the upgrade goes.</summary>
        public static int[] Costs(Upgrade upgrade) => upgrade switch
        {
            Upgrade.StartBalls => new[] { 40, 80, 140, 220, 320 },
            Upgrade.PowerTime  => new[] { 50, 100, 170, 260, 380 },
            _                  => new[] { 200, 500 },
        };

        /// <summary>What the next level would read as on the button.</summary>
        public static string Gain(Upgrade upgrade, int level) => upgrade switch
        {
            Upgrade.StartBalls => $"+{(level + 1) * BallsPerLevel} balls",
            Upgrade.PowerTime  => $"+{(level + 1) * 15}% time",
            _                  => $"{3 + level + 1} lives",
        };
    }
}
