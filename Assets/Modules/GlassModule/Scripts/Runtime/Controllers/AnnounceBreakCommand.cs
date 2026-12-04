using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Enums;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;

namespace Modules.GlassModule.Controllers
{
    /// <summary>Says what a ball just broke: a crystal pays differently from a pane.</summary>
    internal class AnnounceBreakCommand : Command
    {
        [Inject]       private IGlassModel  _glassModel { get; set; }
        [InjectSignal] private GlassSignals _signals    { get; set; }
        [SignalParam]  private PaneHitVO    _hit        { get; set; }

        public override void Execute()
        {
            PaneVO pane = _glassModel.GetPane(_hit.PaneId);
            if (pane != null && pane.Kind == PaneKind.PowerCrystal)
                _signals.Outgoing.PowerCrystalShattered.Dispatch(pane.Power);
            else if (pane != null && pane.IsBoss)
                _signals.Outgoing.BossDefeated.Dispatch();
            else if (pane != null && pane.Kind == PaneKind.Lock)
                _signals.Outgoing.GateOpened.Dispatch();
            else if (pane != null && pane.Kind == PaneKind.Crystal)
                _signals.Outgoing.CrystalShattered.Dispatch();
            else
                _signals.Outgoing.PaneShattered.Dispatch();
        }
    }
}
