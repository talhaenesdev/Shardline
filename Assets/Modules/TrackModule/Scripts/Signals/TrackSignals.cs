using FlowIoC.BaseModule.Signals;
using UnityEngine;

namespace Modules.TrackModule.Signals
{
    public class TrackSignals : ISignalHolder
    {
        public TrackSignalsIncoming Incoming = new();
        public TrackSignalsOutgoing Outgoing = new();
    }

    public class TrackSignalsIncoming
    {
        /// <summary>Applies Battery (0), Balanced (1) or Ultra (2) rendering to track visuals.</summary>
        public Signal<int> ApplyVisualQuality = new();

        /// <summary>The camera is this far along the run. Sent every frame; a smaller value than the last means a new run.</summary>
        public Signal<float> Advance = new(hideCommandLog: true);
    }

    public class TrackSignalsOutgoing
    {
        /// <summary>A segment was built: it starts at the first value, is the second long, and its glass glows in the colour.</summary>
        public Signal<float, float, Color> SegmentSpawned = new();

        /// <summary>Everything before this distance is behind the camera and gone.</summary>
        public Signal<float> SegmentRecycled = new();

        /// <summary>The track was cleared for a new run.</summary>
        public Signal TrackReset = new();

        /// <summary>The camera crossed into a new zone, counted from zero and named; its theme takes over here.</summary>
        public Signal<int, string> ZoneEntered = new();
    }
}
