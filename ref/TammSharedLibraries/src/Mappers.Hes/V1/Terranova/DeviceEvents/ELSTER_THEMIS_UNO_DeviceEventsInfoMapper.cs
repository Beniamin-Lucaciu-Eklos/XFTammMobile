using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class ELSTER_THEMIS_UNO_DeviceEventsInfoMapper : DLMS_UNITS_11_DeviceEventsInfoMapper
    {
        private static readonly Lazy<ELSTER_THEMIS_UNO_DeviceEventsInfoMapper> _instance = new Lazy<ELSTER_THEMIS_UNO_DeviceEventsInfoMapper>(() => new ELSTER_THEMIS_UNO_DeviceEventsInfoMapper());
        public new static ELSTER_THEMIS_UNO_DeviceEventsInfoMapper Instance => _instance.Value;

        public ELSTER_THEMIS_UNO_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            AddOrOverwrite(0x1E, new DeviceEventInfoV1 { RawCode = "30", RawDescription = "Valvola chiusa su comando", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_THEMIS_UNO });
            AddOrOverwrite(0x1F, new DeviceEventInfoV1 { RawCode = "31", RawDescription = "Valvola aperta", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_THEMIS_UNO });
            Add(0xC0, new DeviceEventInfoV1 { RawCode = "192", RawDescription = "Errore posizione valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.StuckValve, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_THEMIS_UNO });
            Add(0xC1, new DeviceEventInfoV1 { RawCode = "193", RawDescription = "Valvola abilitata all'apertura", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_THEMIS_UNO });
            Add(0xC2, new DeviceEventInfoV1 { RawCode = "194", RawDescription = "Modifica del bit 8 del PGV della configurazione valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveConfigurationChanged, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_THEMIS_UNO });
            Add(0xC3, new DeviceEventInfoV1 { RawCode = "195", RawDescription = "Fallimento Miser Mode", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ELSTER_THEMIS_UNO });
        }
    }
}
