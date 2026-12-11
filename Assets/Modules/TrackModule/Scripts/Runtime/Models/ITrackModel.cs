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
        int VisualQuality { get; }

        /// <summary>Built segments, oldest first.</summary>
        IReadOnlyCollection<SegmentVO> Segments { get; }

        /// <summary>
        /// The colours at this distance: the theme there blended into the next one. The same object
        /// is handed out every call, so read it before asking again. Null without config.
        /// </summary>
        TrackThemeCVO ThemeAt(float distance);

        /// <summary>The zone the camera is in: each theme band is one zone, counted from zero.</summary>
        int Zone { get; }

        /// <summary>Which zone this distance falls in.</summary>
        int ZoneAt(float distance);

        /// <summary>The name of the theme a zone wears, such as Crystal Cave.</summary>
        string ZoneName(int zone);

        void SetZone(int zone);

        /// <summary>Moves where the next segment starts without building anything before it, for a run that starts further on.</summary>
        void SkipTo(float startZ, int index);
        void SetDistance(float distance);
        void SetVisualQuality(int level);
        void AddSegment(SegmentVO segment, float length);
        SegmentVO RemoveOldest();

        /// <summary>Forgets every segment and starts again from zero; hands back what was built.</summary>
        List<SegmentVO> Reset();
    }
}
