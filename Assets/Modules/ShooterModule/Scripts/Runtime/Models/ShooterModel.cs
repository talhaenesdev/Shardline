using UnityEngine;

namespace Modules.ShooterModule.Models
{
    public class ShooterModel : IShooterModel
    {
        public Vector2 AimPoint { get; private set; }

        public void SetAim(Vector2 screenPoint) => AimPoint = screenPoint;
    }
}
