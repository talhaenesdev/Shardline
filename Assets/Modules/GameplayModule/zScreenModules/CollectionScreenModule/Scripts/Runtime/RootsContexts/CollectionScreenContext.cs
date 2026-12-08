using Modules.GameplayModule.CollectionScreenModule.Controllers;
using Modules.GameplayModule.CollectionScreenModule.Signals;
using FlowIoC.ScreenModule.Data;
using FlowIoC.ScreenModule.Enums;
using FlowIoC.ScreenModule.RootsContexts;
using Modules.GameplayModule.CollectionScreenModule.ViewsMediators;

namespace Modules.GameplayModule.CollectionScreenModule.RootsContexts
{
    public class CollectionScreenContext : ScreenSubContext<CollectionScreenView, CollectionScreenMediator>
    {
        protected override ScreenCVO Screen => new()
        {
            ManagerId = 0,
            Layer = 2,
            Tag = ScreenTag.Default,
            Load = ScreenLoadCVO.Addressable("CollectionScreen"),
            HasShowAnimation = false,
            HasHideAnimation = false,
        };

        private CollectionScreenSignals _signals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _signals = InjectionBinderCrossContext.Bind<CollectionScreenSignals>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();
            CommandBinder.Bind(_signals.Incoming.OpenCollectionScreen).ToSequence<OpenCollectionScreenCommand>();
        }
    }
}
