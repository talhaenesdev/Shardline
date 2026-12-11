using FlowIoC.BaseModule.Connectors;
using FlowIoC.BaseModule.Contexts;
using Modules.GameplayModule.CollectionScreenModule.Signals;
using Modules.GameplayModule.Signals;
using Modules.GameplayModule.GameplayScreenModule.Signals;
using Modules.LoadingModule.LoadingScreenModule.Signals;
using Modules.MainModule.MainScreenModule.Signals;
using Modules.MainModule.Signals;

namespace Modules.ConnectorModule.RootsContexts
{
    public class MainConnectorSubContext : Context
    {
        private MainSignals _mainSignals;
        private MainScreenSignals _mainScreenSignals;
        private GameplaySignals _gameplaySignals;
        private LoadingScreenSignals _loadingScreenSignals;
        private GameplayScreenSignals _gameplayScreenSignals;
        private CollectionScreenSignals _collectionScreenSignals;

        public override void Setup()
        {
            base.Setup();

            _mainSignals = InjectionBinderCrossContext.GetInstance<MainSignals>();
            _mainScreenSignals = InjectionBinderCrossContext.GetInstance<MainScreenSignals>();
            _gameplaySignals = InjectionBinderCrossContext.GetInstance<GameplaySignals>();
            _loadingScreenSignals = InjectionBinderCrossContext.GetInstance<LoadingScreenSignals>();
            _gameplayScreenSignals = InjectionBinderCrossContext.GetInstance<GameplayScreenSignals>();
            _collectionScreenSignals = InjectionBinderCrossContext.GetInstance<CollectionScreenSignals>();

            IncomingSignals();
            OutgoingSignals();
        }

        private void IncomingSignals()
        {
            _mainSignals.Outgoing.Started.Connect(_mainScreenSignals.Incoming.OpenMainScreen);
            _gameplaySignals.Outgoing.AudioMuteChanged.Connect(_mainScreenSignals.Incoming.ShowMuted);
            _gameplaySignals.Outgoing.VibrationChanged.Connect(_mainScreenSignals.Incoming.ShowVibration);
            _gameplaySignals.Outgoing.CameraMotionChanged.Connect(_mainScreenSignals.Incoming.ShowCameraMotion);
            _gameplaySignals.Outgoing.GraphicsQualityChanged.Connect(_mainScreenSignals.Incoming.ShowGraphicsQuality);
            _gameplaySignals.Outgoing.StartZoneChanged.Connect(_mainScreenSignals.Incoming.ShowStartZone);

            // The loading screen's retry button asks Main to boot again; the set it names is Main's boot.
            _loadingScreenSignals.Outgoing.RetryClicked.Connect(_ => _mainSignals.Incoming.RetryBoot.Dispatch());
        }

        private void OutgoingSignals()
        {
            _mainScreenSignals.Outgoing.PlayClicked.Connect(_gameplaySignals.Incoming.StartRun);
            _mainScreenSignals.Outgoing.PreviousZoneClicked.Connect(_gameplaySignals.Incoming.PreviousStartZone);
            _mainScreenSignals.Outgoing.NextZoneClicked.Connect(_gameplaySignals.Incoming.NextStartZone);
            _mainScreenSignals.Outgoing.ToggleAudioClicked.Connect(_gameplaySignals.Incoming.ToggleAudio);
            _mainScreenSignals.Outgoing.ToggleVibrationClicked.Connect(_gameplaySignals.Incoming.ToggleVibration);
            _mainScreenSignals.Outgoing.ToggleCameraMotionClicked.Connect(_gameplaySignals.Incoming.ToggleCameraMotion);
            _mainScreenSignals.Outgoing.CollectionClicked.Connect(_collectionScreenSignals.Incoming.OpenCollectionScreen);
            _mainScreenSignals.Outgoing.LeaderboardClicked.Connect(_gameplaySignals.Incoming.ShowLeaderboard);
            _mainScreenSignals.Outgoing.AchievementsClicked.Connect(_gameplaySignals.Incoming.ShowAchievements);
            _mainScreenSignals.Outgoing.CycleGraphicsQualityClicked.Connect(_gameplaySignals.Incoming.CycleGraphicsQuality);
            _gameplayScreenSignals.Outgoing.Menu.Connect(_mainScreenSignals.Incoming.OpenMainScreen);
            _gameplaySignals.Outgoing.RunQuit.Connect(_mainScreenSignals.Incoming.OpenMainScreen);
        }

        public override void DestroyContext()
        {
            UnbindIncomingSignals();
            UnbindOutgoingSignals();

            base.DestroyContext();
        }

        private void UnbindIncomingSignals()
        {
            _mainSignals.Outgoing.Started.Disconnect();
            _loadingScreenSignals.Outgoing.RetryClicked.Disconnect();
            _gameplaySignals.Outgoing.AudioMuteChanged.Disconnect();
            _gameplaySignals.Outgoing.VibrationChanged.Disconnect();
            _gameplaySignals.Outgoing.CameraMotionChanged.Disconnect();
            _gameplaySignals.Outgoing.GraphicsQualityChanged.Disconnect();
            _gameplaySignals.Outgoing.StartZoneChanged.Disconnect();
        }

        private void UnbindOutgoingSignals()
        {
            _mainScreenSignals.Outgoing.PlayClicked.Disconnect();
            _mainScreenSignals.Outgoing.PreviousZoneClicked.Disconnect();
            _mainScreenSignals.Outgoing.NextZoneClicked.Disconnect();
            _mainScreenSignals.Outgoing.ToggleAudioClicked.Disconnect();
            _mainScreenSignals.Outgoing.ToggleVibrationClicked.Disconnect();
            _mainScreenSignals.Outgoing.ToggleCameraMotionClicked.Disconnect();
            _mainScreenSignals.Outgoing.CollectionClicked.Disconnect();
            _mainScreenSignals.Outgoing.LeaderboardClicked.Disconnect();
            _mainScreenSignals.Outgoing.AchievementsClicked.Disconnect();
            _mainScreenSignals.Outgoing.CycleGraphicsQualityClicked.Disconnect();
            _gameplayScreenSignals.Outgoing.Menu.Disconnect();
            _gameplaySignals.Outgoing.RunQuit.Disconnect();
        }
    }
}
