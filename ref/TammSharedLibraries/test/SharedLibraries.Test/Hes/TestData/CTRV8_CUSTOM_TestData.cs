using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class CTRV8_CUSTOM_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 48, RawCode = "48", RawDescription = "Generico", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 49, RawCode = "49", RawDescription = "Fuori limite (rispetto all soglie impostate)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasFlowAboveMaxPlannedThreshold } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 50, RawCode = "50", RawDescription = "Fuori range metrologico", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 51, RawCode = "51", RawDescription = "Programmazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 52, RawCode = "52", RawDescription = "Modifica di un parametro rilevante", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedParameters } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 53, RawCode = "53", RawDescription = "Guasto generico", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 54, RawCode = "54", RawDescription = "Alim primaria OFF", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.PrimaryPowerSupplyMissing } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 55, RawCode = "55", RawDescription = "Battery low", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryLevelBelow10 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 56, RawCode = "56", RawDescription = "Modifica data e ora", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 58, RawCode = "58", RawDescription = "Errore nel calcolo", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 59, RawCode = "59", RawDescription = "Memorie resettate", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 60, RawCode = "60", RawDescription = "Sigillo disattivato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.SealDeactivated } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 61, RawCode = "61", RawDescription = "Impostazione data e ora errata (superiore alle 2 ore)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroTooHigh } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 62, RawCode = "62", RawDescription = "Cancellazione del registro eventi", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 63, RawCode = "63", RawDescription = "Programmazione ora legale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 64, RawCode = "64", RawDescription = "Buffer eventi pieno", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterFull } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 65, RawCode = "65", RawDescription = "Configurazione programma tariffario", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanProgramming } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 66, RawCode = "66", RawDescription = "Entrata in vigore di nuovo programma", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanActivation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 67, RawCode = "67", RawDescription = "Download di una nuova versione del firmware", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DownloadedFirmware } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 68, RawCode = "68", RawDescription = "Entrata in vigore di un nuovo software", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwareActivationOK } };

        //Nel CTRV8 non c'è l'evento 69 (0x45)
        //yield return new object[] { new DeviceEventInfoV1ForTest { Code = 69, RawCode = "69", RawDescription = "Chiusura periodo per switch", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BillingPeriodClosureTariffPlanChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 70, RawCode = "70", RawDescription = "Tentativo di frode", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TamperingDetected } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 71, RawCode = "71", RawDescription = "Cambio di stato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 72, RawCode = "72", RawDescription = "Programmazione fallita", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationProgrammingSessionClosingFailed } };

        //Eventi CTRV8
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 73, RawCode = "73", RawDescription = "Cut-off di portata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FlowCutOff } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 74, RawCode = "74", RawDescription = "Cut-off di pressione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.PressureCutOff } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 75, RawCode = "75", RawDescription = "Arresto del calcolo volumi alla condizioni termodinamiche di riferimento", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.StopCalculationVolumesUnderReferenceConditions } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 76, RawCode = "76", RawDescription = "Modifica di un parametro di sicurezza", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangeOfASecurityParameter } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 77, RawCode = "77", RawDescription = "Sostituzione batteria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryReplacement } };

        //Eventi di valvola
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 96, RawCode = "96", RawDescription = "Ricevuto comando valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveCommandReceived } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 97, RawCode = "97", RawDescription = "Attuato comando valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveCommandExecuted } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 98, RawCode = "98", RawDescription = "Diagnostica valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveDiagnostic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 99, RawCode = "99", RawDescription = "Bloccato codice di apertura", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpeningCodeBlocked } };

        //Eventi custom CPL
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 128, RawCode = "128", RawDescription = "Programmazione fallita o mancata chiusura della stessa", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationProgrammingSessionClosingFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 129, RawCode = "129", RawDescription = "Guasto apparato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 130, RawCode = "130", RawDescription = "Guasto", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 131, RawCode = "131", RawDescription = "Guasto T", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasTemperatureSensorError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 132, RawCode = "132", RawDescription = "Apparato da configurare", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 133, RawCode = "133", RawDescription = "Apparato funzionante : stato Normale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 134, RawCode = "134", RawDescription = "Apparato in configurazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 141, RawCode = "141", RawDescription = "Evento 8D", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 142, RawCode = "142", RawDescription = "Evento 8E", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
    }
}
