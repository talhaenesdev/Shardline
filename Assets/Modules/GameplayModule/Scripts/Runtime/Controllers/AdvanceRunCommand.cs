using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    internal class AdvanceRunCommand : Command
    {
        [Inject] private IRunModel _runModel { get; set; }

        public override void Execute() => _runModel.Advance(Time.deltaTime);
    }
}
