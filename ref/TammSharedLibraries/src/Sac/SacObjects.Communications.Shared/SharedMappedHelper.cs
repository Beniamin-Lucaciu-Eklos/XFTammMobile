using SharedDataStore;
using Terranova.Tamm.Abstractions;

namespace SACObjects.Communications
{
    public static class SharedMappedHelper
    {
        public static EventStartEnd TimingToStartEnd(MdmDeviceEventTiming? Timing)
        {
            if (Timing == null)
                return EventStartEnd.NonDefinito;

            switch (Timing)
            {
                case MdmDeviceEventTiming.SnapshotDate:
                    return EventStartEnd.NonDefinito;
                case MdmDeviceEventTiming.Start:
                    return EventStartEnd.Inizio;
                case MdmDeviceEventTiming.End:
                    return EventStartEnd.Fine;
                default:
                    return EventStartEnd.Errore;
            }
        }

    }
}