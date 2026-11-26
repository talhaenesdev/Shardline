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

        /// <summary>Pool keys of the segment variants in Pool_Track, picked at random per segment.</summary>
        public static readonly string[] SegmentPoolKeys = { "track.segment_01", "track.segment_02", "track.segment_03", "track.segment_04" };
    }
}
