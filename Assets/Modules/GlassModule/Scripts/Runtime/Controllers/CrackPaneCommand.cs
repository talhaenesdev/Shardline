using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;

namespace Modules.GlassModule.Controllers
{
    /// <summary>
    /// Armoured glass takes a hit without breaking: it cracks, says so, and the sequence ends here.
    /// The last hit it can take falls through to the break.
    /// </summary>
    internal class CrackPaneCommand : Command
    {
        [Inject]       private IGlassModel  _glassModel { get; set; }
        [InjectSignal] private GlassSignals _signals    { get; set; }
        [SignalParam]  private PaneHitVO    _hit        { get; set; }

        public override void Execute()
        {
            PaneVO pane = _glassModel.GetPane(_hit.PaneId);
            if (pane.Hits <= 1)
                return;

            pane.Hits--;
            pane.Body.ShowCracked(true);
            _signals.Outgoing.PaneCracked.Dispatch();
            Retain();
            Stop();
        }
    }
}
