using FlowIoC.BaseModule.Signals;
using UnityEngine;

namespace Modules.GlassModule.Signals
{
    public class GlassSignals : ISignalHolder
    {
        public GlassSignalsIncoming Incoming = new();
        public GlassSignalsOutgoing Outgoing = new();
    }

    public class GlassSignalsIncoming
    {
        /// <summary>Put glass over this stretch of track: it starts at the first value and is the second long.</summary>
        public Signal<float, float, Color> SpawnPanes = new();

        /// <summary>Everything before this distance is behind the camera: take its glass away.</summary>
        public Signal<float> ClearPanesBehind = new();

        /// <summary>Take every pane away, for a new run.</summary>
        public Signal ClearAllPanes = new();

        /// <summary>The camera is this far along the track: anything unbroken in its path is flown into. Every frame.</summary>
        public Signal<float> CheckCameraPassing = new(hideCommandLog: true);
    }

    public class GlassSignalsOutgoing
    {
        /// <summary>A ball broke a pane.</summary>
        public Signal PaneShattered = new();

        /// <summary>A ball cracked armoured glass without breaking it.</summary>
        public Signal PaneCracked = new();

        /// <summary>A ball broke a crystal.</summary>
        public Signal CrystalShattered = new();

        /// <summary>A ball broke a power crystal carrying this power: 1 triple shot, 2 slow motion, 3 shield.</summary>
        public Signal<int> PowerCrystalShattered = new();

        /// <summary>The camera flew into an unbroken blocking pane.</summary>
        public Signal PaneCrashed = new();

        /// <summary>The camera slipped past unbroken glass by a hair, or through a laser gate while it was dark.</summary>
        public Signal NearMissed = new();

        /// <summary>A ball hit a metal gate and bounced off.</summary>
        public Signal MetalClanged = new();

        /// <summary>A gate's lock was shot and the gate is lifting.</summary>
        public Signal GateOpened = new();

        /// <summary>Explosive glass went off, shattering the glass around it.</summary>
        public Signal PaneExploded = new();

        /// <summary>The mini boss shattered.</summary>
        public Signal BossDefeated = new();
    }
}
