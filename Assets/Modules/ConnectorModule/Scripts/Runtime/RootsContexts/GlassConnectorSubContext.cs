using FlowIoC.BaseModule.Connectors;
using FlowIoC.BaseModule.Contexts;
using Modules.GlassModule.Signals;
using Modules.TrackModule.Signals;

namespace Modules.ConnectorModule.RootsContexts
{
    public class GlassConnectorSubContext : Context
    {
        private GlassSignals _glassSignals;
        private TrackSignals _trackSignals;

        public override void Setup()
        {
            base.Setup();

            _glassSignals = InjectionBinderCrossContext.GetInstance<GlassSignals>();
            _trackSignals = InjectionBinderCrossContext.GetInstance<TrackSignals>();

            IncomingSignals();
        }

        private void IncomingSignals()
        {
            _trackSignals.Outgoing.SegmentSpawned.Connect(_glassSignals.Incoming.SpawnPanes);
            _trackSignals.Outgoing.SegmentRecycled.Connect(_glassSignals.Incoming.ClearPanesBehind);
            _trackSignals.Outgoing.TrackReset.Connect(_glassSignals.Incoming.ClearAllPanes);
        }

        public override void DestroyContext()
        {
            UnbindIncomingSignals();
            base.DestroyContext();
        }

        private void UnbindIncomingSignals()
        {
            _trackSignals.Outgoing.SegmentSpawned.Disconnect();
            _trackSignals.Outgoing.SegmentRecycled.Disconnect();
            _trackSignals.Outgoing.TrackReset.Disconnect();
        }
    }
}
