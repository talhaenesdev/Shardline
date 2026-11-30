using System;
using System.Collections.Generic;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Modules.ShooterModule.ViewsMediators
{
    /// <summary>
    /// Reads the tap and throws the balls. It decides nothing: a tap is reported, and balls are
    /// launched only when the mediator says so.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    public class ShooterView : MonoBehaviour, IView
    {
        [SerializeField] private Rigidbody _ballPrefab;
        [SerializeField] private float     _launchSpeed   = 40f;
        [SerializeField] private float     _spawnDistance = 0.6f;
        [SerializeField] private float     _spreadRadius  = 0.25f;
        [SerializeField] private float     _ballLifetime  = 4f;

        private Material _trailMaterial;
        private readonly List<Rigidbody> _activeBalls = new();

        public bool IsRegistered { get; set; }

        public event Action<Vector2> Tapped;

        private readonly List<RaycastResult> _uiHits = new();
        private PointerEventData _uiPointer;

        private void Update()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame)
                return;

            Vector2 position = pointer.position.ReadValue();
            if (IsOverUi(position))
                return;

            Tapped?.Invoke(position);
        }

        /// <summary>A tap that lands on a button, a panel or any other UI is the UI's, not a throw.</summary>
        private bool IsOverUi(Vector2 screenPoint)
        {
            EventSystem events = EventSystem.current;
            if (events == null)
                return false;

            _uiPointer ??= new PointerEventData(events);
            _uiPointer.position = screenPoint;
            _uiHits.Clear();
            events.RaycastAll(_uiPointer, _uiHits);
            return _uiHits.Count > 0;
        }

        public void LaunchBalls(Vector2 screenPoint, int count)
        {
            Camera cam = Camera.main;
            if (cam == null || _ballPrefab == null)
                return;

            Ray ray = cam.ScreenPointToRay(screenPoint);
            Vector3 origin = ray.origin + ray.direction * _spawnDistance;

            for (int i = 0; i < count; i++)
            {
                Vector3 offset = count == 1
                    ? Vector3.zero
                    : Quaternion.AngleAxis(360f * i / count, ray.direction) * cam.transform.up * _spreadRadius;

                Rigidbody ball = Instantiate(_ballPrefab, origin + offset, Quaternion.identity);
                ball.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                ball.linearVelocity = ray.direction * _launchSpeed;
                _activeBalls.Add(ball);
                AddTrail(ball.gameObject);
                Destroy(ball.gameObject, _ballLifetime);
            }
        }

        public void ClearBalls()
        {
            for (int i = _activeBalls.Count - 1; i >= 0; i--)
            {
                Rigidbody ball = _activeBalls[i];
                if (ball != null)
                    Destroy(ball.gameObject);
            }

            _activeBalls.Clear();
        }

        private void AddTrail(GameObject ball)
        {
            if (_trailMaterial == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                _trailMaterial = new Material(shader) { name = "MT_Runtime_BallTrail" };
                _trailMaterial.SetColor("_BaseColor", new Color(0.2f, 1.8f, 2.8f, 1f));
            }

            TrailRenderer trail = ball.AddComponent<TrailRenderer>();
            trail.material = _trailMaterial;
            trail.time = 0.22f;
            trail.startWidth = 0.22f;
            trail.endWidth = 0f;
            trail.minVertexDistance = 0.06f;
            trail.numCornerVertices = 2;
            trail.emitting = true;
            trail.startColor = new Color(0.55f, 1f, 1f, 0.9f);
            trail.endColor = new Color(0.1f, 0.65f, 1f, 0f);
        }
    }
}
