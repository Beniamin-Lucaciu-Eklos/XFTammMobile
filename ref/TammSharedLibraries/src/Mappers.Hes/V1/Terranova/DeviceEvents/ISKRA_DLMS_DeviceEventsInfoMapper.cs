using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class ISKRA_DLMS_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<ISKRA_DLMS_DeviceEventsInfoMapper> _instance = new Lazy<ISKRA_DLMS_DeviceEventsInfoMapper>(() => new ISKRA_DLMS_DeviceEventsInfoMapper());
        public static ISKRA_DLMS_DeviceEventsInfoMapper Instance => _instance.Value;

        public ISKRA_DLMS_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x0001, new DeviceEventInfoV1 { RawCode = "1", RawDescription = "Errore fatale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x0002, new DeviceEventInfoV1 { RawCode = "2", RawDescription = "Sostituire la batteria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x0004, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "Valore corrotto", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x0008, new DeviceEventInfoV1 { RawCode = "8", RawDescription = "Ora legale (DST) abilitata o disabilitata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x0010, new DeviceEventInfoV1 { RawCode = "10", RawDescription = "Reset di fatturazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x0020, new DeviceEventInfoV1 { RawCode = "20", RawDescription = "Allineamento del Clock (vecchia data/ora)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x0040, new DeviceEventInfoV1 { RawCode = "40", RawDescription = "Accensione (Power Up)", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x0080, new DeviceEventInfoV1 { RawCode = "80", RawDescription = "Spegnimento (Power Down)", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x2000, new DeviceEventInfoV1 { RawCode = "2000", RawDescription = "Azzeramento del registro degli eventi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x4000, new DeviceEventInfoV1 { RawCode = "4000", RawDescription = "Azzeramento della curva di carico", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8001, new DeviceEventInfoV1 { RawCode = "8001", RawDescription = "Mancanza di tensione della fase L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8002, new DeviceEventInfoV1 { RawCode = "8002", RawDescription = "Mancanza di tensione della fase L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8003, new DeviceEventInfoV1 { RawCode = "8003", RawDescription = "Mancanza di tensione della fase L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8004, new DeviceEventInfoV1 { RawCode = "8004", RawDescription = "Ripristino della tensione sulla fase L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8005, new DeviceEventInfoV1 { RawCode = "8005", RawDescription = "Ripristino della tensione sulla fase L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8006, new DeviceEventInfoV1 { RawCode = "8006", RawDescription = "Ripristino della tensione sulla fase L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8012, new DeviceEventInfoV1 { RawCode = "8012", RawDescription = "Timeout di mancata connessione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.RemoteConnectionTimeout, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8040, new DeviceEventInfoV1 { RawCode = "8040", RawDescription = "Allineamento del Clock(nuova data / ora)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8041, new DeviceEventInfoV1 { RawCode = "8041", RawDescription = "Cambiamento di uno o più parametri", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedParameters, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8042, new DeviceEventInfoV1 { RawCode = "8042", RawDescription = "Reset complete (master)del contatore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DeviceReset, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8043, new DeviceEventInfoV1 { RawCode = "8043", RawDescription = "Azzeramento del registro degli errori", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DiagnosticRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8044, new DeviceEventInfoV1 { RawCode = "8044", RawDescription = "Azzeramento del registro degli allarmi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DiagnosticRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8045, new DeviceEventInfoV1 { RawCode = "8045", RawDescription = "Programmazione di struttura tariffaria passiva", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanProgramming, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8046, new DeviceEventInfoV1 { RawCode = "8046", RawDescription = "Attivazione di struttura tariffaria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanActivation, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8047, new DeviceEventInfoV1 { RawCode = "8047", RawDescription = "Modifica alla/e chiave/i globale/i", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MasterKeyChanged, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8048, new DeviceEventInfoV1 { RawCode = "8048", RawDescription = "Contatore in stato sbloccato", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.StuckMeter, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8049, new DeviceEventInfoV1 { RawCode = "8049", RawDescription = "Contatore in stato bloccato", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.StuckMeter, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x804A, new DeviceEventInfoV1 { RawCode = "804A", RawDescription = "Errore nella memoria del programma", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MemoryError, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x804B, new DeviceEventInfoV1 { RawCode = "804B", RawDescription = "Errore nella memoria RAM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MemoryError, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x804C, new DeviceEventInfoV1 { RawCode = "804C", RawDescription = "Errore nella memoria NV", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MemoryError, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x804D, new DeviceEventInfoV1 { RawCode = "804D", RawDescription = "Errore di Watchdog", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x804E, new DeviceEventInfoV1 { RawCode = "804E", RawDescription = "Errore del Sistema di misura", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x804F, new DeviceEventInfoV1 { RawCode = "804F", RawDescription = "Clock non valido", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8060, new DeviceEventInfoV1 { RawCode = "8060", RawDescription = "Firmware pronto per l’attivazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DownloadedFirmware, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8061, new DeviceEventInfoV1 { RawCode = "8061", RawDescription = "Firmware attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwareActivationOK, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8062, new DeviceEventInfoV1 { RawCode = "8062", RawDescription = "Verifica del FW fallita", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwaresCheckFailed, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8070, new DeviceEventInfoV1 { RawCode = "8070", RawDescription = "Azzeramento dei valori di fatturazione precedenti", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanProgramming, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8071, new DeviceEventInfoV1 { RawCode = "8071", RawDescription = "Errata sequenza delle fasi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.WrongPhaseSequence, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8074, new DeviceEventInfoV1 { RawCode = "8074", RawDescription = "Registro di certificazione saturo", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8075, new DeviceEventInfoV1 { RawCode = "8075", RawDescription = "Azzeramento di tutte le misure registrate", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8130, new DeviceEventInfoV1 { RawCode = "8130", RawDescription = "Ingresso di allarme 1 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8131, new DeviceEventInfoV1 { RawCode = "8131", RawDescription = "Ingresso di allarme 2 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8132, new DeviceEventInfoV1 { RawCode = "8132", RawDescription = "Uscita di allarme 1 attivata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8133, new DeviceEventInfoV1 { RawCode = "8133", RawDescription = "Uscita di allarme 2 attivata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8140, new DeviceEventInfoV1 { RawCode = "8140", RawDescription = "Controllo del carico 1 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8141, new DeviceEventInfoV1 { RawCode = "8141", RawDescription = "Controllo del carico 1 disattivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8142, new DeviceEventInfoV1 { RawCode = "8142", RawDescription = "Controllo del carico 2 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8143, new DeviceEventInfoV1 { RawCode = "8143", RawDescription = "Controllo del carico 2 disattivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8144, new DeviceEventInfoV1 { RawCode = "8144", RawDescription = "Controllo del carico 3 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
            Add(0x8145, new DeviceEventInfoV1 { RawCode = "8145", RawDescription = "Controllo del carico 3 disattivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ISKRA_DLMS });
        }
    }
}
