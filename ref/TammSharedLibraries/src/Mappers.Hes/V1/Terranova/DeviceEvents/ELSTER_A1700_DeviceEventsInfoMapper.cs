using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class ELSTER_A1700_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<ELSTER_A1700_DeviceEventsInfoMapper> _instance = new Lazy<ELSTER_A1700_DeviceEventsInfoMapper>(() => new ELSTER_A1700_DeviceEventsInfoMapper());
        public static ELSTER_A1700_DeviceEventsInfoMapper Instance => _instance.Value;

        public ELSTER_A1700_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x693010, new DeviceEventInfoV1 { RawCode = "693", RawDescription = "Start Phase fail on phase A", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x693020, new DeviceEventInfoV1 { RawCode = "693", RawDescription = "Start Phase fail on phase B", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x693030, new DeviceEventInfoV1 { RawCode = "693", RawDescription = "Start Phase fail on phase C", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x693011, new DeviceEventInfoV1 { RawCode = "693", RawDescription = "End Phase fail on phase A", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x693021, new DeviceEventInfoV1 { RawCode = "693", RawDescription = "End Phase fail on phase B", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x693031, new DeviceEventInfoV1 { RawCode = "693", RawDescription = "End Phase fail on phase C", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x701000, new DeviceEventInfoV1 { RawCode = "701", RawDescription = "Power fail", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x701001, new DeviceEventInfoV1 { RawCode = "701", RawDescription = "Power fail", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x694000, new DeviceEventInfoV1 { RawCode = "694", RawDescription = "Power fail", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x694001, new DeviceEventInfoV1 { RawCode = "694", RawDescription = "Power fail", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x695000, new DeviceEventInfoV1 { RawCode = "695", RawDescription = "Reverse run", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.WrongPhaseSequence, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
            Add(0x695001, new DeviceEventInfoV1 { RawCode = "695", RawDescription = "Reverse run", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.WrongPhaseSequence, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_A1700 });
        }
    }
}
