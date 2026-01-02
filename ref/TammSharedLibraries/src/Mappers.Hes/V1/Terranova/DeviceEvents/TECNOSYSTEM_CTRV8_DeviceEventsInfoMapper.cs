using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class TECNOSYSTEM_CTRV8_DeviceEventsInfoMapper : CTRV8_DeviceEventsInfoMapper
    {
        private static readonly Lazy<TECNOSYSTEM_CTRV8_DeviceEventsInfoMapper> _instance = new Lazy<TECNOSYSTEM_CTRV8_DeviceEventsInfoMapper>(() => new TECNOSYSTEM_CTRV8_DeviceEventsInfoMapper());
        public new static TECNOSYSTEM_CTRV8_DeviceEventsInfoMapper Instance => _instance.Value;

        public TECNOSYSTEM_CTRV8_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)

            Add(0x80, new DeviceEventInfoV1 { RawCode = "128", RawDescription = "Invio cartolina", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.TECNOSYSTEM_CTRV8 });
            Add(0x8B, new DeviceEventInfoV1 { RawCode = "139", RawDescription = "Fallita autenticazione nuovo software", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwaresCheckFailed, ResourceKeyPrefix = EventsResourcePrefixes.TECNOSYSTEM_CTRV8 });
            Add(0x8E, new DeviceEventInfoV1 { RawCode = "142", RawDescription = "Modem bloccato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ModemError, ResourceKeyPrefix = EventsResourcePrefixes.TECNOSYSTEM_CTRV8 });
            Add(0x8F, new DeviceEventInfoV1 { RawCode = "143", RawDescription = "Errore modem", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ModemError, ResourceKeyPrefix = EventsResourcePrefixes.TECNOSYSTEM_CTRV8 });
            Add(0x90, new DeviceEventInfoV1 { RawCode = "144", RawDescription = "Reset dispositivo", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DeviceReset, ResourceKeyPrefix = EventsResourcePrefixes.TECNOSYSTEM_CTRV8 });
        }
    }
}
