using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.TrackModule.Data.ValueObjects;
using Modules.TrackModule.Models;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Modules.TrackModule.Controllers
{
    internal class ApplyVisualQualityCommand : Command
    {
        [Inject] private ITrackModel _trackModel { get; set; }
        [SignalParam] private int _level { get; set; }

        public override void Execute()
        {
            _trackModel.SetVisualQuality(_level);

            foreach (SegmentVO segment in _trackModel.Segments)
                segment.Body.ApplyVisualQuality(_trackModel.VisualQuality);

            ReflectionProbe probe = Object.FindFirstObjectByType<ReflectionProbe>();
            if (probe != null)
                probe.enabled = _trackModel.VisualQuality > 0;

            Volume volume = Object.FindFirstObjectByType<Volume>();
            if (volume != null && volume.profile.TryGet(out Bloom bloom))
                bloom.intensity.Override(_trackModel.VisualQuality == 0 ? 0.16f : _trackModel.VisualQuality == 2 ? 0.42f : 0.3f);

            UniversalRenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (pipeline == null)
                return;

            if (pipeline.rendererDataList.Length == 0 || pipeline.rendererDataList[0] == null)
                return;

            foreach (ScriptableRendererFeature feature in pipeline.rendererDataList[0].rendererFeatures)
                if (feature is ScreenSpaceAmbientOcclusion)
                    feature.SetActive(_trackModel.VisualQuality > 0);
        }
    }
}
