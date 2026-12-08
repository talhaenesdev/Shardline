using FlowIoC.BaseModule.Connectors;
using FlowIoC.BaseModule.Contexts;
using Modules.GameplayModule.Signals;
using Modules.ShooterModule.Signals;

namespace Modules.ConnectorModule.RootsContexts
{
    public class ShooterConnectorSubContext : Context
    {
        private ShooterSignals  _shooterSignals;
        private GameplaySignals _gameplaySignals;

        public override void Setup()
        {
            base.Setup();

            _shooterSignals  = InjectionBinderCrossContext.GetInstance<ShooterSignals>();
            _gameplaySignals = InjectionBinderCrossContext.GetInstance<GameplaySignals>();

            IncomingSignals();
            OutgoingSignals();
        }

        private void IncomingSignals()
        {
            _gameplaySignals.Outgoing.ShotGranted.Connect(_shooterSignals.Incoming.Fire);
            _gameplaySignals.Outgoing.RunEnded.Connect(_shooterSignals.Incoming.ClearBalls);
            _gameplaySignals.Outgoing.BallSkinChanged.Connect(_shooterSignals.Incoming.ApplyBallSkin);
        }

        private void OutgoingSignals() =>
            _shooterSignals.Outgoing.ShotRequested.Connect(_gameplaySignals.Incoming.RequestShot);

        public override void DestroyContext()
        {
            UnbindIncomingSignals();
            UnbindOutgoingSignals();
            base.DestroyContext();
        }

        private void UnbindIncomingSignals()
        {
            _gameplaySignals.Outgoing.ShotGranted.Disconnect();
            _gameplaySignals.Outgoing.RunEnded.Disconnect();
            _gameplaySignals.Outgoing.BallSkinChanged.Disconnect();
        }

        private void UnbindOutgoingSignals() => _shooterSignals.Outgoing.ShotRequested.Disconnect();
    }
}
