using UnityEngine;

namespace Modules.ShooterModule.Models
{
    public interface IShooterModel
    {
        /// <summary>The screen point of the last tap, kept until the run answers the shot request.</summary>
        Vector2 AimPoint { get; }

        void SetAim(Vector2 screenPoint);
    }
}
