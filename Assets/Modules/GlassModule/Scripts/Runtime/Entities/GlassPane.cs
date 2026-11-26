using FlowIoC.BaseModule.Signals;
using FlowIoC.PoolModule.Entities;
using Modules.GlassModule.Constants;
using Modules.GlassModule.Data.ValueObjects;
using UnityEngine;

namespace Modules.GlassModule.Entities
{
    /// <summary>
    /// A whole pane, taken from the pool where the track asks for glass. Its collider is a trigger,
    /// so a ball that breaks it carries on through. It reports the ball on the signal it was armed
    /// with and decides nothing about it.
    /// </summary>
    public class GlassPane : PoolableItem
    {
        private static readonly Collider[] OverlapBuffer = new Collider[8];

        private int _id;
        private Signal<PaneHitVO> _hit;
        private BoxCollider _collider;

        private void Awake() => _collider = GetComponent<BoxCollider>();

        /// <summary>Gives the pane the id it reports under and the signal it reports on.</summary>
        public void Arm(int id, Signal<PaneHitVO> hit)
        {
            _id = id;
            _hit = hit;
        }

        public void Place(Vector3 position, Quaternion rotation) => transform.SetPositionAndRotation(position, rotation);

        public override void OnReturnToPool() => _hit = null;

        private void OnTriggerEnter(Collider other)
        {
            ReportHit(other);
        }

        /// <summary>
        /// Continuous rigidbodies can cross a trigger between mobile physics steps. The overlap
        /// sweep is a cheap fallback for the handful of live panes and uses the same raw hit path.
        /// </summary>
        private void FixedUpdate()
        {
            if (_hit == null)
                return;

            if (_collider == null)
                _collider = GetComponent<BoxCollider>();
            if (_collider == null)
                return;

            Vector3 halfExtents = Vector3.Scale(_collider.size * 0.5f, transform.lossyScale);
            Vector3 center = transform.TransformPoint(_collider.center);
            int count = Physics.OverlapBoxNonAlloc(center, halfExtents, OverlapBuffer, transform.rotation,
                ~0, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                Collider candidate = OverlapBuffer[i];
                if (candidate != null && candidate.CompareTag(GlassConstants.BallTag))
                {
                    ReportHit(candidate);
                    break;
                }
            }
        }

        private void ReportHit(Collider other)
        {
            if (_hit == null || !other.CompareTag(GlassConstants.BallTag) || other.attachedRigidbody == null)
                return;

            Signal<PaneHitVO> hit = _hit;
            _hit = null;
            hit.Dispatch(new PaneHitVO
            {
                PaneId = _id,
                Point = other.ClosestPoint(transform.position),
                Velocity = other.attachedRigidbody.linearVelocity,
            });
        }
    }
}
