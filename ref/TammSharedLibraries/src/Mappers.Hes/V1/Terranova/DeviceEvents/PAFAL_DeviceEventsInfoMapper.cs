using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class PAFAL_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<PAFAL_DeviceEventsInfoMapper> _instance = new Lazy<PAFAL_DeviceEventsInfoMapper>(() => new PAFAL_DeviceEventsInfoMapper());
        public static PAFAL_DeviceEventsInfoMapper Instance => _instance.Value;

        public PAFAL_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x0001, new DeviceEventInfoV1 { RawCode = "1", RawDescription = "Mancanza fase 1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0002, new DeviceEventInfoV1 { RawCode = "2", RawDescription = "Mancanza fase 2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0004, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "Mancanza fase 3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0008, new DeviceEventInfoV1 { RawCode = "8", RawDescription = "Manipolazione coprimorsetto", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0010, new DeviceEventInfoV1 { RawCode = "10", RawDescription = "Tensione superiore alla soglia in L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0020, new DeviceEventInfoV1 { RawCode = "20", RawDescription = "Tensione superiore alla soglia in L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0040, new DeviceEventInfoV1 { RawCode = "40", RawDescription = "Tensione superiore alla soglia in L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0080, new DeviceEventInfoV1 { RawCode = "80", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0100, new DeviceEventInfoV1 { RawCode = "100", RawDescription = "Accesso di lettura non permesso", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0200, new DeviceEventInfoV1 { RawCode = "200", RawDescription = "Accesso di scrittura non permesso", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0400, new DeviceEventInfoV1 { RawCode = "400", RawDescription = "Interruzione consumi", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x0800, new DeviceEventInfoV1 { RawCode = "800", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x1000, new DeviceEventInfoV1 { RawCode = "1000", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x2000, new DeviceEventInfoV1 { RawCode = "2000", RawDescription = "Log book cancellato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x4000, new DeviceEventInfoV1 { RawCode = "4000", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
            Add(0x8000, new DeviceEventInfoV1 { RawCode = "8000", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PAFAL });
        }
    }
}
