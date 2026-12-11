using System.Collections.Generic;
using FlowIoC.BaseModule.Adapters;
using FlowIoC.BaseModule.Constructables;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using Modules.TrackModule.Constants;
using Modules.TrackModule.Data.UnityObjects;
using Modules.TrackModule.Data.ValueObjects;
using Modules.TrackModule.RootsContexts;
using UnityEngine;

namespace Modules.TrackModule.Models
{
    public class TrackModel : ITrackModel, IConstructable
    {
        [Inject(nameof(TrackSystemContext))]
        private GameObject _root { get; set; }

        private readonly Queue<SegmentVO> _segments = new();
        private readonly TrackThemeCVO _blended = new();
        private CD_TrackThemes _config;

        public bool IsPostConstructed { get; set; }
        public bool IsDeconstructed { get; set; }

        public float Distance   { get; private set; }
        public int   Zone       { get; private set; }
        public float NextStartZ { get; private set; }
        public int   NextIndex  { get; private set; }
        public int   VisualQuality { get; private set; } = 1;

        public IReadOnlyCollection<SegmentVO> Segments => _segments;

        public void PostConstruct()
        {
            if (_root == null) return;

            var adapter = _root.GetComponent<RootAdapter>();
            if (adapter == null)
            {
                FlowLogger.LogError("TrackSystemRoot has no RootAdapter, so CD_TrackThemes cannot be read and the track wears no theme.", _root);
                return;
            }

            _config = adapter.GetScriptable<CD_TrackThemes>();
            if (_config == null || _config.Themes.Count == 0)
            {
                FlowLogger.LogError("TrackSystemRoot's adapter files no CD_TrackThemes with a theme in it, so the track wears no theme.", _root);
                _config = null;
            }
        }

        public void Deconstruct()
        {
            _segments.Clear();
            _config = null;
        }

        public TrackThemeCVO ThemeAt(float distance)
        {
            if (_config == null)
                return null;

            float position = Mathf.Max(0f, distance) / _config.ThemeLength;
            int band = Mathf.FloorToInt(position);
            float intoBand = position - band;
            float hold = 1f - _config.BlendShare;

            TrackThemeCVO current = _config.Themes[band % _config.Themes.Count];
            TrackThemeCVO next = _config.Themes[(band + 1) % _config.Themes.Count];
            float t = intoBand <= hold || _config.BlendShare <= 0f
                ? 0f
                : Mathf.SmoothStep(0f, 1f, (intoBand - hold) / _config.BlendShare);

            _blended.Blend(current, next, t);
            return _blended;
        }

        public string ZoneName(int zone) =>
            _config == null ? string.Empty : _config.Themes[Mathf.Max(0, zone) % _config.Themes.Count].Name;

        public int ZoneAt(float distance) =>
            _config == null ? 0 : Mathf.FloorToInt(Mathf.Max(0f, distance) / _config.ThemeLength);

        public void SetZone(int zone) => Zone = zone;

        public void SkipTo(float startZ, int index)
        {
            NextStartZ = startZ;
            NextIndex = index;
        }

        public void SetDistance(float distance) => Distance = distance;

        public void SetVisualQuality(int level) => VisualQuality = Mathf.Clamp(level, 0, 2);

        public void AddSegment(SegmentVO segment, float length)
        {
            _segments.Enqueue(segment);
            NextStartZ = segment.StartZ + length;
            NextIndex = segment.Index + 1;
        }

        public SegmentVO RemoveOldest() => _segments.Count > 0 ? _segments.Dequeue() : null;

        public List<SegmentVO> Reset()
        {
            List<SegmentVO> built = new(_segments);
            _segments.Clear();
            Distance = 0f;
            Zone = 0;
            NextStartZ = 0f;
            NextIndex = 0;
            return built;
        }
    }
}
