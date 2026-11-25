using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.ShooterModule.Models;
using UnityEngine;

namespace Modules.ShooterModule.Controllers
{
    internal class StoreAimCommand : Command
    {
        [Inject]      private IShooterModel _shooterModel { get; set; }
        [SignalParam] private Vector2       _screenPoint  { get; set; }

        public override void Execute() => _shooterModel.SetAim(_screenPoint);
    }
}
