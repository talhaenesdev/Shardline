using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;

namespace Modules.GlassModule.Controllers
{
    internal class BreakPaneCommand : Command
    {
        [Inject]       private IGlassModel          _glassModel      { get; set; }
        [InjectSignal] private GlassInternalSignals _internalSignals { get; set; }
        [SignalParam]  private PaneHitVO            _hit             { get; set; }

        public override void Execute()
        {
            _glassModel.BreakPane(_hit.PaneId);
            _internalSignals.HidePane.Dispatch(_hit.PaneId);
        }
    }
}
