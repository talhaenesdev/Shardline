using FlowIoC.BaseModule.Connectors;
using FlowIoC.BaseModule.Contexts;
using Modules.GameplayModule.Signals;
using Modules.TrackModule.Signals;

namespace Modules.ConnectorModule.RootsContexts
{
    public class TrackConnectorSubContext : Context
    {
        private TrackSignals    _trackSignals;
        private GameplaySignals _gameplaySignals;

        public override void Setup()
        {
            base.Setup();

            _trackSignals    = InjectionBinderCrossContext.GetInstance<TrackSignals>();
            _gameplaySignals = InjectionBinderCrossContext.GetInstance<GameplaySignals>();

            IncomingSignals();
            OutgoingSignals();
        }

        private void IncomingSignals()
        {
            _gameplaySignals.Outgoing.DistanceChanged.Connect(_trackSignals.Incoming.Advance);
            _gameplaySignals.Outgoing.GraphicsQualityChanged.Connect(_trackSignals.Incoming.ApplyVisualQuality);
        }

        private void OutgoingSignals()
        {
            _trackSignals.Outgoing.ZoneEntered.Connect(_gameplaySignals.Incoming.ReachZone);
        }

        public override void DestroyContext()
        {
            UnbindIncomingSignals();
            UnbindOutgoingSignals();
            base.DestroyContext();
        }

        private void UnbindIncomingSignals()
        {
            _gameplaySignals.Outgoing.DistanceChanged.Disconnect();
            _gameplaySignals.Outgoing.GraphicsQualityChanged.Disconnect();
        }

        private void UnbindOutgoingSignals()
        {
            _trackSignals.Outgoing.ZoneEntered.Disconnect();
        }
    }
}
