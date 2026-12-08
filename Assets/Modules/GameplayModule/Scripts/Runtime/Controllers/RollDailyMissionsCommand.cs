using FlowIoC.BaseModule.Controller;
using FlowIoC.BaseModule.Injectable.Attributes;
using Modules.GameplayModule.Models;

namespace Modules.GameplayModule.Controllers
{
    /// <summary>A new day brings three new missions; the same day keeps the ones it has.</summary>
    internal class RollDailyMissionsCommand : Command
    {
        [Inject] private ICollectionModel _collectionModel { get; set; }

        public override void Execute() => _collectionModel.EnsureMissionsFor(System.DateTime.Now.ToString("yyyy-MM-dd"));
    }
}
