using FlowIoC.BaseModule.Connectors;
using FlowIoC.BaseModule.Contexts;
using Modules.GameplayModule.CollectionScreenModule.Signals;
using Modules.GameplayModule.GameplayScreenModule.Signals;
using Modules.GameplayModule.Signals;

namespace Modules.ConnectorModule.RootsContexts
{
    public class GameplayConnectorSubContext : Context
    {
        private GameplaySignals       _gameplaySignals;
        private GameplayScreenSignals _gameplayScreenSignals;
        private CollectionScreenSignals _collectionScreenSignals;

        public override void Setup()
        {
            base.Setup();

            _gameplaySignals       = InjectionBinderCrossContext.GetInstance<GameplaySignals>();
            _gameplayScreenSignals = InjectionBinderCrossContext.GetInstance<GameplayScreenSignals>();
            _collectionScreenSignals = InjectionBinderCrossContext.GetInstance<CollectionScreenSignals>();

            OutgoingSignals();
        }

        private void OutgoingSignals()
        {
            _gameplaySignals.Outgoing.RunStarted.Connect(_gameplayScreenSignals.Incoming.OpenGameplayScreen);
            _gameplaySignals.Outgoing.BallsChanged.Connect(_gameplayScreenSignals.Incoming.ShowBalls);
            _gameplaySignals.Outgoing.ScoreChanged.Connect(_gameplayScreenSignals.Incoming.ShowDistance);
            _gameplaySignals.Outgoing.ComboChanged.Connect(_gameplayScreenSignals.Incoming.ShowCombo);
            _gameplayScreenSignals.Outgoing.ToggleAudio.Connect(_gameplaySignals.Incoming.ToggleAudio);
            _gameplayScreenSignals.Outgoing.CycleGraphicsQuality.Connect(_gameplaySignals.Incoming.CycleGraphicsQuality);
            _gameplaySignals.Outgoing.GraphicsQualityChanged.Connect(_gameplayScreenSignals.Incoming.ShowGraphicsQuality);
            _gameplaySignals.Outgoing.AudioMuteChanged.Connect(_gameplayScreenSignals.Incoming.ShowMuted);
            _gameplaySignals.Outgoing.RunPaused.Connect(_gameplayScreenSignals.Incoming.ShowPaused);
            _gameplaySignals.Outgoing.LivesChanged.Connect(_gameplayScreenSignals.Incoming.ShowLives);
            _gameplaySignals.Outgoing.PowerUpChanged.Connect(_gameplayScreenSignals.Incoming.ShowPowerUp);
            _gameplaySignals.Outgoing.CheckpointReached.Connect(_gameplayScreenSignals.Incoming.ShowCheckpoint);
            _gameplaySignals.Outgoing.BossDefeated.Connect(_gameplayScreenSignals.Incoming.ShowBossDefeated);
            _gameplaySignals.Outgoing.NearMissed.Connect(_gameplayScreenSignals.Incoming.ShowNearMiss);
            _gameplayScreenSignals.Outgoing.Pause.Connect(_gameplaySignals.Incoming.PauseRun);
            _gameplayScreenSignals.Outgoing.Resume.Connect(_gameplaySignals.Incoming.ResumeRun);
            _gameplayScreenSignals.Outgoing.QuitToMenu.Connect(_gameplaySignals.Incoming.QuitRun);
            _gameplaySignals.Outgoing.RunResultReady.Connect(_gameplayScreenSignals.Incoming.ShowRunResult);
            _gameplayScreenSignals.Outgoing.Retry.Connect(_gameplaySignals.Incoming.StartRun);
            _gameplaySignals.Outgoing.CollectionChanged.Connect(_collectionScreenSignals.Incoming.ShowCollection);
            _collectionScreenSignals.Outgoing.SkinClicked.Connect(_gameplaySignals.Incoming.ChooseBallSkin);
            _collectionScreenSignals.Outgoing.UpgradeClicked.Connect(_gameplaySignals.Incoming.BuyUpgrade);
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
            _gameplaySignals.Outgoing.ScoreChanged.Disconnect();
            _gameplaySignals.Outgoing.ComboChanged.Disconnect();
            _gameplayScreenSignals.Outgoing.ToggleAudio.Disconnect();
            _gameplayScreenSignals.Outgoing.CycleGraphicsQuality.Disconnect();
            _gameplaySignals.Outgoing.GraphicsQualityChanged.Disconnect();
            _gameplaySignals.Outgoing.AudioMuteChanged.Disconnect();
            _gameplaySignals.Outgoing.RunPaused.Disconnect();
            _gameplaySignals.Outgoing.LivesChanged.Disconnect();
            _gameplaySignals.Outgoing.PowerUpChanged.Disconnect();
            _gameplaySignals.Outgoing.CheckpointReached.Disconnect();
            _gameplaySignals.Outgoing.BossDefeated.Disconnect();
            _gameplaySignals.Outgoing.NearMissed.Disconnect();
            _gameplayScreenSignals.Outgoing.Pause.Disconnect();
            _gameplayScreenSignals.Outgoing.Resume.Disconnect();
            _gameplayScreenSignals.Outgoing.QuitToMenu.Disconnect();
            _gameplaySignals.Outgoing.RunResultReady.Disconnect();
            _gameplayScreenSignals.Outgoing.Retry.Disconnect();
            _gameplaySignals.Outgoing.CollectionChanged.Disconnect();
            _collectionScreenSignals.Outgoing.SkinClicked.Disconnect();
            _collectionScreenSignals.Outgoing.UpgradeClicked.Disconnect();
        }
    }
}
