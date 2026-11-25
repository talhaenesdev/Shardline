using Modules.GlassModule.Entities;
using UnityEngine;

namespace Modules.GlassModule.Data.ValueObjects
{
    /// <summary>One pane on the track: where it stands, the pooled body standing there, and whether it broke.</summary>
    public class PaneVO
    {
        public int        Id;
        public Vector3    Position;
        public Quaternion Rotation;
        public GlassPane  Body;
        public bool       IsBroken;
    }
}
