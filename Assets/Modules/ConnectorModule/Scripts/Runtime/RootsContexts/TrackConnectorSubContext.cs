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
        }

        private void IncomingSignals()
        {
            _gameplaySignals.Outgoing.DistanceChanged.Connect(_trackSignals.Incoming.Advance);
            _gameplaySignals.Outgoing.GraphicsQualityChanged.Connect(_trackSignals.Incoming.ApplyVisualQuality);
        }

        public override void DestroyContext()
        {
            UnbindIncomingSignals();
            base.DestroyContext();
        }

        private void UnbindIncomingSignals()
        {
            _gameplaySignals.Outgoing.DistanceChanged.Disconnect();
            _gameplaySignals.Outgoing.GraphicsQualityChanged.Disconnect();
        }
    }
}
