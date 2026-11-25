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
        [SerializeField] private float _fogStart = 40f;
        [SerializeField] private float _fogEnd   = 185f;

        public bool IsRegistered { get; set; }

        private void OnEnable()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = _fogStart;
            RenderSettings.fogEndDistance = _fogEnd;
            RenderSettings.ambientMode = AmbientMode.Trilight;
        }

        public void Draw(TrackThemeCVO air)
        {
            RenderSettings.fogColor = air.Sky;
            RenderSettings.ambientSkyColor = air.AmbientSky;
            RenderSettings.ambientEquatorColor = air.AmbientEquator;
            RenderSettings.ambientGroundColor = air.AmbientGround;

            if (_sun != null)
                _sun.color = air.Sun;

            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = air.Sky;
            }
        }
    }
}
