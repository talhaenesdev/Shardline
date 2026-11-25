using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;

namespace Modules.GlassModule.Controllers
{
    internal class ClearPanesBehindCommand : Command
    {
        [Inject]      private IGlassModel _glassModel { get; set; }
        [SignalParam] private float       _z          { get; set; }

        public override void Execute()
        {
            foreach (PaneVO pane in _glassModel.RemoveBehind(_z))
                pane.Body?.Dismiss();
        }
    }
}
