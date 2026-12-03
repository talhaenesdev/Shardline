using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using UnityEngine;

namespace Modules.GameplayModule.ViewsMediators
{
    /// <summary>
    /// The camera rig that flies down the track. It is placed, it never moves itself: each frame it
    /// is handed the distance and the speed, and from those it banks into slow curves, bobs a
    /// little, widens its view and streams speed lines as the run gets faster.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    public class RunCameraView : MonoBehaviour, IView
    {
        [Header("Feel of speed")]
        [SerializeField] private Camera         _camera;
        [SerializeField] private ParticleSystem _speedLines;
        [SerializeField] private float _slowSpeed  = 8f;
        [SerializeField] private float _fastSpeed  = 18f;
        [SerializeField] private float _fovSlow    = 66f;
        [SerializeField] private float _fovFast    = 80f;
        [SerializeField] private float _maxBank    = 5f;
        [SerializeField] private float _maxLines   = 140f;

        private Vector3    _startPosition;
        private Quaternion _startRotation;
        private Quaternion _baseRotation;
        private bool       _hasStart;
        private float      _impactTime;
        private float      _impactStrength;
        private float      _motion = 1f;

        public bool IsRegistered { get; set; }

        /// <summary>With motion off the camera flies level: no banking, sway, bob or shake.</summary>
        public void SetMotion(bool on) => _motion = on ? 1f : 0f;

        public void PlaceAt(float distance, float speed)
        {
            if (!_hasStart)
            {
                _startPosition = transform.position;
                _startRotation = transform.localRotation;
                _hasStart = true;
            }

            float pace = Mathf.InverseLerp(_slowSpeed, _fastSpeed, speed);

            // Two slow waves of different length, so the banking never quite repeats.
            float bank = (Mathf.Sin(distance * 0.018f) * 0.75f + Mathf.Sin(distance * 0.047f) * 0.25f) * _maxBank * (0.5f + pace * 0.5f);
            float sway = Mathf.Sin(distance * 0.018f + 0.6f) * 1.4f;
            float bob  = Mathf.Sin(distance * 0.9f) * 0.035f;
            bank *= _motion;
            sway *= _motion;
            bob  *= _motion;

            transform.position = _startPosition + Vector3.forward * distance + Vector3.up * bob;
            _baseRotation = _startRotation * Quaternion.Euler(0f, sway, bank);
            transform.localRotation = _baseRotation;

            if (_camera != null)
                _camera.fieldOfView = Mathf.Lerp(_fovSlow, _fovFast, pace);

            if (_speedLines != null)
            {
                ParticleSystem.EmissionModule emission = _speedLines.emission;
                emission.rateOverTime = distance > 1f ? Mathf.Lerp(12f, _maxLines, pace) : 0f;
            }
        }

        public void PlayImpact()
        {
            if (_motion <= 0f)
                return;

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
            transform.localRotation = _baseRotation * Quaternion.Euler(Random.Range(-0.35f, 0.35f) * fade, 0f, Random.Range(-0.5f, 0.5f) * fade);

            if (_impactTime <= 0f)
            {
                _impactStrength = 0f;
                transform.localRotation = _baseRotation;
            }
        }
    }
}
