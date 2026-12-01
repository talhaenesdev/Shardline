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
        public bool       IsBroken;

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

        public bool IsMoving => SwayAmplitude > 0f || SpinSpeed != 0f;
    }
}
