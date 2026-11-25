using Modules.TrackModule.Entities;

namespace Modules.TrackModule.Data.ValueObjects
{
    /// <summary>One built segment: its place in the run and the pooled object standing there.</summary>
    public class SegmentVO
    {
        public int          Index;
        public float        StartZ;
        public TrackSegment Body;
    }
}
