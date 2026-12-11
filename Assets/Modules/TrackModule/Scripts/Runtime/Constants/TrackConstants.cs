using Modules.TrackModule.Enums;

namespace Modules.TrackModule.Constants
{
    internal static class TrackConstants
    {
        /// <summary>Every segment prefab is built this long along Z.</summary>
        public const float SegmentLength = 20f;

        /// <summary>How far ahead of the camera the track is kept built.</summary>
        public const float BuildAhead = 200f;

        /// <summary>How far behind the camera a segment may stay before it goes back to the pool.</summary>
        public const float KeepBehind = 20f;

        /// <summary>Pool keys of the open skyline segments in Pool_Track.</summary>
        public static readonly string[] SegmentPoolKeys = { "track.segment_01", "track.segment_02", "track.segment_03", "track.segment_04" };

        /// <summary>The segment variants each district is built from, picked at random per segment.</summary>
        public static string[] DistrictPoolKeys(District district) => district switch
        {
            District.Canyon    => new[] { "track.canyon_01", "track.canyon_02", "track.canyon_03" },
            District.Tunnel    => new[] { "track.tunnel_01", "track.tunnel_02", "track.tunnel_03" },
            District.SkyBridge => new[] { "track.bridge_01", "track.bridge_02", "track.bridge_03" },
            District.Ruins     => new[] { "track.ruins_01", "track.ruins_02", "track.ruins_03" },
            District.Cave      => new[] { "track.cave_01", "track.cave_02", "track.cave_03" },
            District.Orbital   => new[] { "track.orbital_01", "track.orbital_02", "track.orbital_03" },
            District.Garden    => new[] { "track.garden_01", "track.garden_02", "track.garden_03" },
            _                  => SegmentPoolKeys,
        };
    }
}
