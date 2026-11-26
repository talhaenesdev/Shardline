using FlowIoC.BaseModule.Connectors;
using FlowIoC.BaseModule.Contexts;
using Modules.GameplayModule.GameplayScreenModule.Signals;
using Modules.GameplayModule.Signals;

namespace Modules.ConnectorModule.RootsContexts
{
    public class GameplayConnectorSubContext : Context
    {
        private GameplaySignals       _gameplaySignals;
        private GameplayScreenSignals _gameplayScreenSignals;

        public override void Setup()
        {
            base.Setup();

            _gameplaySignals       = InjectionBinderCrossContext.GetInstance<GameplaySignals>();
            _gameplayScreenSignals = InjectionBinderCrossContext.GetInstance<GameplayScreenSignals>();

            OutgoingSignals();
        }

        private void OutgoingSignals()
        {
            _gameplaySignals.Outgoing.RunStarted.Connect(_gameplayScreenSignals.Incoming.OpenGameplayScreen);
            _gameplaySignals.Outgoing.BallsChanged.Connect(_gameplayScreenSignals.Incoming.ShowBalls);
        }

        public override void DestroyContext()
        {
            UnbindOutgoingSignals();
            base.DestroyContext();
        }

        private void UnbindOutgoingSignals()
        {
            _gameplaySignals.Outgoing.RunStarted.Disconnect();
            _gameplaySignals.Outgoing.BallsChanged.Disconnect();
        }
    }
}
