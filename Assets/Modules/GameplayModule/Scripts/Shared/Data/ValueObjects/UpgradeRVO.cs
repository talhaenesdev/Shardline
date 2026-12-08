using System;

namespace Modules.GameplayModule.Shared.Data.ValueObjects
{
    /// <summary>One shard upgrade as the collection screen shows it.</summary>
    [Serializable]
    public class UpgradeRVO
    {
        public string Name;
        public int    Level;
        public int    MaxLevel;

        /// <summary>The next level's price and what it gives; unused once the upgrade is full.</summary>
        public int    Cost;
        public string Gain;
    }
}
