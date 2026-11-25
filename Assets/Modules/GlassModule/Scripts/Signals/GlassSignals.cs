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
        /// <summary>Put every pane back whole, for a new run.</summary>
        public Signal RestorePanes = new();
    }

    public class GlassSignalsOutgoing
    {
        /// <summary>A ball broke a pane.</summary>
        public Signal PaneShattered = new();
    }
}
