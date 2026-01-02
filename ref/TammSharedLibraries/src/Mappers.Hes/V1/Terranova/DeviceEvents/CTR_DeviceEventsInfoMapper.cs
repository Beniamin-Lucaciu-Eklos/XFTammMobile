using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class CTR_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<CTR_DeviceEventsInfoMapper> _instance = new Lazy<CTR_DeviceEventsInfoMapper>(() => new CTR_DeviceEventsInfoMapper());
        public static CTR_DeviceEventsInfoMapper Instance => _instance.Value;

        public CTR_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x30, new DeviceEventInfoV1 { RawCode = "48", RawDescription = "Generico", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x31, new DeviceEventInfoV1 { RawCode = "49", RawDescription = "Fuori limite (rispetto all soglie impostate)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasFlowAboveMaxPlannedThreshold, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x32, new DeviceEventInfoV1 { RawCode = "50", RawDescription = "Fuori range metrologico", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x33, new DeviceEventInfoV1 { RawCode = "51", RawDescription = "Programmazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x34, new DeviceEventInfoV1 { RawCode = "52", RawDescription = "Modifica di un parametro rilevante", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedParameters, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x35, new DeviceEventInfoV1 { RawCode = "53", RawDescription = "Guasto generico", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x36, new DeviceEventInfoV1 { RawCode = "54", RawDescription = "Alim primaria OFF", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.PrimaryPowerSupplyMissing, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x37, new DeviceEventInfoV1 { RawCode = "55", RawDescription = "Battery low", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryLevelBelow10, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x38, new DeviceEventInfoV1 { RawCode = "56", RawDescription = "Modifica data e ora", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x3A, new DeviceEventInfoV1 { RawCode = "58", RawDescription = "Errore nel calcolo", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x3B, new DeviceEventInfoV1 { RawCode = "59", RawDescription = "Memorie resettate", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x3C, new DeviceEventInfoV1 { RawCode = "60", RawDescription = "Sigillo disattivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.SealDeactivated, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x3D, new DeviceEventInfoV1 { RawCode = "61", RawDescription = "Impostazione data e ora errata (superiore alle 2 ore)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroTooHigh, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x3E, new DeviceEventInfoV1 { RawCode = "62", RawDescription = "Cancellazione del registro eventi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x3F, new DeviceEventInfoV1 { RawCode = "63", RawDescription = "Programmazione ora legale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationChanged, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x40, new DeviceEventInfoV1 { RawCode = "64", RawDescription = "Buffer eventi pieno", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterFull, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x41, new DeviceEventInfoV1 { RawCode = "65", RawDescription = "Configurazione programma tariffario", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanProgramming, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x42, new DeviceEventInfoV1 { RawCode = "66", RawDescription = "Entrata in vigore di nuovo programma", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanActivation, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x43, new DeviceEventInfoV1 { RawCode = "67", RawDescription = "Download di una nuova versione del firmware", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DownloadedFirmware, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x44, new DeviceEventInfoV1 { RawCode = "68", RawDescription = "Entrata in vigore di un nuovo software", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwareActivationOK, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x45, new DeviceEventInfoV1 { RawCode = "69", RawDescription = "Chiusura periodo per switch", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BillingPeriodClosureTariffPlanChanged, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x46, new DeviceEventInfoV1 { RawCode = "70", RawDescription = "Tentativo di frode", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TamperingDetected, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x47, new DeviceEventInfoV1 { RawCode = "71", RawDescription = "Cambio di stato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
            Add(0x48, new DeviceEventInfoV1 { RawCode = "72", RawDescription = "Programmazione fallita", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationProgrammingSessionClosingFailed, ResourceKeyPrefix = EventsResourcePrefixes.CTR });
        }
    }
}
