using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.BaseModule.ViewsMediators.View;
using UnityEngine;

namespace Modules.GameplayModule.ViewsMediators
{
    /// <summary>The camera rig that flies down the track. It is placed, it never moves itself.</summary>
    [RequireComponent(typeof(ViewInjector))]
    public class RunCameraView : MonoBehaviour, IView
    {
        private Vector3 _startPosition;
        private bool    _hasStart;

        public bool IsRegistered { get; set; }

        public void PlaceAt(float distance)
        {
            if (!_hasStart)
            {
                _startPosition = transform.position;
                _hasStart = true;
            }

            transform.position = _startPosition + Vector3.forward * distance;
        }
    }
}
