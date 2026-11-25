using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;

namespace Modules.GameplayModule.Controllers
{
    internal class EndRunCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }

        public override void Execute()
        {
            _runModel.End();
            _runModel.IsTicking = false;
        }
    }
}
