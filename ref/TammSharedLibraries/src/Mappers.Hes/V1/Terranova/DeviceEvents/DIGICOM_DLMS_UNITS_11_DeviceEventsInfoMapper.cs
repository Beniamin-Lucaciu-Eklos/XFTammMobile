using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class DIGICOM_DLMS_UNITS_11_DeviceEventsInfoMapper : DLMS_UNITS_11_DeviceEventsInfoMapper
    {
        private static readonly Lazy<DIGICOM_DLMS_UNITS_11_DeviceEventsInfoMapper> _instance = new Lazy<DIGICOM_DLMS_UNITS_11_DeviceEventsInfoMapper>(() => new DIGICOM_DLMS_UNITS_11_DeviceEventsInfoMapper());
        public static new DIGICOM_DLMS_UNITS_11_DeviceEventsInfoMapper Instance => _instance.Value;

        public DIGICOM_DLMS_UNITS_11_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0xCD, new DeviceEventInfoV1 { RawCode = "205", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.DeviceReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 });
            Add(0xCE, new DeviceEventInfoV1 { RawCode = "206", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 });
            Add(0xCF, new DeviceEventInfoV1 { RawCode = "207", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 });
            Add(0xD0, new DeviceEventInfoV1 { RawCode = "208", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 });
            Add(0xD2, new DeviceEventInfoV1 { RawCode = "210", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 });
            Add(0xD3, new DeviceEventInfoV1 { RawCode = "211", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 });
        }
    }
}
