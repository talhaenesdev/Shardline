using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.Controller.Commands;
using Modules.ShooterModule.Controllers;
using Modules.ShooterModule.Models;
using Modules.ShooterModule.Signals;
using Modules.ShooterModule.ViewsMediators;

namespace Modules.ShooterModule.RootsContexts
{
    public class ShooterSystemContext : Context
    {
        private ShooterSignals         _signals;
        private ShooterInternalSignals _internalSignals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _signals         = InjectionBinderCrossContext.Bind<ShooterSignals>();
            _internalSignals = InjectionBinder.Bind<ShooterInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();
            InjectionBinder.Bind<IShooterModel, ShooterModel>();
        }

        public override void MediationBindings()
        {
            base.MediationBindings();
            MediationBinder.Bind<ShooterView>().To<ShooterMediator>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_internalSignals.Tapped)
                .ToSequence<StoreAimCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.ShotRequested);

            CommandBinder.Bind(_signals.Incoming.Fire).ToSequence<LaunchBallsCommand>();
            CommandBinder.Bind(_signals.Incoming.ClearBalls)
                .ToSequence<SignalDispatchCommand>(_internalSignals.ClearBalls);
        }
    }
}
