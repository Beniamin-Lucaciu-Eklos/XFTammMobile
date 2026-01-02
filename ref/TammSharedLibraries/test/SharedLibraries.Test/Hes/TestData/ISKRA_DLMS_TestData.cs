using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class ISKRA_DLMS_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0001, RawCode = "1", RawDescription = "Errore fatale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0002, RawCode = "2", RawDescription = "Sostituire la batteria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0004, RawCode = "4", RawDescription = "Valore corrotto", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0008, RawCode = "8", RawDescription = "Ora legale (DST) abilitata o disabilitata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0010, RawCode = "10", RawDescription = "Reset di fatturazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0020, RawCode = "20", RawDescription = "Allineamento del Clock (vecchia data/ora)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0040, RawCode = "40", RawDescription = "Accensione (Power Up)", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0080, RawCode = "80", RawDescription = "Spegnimento (Power Down)", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2000, RawCode = "2000", RawDescription = "Azzeramento del registro degli eventi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4000, RawCode = "4000", RawDescription = "Azzeramento della curva di carico", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8001, RawCode = "8001", RawDescription = "Mancanza di tensione della fase L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8002, RawCode = "8002", RawDescription = "Mancanza di tensione della fase L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8003, RawCode = "8003", RawDescription = "Mancanza di tensione della fase L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8004, RawCode = "8004", RawDescription = "Ripristino della tensione sulla fase L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8005, RawCode = "8005", RawDescription = "Ripristino della tensione sulla fase L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8006, RawCode = "8006", RawDescription = "Ripristino della tensione sulla fase L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8012, RawCode = "8012", RawDescription = "Timeout di mancata connessione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.RemoteConnectionTimeout } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8040, RawCode = "8040", RawDescription = "Allineamento del Clock(nuova data / ora)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8041, RawCode = "8041", RawDescription = "Cambiamento di uno o più parametri", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedParameters } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8042, RawCode = "8042", RawDescription = "Reset complete (master)del contatore", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DeviceReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8043, RawCode = "8043", RawDescription = "Azzeramento del registro degli errori", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DiagnosticRegisterReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8044, RawCode = "8044", RawDescription = "Azzeramento del registro degli allarmi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DiagnosticRegisterReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8045, RawCode = "8045", RawDescription = "Programmazione di struttura tariffaria passiva", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanProgramming } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8046, RawCode = "8046", RawDescription = "Attivazione di struttura tariffaria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanActivation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8047, RawCode = "8047", RawDescription = "Modifica alla/e chiave/i globale/i", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MasterKeyChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8048, RawCode = "8048", RawDescription = "Contatore in stato sbloccato", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.StuckMeter } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8049, RawCode = "8049", RawDescription = "Contatore in stato bloccato", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.StuckMeter } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x804A, RawCode = "804A", RawDescription = "Errore nella memoria del programma", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MemoryError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x804B, RawCode = "804B", RawDescription = "Errore nella memoria RAM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MemoryError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x804C, RawCode = "804C", RawDescription = "Errore nella memoria NV", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MemoryError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x804D, RawCode = "804D", RawDescription = "Errore di Watchdog", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x804E, RawCode = "804E", RawDescription = "Errore del Sistema di misura", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x804F, RawCode = "804F", RawDescription = "Clock non valido", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8060, RawCode = "8060", RawDescription = "Firmware pronto per l’attivazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DownloadedFirmware } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8061, RawCode = "8061", RawDescription = "Firmware attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwareActivationOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8062, RawCode = "8062", RawDescription = "Verifica del FW fallita", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwaresCheckFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8070, RawCode = "8070", RawDescription = "Azzeramento dei valori di fatturazione precedenti", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanProgramming } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8071, RawCode = "8071", RawDescription = "Errata sequenza delle fasi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.WrongPhaseSequence } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8074, RawCode = "8074", RawDescription = "Registro di certificazione saturo", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8075, RawCode = "8075", RawDescription = "Azzeramento di tutte le misure registrate", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8130, RawCode = "8130", RawDescription = "Ingresso di allarme 1 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8131, RawCode = "8131", RawDescription = "Ingresso di allarme 2 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8132, RawCode = "8132", RawDescription = "Uscita di allarme 1 attivata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8133, RawCode = "8133", RawDescription = "Uscita di allarme 2 attivata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8140, RawCode = "8140", RawDescription = "Controllo del carico 1 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8141, RawCode = "8141", RawDescription = "Controllo del carico 1 disattivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8142, RawCode = "8142", RawDescription = "Controllo del carico 2 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8143, RawCode = "8143", RawDescription = "Controllo del carico 2 disattivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8144, RawCode = "8144", RawDescription = "Controllo del carico 3 attivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8145, RawCode = "8145", RawDescription = "Controllo del carico 3 disattivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
    }
}
