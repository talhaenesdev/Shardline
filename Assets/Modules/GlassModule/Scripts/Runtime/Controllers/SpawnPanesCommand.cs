using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.PoolModule.Services;
using Modules.GlassModule.Constants;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Entities;
using Modules.GlassModule.Enums;
using Modules.GlassModule.Models;
using Modules.GlassModule.Signals;
using UnityEngine;

namespace Modules.GlassModule.Controllers
{
    /// <summary>
    /// Fills a stretch of track with glass: usually one blocking pane right in the camera's path,
    /// a few side panes off to either side, and now and then a crystal.
    /// </summary>
    internal class SpawnPanesCommand : Command
    {
        [Inject]       private IPoolService         _poolService     { get; set; }
        [Inject]       private IGlassModel          _glassModel      { get; set; }
        [InjectSignal] private GlassInternalSignals _internalSignals { get; set; }
        [SignalParam(0)] private float              _startZ          { get; set; }
        [SignalParam(1)] private float              _length          { get; set; }

        public override void Execute()
        {
            float from = Mathf.Max(_startZ, GlassConstants.ClearStart);
            float to = _startZ + _length;
            if (from >= to)
                return;

            int sides = Random.Range(GlassConstants.MinPanesPerSegment - 1, GlassConstants.MaxPanesPerSegment - 1);
            float slice = (to - from) / Mathf.Max(1, sides);
            for (int i = 0; i < sides; i++)
            {
                float side = Random.value < 0.5f ? -1f : 1f;
                Vector3 position = new(
                    side * Random.Range(GlassConstants.SideClearance, GlassConstants.SpreadHalfWidth),
                    Random.Range(GlassConstants.MinHeight, GlassConstants.MaxHeight),
                    from + slice * (i + Random.Range(0.2f, 0.8f)));
                if (!Place(PickShape(), PaneKind.Side, position, Random.Range(-GlassConstants.MaxYaw, GlassConstants.MaxYaw)))
                    return;
            }

            if (Random.value < GlassConstants.BlockingChance)
            {
                Vector3 position = new(
                    Random.Range(-GlassConstants.BlockingHalfWidth, GlassConstants.BlockingHalfWidth),
                    GlassConstants.CameraHeight + Random.Range(-0.3f, 0.3f),
                    Mathf.Lerp(from, to, Random.Range(0.35f, 0.65f)));
                float armoured = Mathf.InverseLerp(GlassConstants.ArmouredStart, GlassConstants.ArmouredRampEnd, position.z) * GlassConstants.MaxArmouredChance;
                bool placed = position.z >= GlassConstants.ArmouredStart && Random.value < armoured
                    ? Place(GlassConstants.ArmouredPoolKey, GlassConstants.ShardsPoolKey, PaneKind.Blocking, position, Random.Range(-8f, 8f), 0, 2)
                    : Place(PickShape(), PaneKind.Blocking, position, Random.Range(-8f, 8f));
                if (!placed)
                    return;
            }

            if (Random.value < GlassConstants.CrystalChance)
            {
                Vector3 position = new(
                    Random.Range(-5f, 5f),
                    Random.Range(1.6f, 4.2f),
                    Mathf.Lerp(from, to, Random.Range(0.1f, 0.9f)));
                Place(GlassConstants.CrystalPoolKey, null, PaneKind.Crystal, position, 0f);
            }

            if (from >= GlassConstants.PowerStart && Random.value < GlassConstants.PowerChance)
            {
                int power = GlassConstants.Powers[Random.Range(0, GlassConstants.Powers.Length)];
                Vector3 position = new(
                    Random.Range(-3.5f, 3.5f),
                    Random.Range(2f, 3.8f),
                    Mathf.Lerp(from, to, Random.Range(0.2f, 0.8f)));
                Place(GlassConstants.PowerCrystalPoolKey(power), null, PaneKind.PowerCrystal, position, 0f, power);
            }
        }

