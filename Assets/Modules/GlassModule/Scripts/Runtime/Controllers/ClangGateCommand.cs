using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;

namespace Modules.GlassModule.Controllers
{
    /// <summary>A ball on a metal gate only clangs: nothing breaks and the sequence ends here.</summary>
    internal class ClangGateCommand : Command
    {
        [Inject]       private IGlassModel  _glassModel { get; set; }
        [InjectSignal] private GlassSignals _signals    { get; set; }
        [SignalParam]  private PaneHitVO    _hit        { get; set; }

        public override void Execute()
        {
            PaneVO pane = _glassModel.GetPane(_hit.PaneId);
            if (!pane.IsMetal)
                return;

            _signals.Outgoing.MetalClanged.Dispatch();
            Retain();
            Stop();
        }
    }
}
