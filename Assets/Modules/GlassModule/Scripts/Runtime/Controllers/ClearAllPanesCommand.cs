using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;

namespace Modules.GlassModule.Controllers
{
    internal class ClearAllPanesCommand : Command
    {
        [Inject] private IGlassModel _glassModel { get; set; }

        public override void Execute()
        {
            foreach (PaneVO pane in _glassModel.RemoveAll())
                pane.Body?.Dismiss();
        }
    }
}
