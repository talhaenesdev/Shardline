using FlowIoC.BaseModule.Signals;

namespace Modules.GameplayModule.Signals
{
    /// <summary>
    /// What the module says to its own commands and its view. None of these leave the module.
    /// </summary>
    internal class GameplayInternalSignals : ISignalHolder
    {
        /// <summary>The game came up: publish what is kept between runs and dress the world behind the menu.</summary>
        public Signal Boot = new();

        /// <summary>One frame of a run.</summary>
        public Signal Tick = new(hideCommandLog: true);

        /// <summary>Place the run camera this far along the track.</summary>
        public Signal<float, float> DrawCamera = new(hideCommandLog: true);

        /// <summary>Give the camera a short impact response after a valid pane hit.</summary>
        public Signal ImpactFeedback = new();

        /// <summary>The active power-up ran out.</summary>
        public Signal PowerUpExpired = new();

        public Signal ShotAudio = new();
        public Signal GlassAudio = new();
        public Signal CrackAudio = new();

        /// <summary>The music moves to the key of this zone.</summary>
        public Signal<int> ZoneMusic = new();
        public Signal<bool> ApplyAudioMute = new();
        public Signal<bool> ApplyVibration = new();
        public Signal<bool> ApplyCameraMotion = new();
    }
}
