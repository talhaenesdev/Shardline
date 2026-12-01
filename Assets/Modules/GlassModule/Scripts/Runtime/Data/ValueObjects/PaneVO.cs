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
    }
}
