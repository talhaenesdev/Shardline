using FlowIoC.BaseModule.Signals;

namespace Modules.GlassModule.Signals
{
    public class GlassSignals : ISignalHolder
    {
        public GlassSignalsIncoming Incoming = new();
        public GlassSignalsOutgoing Outgoing = new();
    }

    public class GlassSignalsIncoming
    {
        /// <summary>Put glass over this stretch of track: it starts at the first value and is the second long.</summary>
        public Signal<float, float> SpawnPanes = new();

        /// <summary>Everything before this distance is behind the camera: take its glass away.</summary>
        public Signal<float> ClearPanesBehind = new();

        /// <summary>Take every pane away, for a new run.</summary>
        public Signal ClearAllPanes = new();
    }

    public class GlassSignalsOutgoing
    {
        /// <summary>A ball broke a pane.</summary>
        public Signal PaneShattered = new();
    }
}
