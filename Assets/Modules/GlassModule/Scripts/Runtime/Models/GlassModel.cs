using System.Collections.Generic;
using Modules.GlassModule.Data.ValueObjects;

namespace Modules.GlassModule.Models
{
    public class GlassModel : IGlassModel
    {
        private readonly Dictionary<int, PaneVO> _panes = new();

        public void AddPane(PaneVO pane) => _panes[pane.Id] = pane;

        public PaneVO GetPane(int id) => _panes.TryGetValue(id, out PaneVO pane) ? pane : null;

        public void BreakPane(int id)
        {
            if (_panes.TryGetValue(id, out PaneVO pane))
                pane.IsBroken = true;
        }

        public void RestoreAll()
        {
            foreach (PaneVO pane in _panes.Values)
                pane.IsBroken = false;
        }
    }
}
