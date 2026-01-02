using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class SIEMENS_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<SIEMENS_DeviceEventsInfoMapper> _instance = new Lazy<SIEMENS_DeviceEventsInfoMapper>(() => new SIEMENS_DeviceEventsInfoMapper());
        public static SIEMENS_DeviceEventsInfoMapper Instance => _instance.Value;

        public SIEMENS_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x0001, new DeviceEventInfoV1 { RawCode = "1", RawDescription = "A fatal device error exists (legally relevant error)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0002, new DeviceEventInfoV1 { RawCode = "2", RawDescription = "Power reserve of the device clock is exhausted", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryLevelBelow10, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0004, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "Disturbed reading", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0008, new DeviceEventInfoV1 { RawCode = "8", RawDescription = "Season change has occurred (summer time to winter time and vice versa)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0010, new DeviceEventInfoV1 { RawCode = "10", RawDescription = "Reset contatori consumi (Fine periodo di fatturazione)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0020, new DeviceEventInfoV1 { RawCode = "20", RawDescription = "Device clock was set", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0040, new DeviceEventInfoV1 { RawCode = "40", RawDescription = "Power UP", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0080, new DeviceEventInfoV1 { RawCode = "80", RawDescription = "Power DOWN", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0100, new DeviceEventInfoV1 { RawCode = "100", RawDescription = "A variable was altered by setting", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedParameters, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0200, new DeviceEventInfoV1 { RawCode = "200", RawDescription = "There is (at least) an unacceptable operating conditions", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0400, new DeviceEventInfoV1 { RawCode = "400", RawDescription = "Recognized end of impermissible operating conditions", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x0800, new DeviceEventInfoV1 { RawCode = "800", RawDescription = "At least one invalid external control exists", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x1000, new DeviceEventInfoV1 { RawCode = "1000", RawDescription = "Recognized end of impermissible external controls", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x2000, new DeviceEventInfoV1 { RawCode = "2000", RawDescription = "Logbook has been completely erased", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x4000, new DeviceEventInfoV1 { RawCode = "4000", RawDescription = "Load profile memory has been completely erased", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
            Add(0x8000, new DeviceEventInfoV1 { RawCode = "8000", RawDescription = "Save before clock adjust", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.SIEMENS });
        }
    }
}
