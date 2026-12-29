using FlowIoC.BaseModule.Connectors;
using FlowIoC.BaseModule.Contexts;
using Modules.GameplayModule.Signals;
using Modules.GlassModule.Signals;
using Modules.TrackModule.Signals;

namespace Modules.ConnectorModule.RootsContexts
{
    public class GlassConnectorSubContext : Context
    {
        private GlassSignals    _glassSignals;
        private TrackSignals    _trackSignals;
        private GameplaySignals _gameplaySignals;

        public override void Setup()
        {
            base.Setup();

            _glassSignals = InjectionBinderCrossContext.GetInstance<GlassSignals>();
            _trackSignals = InjectionBinderCrossContext.GetInstance<TrackSignals>();
            _gameplaySignals = InjectionBinderCrossContext.GetInstance<GameplaySignals>();

            IncomingSignals();
            OutgoingSignals();
        }

        private void OutgoingSignals()
        {
            _glassSignals.Outgoing.PaneShattered.Connect(_gameplaySignals.Incoming.AwardPaneBalls);
            _glassSignals.Outgoing.PaneCracked.Connect(_gameplaySignals.Incoming.PaneCracked);
            _glassSignals.Outgoing.MetalClanged.Connect(_gameplaySignals.Incoming.MetalClanged);
            _glassSignals.Outgoing.GateOpened.Connect(_gameplaySignals.Incoming.AwardCrystalBalls);
            _glassSignals.Outgoing.BossDefeated.Connect(_gameplaySignals.Incoming.DefeatBoss);
            _glassSignals.Outgoing.CrystalShattered.Connect(_gameplaySignals.Incoming.AwardCrystalBalls);
            _glassSignals.Outgoing.PowerCrystalShattered.Connect(_gameplaySignals.Incoming.ActivatePowerUp);
            _glassSignals.Outgoing.PaneCrashed.Connect(_gameplaySignals.Incoming.Crash);
            _glassSignals.Outgoing.NearMissed.Connect(_gameplaySignals.Incoming.AwardNearMiss);
            _glassSignals.Outgoing.PaneExploded.Connect(_gameplaySignals.Incoming.Explosion);
        }

        private void IncomingSignals()
        {
            _trackSignals.Outgoing.SegmentSpawned.Connect(_glassSignals.Incoming.SpawnPanes);
            _trackSignals.Outgoing.SegmentRecycled.Connect(_glassSignals.Incoming.ClearPanesBehind);
            _trackSignals.Outgoing.TrackReset.Connect(_glassSignals.Incoming.ClearAllPanes);
            _gameplaySignals.Outgoing.DistanceChanged.Connect(_glassSignals.Incoming.CheckCameraPassing);
        }

        public override void DestroyContext()
        {
            UnbindIncomingSignals();
            UnbindOutgoingSignals();
            base.DestroyContext();
        }

        private void UnbindOutgoingSignals()
        {
            _glassSignals.Outgoing.PaneShattered.Disconnect();
            _glassSignals.Outgoing.PaneCracked.Disconnect();
            _glassSignals.Outgoing.MetalClanged.Disconnect();
            _glassSignals.Outgoing.GateOpened.Disconnect();
            _glassSignals.Outgoing.BossDefeated.Disconnect();
            _glassSignals.Outgoing.CrystalShattered.Disconnect();
            _glassSignals.Outgoing.PowerCrystalShattered.Disconnect();
            _glassSignals.Outgoing.PaneCrashed.Disconnect();
            _glassSignals.Outgoing.NearMissed.Disconnect();
            _glassSignals.Outgoing.PaneExploded.Disconnect();
        }

        private void UnbindIncomingSignals()
        {
            _trackSignals.Outgoing.SegmentSpawned.Disconnect();
            _trackSignals.Outgoing.SegmentRecycled.Disconnect();
            _trackSignals.Outgoing.TrackReset.Disconnect();
            _gameplaySignals.Outgoing.DistanceChanged.Disconnect();
        }
    }
}
