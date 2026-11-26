using FlowIoC.BaseModule.Signals;
using UnityEngine;

namespace Modules.ShooterModule.Signals
{
    /// <summary>
    /// What the module says to its own commands and its view. None of these leave the module.
    /// </summary>
    internal class ShooterInternalSignals : ISignalHolder
    {
        /// <summary>The view saw a tap at this screen point.</summary>
        public Signal<Vector2> Tapped = new();

        /// <summary>The view should launch this many balls towards this screen point.</summary>
        public Signal<Vector2, int> LaunchBalls = new();

        /// <summary>The view should remove every active ball.</summary>
        public Signal ClearBalls = new();
    }
}
