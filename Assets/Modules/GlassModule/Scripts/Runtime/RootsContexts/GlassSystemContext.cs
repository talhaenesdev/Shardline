using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.Controller.Commands;
using Modules.GlassModule.Controllers;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;
using Modules.GlassModule.ViewsMediators;

namespace Modules.GlassModule.RootsContexts
{
    public class GlassSystemContext : Context
    {
        private GlassSignals         _signals;
        private GlassInternalSignals _internalSignals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _signals         = InjectionBinderCrossContext.Bind<GlassSignals>();
            _internalSignals = InjectionBinder.Bind<GlassInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();
            InjectionBinder.Bind<IGlassModel, GlassModel>();
        }

        public override void MediationBindings()
        {
            base.MediationBindings();
            MediationBinder.Bind<GlassPaneView>().To<GlassPaneMediator>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_internalSignals.RegisterPane).ToSequence<RegisterPaneCommand>();

            CommandBinder.Bind(_internalSignals.PaneHit)
                .ToSequence<JudgePaneHitCommand>()
                .ToSequence<BreakPaneCommand>()
                .ToSequence<SpawnShardsCommand>()
                .ToSequence<SignalDispatchCommand>(_signals.Outgoing.PaneShattered);

            CommandBinder.Bind(_signals.Incoming.RestorePanes).ToSequence<RestorePanesCommand>();
        }
    }
}
