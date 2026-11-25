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
        private int _id;
        private Signal<PaneHitVO> _hit;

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
            if (_hit == null || !other.CompareTag(GlassConstants.BallTag) || other.attachedRigidbody == null)
                return;

            _hit.Dispatch(new PaneHitVO
            {
                PaneId = _id,
                Point = other.ClosestPoint(transform.position),
                Velocity = other.attachedRigidbody.linearVelocity,
            });
        }
    }
}
