using System.Collections.Generic;
using Modules.GlassModule.Data.ValueObjects;

namespace Modules.GlassModule.Models
{
    public class GlassModel : IGlassModel
    {
        private readonly Dictionary<int, PaneVO> _panes = new();
        private readonly List<PaneVO> _removed = new();
        private int _nextId = 1;

        public int TakeId() => _nextId++;

        public IEnumerable<PaneVO> Panes => _panes.Values;

        public void AddPane(PaneVO pane) => _panes[pane.Id] = pane;

        public PaneVO GetPane(int id) => _panes.TryGetValue(id, out PaneVO pane) ? pane : null;

        public void BreakPane(int id)
        {
            if (_panes.TryGetValue(id, out PaneVO pane))
                pane.IsBroken = true;
        }

        public List<PaneVO> RemoveBehind(float z)
        {
            _removed.Clear();
            foreach (PaneVO pane in _panes.Values)
            {
                if (pane.Position.z < z)
                    _removed.Add(pane);
            }

            foreach (PaneVO pane in _removed)
                _panes.Remove(pane.Id);

            return _removed;
        }

        public float CameraZ { get; private set; }

        public void SetCameraZ(float z) => CameraZ = z;

        public List<PaneVO> RemoveAll()
        {
            CameraZ = 0f;
            _removed.Clear();
            _removed.AddRange(_panes.Values);
            _panes.Clear();
            return _removed;
        }
    }
}
