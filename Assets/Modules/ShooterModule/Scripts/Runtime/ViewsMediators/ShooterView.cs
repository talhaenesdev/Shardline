using System;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using UnityEngine;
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

        public bool IsRegistered { get; set; }

        public event Action<Vector2> Tapped;

        private void Update()
        {
            Pointer pointer = Pointer.current;
            if (pointer != null && pointer.press.wasPressedThisFrame)
                Tapped?.Invoke(pointer.position.ReadValue());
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
                ball.linearVelocity = ray.direction * _launchSpeed;
                Destroy(ball.gameObject, _ballLifetime);
            }
        }
    }
}
