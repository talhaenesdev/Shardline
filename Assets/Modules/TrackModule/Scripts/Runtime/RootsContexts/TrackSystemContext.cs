using FlowIoC.BaseModule.Contexts;
using Modules.TrackModule.Controllers;
using Modules.TrackModule.Models;
using Modules.TrackModule.Signals;
using Modules.TrackModule.ViewsMediators;

namespace Modules.TrackModule.RootsContexts
{
    public class TrackSystemContext : Context
    {
        private TrackSignals         _signals;
        private TrackInternalSignals _internalSignals;

        public override void SignalBindings()
        {
            base.SignalBindings();
            _signals         = InjectionBinderCrossContext.Bind<TrackSignals>();
            _internalSignals = InjectionBinder.Bind<TrackInternalSignals>();
        }

        public override void InjectionBindings()
        {
            base.InjectionBindings();
            InjectionBinder.Bind<ITrackModel, TrackModel>();
        }

        public override void MediationBindings()
        {
            base.MediationBindings();
            MediationBinder.Bind<AirView>().To<AirMediator>();
        }

        public override void CommandBindings()
        {
            base.CommandBindings();

            CommandBinder.Bind(_signals.Incoming.ApplyVisualQuality).ToSequence<ApplyVisualQualityCommand>();

            CommandBinder.Bind(_signals.Incoming.Advance)
                .ToSequence<RewindTrackCommand>()
                .ToSequence<StoreDistanceCommand>()
                .ToSequence<AnnounceZoneCommand>()
                .ToSequence<BuildSegmentsAheadCommand>()
                .ToSequence<RecycleSegmentsBehindCommand>()
                .ToSequence<DrawAirCommand>();
        }
    }
}
