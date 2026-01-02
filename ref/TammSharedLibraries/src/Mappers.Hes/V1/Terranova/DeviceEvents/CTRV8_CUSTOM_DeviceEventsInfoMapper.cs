using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class CTRV8_CUSTOM_DeviceEventsInfoMapper : CTRV8_DeviceEventsInfoMapper
    {
        private static readonly Lazy<CTRV8_CUSTOM_DeviceEventsInfoMapper> _instance = new Lazy<CTRV8_CUSTOM_DeviceEventsInfoMapper>(() => new CTRV8_CUSTOM_DeviceEventsInfoMapper());
        public new static CTRV8_CUSTOM_DeviceEventsInfoMapper Instance => _instance.Value;

        public CTRV8_CUSTOM_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)            
            Add(0x80, new DeviceEventInfoV1 { RawCode = "128", RawDescription = "Programmazione fallita o mancata chiusura della stessa", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationProgrammingSessionClosingFailed, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8_CUSTOM });
            Add(0x81, new DeviceEventInfoV1 { RawCode = "129", RawDescription = "Guasto apparato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8_CUSTOM });
            Add(0x82, new DeviceEventInfoV1 { RawCode = "130", RawDescription = "Guasto", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8_CUSTOM });
            Add(0x83, new DeviceEventInfoV1 { RawCode = "131", RawDescription = "Guasto T", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasTemperatureSensorError, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8_CUSTOM });
            Add(0x84, new DeviceEventInfoV1 { RawCode = "132", RawDescription = "Apparato da configurare", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationFailed, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8_CUSTOM });
            Add(0x85, new DeviceEventInfoV1 { RawCode = "133", RawDescription = "Apparato funzionante : stato Normale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8_CUSTOM });
            Add(0x86, new DeviceEventInfoV1 { RawCode = "134", RawDescription = "Apparato in configurazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8_CUSTOM });
            Add(0x8D, new DeviceEventInfoV1 { RawCode = "141", RawDescription = "Evento 8D", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8_CUSTOM });
            Add(0x8E, new DeviceEventInfoV1 { RawCode = "142", RawDescription = "Evento 8E", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.CTRV8_CUSTOM });
        }
    }
}
