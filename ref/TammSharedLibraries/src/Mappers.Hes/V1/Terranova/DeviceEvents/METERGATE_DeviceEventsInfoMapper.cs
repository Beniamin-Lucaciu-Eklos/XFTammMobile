using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class METERGATE_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<METERGATE_DeviceEventsInfoMapper> _instance = new Lazy<METERGATE_DeviceEventsInfoMapper>(() => new METERGATE_DeviceEventsInfoMapper());
        public static METERGATE_DeviceEventsInfoMapper Instance => _instance.Value;

        public METERGATE_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0xCD, new DeviceEventInfoV1 { RawCode = "205", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.BatteryToBeChanged, ResourceKeyPrefix = EventsResourcePrefixes.METERGATE });
            Add(0xCE, new DeviceEventInfoV1 { RawCode = "206", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.BatteryToBeChanged, ResourceKeyPrefix = EventsResourcePrefixes.METERGATE });
            Add(0xCF, new DeviceEventInfoV1 { RawCode = "207", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERGATE });
            Add(0xD0, new DeviceEventInfoV1 { RawCode = "208", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERGATE });
            Add(0xD2, new DeviceEventInfoV1 { RawCode = "210", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERGATE });
            Add(0xD3, new DeviceEventInfoV1 { RawCode = "211", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERGATE });
        }
    }
}
