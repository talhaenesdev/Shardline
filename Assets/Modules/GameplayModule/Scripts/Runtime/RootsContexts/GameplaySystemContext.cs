using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.Controller.Commands;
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
        }

        public override void MediationBindings()
        {
            base.MediationBindings();
            MediationBinder.Bind<RunCameraView>().To<RunCameraMediator>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_signals.Incoming.StartRun)
                .ToSequence<BeginRunCommand>()
                .ToSequence<StartFrameTickCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.RunStarted);

            CommandBinder.Bind(_internalSignals.Tick)
                .ToSequence<AdvanceRunCommand>()
                .ToSequence<DrawRunCameraCommand>()
                .ToSequence<ReportDistanceCommand>();

            CommandBinder.Bind(_signals.Incoming.RequestShot)
                .ToSequence<JudgeShotCommand>()
                .ToSequence<SpendShotCommand>()
                .ToSequence<JudgeOutOfBallsCommand>()
                .ToSequence<EndRunCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.RunEnded);
        }
    }
}
