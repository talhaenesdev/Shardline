using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Modules.GameplayModule.CollectionScreenModule.ViewsMediators
{
    /// <summary>
    /// Makes a button feel physical: it sinks while held and springs back past its size on release.
    /// Purely visual - the click itself still goes through the Button.
    /// </summary>
    [DisallowMultipleComponent]
    public class ButtonPressFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private const float PressedScale = 0.9f;
        private const float Stiffness    = 520f;
        private const float Damping      = 22f;

        private Vector3 _restScale = Vector3.one;
        private float   _target    = 1f;
        private float   _scale     = 1f;
        private float   _velocity;
        private Button  _button;
        private float   _popDelay;

        private bool    _initialised;

        private void Awake()
        {
            if (_initialised)
                return;
            _initialised = true;
            _restScale = transform.localScale;
            _button = GetComponent<Button>();
        }

        private void OnDisable()
        {
            _popDelay = 0f;
            _target = _scale = 1f;
            _velocity = 0f;
            transform.localScale = _restScale;
        }

        /// <summary>Starts the button at nothing and lets the spring pop it in after a delay.</summary>
        public void PopIn(float delay)
        {
            Awake();
            _scale = 0f;
            _target = 1f;
            _velocity = 0f;
            _popDelay = delay;
            transform.localScale = Vector3.zero;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_button == null || _button.interactable)
                _target = PressedScale;
        }

        public void OnPointerUp(PointerEventData eventData) => Release();
        public void OnPointerExit(PointerEventData eventData) => Release();

        private void Release()
        {
            if (_target < 1f)
                _velocity += 4f;   // the spring overshoots on the way back
            _target = 1f;
        }

        private void Update()
        {
            if (_popDelay > 0f)
            {
                _popDelay -= Time.unscaledDeltaTime;
                return;
            }

            if (Mathf.Approximately(_scale, _target) && Mathf.Abs(_velocity) < 0.001f)
                return;

            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.033f);
            _velocity += ((_target - _scale) * Stiffness - _velocity * Damping) * dt;
            _scale += _velocity * dt;
            if (Mathf.Abs(_scale - _target) < 0.0005f && Mathf.Abs(_velocity) < 0.01f)
            {
                _scale = _target;
                _velocity = 0f;
            }
            transform.localScale = _restScale * _scale;
        }
    }
}
