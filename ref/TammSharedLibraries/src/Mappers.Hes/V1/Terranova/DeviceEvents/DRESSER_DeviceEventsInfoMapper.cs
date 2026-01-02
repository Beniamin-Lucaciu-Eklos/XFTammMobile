using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class DRESSER_DeviceEventsInfoMapper : DLMS_UNITS_11_DeviceEventsInfoMapper
    {
        private static readonly Lazy<DRESSER_DeviceEventsInfoMapper> _instance = new Lazy<DRESSER_DeviceEventsInfoMapper>(() => new DRESSER_DeviceEventsInfoMapper());
        public new static DRESSER_DeviceEventsInfoMapper Instance => _instance.Value;

        public DRESSER_DeviceEventsInfoMapper()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0xC1, new DeviceEventInfoV1 { RawCode = "193", RawDescription = "Rilevata apertura vano batteria", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.TamperingDetected, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xC2, new DeviceEventInfoV1 { RawCode = "194", RawDescription = "Rilevata apertura vano batteria", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.TamperingDetected, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xC5, new DeviceEventInfoV1 { RawCode = "197", RawDescription = "SIM Failure", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.SIMMissingOrNotWorking, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xC7, new DeviceEventInfoV1 { RawCode = "199", RawDescription = "RD IMSI FAIL", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xC9, new DeviceEventInfoV1 { RawCode = "201", RawDescription = "BAD RX Signal", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xCA, new DeviceEventInfoV1 { RawCode = "202", RawDescription = "RD IMSI FAIL", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xCB, new DeviceEventInfoV1 { RawCode = "203", RawDescription = "Init Flags Allarmi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xCC, new DeviceEventInfoV1 { RawCode = "204", RawDescription = "Init Registri Diagnostici", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DiagnosticRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xCD, new DeviceEventInfoV1 { RawCode = "205", RawDescription = "Attivato sostituzione batteria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryToBeChanged, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xCE, new DeviceEventInfoV1 { RawCode = "206", RawDescription = "Richiesta reboot applicativo", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DeviceReset, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xCF, new DeviceEventInfoV1 { RawCode = "207", RawDescription = "Richiesta connessione host", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.RemoteConnection, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xD0, new DeviceEventInfoV1 { RawCode = "208", RawDescription = "Reboot per swap software", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwaresActivationStart, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xD1, new DeviceEventInfoV1 { RawCode = "209", RawDescription = "Sincronizzazione in corso", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xD2, new DeviceEventInfoV1 { RawCode = "210", RawDescription = "Attuato comando valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xD3, new DeviceEventInfoV1 { RawCode = "211", RawDescription = "Quota radio limite", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xD4, new DeviceEventInfoV1 { RawCode = "212", RawDescription = "Quota radio limite", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xD6, new DeviceEventInfoV1 { RawCode = "214", RawDescription = "Quota radio limite", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
            Add(0xD7, new DeviceEventInfoV1 { RawCode = "215", RawDescription = "Quota radio limite", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.StuckValve, ResourceKeyPrefix = EventsResourcePrefixes.DRESSER_DLMS_UNITS_11 });
        }
    }
}