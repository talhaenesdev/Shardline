using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// However a run ends, the map keeps what it reached: the next run starts at the beginning of
    /// the zone this one ended in. The score starts over; the place does not.
    /// </summary>
    internal class ContinueFromHereCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }

        public override void Execute() => _runModel.ContinueFrom(_runModel.Distance);
    }
}
