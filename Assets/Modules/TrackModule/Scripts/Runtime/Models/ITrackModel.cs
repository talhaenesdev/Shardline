using System.Collections.Generic;
using Modules.TrackModule.Data.ValueObjects;

namespace Modules.TrackModule.Models
{
    public interface ITrackModel
    {
        /// <summary>How far along the run the camera is.</summary>
        float Distance { get; }

        /// <summary>Where the next segment starts.</summary>
        float NextStartZ { get; }

        int NextIndex { get; }

        /// <summary>Built segments, oldest first.</summary>
        IReadOnlyCollection<SegmentVO> Segments { get; }

        /// <summary>The theme a segment wears, or null when the config holds none.</summary>
        TrackThemeCVO ThemeForSegment(int index);

        /// <summary>The air at this distance, blended near a theme change. Null without config.</summary>
        TrackThemeCVO AirAt(float distance);

        void SetDistance(float distance);
        void AddSegment(SegmentVO segment, float length);
        SegmentVO RemoveOldest();

        /// <summary>Forgets every segment and starts again from zero; hands back what was built.</summary>
        List<SegmentVO> Reset();
    }
}
