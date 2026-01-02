using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class PF_CTRV2_DeviceEventsInfoMapper : CTR_DeviceEventsInfoMapper
    {
        private static readonly Lazy<PF_CTRV2_DeviceEventsInfoMapper> _instance = new Lazy<PF_CTRV2_DeviceEventsInfoMapper>(() => new PF_CTRV2_DeviceEventsInfoMapper());
        public new static PF_CTRV2_DeviceEventsInfoMapper Instance => _instance.Value;

        public PF_CTRV2_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x80, new DeviceEventInfoV1 { RawCode = "128", RawDescription = "Annullamento della procedura di configurazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x81, new DeviceEventInfoV1 { RawCode = "129", RawDescription = "Guasto dell’apparato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x82, new DeviceEventInfoV1 { RawCode = "130", RawDescription = "Guasto del sensore di pressione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasPressureSensorError, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x83, new DeviceEventInfoV1 { RawCode = "131", RawDescription = "Guasto del sensore di temperatura", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasTemperatureSensorError, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x84, new DeviceEventInfoV1 { RawCode = "132", RawDescription = "Cambiamento di stato a NON-CONFIGURATO", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x85, new DeviceEventInfoV1 { RawCode = "133", RawDescription = "Cambiamento di stato a NORMALE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x86, new DeviceEventInfoV1 { RawCode = "134", RawDescription = "Cambiamento di stato a PROGRAMMAZIONE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x87, new DeviceEventInfoV1 { RawCode = "135", RawDescription = "Cambiamento di stato a MANUTENZIONE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x88, new DeviceEventInfoV1 { RawCode = "136", RawDescription = "Warm restart dell’apparato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.WarmRestart, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x89, new DeviceEventInfoV1 { RawCode = "137", RawDescription = "Cold restart dell’apparato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ColdRestart, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x8D, new DeviceEventInfoV1 { RawCode = "141", RawDescription = "Accensione modem fallita", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ModemError, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x8E, new DeviceEventInfoV1 { RawCode = "142", RawDescription = "Terminazione automa senza invio dati", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x8F, new DeviceEventInfoV1 { RawCode = "143", RawDescription = "Reset tempo di vita nanopico", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
            Add(0x9A, new DeviceEventInfoV1 { RawCode = "154", RawDescription = "Registro eventi al 90%", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegister90, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV2 });
        }
    }
}
