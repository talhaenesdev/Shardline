using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;
using Modules.GameplayModule.Signals;
using UnityEngine;

namespace Modules.GameplayModule.Controllers
{
    internal class ApplyGraphicsQualityCommand : Command
    {
        [Inject] private IGraphicsQualityModel _model { get; set; }
        [InjectSignal] private GameplaySignals _signals { get; set; }

        public override void Execute()
        {
            switch (_model.Level)
            {
                case 0:
                    Application.targetFrameRate = 60;
                    QualitySettings.shadowDistance = 28f;
                    QualitySettings.shadowCascades = 1;
                    QualitySettings.antiAliasing = 0;
                    QualitySettings.lodBias = 0.72f;
                    QualitySettings.globalTextureMipmapLimit = 1;
                    QualitySettings.realtimeReflectionProbes = false;
                    break;
                case 2:
                    Application.targetFrameRate = 60;
                    QualitySettings.shadowDistance = 80f;
                    QualitySettings.shadowCascades = 4;
                    QualitySettings.antiAliasing = 4;
                    QualitySettings.lodBias = 1.35f;
                    QualitySettings.globalTextureMipmapLimit = 0;
                    QualitySettings.realtimeReflectionProbes = true;
                    break;
                default:
                    Application.targetFrameRate = 60;
                    QualitySettings.shadowDistance = 50f;
                    QualitySettings.shadowCascades = 2;
                    QualitySettings.antiAliasing = 2;
                    QualitySettings.lodBias = 1f;
                    QualitySettings.globalTextureMipmapLimit = 0;
                    QualitySettings.realtimeReflectionProbes = true;
                    break;
            }

            QualitySettings.vSyncCount = 0;
            _signals.Outgoing.GraphicsQualityChanged.Dispatch(_model.Level);
        }
    }
}
