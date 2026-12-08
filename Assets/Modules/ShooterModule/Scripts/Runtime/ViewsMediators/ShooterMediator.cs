using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using Modules.ShooterModule.Signals;
using UnityEngine;

namespace Modules.ShooterModule.ViewsMediators
{
    public class ShooterMediator : IMediator
    {
        [Inject]       private ShooterView            _view            { get; set; }
        [InjectSignal] private ShooterInternalSignals _internalSignals { get; set; }
        [InjectSignal] private ShooterSignals         _signals         { get; set; }

        public void OnRegister()
        {
            _view.Tapped += OnTapped;
            _internalSignals.LaunchBalls.AddListener(_view.LaunchBalls);
            _internalSignals.ClearBalls.AddListener(_view.ClearBalls);
            _signals.Incoming.ApplyBallSkin.AddListener(_view.SetSkin);
        }

        public void OnRemove()
        {
            _view.Tapped -= OnTapped;
            _internalSignals.LaunchBalls.RemoveListener(_view.LaunchBalls);
            _internalSignals.ClearBalls.RemoveListener(_view.ClearBalls);
            _signals.Incoming.ApplyBallSkin.RemoveListener(_view.SetSkin);
        }

        private void OnTapped(Vector2 screenPoint) => _internalSignals.Tapped.Dispatch(screenPoint);
    }
}
