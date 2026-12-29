using UnityEngine;

namespace Modules.GlassModule.Constants
{
    internal static class GlassConstants
    {
        /// <summary>Pool keys in Pool_Glass.</summary>
        public const string PanePoolKey   = "glass.pane";
        public const string ShardsPoolKey = "glass.pane_shards";

        /// <summary>What a pane reacts to. Balls carry this tag.</summary>
        public const string BallTag = "Ball";

        /// <summary>
        /// Every pane is built at this size, so one shattered prefab fits all of them. A pane is
        /// never scaled: a scaled parent skews the shards as they spin.
        /// </summary>
        public static readonly Vector3 PaneSize = new(1.6f, 2.2f, 0.06f);

        /// <summary>Where panes may stand across the open track, around its centre line.</summary>
        public const float SpreadHalfWidth = 7f;
        public const float MinHeight       = 0.9f;
        public const float MaxHeight       = 4.6f;

        /// <summary>How many panes one track segment holds, the upper bound exclusive.</summary>
        public const int MinPanesPerSegment = 2;
        public const int MaxPanesPerSegment = 5;

        /// <summary>No glass before this distance, so a run starts with a moment of open air.</summary>
        public const float ClearStart = 18f;

        /// <summary>A camera that moves further than this in one step jumped ahead: a run starting in a later zone.</summary>
        public const float CameraJump = 40f;

        /// <summary>Panes turn a little towards or away from the track, never more than this.</summary>
        public const float MaxYaw = 25f;

        public const string CrystalPoolKey = "glass.crystal";

        /// <summary>The shaped panes, each listed in Pool_Glass under ShapePoolKey(name).</summary>
        public static readonly string[] Shapes = { "Hexagon", "Disc", "Diamond", "Triangle", "Cone", "Plus", "Stairs", "Arch", "Ring" };
        public static string ShapePoolKey(string shape) => "glass.pane." + shape.ToLowerInvariant();

        /// <summary>Each shape breaks into shards cut to its own outline, listed under this key.</summary>
        public static string ShapeShardsPoolKey(string shape) => "glass.pane_shards." + shape.ToLowerInvariant();

        /// <summary>Chance a pane takes a shape rather than the plain rectangle.</summary>
        public const float ShapeChance = 0.6f;

        /// <summary>Panes start moving from this distance; the chance climbs to MaxMovingChance by MovingRampEnd.</summary>
        public const float MovingStart     = 40f;
        public const float MovingRampEnd   = 500f;
        public const float MaxMovingChance = 0.6f;

        /// <summary>
        /// A blocking pane stands in the camera's path: centred within this of the track's middle,
        /// at the camera's height, so flying on means flying into it.
        /// </summary>
        public const float BlockingHalfWidth = 0.9f;
        public const float CameraHeight      = 2.8f;

        /// <summary>Chance a track segment carries a blocking pane, and a crystal.</summary>
        public const float BlockingChance = 0.85f;
        public const float CrystalChance  = 0.3f;

        /// <summary>Power crystals: none before PowerStart, then this chance per segment.</summary>
        public const float PowerStart  = 60f;
        public const float PowerChance = 0.14f;

        /// <summary>Armoured glass takes two hits. It appears in the camera's path from ArmouredStart, ever more often.</summary>
        public const string ArmouredPoolKey    = "glass.pane.armoured";
        public const float  ArmouredStart      = 150f;
        public const float  ArmouredRampEnd    = 900f;
        public const float  MaxArmouredChance  = 0.4f;

        /// <summary>The powers a crystal can carry, numbered as Gameplay reads them.</summary>
        public static readonly int[] Powers = { 1, 2, 3 };
        public static string PowerCrystalPoolKey(int power) => "glass.crystal.power" + power;
        public const string CrystalShardsPoolKey = "glass.crystal_shards";
        public static string PowerCrystalShardsPoolKey(int power) => "glass.crystal_shards.power" + power;

        /// <summary>Side panes keep clear of the camera's path by at least this much.</summary>
        public const float SideClearance = 2.4f;

        /// <summary>How close the camera gets to an unbroken blocking pane before it counts as a crash.</summary>
        public const float CrashDistance = 0.8f;

        /// <summary>How far inside a pane's outline the camera must be for it to count as flying into it.</summary>
        public const float CrashInset = 0.12f;

        /// <summary>Glass left standing this close to the camera as it flies by is a near miss.</summary>
        public const float NearMissReach = 0.6f;

        /// <summary>Metal gates: their pools, from where they appear and how often at most, and how they lift.</summary>
        public const string GatePoolKey    = "glass.gate.metal";
        public const string LockPoolKey    = "glass.gate.lock";
        public const float  GateStart      = 300f;
        public const float  GateRampEnd    = 1200f;
        public const float  MaxGateChance  = 0.3f;
        public const float  GateLiftSpeed  = 7f;
        public const float  GateLiftHeight = 5f;

        /// <summary>The mini boss: its pool, every how far it stands across the path, and its orbiting locks.</summary>
        public const string BossPoolKey      = "glass.boss";
        public const float  BossEvery        = 500f;
        public const int    BossLocks        = 4;
        public const float  BossOrbitRadius  = 1.5f;
        public const float  BossOrbitSpeed   = 1.1f;

        /// <summary>Explosive glass: stands among the side panes from ExplosiveStart; breaking it shatters everything within ExplosionRadius.</summary>
        public const string ExplosivePoolKey  = "glass.pane.explosive";
        public const float  ExplosiveStart    = 100f;
        public const float  ExplosiveChance   = 0.35f;
        public const float  ExplosionRadius   = 4.5f;

        /// <summary>A glass fan: blades circling a hub beside the camera's path, so a blade sweeps through it.</summary>
        public const string BladePoolKey   = "glass.blade";
        public const float  FanStart       = 200f;
        public const float  FanRampEnd     = 1000f;
        public const float  MaxFanChance   = 0.22f;
        public const int    FanBlades      = 3;
        public const float  FanHubOffset   = 1.1f;
        public const float  FanBladeRadius = 1.25f;

        /// <summary>A laser gate across the path: on and off by turns, never shot.</summary>
        public const string LaserPoolKey    = "glass.laser";
        public const float  LaserStart      = 250f;
        public const float  LaserRampEnd    = 1100f;
        public const float  MaxLaserChance  = 0.2f;
        public const float  LaserSpeed      = 2.2f;

        /// <summary>A mirror pane: balls bounce off it, and it breaks only on its third hit.</summary>
        public const string MirrorPoolKey   = "glass.pane.mirror";
        public const float  MirrorStart     = 400f;
        public const float  MirrorRampEnd   = 1300f;
        public const float  MaxMirrorChance = 0.2f;
        public const int    MirrorHits      = 3;

        /// <summary>Where the lock sits on its gate: above the middle and just in front of it.</summary>
        public static readonly UnityEngine.Vector3 LockOffset = new(0f, 0.75f, -0.2f);
    }
}
