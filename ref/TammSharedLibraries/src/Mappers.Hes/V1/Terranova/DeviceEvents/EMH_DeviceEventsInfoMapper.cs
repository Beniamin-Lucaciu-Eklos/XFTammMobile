using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class EMH_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<EMH_DeviceEventsInfoMapper> _instance = new Lazy<EMH_DeviceEventsInfoMapper>(() => new EMH_DeviceEventsInfoMapper());
        public static EMH_DeviceEventsInfoMapper Instance => _instance.Value;

        public EMH_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x0001, new DeviceEventInfoV1 { RawCode = "1", RawDescription = "There is a critical meter error (certification relevant error)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0002, new DeviceEventInfoV1 { RawCode = "2", RawDescription = "Running reserve of the meter clock is exhausted", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryLevelBelow10, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0004, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "Measured value interfered", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0008, new DeviceEventInfoV1 { RawCode = "8", RawDescription = "Season change has taken place (summer time after winter time or vice versa)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0010, new DeviceEventInfoV1 { RawCode = "10", RawDescription = "Reset / Cumulation was carried out", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0020, new DeviceEventInfoV1 { RawCode = "20", RawDescription = "Meter clock was set, The status word was logged before execution of the last setting of the time setting", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0040, new DeviceEventInfoV1 { RawCode = "40", RawDescription = "Voltage return (1-phase) recognized after 3 phase voltage failure", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0080, new DeviceEventInfoV1 { RawCode = "80", RawDescription = "Voltage failure (3-phase) recognized", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0100, new DeviceEventInfoV1 { RawCode = "100", RawDescription = "A variable was changed by setting", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedParameters, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0200, new DeviceEventInfoV1 { RawCode = "200", RawDescription = "There is at least one illegal operating condition", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0400, new DeviceEventInfoV1 { RawCode = "400", RawDescription = "Reserved for future extensions (always 0)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x0800, new DeviceEventInfoV1 { RawCode = "800", RawDescription = "There is at least one illegal external activation", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x1000, new DeviceEventInfoV1 { RawCode = "1000", RawDescription = "Reserved for future extensions (always 0)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x2000, new DeviceEventInfoV1 { RawCode = "2000", RawDescription = "Log book was completely deleted", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x4000, new DeviceEventInfoV1 { RawCode = "4000", RawDescription = "Load profile memory was completely deleted", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
            Add(0x8000, new DeviceEventInfoV1 { RawCode = "8000", RawDescription = "The status word was logged before execution of the last setting of the time setting", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.EMH });
        }
    }
}
