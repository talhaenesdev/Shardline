using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using UnityEngine;

namespace Modules.GameplayModule.ViewsMediators
{
    /// <summary>The camera rig that flies down the track. It is placed, it never moves itself.</summary>
    [RequireComponent(typeof(ViewInjector))]
    public class RunCameraView : MonoBehaviour, IView
    {
        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private bool    _hasStart;
        private float _impactTime;
        private float _impactStrength;

        public bool IsRegistered { get; set; }

        public void PlaceAt(float distance)
        {
            if (!_hasStart)
            {
                _startPosition = transform.position;
                _startRotation = transform.localRotation;
                _hasStart = true;
            }

            transform.position = _startPosition + Vector3.forward * distance;
        }

        public void PlayImpact()
        {
            _impactTime = 0.16f;
            _impactStrength = Mathf.Min(0.16f, _impactStrength + 0.075f);
        }

        private void LateUpdate()
        {
            if (_impactTime <= 0f)
                return;

            _impactTime -= Time.unscaledDeltaTime;
            float fade = Mathf.Clamp01(_impactTime / 0.16f);
            transform.position += Random.insideUnitSphere * (_impactStrength * fade);
            transform.localRotation = _startRotation * Quaternion.Euler(Random.Range(-0.35f, 0.35f) * fade, 0f, Random.Range(-0.5f, 0.5f) * fade);

            if (_impactTime <= 0f)
            {
                _impactStrength = 0f;
                transform.localRotation = _startRotation;
            }
        }
    }
}
