using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;

namespace Modules.GameplayModule.Controllers
{
    internal class CycleGraphicsQualityCommand : Command
    {
        [Inject] private IGraphicsQualityModel _model { get; set; }
        public override void Execute() => _model.Cycle();
    }
}
