using System;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using Modules.GlassModule.Constants;
using UnityEngine;

namespace Modules.GlassModule.ViewsMediators
{
    /// <summary>
    /// One whole pane. Its collider is a trigger, so a ball that breaks it carries on through. It
    /// reports the ball and is hidden or shown when told; whether the ball breaks it is not its call.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    public class GlassPaneView : MonoBehaviour, IView
    {
        [SerializeField] private Renderer _renderer;
        [SerializeField] private Collider _collider;

        public bool IsRegistered { get; set; }

        public int Id => GetInstanceID();

        public event Action<Vector3, Vector3> BallEntered;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(GlassConstants.BallTag) || other.attachedRigidbody == null)
                return;

            BallEntered?.Invoke(other.ClosestPoint(transform.position), other.attachedRigidbody.linearVelocity);
        }

        public void Hide() => SetWhole(false);

        public void Show() => SetWhole(true);

        private void SetWhole(bool whole)
        {
            _renderer.enabled = whole;
            _collider.enabled = whole;
        }
    }
}
