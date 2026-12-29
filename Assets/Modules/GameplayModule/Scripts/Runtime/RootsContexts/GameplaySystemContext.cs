using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.Controller.Commands;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Controllers;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using Modules.GameplayModule.ViewsMediators;
using Modules.LocalSaveModule.Services;

namespace Modules.GameplayModule.RootsContexts
{
    public class GameplaySystemContext : Context
    {
        private GameplaySignals         _signals;
        private GameplayInternalSignals _internalSignals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _signals         = InjectionBinderCrossContext.Bind<GameplaySignals>();
            _internalSignals = InjectionBinder.Bind<GameplayInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();
            InjectionBinder.Bind<IRunModel, RunModel>();
            InjectionBinder.Bind<IAudioFeedbackModel, AudioFeedbackModel>();
            InjectionBinder.Bind<IGraphicsQualityModel, GraphicsQualityModel>();
            InjectionBinder.Bind<ICollectionModel, CollectionModel>();
        }

        public override void MediationBindings()
        {
            base.MediationBindings();
            MediationBinder.Bind<RunCameraView>().To<RunCameraMediator>();
            MediationBinder.Bind<AudioFeedbackView>().To<AudioFeedbackMediator>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            // Before any run the world is already built at distance zero, so the main menu sits
            // over the live sky city instead of empty air.
            CommandBinder.Bind(_internalSignals.Boot)
                .ToSequence<RollDailyMissionsCommand>()
                .ToSequence<ApplyBallSkinCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ApplyGraphicsQualityCommand>()
                .ToSequence<ApplySavedAudioMuteCommand>()
                .ToSequence<ReportDistanceCommand>();

            CommandBinder.Bind(_signals.Incoming.StartRun)
                .ToSequence<ClearPauseCommand>()
                .ToSequence<BeginRunCommand>()
                .ToSequence<StartFrameTickCommand>()
                .ToSequence<AnnounceRunStartedCommand>()
                .ToSequence<ApplyGraphicsQualityCommand>()
                .ToSequence<ApplySavedAudioMuteCommand>();

            CommandBinder.Bind(_internalSignals.Tick)
                .ToSequence<AdvanceRunCommand>()
                .ToSequence<TickPowerUpCommand>()
                .ToSequence<TickMomentCommand>()
                .ToSequence<DrawRunCameraCommand>()
                .ToSequence<DrawMusicCommand>()
                .ToSequence<ReportDistanceCommand>();

            // The last ball may still be flying towards a pane that pays it back, so an empty run
            // waits a moment and looks again before it ends. The result screen owns the player's
            // explicit retry/menu choice; a run never restarts itself.
            CommandBinder.Bind(_signals.Incoming.RequestShot)
                .ToSequence<JudgeShotCommand>()
                .ToSequence<SpendShotCommand>()
                .ToSequence<JudgeOutOfBallsCommand>()
                .ToSequence<WaitSecondsCommand>(RunConstants.LastBallGrace)
                .ToSequence<JudgeOutOfBallsCommand>()
                .ToSequence<EndRunCommand>()
                .ToSequence<ContinueFromHereCommand>()
                .ToSequence<ProgressMissionsCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress)
                .ToSequence<ReportToPlayGamesCommand>();

            CommandBinder.Bind(_signals.Incoming.AwardPaneBalls)
                .ToSequence<AwardPaneBallsCommand>()
                .ToSequence<JudgeComboMomentCommand>()
                .ToSequence<PlayHitPauseCommand>();

            CommandBinder.Bind(_internalSignals.StartMoment).ToSequence<StartMomentCommand>();

