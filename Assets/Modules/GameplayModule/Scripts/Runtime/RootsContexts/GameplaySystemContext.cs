using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.Controller.Commands;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Controllers;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using Modules.GameplayModule.ViewsMediators;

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

            CommandBinder.Bind(_signals.Incoming.StartRun)
                .ToSequence<BeginRunCommand>()
                .ToSequence<StartFrameTickCommand>()
                .ToSequence<AnnounceRunStartedCommand>()
                .ToSequence<ApplyGraphicsQualityCommand>()
                .ToSequence<ApplySavedAudioMuteCommand>();

            CommandBinder.Bind(_internalSignals.Tick)
                .ToSequence<AdvanceRunCommand>()
                .ToSequence<DrawRunCameraCommand>()
                .ToSequence<ReportDistanceCommand>();

            // The last ball may still be flying towards a pane that pays it back, so an empty run
            // waits a moment and looks again before it ends. Until a game over screen exists, the
            // next run starts on its own - without RunStarted, whose screen is still open.
            CommandBinder.Bind(_signals.Incoming.RequestShot)
                .ToSequence<JudgeShotCommand>()
                .ToSequence<SpendShotCommand>()
                .ToSequence<JudgeOutOfBallsCommand>()
                .ToSequence<WaitSecondsCommand>(RunConstants.LastBallGrace)
                .ToSequence<JudgeOutOfBallsCommand>()
                .ToSequence<EndRunCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.RunEnded)
                .ToSequence<WaitSecondsCommand>(RunConstants.RestartDelay)
                .ToSequence<BeginRunCommand>()
                .ToSequence<StartFrameTickCommand>();

            CommandBinder.Bind(_signals.Incoming.AwardPaneBalls)
                .ToSequence<AwardPaneBallsCommand>()
                .ToSequence<PlayHitPauseCommand>();

            CommandBinder.Bind(_signals.Incoming.ToggleAudio)
                .ToSequence<ToggleAudioCommand>();

            CommandBinder.Bind(_signals.Incoming.CycleGraphicsQuality)
                .ToSequence<CycleGraphicsQualityCommand>()
                .ToSequence<ApplyGraphicsQualityCommand>();
        }
    }
}
