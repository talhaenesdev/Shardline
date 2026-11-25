using System;
using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.Provider.Update;
using FlowIoC.BaseModule.Signals;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;

namespace Modules.GameplayModule.Controllers
{
    internal class StartFrameTickCommand : Command
    {
        [Inject]       private IUpdateProvider         _updateProvider  { get; set; }
        [Inject]       private IRunModel               _runModel        { get; set; }
        [InjectSignal] private GameplayInternalSignals _internalSignals { get; set; }

        public override void Execute()
        {
            _runModel.IsTicking = true;

            // A callback still on the frame carries the new run; a second one would tick twice a frame.
            if (_runModel.IsHooked)
                return;

            _runModel.IsHooked = true;

            // Locals: this command returns to its pool when Execute ends, and the callback outlives it.
            IRunModel runModel = _runModel;
            IUpdateProvider updateProvider = _updateProvider;
            Signal tick = _internalSignals.Tick;

            Action onFrame = null;
            onFrame = () =>
            {
                if (!runModel.IsTicking)
                {
                    updateProvider.RemoveUpdate(onFrame);
                    runModel.IsHooked = false;
                    return;
                }

                tick.Dispatch();
            };

            updateProvider.AddUpdate(onFrame);
        }
    }
}
