using FlowIoC.BaseModule.Signals;
using Modules.GlassModule.Data.ValueObjects;

namespace Modules.GlassModule.Signals
{
    /// <summary>
    /// What the module says to its own commands. None of these leave the module.
    /// </summary>
    internal class GlassInternalSignals : ISignalHolder
    {
        /// <summary>A ball reached a pane. Panes are armed with this signal when they are placed.</summary>
        public Signal<PaneHitVO> PaneHit = new();

        /// <summary>Break this pane outright, without a ball: a boss whose last lock fell, or glass caught in an explosion.</summary>
        public Signal<PaneHitVO> ShatterPane = new();
    }
}
