namespace Modules.GlassModule.Enums
{
    /// <summary>What a piece of glass on the track is. Numbered: Unity stores enums as ints.</summary>
    public enum PaneKind
    {
        /// <summary>Off to the side: breaking it pays a ball, missing it costs nothing.</summary>
        Side = 0,

        /// <summary>Right in the camera's path: break it, or fly into it and lose a life.</summary>
        Blocking = 1,

        /// <summary>A crystal: breaking it pays extra balls.</summary>
        Crystal = 2,

        /// <summary>A coloured crystal: breaking it switches on a power-up (PaneVO.Power).</summary>
        PowerCrystal = 3,

        /// <summary>The glass lock on a metal gate: breaking it lifts the gate (PaneVO.GateId).</summary>
        Lock = 4,

        /// <summary>Glass with a burning core: breaking it shatters every pane near it, and those may carry on the chain.</summary>
        Explosive = 5,

        /// <summary>A laser gate: a beam across the path that switches on and off. It cannot be shot; fly through while it is dark.</summary>
        Laser = 6,
    }
}
