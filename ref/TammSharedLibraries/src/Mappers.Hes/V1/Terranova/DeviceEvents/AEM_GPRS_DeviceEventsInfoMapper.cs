using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class AEM_GPRS_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<AEM_GPRS_DeviceEventsInfoMapper> _instance = new Lazy<AEM_GPRS_DeviceEventsInfoMapper>(() => new AEM_GPRS_DeviceEventsInfoMapper());
        public static AEM_GPRS_DeviceEventsInfoMapper Instance => _instance.Value;

        public AEM_GPRS_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x1, new DeviceEventInfoV1 { RawCode = "1", RawDescription = "Coperchio superiore aperto", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.TamperingDetected, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x2, new DeviceEventInfoV1 { RawCode = "2", RawDescription = "Coperchio inferiore aperto", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.TamperingDetected, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x3, new DeviceEventInfoV1 { RawCode = "3", RawDescription = "Flusso invertito", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasReverseFlow, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x4, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "Portata superiore al valore di 7200 litri/ora", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x5, new DeviceEventInfoV1 { RawCode = "5", RawDescription = "Temperatura sopra a +55° Celsius", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureAboveMaxValue, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x6, new DeviceEventInfoV1 { RawCode = "6", RawDescription = "Temperatura sotto a -25° Celsius", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureBelowMinValue, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x7, new DeviceEventInfoV1 { RawCode = "7", RawDescription = "Fallimento tentativo apertura valvola", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.ValveTestOpeningFailed, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x8, new DeviceEventInfoV1 { RawCode = "8", RawDescription = "Fallimento tentativo chiusura valvola", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.ValveTestClosingFailed, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x9, new DeviceEventInfoV1 { RawCode = "9", RawDescription = "Database corrotto", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.CorruptedDB, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0xA, new DeviceEventInfoV1 { RawCode = "10", RawDescription = "Errore nel calcolo del volume", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0xB, new DeviceEventInfoV1 { RawCode = "11", RawDescription = "Orologio interno non sincronizzato", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.InvalidClock, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0xC, new DeviceEventInfoV1 { RawCode = "12", RawDescription = "Buffer eventi pieno", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.EventsRegisterFull, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0xD, new DeviceEventInfoV1 { RawCode = "13", RawDescription = "Allarme generico", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0xE, new DeviceEventInfoV1 { RawCode = "14", RawDescription = "Buffer eventi 90% pieno", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.EventsRegister90, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0xF, new DeviceEventInfoV1 { RawCode = "15", RawDescription = "Batteria 90% consumata", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.BatteryLevelBelow10, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x10, new DeviceEventInfoV1 { RawCode = "16", RawDescription = "No batteria", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x11, new DeviceEventInfoV1 { RawCode = "17", RawDescription = "Fallimento del sensore US", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x12, new DeviceEventInfoV1 { RawCode = "18", RawDescription = "Voltaggio sotto 3.3 V", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.PowerSupplyCriticalMissing, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x13, new DeviceEventInfoV1 { RawCode = "19", RawDescription = "Errore sensore di temperatura", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureSensorError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x14, new DeviceEventInfoV1 { RawCode = "20", RawDescription = "Portata superiore al valore nominale", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasFlowAboveMaxPlannedThreshold, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x15, new DeviceEventInfoV1 { RawCode = "21", RawDescription = "Portata superiore al valore massimo di 7200 litri/ora", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x16, new DeviceEventInfoV1 { RawCode = "22", RawDescription = "Temperatura sotto a -25° Celsius", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureBelowMinValue, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x17, new DeviceEventInfoV1 { RawCode = "23", RawDescription = "Temperatura sopra a +55° Celsius", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GasTemperatureAboveMaxValue, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x18, new DeviceEventInfoV1 { RawCode = "24", RawDescription = "Coperchio superiore aperto", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.TamperingDetected, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x19, new DeviceEventInfoV1 { RawCode = "25", RawDescription = "Coperchio inferiore aperto", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.TamperingDetected, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x1A, new DeviceEventInfoV1 { RawCode = "26", RawDescription = "Flusso invertito", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasReverseFlow, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x1B, new DeviceEventInfoV1 { RawCode = "27", RawDescription = "Portata superiore al valore di 7200 litri/ora", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x1C, new DeviceEventInfoV1 { RawCode = "28", RawDescription = "Temperatura sopra a +55° Celsius", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureAboveMaxValue, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x1D, new DeviceEventInfoV1 { RawCode = "29", RawDescription = "Temperatura sotto a -25° Celsius", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureBelowMinValue, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x1E, new DeviceEventInfoV1 { RawCode = "30", RawDescription = "Fallimento tentativo apertura valvola", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ValveTestOpeningFailed, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x1F, new DeviceEventInfoV1 { RawCode = "31", RawDescription = "Fallimento tentativo chiusura valvola", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ValveTestClosingFailed, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x20, new DeviceEventInfoV1 { RawCode = "32", RawDescription = "Database corrotto", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.CorruptedDB, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x21, new DeviceEventInfoV1 { RawCode = "33", RawDescription = "Errore nel calcolo del volume", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x22, new DeviceEventInfoV1 { RawCode = "34", RawDescription = "Orologio interno non sincronizzato", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.InvalidClock, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x23, new DeviceEventInfoV1 { RawCode = "35", RawDescription = "Buffer eventi pieno", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegisterFull, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x24, new DeviceEventInfoV1 { RawCode = "36", RawDescription = "Allarme generico", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x25, new DeviceEventInfoV1 { RawCode = "37", RawDescription = "Buffer evento 90% pieno", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegister90, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x26, new DeviceEventInfoV1 { RawCode = "38", RawDescription = "Batteria 90% consumata", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.BatteryLevelBelow10, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x27, new DeviceEventInfoV1 { RawCode = "39", RawDescription = "No batteria", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x28, new DeviceEventInfoV1 { RawCode = "40", RawDescription = "Fallimento del sensore US", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x29, new DeviceEventInfoV1 { RawCode = "41", RawDescription = "Voltaggio sotto 3.3 V", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.PowerSupplyCriticalMissing, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x2A, new DeviceEventInfoV1 { RawCode = "42", RawDescription = "Errore sensore di temperatura", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureSensorError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x2B, new DeviceEventInfoV1 { RawCode = "43", RawDescription = "Portata superiore al valore nominale", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasFlowAboveMaxPlannedThreshold, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x2C, new DeviceEventInfoV1 { RawCode = "44", RawDescription = "Portata superiore al valore massimo di 7200 litri/ora", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.FlowAboveMaxAdmittedValueOutOfWorkingRange, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x2D, new DeviceEventInfoV1 { RawCode = "45", RawDescription = "Temperatura sotto a -25° Celsius", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureBelowMinValue, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x2E, new DeviceEventInfoV1 { RawCode = "46", RawDescription = "Temperatura sopra a +55° Celsius", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GasTemperatureAboveMaxValue, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x2F, new DeviceEventInfoV1 { RawCode = "47", RawDescription = "Resincronizzazione dell’orologio", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x30, new DeviceEventInfoV1 { RawCode = "48", RawDescription = "Temperatura base", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x31, new DeviceEventInfoV1 { RawCode = "49", RawDescription = "Pressione base", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x32, new DeviceEventInfoV1 { RawCode = "50", RawDescription = "Pressione di lavoro", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x33, new DeviceEventInfoV1 { RawCode = "51", RawDescription = "Chiusura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x34, new DeviceEventInfoV1 { RawCode = "52", RawDescription = "Apertura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x35, new DeviceEventInfoV1 { RawCode = "53", RawDescription = "Autorizzazione per il funzionamento della valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ReadyToBeOpenedValve, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x36, new DeviceEventInfoV1 { RawCode = "54", RawDescription = "Gas giornaliero", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x37, new DeviceEventInfoV1 { RawCode = "55", RawDescription = "Piano tariffario", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x38, new DeviceEventInfoV1 { RawCode = "56", RawDescription = "Cambio dello stato del misuratore in modalità servizio", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x39, new DeviceEventInfoV1 { RawCode = "57", RawDescription = "Cambio dello stato del misuratore in modalità normale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x3A, new DeviceEventInfoV1 { RawCode = "58", RawDescription = "Errore nella re sincronizzazione dell’orologio", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedClockSynchro, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x3B, new DeviceEventInfoV1 { RawCode = "59", RawDescription = "Errore temperatura base", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x3C, new DeviceEventInfoV1 { RawCode = "60", RawDescription = "Errore pressione base", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x3D, new DeviceEventInfoV1 { RawCode = "61", RawDescription = "Errore pressione di lavoro", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasPressureSensorError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x3E, new DeviceEventInfoV1 { RawCode = "62", RawDescription = "Errore chiusura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.StuckValve, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x3F, new DeviceEventInfoV1 { RawCode = "63", RawDescription = "Errore apertura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.StuckValve, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x40, new DeviceEventInfoV1 { RawCode = "64", RawDescription = "Errore autorizzazione per il funzionamento della valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveInvalidAction, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x41, new DeviceEventInfoV1 { RawCode = "65", RawDescription = "Errore gas giornaliero", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x42, new DeviceEventInfoV1 { RawCode = "66", RawDescription = "Errore piano tariffario", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x43, new DeviceEventInfoV1 { RawCode = "67", RawDescription = "Errore cambio dello stato del misuratore in modalità servizio", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x44, new DeviceEventInfoV1 { RawCode = "68", RawDescription = "Errore cambio dello stato del misuratore in modalità normale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x45, new DeviceEventInfoV1 { RawCode = "69", RawDescription = "Tentativo di accesso del DLMS con una password errata", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.AuthenticationError, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
            Add(0x46, new DeviceEventInfoV1 { RawCode = "70", RawDescription = "Firmware della scheda di comunicazione aggiornato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedFirmware, ResourceKeyPrefix = EventsResourcePrefixes.AEM_GPRS });
        }
    }
}
