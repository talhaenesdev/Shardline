using UnityEngine;

namespace Modules.GlassModule.Entities
{
    /// <summary>Turns a crystal slowly and lets it bob, so it reads as something to grab, not a pane.</summary>
    public class CrystalSpin : MonoBehaviour
    {
        [SerializeField] private Transform _body;
        [SerializeField] private float _degreesPerSecond = 70f;
        [SerializeField] private float _bob = 0.18f;

        private float _phase;

        private void OnEnable() => _phase = Random.value * 10f;

        private void Update()
        {
            _phase += Time.deltaTime;
            _body.localRotation = Quaternion.Euler(0f, _phase * _degreesPerSecond, 0f);
            _body.localPosition = new Vector3(0f, Mathf.Sin(_phase * 2.2f) * _bob, 0f);
        }
    }
}
