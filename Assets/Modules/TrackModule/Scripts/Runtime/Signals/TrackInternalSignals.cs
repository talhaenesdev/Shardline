using FlowIoC.BaseModule.Signals;
using Modules.TrackModule.Data.ValueObjects;

namespace Modules.TrackModule.Signals
{
    /// <summary>
    /// What the module says to its own commands and its view. None of these leave the module.
    /// </summary>
    internal class TrackInternalSignals : ISignalHolder
    {
        /// <summary>Dress the sky, fog and light in this air.</summary>
        public Signal<TrackThemeCVO> DrawAir = new(hideCommandLog: true);
    }
}
