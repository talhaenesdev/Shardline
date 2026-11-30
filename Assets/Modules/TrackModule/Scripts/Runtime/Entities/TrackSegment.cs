using FlowIoC.PoolModule.Entities;
using Modules.TrackModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.TrackModule.Entities
{
    /// <summary>
    /// A pooled piece of the open-air track. Its renderers are sorted by role when the prefab is
    /// built, so a theme is worn by setting three colours.
    /// </summary>
    public class TrackSegment : PoolableItem
    {
        private static readonly int BaseColorId     = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Renderer[] _ground;
        [SerializeField] private Renderer[] _accent;
        [SerializeField] private Renderer[] _glow;
        [SerializeField] private Renderer[] _cloud;
        [SerializeField] private Renderer[] _beams;

        private MaterialPropertyBlock _block;

        public override void OnInitialized() => _block = new MaterialPropertyBlock();

        public void Place(float startZ) => transform.SetPositionAndRotation(new Vector3(0f, 0f, startZ), Quaternion.identity);

        public void Wear(TrackThemeCVO theme)
        {
            Paint(_ground, theme.Ground, Color.black);
            Paint(_accent, theme.Accent, Color.black);
            Paint(_glow, theme.Glow, theme.Glow);
            // A little light of their own keeps clouds soft instead of grey in their own shadow.
            Paint(_cloud, theme.Cloud, theme.Cloud * 0.35f);
            Paint(_beams, theme.Glow, theme.Glow * 1.8f);
        }

        public void ApplyVisualQuality(int level)
        {
            bool showBeams = level > 0;
            foreach (Renderer beam in _beams)
                beam.enabled = showBeams;
        }

        private void Paint(Renderer[] renderers, Color baseColor, Color emission)
        {
            _block.Clear();
            _block.SetColor(BaseColorId, baseColor);
            _block.SetColor(EmissionColorId, emission);

            foreach (Renderer target in renderers)
                target.SetPropertyBlock(_block);
        }
    }
}
