using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.SharedData;
using Modules.GameplayModule.Data.UnityObjects;
using UnityEngine;

namespace Modules.GameplayModule.Models
{
    internal class GraphicsQualityModel : IGraphicsQualityModel
    {
        [Inject] private ISharedDataModel _sharedData { get; set; }

        private SD_ShardlineProgress Progress => _sharedData.GetScriptable<SD_ShardlineProgress>();

        public int Level => Mathf.Clamp(Progress.GraphicsQuality, 0, 2);

        public void Cycle() => Progress.GraphicsQuality = (Level + 1) % 3;
    }
}
