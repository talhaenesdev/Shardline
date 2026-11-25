using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;

namespace Modules.GlassModule.Controllers
{
    internal class RestorePanesCommand : Command
    {
        [Inject]       private IGlassModel          _glassModel      { get; set; }
        [InjectSignal] private GlassInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            _glassModel.RestoreAll();
            _internalSignals.ShowAllPanes.Dispatch();
        }
    }
}
