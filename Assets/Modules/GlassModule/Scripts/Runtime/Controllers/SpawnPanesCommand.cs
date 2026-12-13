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
        [SignalParam]    private Color              _glassTint       { get; set; }

        public override void Execute()
        {
            // Never right in front of the camera, at the very start or where a run jumped in.
            float from = Mathf.Max(_startZ, Mathf.Max(GlassConstants.ClearStart, _glassModel.CameraZ + GlassConstants.ClearStart));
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
                bool placed = position.z >= GlassConstants.ExplosiveStart && Random.value < GlassConstants.ExplosiveChance / Mathf.Max(1, sides)
                    ? Place(GlassConstants.ExplosivePoolKey, GlassConstants.ShardsPoolKey, PaneKind.Explosive, position, Random.Range(-GlassConstants.MaxYaw, GlassConstants.MaxYaw))
                    : Place(PickShape(), PaneKind.Side, position, Random.Range(-GlassConstants.MaxYaw, GlassConstants.MaxYaw));
                if (!placed)
                    return;
            }

            // A boss distance inside this stretch puts the boss there in place of the usual blocking pane.
            float boss = Mathf.Ceil(from / GlassConstants.BossEvery) * GlassConstants.BossEvery;
            if (boss >= GlassConstants.BossEvery && boss < to)
                PlaceBoss(boss);
            else if (Random.value < GlassConstants.BlockingChance)
            {
                Vector3 position = new(
                    Random.Range(-GlassConstants.BlockingHalfWidth, GlassConstants.BlockingHalfWidth),
                    GlassConstants.CameraHeight + Random.Range(-0.3f, 0.3f),
                    Mathf.Lerp(from, to, Random.Range(0.35f, 0.65f)));
                float gate = Mathf.InverseLerp(GlassConstants.GateStart, GlassConstants.GateRampEnd, position.z) * GlassConstants.MaxGateChance;
                if (position.z >= GlassConstants.GateStart && Random.value < gate)
                {
                    PlaceGate(position.z);
                    return;
                }

                if (Random.value < Ramp(GlassConstants.LaserStart, GlassConstants.LaserRampEnd, GlassConstants.MaxLaserChance, position.z))
                {
                    PlaceLaser(position.z);
                    return;
                }

                if (Random.value < Ramp(GlassConstants.FanStart, GlassConstants.FanRampEnd, GlassConstants.MaxFanChance, position.z))
                {
                    PlaceFan(position.z);
                    return;
                }

                if (Random.value < Ramp(GlassConstants.MirrorStart, GlassConstants.MirrorRampEnd, GlassConstants.MaxMirrorChance, position.z))
                {
                    Place(GlassConstants.MirrorPoolKey, GlassConstants.ShardsPoolKey, PaneKind.Blocking, position, Random.Range(-8f, 8f), 0, GlassConstants.MirrorHits);
                    return;
                }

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
                Place(GlassConstants.CrystalPoolKey, GlassConstants.CrystalShardsPoolKey, PaneKind.Crystal, position, 0f);
            }

            if (from >= GlassConstants.PowerStart && Random.value < GlassConstants.PowerChance)
            {
                int power = GlassConstants.Powers[Random.Range(0, GlassConstants.Powers.Length)];
                Vector3 position = new(
                    Random.Range(-3.5f, 3.5f),
                    Random.Range(2f, 3.8f),
                    Mathf.Lerp(from, to, Random.Range(0.2f, 0.8f)));
                Place(GlassConstants.PowerCrystalPoolKey(power), GlassConstants.PowerCrystalShardsPoolKey(power), PaneKind.PowerCrystal, position, 0f, power);
            }
        }

        /// <summary>Most panes take one of the shapes; the rest stay the plain rectangle (null).</summary>
        private static string PickShape() =>
            Random.value < GlassConstants.ShapeChance
                ? GlassConstants.Shapes[Random.Range(0, GlassConstants.Shapes.Length)]
                : null;

        /// <summary>Plain glass wears the zone's colour; armoured, explosive and mirror glass keep their own.</summary>
        private bool Place(string shape, PaneKind kind, Vector3 position, float yaw)
        {
            PaneVO pane = shape == null
                ? Place(GlassConstants.PanePoolKey, GlassConstants.ShardsPoolKey, kind, position, yaw, 0, 1, false)
                : Place(GlassConstants.ShapePoolKey(shape), GlassConstants.ShapeShardsPoolKey(shape), kind, position, yaw, 0, 1, false);
            if (pane == null)
                return false;
            pane.Body.Tint(_glassTint);
            pane.Tint = _glassTint;
            return true;
        }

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

        /// <summary>No chance before start, then climbing to max by rampEnd.</summary>
        private static float Ramp(float start, float rampEnd, float max, float z) =>
            z < start ? 0f : Mathf.InverseLerp(start, rampEnd, z) * max;

        /// <summary>A laser gate right across the path, standing still; its beam switches by its own clock.</summary>
        private void PlaceLaser(float z)
        {
            PaneVO laser = Place(GlassConstants.LaserPoolKey, null, PaneKind.Laser, new Vector3(0f, 0f, z), 0f, 0, int.MaxValue, true);
            if (laser != null)
                laser.SwayPhase = Random.Range(0f, Mathf.PI * 2f);
        }

        /// <summary>A glass fan: blades circling a hub just off the path, so one sweeps through the camera's line in turn.</summary>
        private void PlaceFan(float z)
        {
            Vector3 hub = new((Random.value < 0.5f ? -1f : 1f) * GlassConstants.FanHubOffset, GlassConstants.CameraHeight, z);
            float speed = (Random.value < 0.5f ? -1f : 1f) * Random.Range(60f, 100f);
            float phase = Random.Range(0f, 360f);
            for (int i = 0; i < GlassConstants.FanBlades; i++)
            {
                PaneVO blade = Place(GlassConstants.BladePoolKey, GlassConstants.ShardsPoolKey, PaneKind.Blocking, hub, 0f, 0, 1, true);
                if (blade == null)
                    return;

                blade.HubCentre = hub;
                blade.HubRadius = GlassConstants.FanBladeRadius;
                blade.HubSpeed = speed;
                blade.HubPhase = phase + i * 360f / GlassConstants.FanBlades;
            }
        }

        /// <summary>A metal gate across the whole path, standing still, with its glass lock on its face.</summary>
        private void PlaceGate(float z)
        {
            Vector3 position = new(0f, GlassConstants.CameraHeight, z);
            PaneVO gate = Place(GlassConstants.GatePoolKey, null, PaneKind.Blocking, position, 0f, 0, int.MaxValue, true);
            if (gate == null)
                return;

            gate.LocksLeft = 1;
            PaneVO glassLock = Place(GlassConstants.LockPoolKey, null, PaneKind.Lock, position + GlassConstants.LockOffset, 0f, 0, 1, true);
            if (glassLock != null)
                glassLock.GateId = gate.Id;
        }

        /// <summary>The mini boss: a great armoured pane right across the path, its locks circling in front of it.</summary>
        private void PlaceBoss(float z)
        {
            Vector3 position = new(0f, GlassConstants.CameraHeight, z);
            PaneVO boss = Place(GlassConstants.BossPoolKey, GlassConstants.ShardsPoolKey, PaneKind.Blocking, position, 0f, 0, int.MaxValue, true);
            if (boss == null)
                return;

            boss.IsBoss = true;
            boss.LocksLeft = GlassConstants.BossLocks;
            for (int i = 0; i < GlassConstants.BossLocks; i++)
            {
                PaneVO glassLock = Place(GlassConstants.LockPoolKey, null, PaneKind.Lock, position + Vector3.back * 0.4f, 0f, 0, 1, true);
                if (glassLock == null)
                    continue;

                glassLock.GateId = boss.Id;
                glassLock.SwayAxis = Vector3.right;
                glassLock.OrbitAxis = Vector3.up;
                glassLock.SwayAmplitude = GlassConstants.BossOrbitRadius;
                glassLock.SwaySpeed = GlassConstants.BossOrbitSpeed;
                glassLock.SwayPhase = i * Mathf.PI * 2f / GlassConstants.BossLocks;
            }
        }

        private bool Place(string poolKey, string shardsPoolKey, PaneKind kind, Vector3 position, float yaw, int power = 0, int hits = 1) =>
            Place(poolKey, shardsPoolKey, kind, position, yaw, power, hits, false) != null;

        private PaneVO Place(string poolKey, string shardsPoolKey, PaneKind kind, Vector3 position, float yaw, int power, int hits, bool still)
        {
            GlassPane body = _poolService.Get<GlassPane>(poolKey);
            if (body == null)
            {
                FlowLogger.LogError($"SpawnPanesCommand - the pool handed out nothing for {poolKey}. Is it in Pool_Glass?");
                return null;
            }

            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            PaneVO pane = new()
            {
                Id = _glassModel.TakeId(), Kind = kind, Position = position, Rotation = rotation, Body = body,
                Home = position, HomeRotation = rotation, ShardsPoolKey = shardsPoolKey, Power = power, Hits = hits,
                IsMetal = poolKey == GlassConstants.GatePoolKey,
            };
            if (!still)
                PickMotion(pane);
            body.Place(position, rotation);
            body.Arm(pane.Id, _internalSignals.PaneHit);
            _glassModel.AddPane(pane);
            return pane;
        }
    }
}
