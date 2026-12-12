using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using FlowIoC.ConsoleModule;
using FlowIoC.PoolModule.Services;
using Modules.GlassModule.Constants;
using Modules.GlassModule.Data.ValueObjects;
using Modules.GlassModule.Entities;
using Modules.GlassModule.Models;

namespace Modules.GlassModule.Controllers
{
    /// <summary>Puts the pane's own pre-fractured shape where the whole one stood and blows it apart from the hit.</summary>
    internal class SpawnShardsCommand : Command
    {
        [Inject]      private IPoolService _poolService { get; set; }
        [Inject]      private IGlassModel  _glassModel  { get; set; }
        [SignalParam] private PaneHitVO    _hit         { get; set; }

        public override void Execute()
        {
            PaneVO pane = _glassModel.GetPane(_hit.PaneId);
            string key = pane.ShardsPoolKey ?? GlassConstants.ShardsPoolKey;
            GlassShards shards = _poolService.Get<GlassShards>(key);
            if (shards == null)
            {
                FlowLogger.LogError($"SpawnShardsCommand - the pool handed out no shards for {key}. Is it in Pool_Glass?");
                return;
            }

            shards.transform.SetPositionAndRotation(pane.Position, pane.Rotation);
            shards.Tint(pane.Tint);
            shards.Shatter(_hit.Point, _hit.Velocity);
        }
    }
}
