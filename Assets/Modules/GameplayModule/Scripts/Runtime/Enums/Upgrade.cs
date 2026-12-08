namespace Modules.GameplayModule.Enums
{
    /// <summary>What shards can buy for every run. Numbered: the save keeps each level at this index.</summary>
    public enum Upgrade
    {
        /// <summary>More balls in hand when a run starts.</summary>
        StartBalls = 0,

        /// <summary>Power-ups last longer.</summary>
        PowerTime = 1,

        /// <summary>One more life a run.</summary>
        ExtraLife = 2,
    }
}
