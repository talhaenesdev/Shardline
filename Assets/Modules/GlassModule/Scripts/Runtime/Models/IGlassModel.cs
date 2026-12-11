using System.Collections.Generic;
using Modules.GlassModule.Data.ValueObjects;

namespace Modules.GlassModule.Models
{
    public interface IGlassModel
    {
        /// <summary>A fresh id for the next pane.</summary>
        int TakeId();

        void AddPane(PaneVO pane);

        /// <summary>The pane with this id, or null when no pane stands under it.</summary>
        PaneVO GetPane(int id);

        void BreakPane(int id);

        /// <summary>Every pane on the track, in no particular order.</summary>
        IEnumerable<PaneVO> Panes { get; }

        /// <summary>Forgets every pane standing before this distance and hands them back.</summary>
        List<PaneVO> RemoveBehind(float z);

        /// <summary>Forgets every pane and hands them back.</summary>
        List<PaneVO> RemoveAll();

        /// <summary>Where the camera last was along the track; back to zero when the glass is all cleared.</summary>
        float CameraZ { get; }
        void SetCameraZ(float z);
    }
}
