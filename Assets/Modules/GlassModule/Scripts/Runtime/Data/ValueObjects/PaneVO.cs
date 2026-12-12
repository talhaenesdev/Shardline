using Modules.GlassModule.Entities;
using Modules.GlassModule.Enums;
using UnityEngine;

namespace Modules.GlassModule.Data.ValueObjects
{
    /// <summary>One piece of glass on the track: what it is, where it stands, the pooled body standing there, and what became of it.</summary>
    public class PaneVO
    {
        public int        Id;
        public PaneKind   Kind;
        public Vector3    Position;
        public Quaternion Rotation;
        public GlassPane  Body;

        /// <summary>The pool its shards come from, cut to this pane's shape.</summary>
        public string     ShardsPoolKey;
        /// <summary>The zone colour the plain glass was tinted with, carried to its shards; null keeps the material's own.</summary>
        public Color?     Tint;
        public bool       IsBroken;

        /// <summary>For a power crystal, which power it carries: 1 triple shot, 2 slow motion, 3 shield.</summary>
        public int        Power;

        /// <summary>Hits it still takes before it breaks: 1 for ordinary glass, 2 for armoured.</summary>
        public int        Hits = 1;

        /// <summary>The camera has gone past it, so it can no longer be flown into.</summary>
        public bool IsPassed;

        /// <summary>Where it stands at rest; a moving pane sways around this.</summary>
        public Vector3 Home;
        public Quaternion HomeRotation;

        /// <summary>Side to side or up and down: the direction, how far and how fast. Zero amplitude stands still.</summary>
        public Vector3 SwayAxis;
        public float   SwayAmplitude;
        public float   SwaySpeed;
        public float   SwayPhase;

        /// <summary>Degrees a second it turns in its own plane.</summary>
        public float SpinSpeed;

        /// <summary>A second axis swayed a quarter turn behind the first, so the pane circles instead of sliding.</summary>
        public Vector3 OrbitAxis;

        /// <summary>Degrees it rocks back and forth in its own plane, like a pendulum.</summary>
        public float SwingDegrees;

        /// <summary>Degrees it swings open and shut about its upright axis, like a revolving door.</summary>
        public float DoorDegrees;

        /// <summary>A metal gate: balls bounce off it and it never breaks; only its lock opens it.</summary>
        public bool IsMetal;

        /// <summary>Locks still standing on this gate or boss; it opens when the last one breaks.</summary>
        public int LocksLeft;

        /// <summary>A mini boss: a great armoured pane ringed by orbiting locks, which shatters once they are all broken.</summary>
        public bool IsBoss;

        /// <summary>For a lock, the gate it opens.</summary>
        public int GateId;

        /// <summary>The gate is lifting out of the way, and how far it has risen.</summary>
        public bool  IsOpening;
        public float Lift;

        /// <summary>A fan blade: it circles this hub at this radius, pointing outward, turning this many degrees a second.</summary>
        public Vector3 HubCentre;
        public float   HubRadius;
        public float   HubSpeed;
        public float   HubPhase;

        /// <summary>A laser gate's beam is on: flying through it now is a crash.</summary>
        public bool IsLit;

        public bool IsMoving => SwayAmplitude > 0f || SpinSpeed != 0f || SwingDegrees > 0f || DoorDegrees > 0f || IsOpening || HubSpeed != 0f || Kind == PaneKind.Laser;
    }
}
