using FlowIoC.BaseModule.Contexts;
using Modules.PlayGamesModule.Controllers;
using Modules.PlayGamesModule.Services;
using Modules.PlayGamesModule.Signals;

namespace Modules.PlayGamesModule.RootsContexts
{
    public class PlayGamesServiceContext : Context
    {
        private PlayGamesInternalSignals _internalSignals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _internalSignals = InjectionBinder.Bind<PlayGamesInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();
            InjectionBinderCrossContext.Bind<IPlayGamesService, PlayGamesService>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();
            CommandBinder.Bind(_internalSignals.Boot).ToSequence<SignInSilentlyCommand>();
        }

        public override void Launch()
        {
            base.Launch();
            _internalSignals.Boot.Dispatch();
        }
    }
}
