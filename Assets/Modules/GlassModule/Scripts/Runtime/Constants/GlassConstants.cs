using UnityEngine;

namespace Modules.GlassModule.Constants
{
    internal static class GlassConstants
    {
        /// <summary>The pool key the shattered pane is registered under in Pool_Glass.</summary>
        public const string ShardsPoolKey = "glass.pane_shards";

        /// <summary>What a pane reacts to. Balls carry this tag.</summary>
        public const string BallTag = "Ball";

        /// <summary>
        /// Every pane is built at this size, so one shattered prefab fits all of them. A pane is
        /// never scaled: a scaled parent skews the shards as they spin.
        /// </summary>
        public static readonly Vector3 PaneSize = new(1.6f, 2.2f, 0.06f);
    }
}
