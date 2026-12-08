using FlowIoC.BaseModule.Signals;

namespace Modules.ShooterModule.Signals
{
    public class ShooterSignals : ISignalHolder
    {
        public ShooterSignalsIncoming Incoming = new();
        public ShooterSignalsOutgoing Outgoing = new();
    }

    public class ShooterSignalsIncoming
    {
        /// <summary>The run allowed the shot the player asked for: launch this many balls at the stored aim.</summary>
        public Signal<int> Fire = new();

        /// <summary>The run ended: remove every ball that still belongs to it.</summary>
        public Signal ClearBalls = new();

        /// <summary>Balls from now on wear these colours: the ball and its trail.</summary>
        public Signal<UnityEngine.Color, UnityEngine.Color> ApplyBallSkin = new();
    }

    public class ShooterSignalsOutgoing
    {
        /// <summary>The player tapped and the aim is stored. Whether a shot follows is the run's call.</summary>
        public Signal ShotRequested = new();
    }
}
