using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.Controller.Commands;
using Modules.GlassModule.Controllers;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;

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

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_signals.Incoming.SpawnPanes).ToSequence<SpawnPanesCommand>();
            CommandBinder.Bind(_signals.Incoming.ClearPanesBehind).ToSequence<ClearPanesBehindCommand>();
            CommandBinder.Bind(_signals.Incoming.ClearAllPanes).ToSequence<ClearAllPanesCommand>();

            CommandBinder.Bind(_internalSignals.PaneHit)
                .ToSequence<JudgePaneHitCommand>()
                .ToSequence<ClangGateCommand>()
                .ToSequence<CrackPaneCommand>()
                .ToSequence<SpawnShardsCommand>()
                .ToSequence<BreakPaneCommand>()
                .ToSequence<OpenGateCommand>()
                .ToSequence<AnnounceBreakCommand>()
                .ToSequence<ExplodePaneCommand>();

            CommandBinder.Bind(_internalSignals.ShatterPane)
                .ToSequence<SpawnShardsCommand>()
                .ToSequence<BreakPaneCommand>()
                .ToSequence<OpenGateCommand>()
                .ToSequence<AnnounceBreakCommand>()
                .ToSequence<ExplodePaneCommand>();

            // Sent every frame the camera moves: the moving panes move first, then the crash check reads where they stand.
            CommandBinder.Bind(_signals.Incoming.CheckCameraPassing)
                .ToSequence<FollowCameraCommand>()
                .ToSequence<MovePanesCommand>()
                .ToSequence<CrashIntoPanesCommand>();
        }
    }
}
