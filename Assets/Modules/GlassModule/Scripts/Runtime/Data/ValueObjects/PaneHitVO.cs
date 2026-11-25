using UnityEngine;

namespace Modules.GlassModule.Data.ValueObjects
{
    /// <summary>A ball reached a pane: which pane, where, and how fast the ball was going.</summary>
    public class PaneHitVO
    {
        public int     PaneId;
        public Vector3 Point;
        public Vector3 Velocity;
    }
}
