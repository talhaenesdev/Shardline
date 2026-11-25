using UnityEngine;

namespace Modules.GlassModule.Data.ValueObjects
{
    /// <summary>One pane on the track: where it stands and whether it is still whole.</summary>
    public class PaneVO
    {
        public int        Id;
        public Vector3    Position;
        public Quaternion Rotation;
        public bool       IsBroken;
    }
}
