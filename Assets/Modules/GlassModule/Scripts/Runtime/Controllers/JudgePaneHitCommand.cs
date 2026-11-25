using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;

namespace Modules.GlassModule.Controllers
{
    /// <summary>A pane nobody registered, or one already broken, takes no hit: the sequence ends here.</summary>
    internal class JudgePaneHitCommand : Command
    {
        [Inject]      private IGlassModel _glassModel { get; set; }
        [SignalParam] private PaneHitVO   _hit        { get; set; }

        public override void Execute()
        {
            PaneVO pane = _glassModel.GetPane(_hit.PaneId);
            if (pane != null && !pane.IsBroken)
                return;

            Retain();
            Stop();
        }
    }
}
