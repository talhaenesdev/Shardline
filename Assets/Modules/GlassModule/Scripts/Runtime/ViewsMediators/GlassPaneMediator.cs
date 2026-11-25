using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.BaseModule.ViewsMediators.Mediator;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Signals;
using UnityEngine;

namespace Modules.GlassModule.ViewsMediators
{
    public class GlassPaneMediator : IMediator
    {
        [Inject]       private GlassPaneView        _view            { get; set; }
        [InjectSignal] private GlassInternalSignals _internalSignals { get; set; }

        public void OnRegister()
        {
            _view.BallEntered += OnBallEntered;
            _internalSignals.HidePane.AddListener(OnHidePane);
            _internalSignals.ShowAllPanes.AddListener(_view.Show);

            Transform paneTransform = _view.transform;
            _internalSignals.RegisterPane.Dispatch(new PaneVO
            {
                Id       = _view.Id,
                Position = paneTransform.position,
                Rotation = paneTransform.rotation,
            });
        }

        public void OnRemove()
        {
            _view.BallEntered -= OnBallEntered;
            _internalSignals.HidePane.RemoveListener(OnHidePane);
            _internalSignals.ShowAllPanes.RemoveListener(_view.Show);
        }

        private void OnBallEntered(Vector3 point, Vector3 velocity) =>
            _internalSignals.PaneHit.Dispatch(new PaneHitVO { PaneId = _view.Id, Point = point, Velocity = velocity });

        // Every pane hears every HidePane; only the one named answers.
        private void OnHidePane(int paneId)
        {
            if (paneId == _view.Id)
                _view.Hide();
        }
    }
}
