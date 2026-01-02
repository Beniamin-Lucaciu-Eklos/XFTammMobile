using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    /// <summary>
    /// Estende il mapper <see cref="DLMS_UNITS_11_DeviceEventsInfoMapper"/>
    /// </summary>
    public class FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper : DLMS_UNITS_11_DeviceEventsInfoMapper
    {
        private static readonly Lazy<FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper> _instance = new Lazy<FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper>(() => new FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper());
        public new static FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper Instance => _instance.Value;

        public FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)



            Add(0xC8, new DeviceEventInfoV1 { RawCode = "200", RawDescription = "Apertura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xC9, new DeviceEventInfoV1 { RawCode = "201", RawDescription = "Chiusura valvola da scheduler", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xCA, new DeviceEventInfoV1 { RawCode = "202", RawDescription = "Chiusura valvola per tamper", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveClosureMaxTamperingAttempts, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xCB, new DeviceEventInfoV1 { RawCode = "203", RawDescription = "Chiusura valvola da comando", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xCC, new DeviceEventInfoV1 { RawCode = "204", RawDescription = "Chiusura valvola timeout cambio batteria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveClosedDueToBatteryRemoval, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xCD, new DeviceEventInfoV1 { RawCode = "205", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.BatteryToBeChanged, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xCE, new DeviceEventInfoV1 { RawCode = "206", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.BatteryToBeChanged, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xCF, new DeviceEventInfoV1 { RawCode = "207", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xD0, new DeviceEventInfoV1 { RawCode = "208", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xD2, new DeviceEventInfoV1 { RawCode = "210", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });
            Add(0xD3, new DeviceEventInfoV1 { RawCode = "211", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.FIORENTINI_DLMS_UNITS_11 });


        }
    }
}
