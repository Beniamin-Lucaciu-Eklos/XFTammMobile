using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class AEM_GPRS_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 1, RawCode = "1", RawDescription = "Coperchio superiore aperto", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.TamperingDetected } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 2, RawCode = "2", RawDescription = "Coperchio inferiore aperto", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.TamperingDetected } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 3, RawCode = "3", RawDescription = "Flusso invertito", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasReverseFlow } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 4, RawCode = "4", RawDescription = "Portata superiore al valore di 7200 litri/ora", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 5, RawCode = "5", RawDescription = "Temperatura sopra a +55° Celsius", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureAboveMaxValue } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 6, RawCode = "6", RawDescription = "Temperatura sotto a -25° Celsius", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureBelowMinValue } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 7, RawCode = "7", RawDescription = "Fallimento tentativo apertura valvola", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.ValveTestOpeningFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 8, RawCode = "8", RawDescription = "Fallimento tentativo chiusura valvola", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.ValveTestClosingFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 9, RawCode = "9", RawDescription = "Database corrotto", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.CorruptedDB } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 10, RawCode = "10", RawDescription = "Errore nel calcolo del volume", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 11, RawCode = "11", RawDescription = "Orologio interno non sincronizzato", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.InvalidClock } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 12, RawCode = "12", RawDescription = "Buffer eventi pieno", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.EventsRegisterFull } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 13, RawCode = "13", RawDescription = "Allarme generico", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 14, RawCode = "14", RawDescription = "Buffer eventi 90% pieno", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.EventsRegister90 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 15, RawCode = "15", RawDescription = "Batteria 90% consumata", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.BatteryLevelBelow10 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 16, RawCode = "16", RawDescription = "No batteria", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 17, RawCode = "17", RawDescription = "Fallimento del sensore US", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 18, RawCode = "18", RawDescription = "Voltaggio sotto 3.3 V", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.PowerSupplyCriticalMissing } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 19, RawCode = "19", RawDescription = "Errore sensore di temperatura", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureSensorError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 20, RawCode = "20", RawDescription = "Portata superiore al valore nominale", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasFlowAboveMaxPlannedThreshold } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 21, RawCode = "21", RawDescription = "Portata superiore al valore massimo di 7200 litri/ora", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 22, RawCode = "22", RawDescription = "Temperatura sotto a -25° Celsius", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureBelowMinValue } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 23, RawCode = "23", RawDescription = "Temperatura sopra a +55° Celsius", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureAboveMaxValue } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 24, RawCode = "24", RawDescription = "Coperchio superiore aperto", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.TamperingDetected } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 25, RawCode = "25", RawDescription = "Coperchio inferiore aperto", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.TamperingDetected } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 26, RawCode = "26", RawDescription = "Flusso invertito", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasReverseFlow } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 27, RawCode = "27", RawDescription = "Portata superiore al valore di 7200 litri/ora", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 28, RawCode = "28", RawDescription = "Temperatura sopra a +55° Celsius", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureAboveMaxValue } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 29, RawCode = "29", RawDescription = "Temperatura sotto a -25° Celsius", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureBelowMinValue } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 30, RawCode = "30", RawDescription = "Fallimento tentativo apertura valvola", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ValveTestOpeningFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 31, RawCode = "31", RawDescription = "Fallimento tentativo chiusura valvola", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ValveTestClosingFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 32, RawCode = "32", RawDescription = "Database corrotto", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.CorruptedDB } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 33, RawCode = "33", RawDescription = "Errore nel calcolo del volume", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 34, RawCode = "34", RawDescription = "Orologio interno non sincronizzato", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.InvalidClock } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 35, RawCode = "35", RawDescription = "Buffer eventi pieno", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegisterFull } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 36, RawCode = "36", RawDescription = "Allarme generico", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 37, RawCode = "37", RawDescription = "Buffer evento 90% pieno", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegister90 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 38, RawCode = "38", RawDescription = "Batteria 90% consumata", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.BatteryLevelBelow10 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 39, RawCode = "39", RawDescription = "No batteria", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 40, RawCode = "40", RawDescription = "Fallimento del sensore US", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 41, RawCode = "41", RawDescription = "Voltaggio sotto 3.3 V", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.PowerSupplyCriticalMissing } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 42, RawCode = "42", RawDescription = "Errore sensore di temperatura", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureSensorError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 43, RawCode = "43", RawDescription = "Portata superiore al valore nominale", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasFlowAboveMaxPlannedThreshold } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 44, RawCode = "44", RawDescription = "Portata superiore al valore massimo di 7200 litri/ora", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 45, RawCode = "45", RawDescription = "Temperatura sotto a -25° Celsius", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureBelowMinValue } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 46, RawCode = "46", RawDescription = "Temperatura sopra a +55° Celsius", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureAboveMaxValue } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 47, RawCode = "47", RawDescription = "Resincronizzazione dell’orologio", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 48, RawCode = "48", RawDescription = "Temperatura base", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 49, RawCode = "49", RawDescription = "Pressione base", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 50, RawCode = "50", RawDescription = "Pressione di lavoro", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 51, RawCode = "51", RawDescription = "Chiusura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 52, RawCode = "52", RawDescription = "Apertura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 53, RawCode = "53", RawDescription = "Autorizzazione per il funzionamento della valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ReadyToBeOpenedValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 54, RawCode = "54", RawDescription = "Gas giornaliero", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 55, RawCode = "55", RawDescription = "Piano tariffario", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 56, RawCode = "56", RawDescription = "Cambio dello stato del misuratore in modalità servizio", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 57, RawCode = "57", RawDescription = "Cambio dello stato del misuratore in modalità normale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 58, RawCode = "58", RawDescription = "Errore nella re sincronizzazione dell’orologio", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedClockSynchro } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 59, RawCode = "59", RawDescription = "Errore temperatura base", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 60, RawCode = "60", RawDescription = "Errore pressione base", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 61, RawCode = "61", RawDescription = "Errore pressione di lavoro", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasPressureSensorError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 62, RawCode = "62", RawDescription = "Errore chiusura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.StuckValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 63, RawCode = "63", RawDescription = "Errore apertura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.StuckValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 64, RawCode = "64", RawDescription = "Errore autorizzazione per il funzionamento della valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveInvalidAction } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 65, RawCode = "65", RawDescription = "Errore gas giornaliero", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } }; 
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 66, RawCode = "66", RawDescription = "Errore piano tariffario", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 67, RawCode = "67", RawDescription = "Errore cambio dello stato del misuratore in modalità servizio", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 68, RawCode = "68", RawDescription = "Errore cambio dello stato del misuratore in modalità normale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 69, RawCode = "69", RawDescription = "Tentativo di accesso del DLMS con una password errata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.AuthenticationError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 70, RawCode = "70", RawDescription = "Firmware della scheda di comunicazione aggiornato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedFirmware } };
    }
}


