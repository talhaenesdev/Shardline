using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// The camera flew into a pane it should have broken: one life goes, the combo breaks, and the
    /// hit is felt. A crash after the run has ended counts for nothing, and the sequence stops.
    /// </summary>
    internal class CrashCommand : Command
    {
        [Inject]       private IRunModel               _runModel        { get; set; }
        [InjectSignal] private GameplaySignals         _signals         { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            if (!_runModel.IsRunning)
            {
                Retain();
                Stop();
                return;
            }

            // A shield takes the hit instead of a life, and the run carries on as if nothing broke.
            if (_runModel.ActivePower == Enums.PowerUp.Shield)
            {
                _runModel.ClearPower();
                _signals.Outgoing.PowerUpChanged.Dispatch((int) Enums.PowerUp.None, 0f);
                _internalSignals.ImpactFeedback.Dispatch();
                _internalSignals.GlassAudio.Dispatch();
                Retain();
                Stop();
                return;
            }

            _runModel.LoseLife();
            _signals.Outgoing.LivesChanged.Dispatch(_runModel.Lives);
            _signals.Outgoing.ComboChanged.Dispatch(_runModel.Combo);
            _internalSignals.ImpactFeedback.Dispatch();
            _internalSignals.GlassAudio.Dispatch();
        }
    }
}
