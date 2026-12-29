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
        [Tooltip("Shown once armoured glass has taken its first hit. Optional.")]
        [SerializeField] private GameObject _cracks;

        [Tooltip("The glass outline as convex parts, in local space: every part's corners in a row, counts saying how many each.")]
        [SerializeField] private Vector2[] _outlinePoints;
        [SerializeField] private int[]     _outlineCounts;

        [Tooltip("A laser gate's beam, shown while it is on. Optional.")]
        [SerializeField] private GameObject _beam;

        private int _id;
        private Signal<PaneHitVO> _hit;

        /// <summary>Gives the pane the id it reports under and the signal it reports on.</summary>
        public void Arm(int id, Signal<PaneHitVO> hit)
        {
            _id = id;
            _hit = hit;
        }

        public void Place(Vector3 position, Quaternion rotation) => transform.SetPositionAndRotation(position, rotation);

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EdgeColorId = Shader.PropertyToID("_EdgeColor");
        private static readonly int ElectricColorId = Shader.PropertyToID("_ElectricColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private Renderer[] _glass;
        private Renderer[] _frames;
        private MaterialPropertyBlock _block;

        /// <summary>
        /// Glows the glass and its rim in <paramref name="edge"/>, an HDR colour. Only the plain
        /// glass and frame materials take it; anything else on the pane keeps its own look.
        /// </summary>
        public void Tint(Color edge)
        {
            if (_glass == null)
            {
                System.Collections.Generic.List<Renderer> glass = new(), frames = new();
                foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
                {
                    string material = r.sharedMaterial != null ? r.sharedMaterial.name : string.Empty;
                    if (material == "MT_Glass") glass.Add(r);
                    else if (material == "MT_GlassFrame") frames.Add(r);
                }
                _glass = glass.ToArray();
                _frames = frames.ToArray();
                _block = new MaterialPropertyBlock();
            }

            float peak = Mathf.Max(edge.r, Mathf.Max(edge.g, edge.b), 0.001f);
            Color hue = new(edge.r / peak, edge.g / peak, edge.b / peak, 1f);

            _block.Clear();
            _block.SetColor(EdgeColorId, edge);
            _block.SetColor(ElectricColorId, edge * 1.35f);
            _block.SetColor(BaseColorId, new Color(hue.r * 0.12f, hue.g * 0.12f, hue.b * 0.12f, 0.34f));
            foreach (Renderer r in _glass)
                r.SetPropertyBlock(_block);

            _block.Clear();
            _block.SetColor(ColorId, new Color(hue.r, hue.g, hue.b, 0.95f));
            _block.SetColor(BaseColorId, new Color(hue.r, hue.g, hue.b, 0.95f));
            foreach (Renderer r in _frames)
                r.SetPropertyBlock(_block);
        }

        public override void OnReturnToPool()
        {
            _hit = null;
            ShowCracked(false);
        }

        /// <summary>The outline is written by the editor builders, so the crash check sees the real shape.</summary>
        public void SetOutline(Vector2[] points, int[] counts)
        {
            _outlinePoints = points;
            _outlineCounts = counts;
        }

        /// <summary>
        /// Whether glass stands at this world point, at least <paramref name="inset"/> inside the
        /// outline: a hole in a ring or the air beside a sliding pane is not glass.
        /// </summary>
        public bool Covers(Vector3 worldPoint, float inset)
        {
            if (_outlineCounts == null || _outlineCounts.Length == 0)
                return true;

            Vector3 local = transform.InverseTransformPoint(worldPoint);
            var point = new Vector2(local.x, local.y);
            if (!InsideAny(point))
                return false;

            // Inset from the whole outline, not from each part: a shape cut into parts has seams
            // inside it, and a point on a seam is still deep in the glass.
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 0.25f;
                if (!InsideAny(point + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * inset))
                    return false;
            }
            return true;
        }

        /// <summary>Whether any of the glass comes within <paramref name="reach"/> of this world point.</summary>
        public bool IsWithin(Vector3 worldPoint, float reach)
        {
            if (_outlineCounts == null || _outlineCounts.Length == 0)
                return true;

            Vector3 local = transform.InverseTransformPoint(worldPoint);
            var point = new Vector2(local.x, local.y);
            if (InsideAny(point))
                return true;

            // Two rings of samples, so a thin rim lying between the point and the reach is not stepped over.
            for (int i = 0; i < 16; i++)
            {
                float angle = i * Mathf.PI * 0.125f;
                Vector2 step = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * reach;
                if (InsideAny(point + step) || InsideAny(point + step * 0.5f))
                    return true;
            }
            return false;
        }

        private bool InsideAny(Vector2 point)
        {
            int start = 0;
            foreach (int count in _outlineCounts)
            {
                if (InsidePart(point, start, count))
                    return true;
                start += count;
            }
            return false;
        }

        private bool InsidePart(Vector2 point, int start, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 a = _outlinePoints[start + i];
                Vector2 b = _outlinePoints[start + (i + 1) % count];
                Vector2 edge = b - a;
                if (edge.x * (point.y - a.y) - edge.y * (point.x - a.x) < -0.0001f)
                    return false;
            }
            return true;
        }

        public void ShowCracked(bool cracked)
        {
            if (_cracks != null)
                _cracks.SetActive(cracked);
        }

        public void ShowBeam(bool lit)
        {
            if (_beam != null && _beam.activeSelf != lit)
                _beam.SetActive(lit);
        }

        /// <summary>A mirror's collider is solid, so the ball bounces off it; it reports the hit the same way.</summary>
        private void OnCollisionEnter(Collision collision) => OnTriggerEnter(collision.collider);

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
