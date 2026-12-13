using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>A new zone during a run is a checkpoint: it pays balls, shows its number and shifts the music.</summary>
    internal class ReachCheckpointCommand : Command
    {
        [Inject]       private IRunModel               _runModel        { get; set; }
        [InjectSignal] private GameplaySignals         _signals         { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }
        [SignalParam]  private int                     _zone            { get; set; }
        [SignalParam]  private string                  _zoneName        { get; set; }

        public override void Execute()
        {
            if (!_runModel.IsRunning || _zone + 1 <= _runModel.Checkpoint)
                return;

            _runModel.SetCheckpoint(_zone + 1);
            bool isNew = _runModel.RaiseBestZone(_zone);
            _runModel.AddBalls(RunConstants.BallsPerCheckpoint);
            _signals.Outgoing.BallsChanged.Dispatch(_runModel.Balls);
            _signals.Outgoing.CheckpointReached.Dispatch(_runModel.Checkpoint, _zoneName, isNew);
            _internalSignals.ZoneMusic.Dispatch(_zone);
        }
    }
}
