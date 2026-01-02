using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class PF_CTRV8_DeviceEventsInfoMapper : CTRV8_DeviceEventsInfoMapper
    {
        private static readonly Lazy<PF_CTRV8_DeviceEventsInfoMapper> _instance = new Lazy<PF_CTRV8_DeviceEventsInfoMapper>(() => new PF_CTRV8_DeviceEventsInfoMapper());
        public new static PF_CTRV8_DeviceEventsInfoMapper Instance => _instance.Value;

        public PF_CTRV8_DeviceEventsInfoMapper()
            : base()
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x80, new DeviceEventInfoV1 { RawCode = "128", RawDescription = "Autosincronismo", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x81, new DeviceEventInfoV1 { RawCode = "129", RawDescription = "Warm restart. Reset del microcontrollore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.WarmRestart, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x82, new DeviceEventInfoV1 { RawCode = "130", RawDescription = "Supero portata DIG", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x83, new DeviceEventInfoV1 { RawCode = "131", RawDescription = "Cold restart. Power On", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ColdRestart, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x84, new DeviceEventInfoV1 { RawCode = "132", RawDescription = "Messaggio DIG inviato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x85, new DeviceEventInfoV1 { RawCode = "133", RawDescription = "Mancata accensione modem", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ModemError, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x86, new DeviceEventInfoV1 { RawCode = "134", RawDescription = "Terminazione automa senza invio dati", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x87, new DeviceEventInfoV1 { RawCode = "135", RawDescription = "Richiesta sospensione attività per sost. Sensori", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x88, new DeviceEventInfoV1 { RawCode = "136", RawDescription = "Sostituzione sensore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x89, new DeviceEventInfoV1 { RawCode = "137", RawDescription = "Rimozione Batteria Comunicatore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x8A, new DeviceEventInfoV1 { RawCode = "138", RawDescription = "Calibrazione sensore T", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x8B, new DeviceEventInfoV1 { RawCode = "139", RawDescription = "Guasto sensore di pressione. Assenza di comunicazione con il sensore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasPressureSensorError, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x8C, new DeviceEventInfoV1 { RawCode = "140", RawDescription = "Calibrazione sensore P", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x8D, new DeviceEventInfoV1 { RawCode = "141", RawDescription = "Guasto sensore di temperatura. Assenza di comunicazione con il sensore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasTemperatureSensorError, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x8E, new DeviceEventInfoV1 { RawCode = "142", RawDescription = "Calibrazione contatore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x8F, new DeviceEventInfoV1 { RawCode = "143", RawDescription = "Lekeage detected", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.LeakageDetected, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x90, new DeviceEventInfoV1 { RawCode = "144", RawDescription = "Config display", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x91, new DeviceEventInfoV1 { RawCode = "145", RawDescription = "Sostituzione modulo di comunicazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.CommunicationModuleReplacement, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x92, new DeviceEventInfoV1 { RawCode = "146", RawDescription = "Consumo anomalo", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x93, new DeviceEventInfoV1 { RawCode = "147", RawDescription = "Stato di Fabbrica", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DeviceReset, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x94, new DeviceEventInfoV1 { RawCode = "148", RawDescription = "Ricezione di un software", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DownloadedFirmware, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x95, new DeviceEventInfoV1 { RawCode = "149", RawDescription = "Guasto sezione di alimentazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
            Add(0x96, new DeviceEventInfoV1 { RawCode = "150", RawDescription = "Guasto circuito di sense della batteria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.PF_CTRV8 });
        }
    }
}
