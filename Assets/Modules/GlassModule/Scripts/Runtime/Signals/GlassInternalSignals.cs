using FlowIoC.BaseModule.Signals;
using Modules.GlassModule.Data.ValueObjects;

namespace Modules.GlassModule.Signals
{
    /// <summary>
    /// What the module says to its own commands and its views. None of these leave the module.
    /// </summary>
    internal class GlassInternalSignals : ISignalHolder
    {
        /// <summary>A pane view came up in the scene.</summary>
        public Signal<PaneVO> RegisterPane = new();

        /// <summary>A ball reached a pane.</summary>
        public Signal<PaneHitVO> PaneHit = new();

        /// <summary>The pane with this id is broken: hide its whole body.</summary>
        public Signal<int> HidePane = new();

        /// <summary>Every pane is whole again.</summary>
        public Signal ShowAllPanes = new();
    }
}
