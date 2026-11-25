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

        private Rigidbody[]  _pieces;
        private Vector3[]    _startPositions;
        private Quaternion[] _startRotations;
        private float        _age;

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

        public void Shatter(Vector3 point, Vector3 velocity)
        {
            foreach (Rigidbody piece in _pieces)
            {
                piece.AddExplosionForce(_explosionForce, point, _explosionRadius, 0.2f, ForceMode.Impulse);
                piece.AddForce(velocity * _carryFactor, ForceMode.Impulse);
            }
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (_age >= _lifetime)
                Dismiss();
        }
    }
}
