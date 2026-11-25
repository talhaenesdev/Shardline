using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;

namespace Modules.GlassModule.Controllers
{
    internal class RegisterPaneCommand : Command
    {
        [Inject]      private IGlassModel _glassModel { get; set; }
        [SignalParam] private PaneVO      _pane       { get; set; }

        public override void Execute() => _glassModel.AddPane(_pane);
    }
}
