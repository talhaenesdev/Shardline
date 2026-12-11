using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GlassModule.Constants;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Models;

namespace Modules.GlassModule.Controllers
{
    /// <summary>
    /// Remembers where the camera is. When it jumped ahead - a run starting in a later zone - any
    /// glass already standing right in front of it is taken away, so the run never opens on a crash.
    /// </summary>
    internal class FollowCameraCommand : Command
    {
        [Inject]      private IGlassModel _glassModel { get; set; }
        [SignalParam] private float       _cameraZ    { get; set; }

        public override void Execute()
        {
            if (_cameraZ - _glassModel.CameraZ > GlassConstants.CameraJump)
                foreach (PaneVO pane in _glassModel.RemoveBehind(_cameraZ + GlassConstants.ClearStart))
                    pane.Body?.Dismiss();

            _glassModel.SetCameraZ(_cameraZ);
        }
    }
}
