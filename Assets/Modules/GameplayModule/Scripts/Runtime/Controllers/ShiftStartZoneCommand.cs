using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>Moves the zone the next run starts in by a step, within the zones already reached, and announces it.</summary>
    internal class ShiftStartZoneCommand : Command<int>
    {
        [Inject]       private IRunModel       _runModel { get; set; }
        [InjectSignal] private GameplaySignals _signals  { get; set; }

        public override void Execute(int step)
        {
            _runModel.ShiftStartZone(step);
            _signals.Outgoing.StartZoneChanged.Dispatch(_runModel.StartZone, _runModel.BestZone);
        }
    }
}