            CommandBinder.Bind(_signals.Incoming.ToggleAudio)
                .ToSequence<ToggleAudioCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress);

            CommandBinder.Bind(_signals.Incoming.ToggleCameraMotion)
                .ToSequence<ToggleCameraMotionCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress);

            CommandBinder.Bind(_signals.Incoming.ToggleVibration)
                .ToSequence<ToggleVibrationCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress);

            CommandBinder.Bind(_signals.Incoming.CycleGraphicsQuality)
                .ToSequence<CycleGraphicsQualityCommand>()
                .ToSequence<ApplyGraphicsQualityCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress);

            // Flying into glass costs a life; the last life ends the run like running out of balls does.
            CommandBinder.Bind(_signals.Incoming.Crash)
                .ToSequence<CrashCommand>()
                .ToSequence<JudgeLivesGoneCommand>()
                .ToSequence<EndRunCommand>()
                .ToSequence<ContinueFromHereCommand>()
                .ToSequence<ProgressMissionsCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress)
                .ToSequence<ReportToPlayGamesCommand>();

            CommandBinder.Bind(_signals.Incoming.AwardNearMiss).ToSequence<AwardNearMissCommand>();

            CommandBinder.Bind(_signals.Incoming.AwardCrystalBalls)
                .ToSequence<AwardCrystalBallsCommand>()
                .ToSequence<PlayHitPauseCommand>();

            // A power crystal also pays like a crystal: balls back and a combo step.
            CommandBinder.Bind(_signals.Incoming.ActivatePowerUp)
                .ToSequence<ActivatePowerUpCommand>()
                .ToSequence<AwardCrystalBallsCommand>();

            CommandBinder.Bind(_internalSignals.PowerUpExpired).ToSequence<EndPowerUpCommand>();
            CommandBinder.Bind(_signals.Incoming.ReachZone)
                .ToSequence<ReachCheckpointCommand>()
                .ToSequence<SignalDispatchCommand>(_internalSignals.StartMoment);

            CommandBinder.Bind(_signals.Incoming.ChooseBallSkin)
                .ToSequence<ChooseBallSkinCommand>()
                .ToSequence<ApplyBallSkinCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<AnnounceCollectionCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress);

            CommandBinder.Bind(_signals.Incoming.BuyUpgrade)
                .ToSequence<BuyUpgradeCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<AnnounceCollectionCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress);

            CommandBinder.Bind(_signals.Incoming.DefeatBoss)
                .ToSequence<AwardBossCommand>()
                .ToSequence<SignalDispatchCommand>(_internalSignals.StartMoment);

            CommandBinder.Bind(_signals.Incoming.MetalClanged).ToSequence<SignalDispatchCommand>(_internalSignals.ClangAudio);

            CommandBinder.Bind(_signals.Incoming.Explosion)
                .ToSequence<SignalDispatchCommand>(_internalSignals.CrackAudio)
                .ToSequence<SignalDispatchCommand>(_internalSignals.ImpactFeedback);

            CommandBinder.Bind(_signals.Incoming.PaneCracked)
                .ToSequence<SignalDispatchCommand>(_internalSignals.CrackAudio)
                .ToSequence<SignalDispatchCommand>(_internalSignals.ImpactFeedback);

            CommandBinder.Bind(_signals.Incoming.PreviousStartZone)
                .ToSequence<ShiftStartZoneCommand>(-1)
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress);

            CommandBinder.Bind(_signals.Incoming.NextStartZone)
                .ToSequence<ShiftStartZoneCommand>(1)
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress);

            CommandBinder.Bind(_signals.Incoming.ShowLeaderboard).ToSequence<ShowLeaderboardCommand>();
            CommandBinder.Bind(_signals.Incoming.ShowAchievements).ToSequence<ShowAchievementsCommand>();

            CommandBinder.Bind(_signals.Incoming.PauseRun).ToSequence<PauseRunCommand>();
            CommandBinder.Bind(_signals.Incoming.ResumeRun).ToSequence<ResumeRunCommand>();

            // Leaving mid-run: time runs again, the run ends without a result, the menu is asked for.
            CommandBinder.Bind(_signals.Incoming.QuitRun)
                .ToSequence<ClearPauseCommand>()
                .ToSequence<QuitRunCommand>()
                .ToSequence<ContinueFromHereCommand>()
                .ToSequence<PublishGameplayRecordCommand>()
                .ToSequence<ILocalSaveService.Commands.Save>(SaveConstants.Progress)
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.RunQuit);
        }

        public override void Launch()
        {
            base.Launch();
            _internalSignals.Boot.Dispatch();
        }
    }
}
