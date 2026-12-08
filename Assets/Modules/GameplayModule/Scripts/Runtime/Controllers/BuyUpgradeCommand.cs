using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Constants;
using Modules.GameplayModule.Enums;
using Modules.GameplayModule.Models;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>
    /// A tapped upgrade goes up a level if it is not full and the shards cover the next one;
    /// otherwise nothing changes and the sequence ends here.
    /// </summary>
    internal class BuyUpgradeCommand : Command
    {
        [Inject]      private ICollectionModel _collectionModel { get; set; }
        [SignalParam] private int              _upgrade         { get; set; }

        public override void Execute()
        {
            bool known = _upgrade >= 0 && _upgrade < UpgradeConstants.All.Length;
            var upgrade = (Upgrade) _upgrade;
            int[] costs = known ? UpgradeConstants.Costs(upgrade) : null;
            int level = known ? _collectionModel.UpgradeLevel(upgrade) : 0;
            bool bought = known && level < costs.Length && _collectionModel.TrySpend(costs[level]);
            if (!bought)
            {
                Retain();
                Stop();
                return;
            }

            _collectionModel.RaiseUpgrade(upgrade);
        }
    }
}
