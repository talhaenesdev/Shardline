using Modules.GameplayModule.Enums;

namespace Modules.GameplayModule.Constants
{
    /// <summary>Daily missions and shards: how many a day, what each kind asks and pays.</summary>
    public static class CollectionConstants
    {
        public const int MissionsPerDay = 3;

        /// <summary>Shards a run pays for every this many panes broken.</summary>
        public const int PanesPerShard = 10;

        public static readonly MissionType[] Types =
            { MissionType.Panes, MissionType.Distance, MissionType.Combo, MissionType.Crystals, MissionType.Bosses, MissionType.Runs };

        /// <summary>Targets each kind may ask for, easiest first; the reward at the same index.</summary>
        public static int[] Targets(MissionType type) => type switch
        {
            MissionType.Panes    => new[] { 50, 100, 200 },
            MissionType.Distance => new[] { 300, 600, 1000 },
            MissionType.Combo    => new[] { 15, 25, 40 },
            MissionType.Crystals => new[] { 5, 10, 20 },
            MissionType.Bosses   => new[] { 1, 2 },
            _                    => new[] { 3, 5 },
        };

        public static int[] Rewards(MissionType type) => type switch
        {
            MissionType.Panes    => new[] { 20, 35, 60 },
            MissionType.Distance => new[] { 20, 40, 70 },
            MissionType.Combo    => new[] { 25, 40, 60 },
            MissionType.Crystals => new[] { 20, 30, 50 },
            MissionType.Bosses   => new[] { 40, 80 },
            _                    => new[] { 15, 25 },
        };

        public static string Text(MissionType type, int target) => type switch
        {
            MissionType.Panes    => $"Break {target} panes",
            MissionType.Distance => $"Fly {target} m in one run",
            MissionType.Combo    => $"Reach a x{target} combo",
            MissionType.Crystals => $"Break {target} crystals",
            MissionType.Bosses   => target == 1 ? "Defeat a boss" : $"Defeat {target} bosses",
            _                    => $"Play {target} runs",
        };

        /// <summary>Distance and combo are the best of one run; the rest add up over the day.</summary>
        public static bool IsBestOfRun(MissionType type) => type == MissionType.Distance || type == MissionType.Combo;
    }
}
