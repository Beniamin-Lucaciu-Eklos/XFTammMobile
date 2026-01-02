using SharedDataStore;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace SACObjects.Abstractions
{
    public static class EventMapHelper
    {
        public static DeviceEventInfoV1 DefaultNoInfoEvent { get { return new DeviceEventInfoV1() { RawDescription = "Unknown event", RawCode = "-", HesProtocolCode = "-" }; } }

        public static MdmDeviceEventQueue MapQueueEnums(LogSource queue)
        {
            // Map LogSource to MdmDeviceEventQueue
            return queue switch
            {
                LogSource.metrological => MdmDeviceEventQueue.Metrological,
                LogSource.standard => MdmDeviceEventQueue.NonMetrological,
                LogSource.metrological_alarm => MdmDeviceEventQueue.Alarm,
                LogSource.Source6 => MdmDeviceEventQueue.Earthquake,
                LogSource.communication => MdmDeviceEventQueue.Communication,
                _ => MdmDeviceEventQueue.NonMetrological // Default case
            };
        }

        public static EventStartEnd MapTimingEnums(MdmDeviceEventTiming? value)
        {
            // Map MdmDeviceEventTiming to EventStartEnd
            return value switch
            {
                MdmDeviceEventTiming.Start => EventStartEnd.Inizio,
                MdmDeviceEventTiming.End => EventStartEnd.Fine,
                MdmDeviceEventTiming.SnapshotDate => EventStartEnd.NonDefinito,
                _ => EventStartEnd.Errore // Default case
            };
        }
    }
}
