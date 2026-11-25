using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;

namespace Modules.GlassModule.Controllers
{
    /// <summary>The whole pane goes back to the pool; its record stays, marked broken, until the track passes it.</summary>
    internal class BreakPaneCommand : Command
    {
        [Inject]      private IGlassModel _glassModel { get; set; }
        [SignalParam] private PaneHitVO   _hit        { get; set; }

        public override void Execute()
        {
            _glassModel.BreakPane(_hit.PaneId);

            PaneVO pane = _glassModel.GetPane(_hit.PaneId);
            pane.Body.Dismiss();
            pane.Body = null;
        }
    }
}
