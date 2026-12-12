using FlowIoC.PoolModule.Entities;
using UnityEngine;

namespace Modules.GlassModule.Entities
{
    /// <summary>
    /// A pane cut into pieces ahead of time. It comes out of the pool whole, flies apart from the
    /// hit, and goes back to the pool once the pieces have fallen.
    /// </summary>
    public class GlassShards : PoolableItem
    {
        [SerializeField] private float _explosionForce  = 4f;
        [SerializeField] private float _explosionRadius = 1.2f;
        [SerializeField] private float _carryFactor     = 0.08f;
        [SerializeField] private float _lifetime        = 2.5f;
        [SerializeField] private Material _shockwaveMaterial;

        private Rigidbody[]  _pieces;
        private Vector3[]    _startPositions;
        private Quaternion[] _startRotations;
        private float        _age;
        private ParticleSystem _shockwave;

        public override void OnInitialized()
        {
            _pieces = GetComponentsInChildren<Rigidbody>(true);
            _startPositions = new Vector3[_pieces.Length];
            _startRotations = new Quaternion[_pieces.Length];

            for (int i = 0; i < _pieces.Length; i++)
            {
                _startPositions[i] = _pieces[i].transform.localPosition;
                _startRotations[i] = _pieces[i].transform.localRotation;
            }

            _shockwave = BuildShockwave();
        }

        public override void OnGetFromPool()
        {
            _age = 0f;

            for (int i = 0; i < _pieces.Length; i++)
            {
                Rigidbody piece = _pieces[i];
                piece.transform.SetLocalPositionAndRotation(_startPositions[i], _startRotations[i]);
                piece.linearVelocity  = Vector3.zero;
                piece.angularVelocity = Vector3.zero;
            }
        }

        private static readonly int BaseColorId     = Shader.PropertyToID("_BaseColor");
        private static readonly int EdgeColorId     = Shader.PropertyToID("_EdgeColor");
        private static readonly int ElectricColorId = Shader.PropertyToID("_ElectricColor");

        private Renderer[] _renderers;
        private MaterialPropertyBlock _block;

        /// <summary>
        /// Gives the pieces the colour of the pane they came from, so glass does not change colour as
        /// it breaks. Null clears it: the shards are pooled, and the next pane may be untinted.
        /// </summary>
        public void Tint(Color? edge)
        {
            _renderers ??= GetComponentsInChildren<MeshRenderer>(true);
            _block ??= new MaterialPropertyBlock();
            _block.Clear();
            if (edge.HasValue)
            {
                Color e = edge.Value;
                float peak = Mathf.Max(e.r, Mathf.Max(e.g, e.b), 0.001f);
                _block.SetColor(EdgeColorId, e);
                _block.SetColor(ElectricColorId, e * 1.35f);
                _block.SetColor(BaseColorId, new Color(e.r / peak * 0.12f, e.g / peak * 0.12f, e.b / peak * 0.12f, 0.34f));
            }
            foreach (Renderer r in _renderers)
                r.SetPropertyBlock(edge.HasValue ? _block : null);
        }

        public void Shatter(Vector3 point, Vector3 velocity)
        {
            // The shockwave is decoration: without it the glass must still break.
            if (_shockwave != null)
            {
                _shockwave.transform.position = point;
                _shockwave.Play(true);
            }

            foreach (Rigidbody piece in _pieces)
            {
                piece.AddExplosionForce(_explosionForce, point, _explosionRadius, 0.2f, ForceMode.Impulse);
                piece.AddForce(velocity * _carryFactor, ForceMode.Impulse);
            }
        }

        private ParticleSystem BuildShockwave()
        {
            GameObject effect = new("Electric Shockwave");
            effect.transform.SetParent(transform, false);
            ParticleSystem particles = effect.AddComponent<ParticleSystem>();
            // A new system starts playing at once, and its duration can only be set while stopped.
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = particles.main;
            main.loop = false;
            main.playOnAwake = false;
            main.duration = 0.35f;
            main.startLifetime = 0.32f;
            main.startSpeed = 5.5f;
            main.startSize = 0.09f;
            main.startColor = new Color(0.45f, 1f, 1f, 1f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 28) });

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.18f;
            shape.radiusThickness = 0f;

            ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 2.4f;
            // A material asset, not Shader.Find: a shader no asset references is left out of the
            // build, and Shader.Find then returns null on the phone while it works in the Editor.
            if (_shockwaveMaterial != null)
                renderer.sharedMaterial = _shockwaveMaterial;
            else
                renderer.enabled = false;
            return particles;
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (_age >= _lifetime)
                Dismiss();
        }
    }
}