        /// <summary>Most panes take one of the shapes; the rest stay the plain rectangle (null).</summary>
        private static string PickShape() =>
            Random.value < GlassConstants.ShapeChance
                ? GlassConstants.Shapes[Random.Range(0, GlassConstants.Shapes.Length)]
                : null;

        private bool Place(string shape, PaneKind kind, Vector3 position, float yaw) =>
            shape == null
                ? Place(GlassConstants.PanePoolKey, GlassConstants.ShardsPoolKey, kind, position, yaw)
                : Place(GlassConstants.ShapePoolKey(shape), GlassConstants.ShapeShardsPoolKey(shape), kind, position, yaw);

        /// <summary>
        /// Further down the track more panes move. A blocking pane only slides within the camera's
        /// path or spins, so it still has to be shot; a side pane may sway wider or bob.
        /// </summary>
        private void PickMotion(PaneVO pane)
        {
            float ramp = Mathf.InverseLerp(GlassConstants.MovingStart, GlassConstants.MovingRampEnd, pane.Home.z);
            if (pane.Kind == PaneKind.Crystal || pane.Kind == PaneKind.PowerCrystal || pane.Home.z < GlassConstants.MovingStart || Random.value > ramp * GlassConstants.MaxMovingChance + 0.1f)
                return;

            pane.SwayPhase = Random.Range(0f, Mathf.PI * 2f);
            pane.SwaySpeed = Random.Range(1.2f, 2.2f + ramp);
            float roll = Random.value;
            if (roll < 0.3f)
            {
                pane.SwayAxis = Vector3.right;
                // A sliding blocking pane sways about the centre line, so it never leaves the path.
                if (pane.Kind == PaneKind.Blocking)
                    pane.Home.x = 0f;
                pane.SwayAmplitude = pane.Kind == PaneKind.Blocking ? GlassConstants.BlockingHalfWidth : Random.Range(0.8f, 1.8f);
            }
            else if (roll < 0.45f)
            {
                pane.SwayAxis = Vector3.up;
                pane.SwayAmplitude = Random.Range(0.3f, 0.7f);
            }
            else if (roll < 0.6f)
            {
                // Circles in its own plane: a target that never stands where it stood.
                pane.SwayAxis = Vector3.right;
                pane.OrbitAxis = Vector3.up;
                pane.SwayAmplitude = Random.Range(0.35f, 0.75f);
                pane.SwaySpeed *= 0.8f;
            }
            else if (roll < 0.75f)
            {
                pane.SwingDegrees = Random.Range(25f, 50f);
                pane.SwaySpeed *= 1.2f;
            }
            else if (roll < 0.87f && pane.Kind != PaneKind.Blocking)
            {
                // Swings edge-on and back, so it is only worth shooting while it faces the camera.
                pane.DoorDegrees = Random.Range(55f, 80f);
            }
            else
            {
                pane.SpinSpeed = (Random.value < 0.5f ? -1f : 1f) * Random.Range(40f, 90f + ramp * 60f);
            }
        }

        private bool Place(string poolKey, string shardsPoolKey, PaneKind kind, Vector3 position, float yaw, int power = 0, int hits = 1)
        {
            GlassPane body = _poolService.Get<GlassPane>(poolKey);
            if (body == null)
            {
                FlowLogger.LogError($"SpawnPanesCommand - the pool handed out nothing for {poolKey}. Is it in Pool_Glass?");
                return false;
            }

            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            PaneVO pane = new()
            {
                Id = _glassModel.TakeId(), Kind = kind, Position = position, Rotation = rotation, Body = body,
                Home = position, HomeRotation = rotation, ShardsPoolKey = shardsPoolKey, Power = power, Hits = hits,
            };
            PickMotion(pane);
            body.Place(position, rotation);
            body.Arm(pane.Id, _internalSignals.PaneHit);
            _glassModel.AddPane(pane);
            return true;
        }
    }
}
