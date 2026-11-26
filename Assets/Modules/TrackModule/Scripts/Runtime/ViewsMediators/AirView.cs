using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using Modules.TrackModule.Data.ValueObjects;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.TrackModule.ViewsMediators
{
    /// <summary>
    /// The sky, fog and sunlight of the open track. The camera clears to the fog colour, so the
    /// distance fades into one endless sky rather than ending at a wall.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    public class AirView : MonoBehaviour, IView
    {
        [SerializeField] private Light _sun;
        [SerializeField] private Material _skyMaterial;
        [SerializeField] private float _fogStart = 40f;
        [SerializeField] private float _fogEnd   = 210f;

        private static readonly int TopColorId = Shader.PropertyToID("_TopColor");
        private static readonly int HorizonColorId = Shader.PropertyToID("_HorizonColor");
        private static readonly int BottomColorId = Shader.PropertyToID("_BottomColor");
        private static readonly int SunColorId = Shader.PropertyToID("_SunColor");
        private static readonly int SunDirectionId = Shader.PropertyToID("_SunDirection");

        public bool IsRegistered { get; set; }

        private void OnEnable()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = _fogStart;
            RenderSettings.fogEndDistance = _fogEnd;
            RenderSettings.ambientMode = AmbientMode.Trilight;

            if (_skyMaterial != null)
                RenderSettings.skybox = _skyMaterial;
        }

        public void Draw(TrackThemeCVO air)
        {
            RenderSettings.fogColor = air.Sky;
            RenderSettings.ambientSkyColor = air.AmbientSky;
            RenderSettings.ambientEquatorColor = air.AmbientEquator;
            RenderSettings.ambientGroundColor = air.AmbientGround;

            if (_sun != null)
                _sun.color = air.Sun;

            if (_skyMaterial != null)
            {
                _skyMaterial.SetColor(TopColorId, air.Sky * 0.55f);
                _skyMaterial.SetColor(HorizonColorId, air.AmbientSky * 1.15f);
                _skyMaterial.SetColor(BottomColorId, Color.Lerp(air.AmbientEquator, air.Cloud, 0.35f));
                _skyMaterial.SetColor(SunColorId, air.Sun * 2.2f);

                if (_sun != null)
                    _skyMaterial.SetVector(SunDirectionId, -_sun.transform.forward);
            }

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.clearFlags = _skyMaterial == null ? CameraClearFlags.SolidColor : CameraClearFlags.Skybox;
                cam.backgroundColor = air.Sky;
            }
        }
    }
}
