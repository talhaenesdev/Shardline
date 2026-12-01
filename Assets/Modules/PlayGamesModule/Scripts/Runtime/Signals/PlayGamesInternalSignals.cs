using FlowIoC.BaseModule.Signals;

namespace Modules.PlayGamesModule.Signals
{
    internal class PlayGamesInternalSignals : ISignalHolder
    {
        public Signal Boot = new();
    }
}
