using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class METERSIT_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<METERSIT_DeviceEventsInfoMapper> _instance = new Lazy<METERSIT_DeviceEventsInfoMapper>(() => new METERSIT_DeviceEventsInfoMapper());
        public static METERSIT_DeviceEventsInfoMapper Instance => _instance.Value;

        public METERSIT_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x1, new DeviceEventInfoV1 { RawCode = "1", RawDescription = "Battery missing", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.PrimaryPowerSupplyMissing, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x2, new DeviceEventInfoV1 { RawCode = "2", RawDescription = "Battery very low", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x3, new DeviceEventInfoV1 { RawCode = "3", RawDescription = "Log register almost full (90%)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegister90, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x4, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "Generic alarm", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x5, new DeviceEventInfoV1 { RawCode = "5", RawDescription = "Log register full", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterFull, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x6, new DeviceEventInfoV1 { RawCode = "6", RawDescription = "Invalid clock", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x7, new DeviceEventInfoV1 { RawCode = "7", RawDescription = "Volume registers inconsistency", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x8, new DeviceEventInfoV1 { RawCode = "8", RawDescription = "Invalid database", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.CorruptedDB, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x9, new DeviceEventInfoV1 { RawCode = "9", RawDescription = "Valve closing interception", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveTestClosingFailed, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0xA, new DeviceEventInfoV1 { RawCode = "10", RawDescription = "Valve opening interception", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveTestOpeningFailed, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0xB, new DeviceEventInfoV1 { RawCode = "11", RawDescription = "Database creation", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0xC, new DeviceEventInfoV1 { RawCode = "12", RawDescription = "Generic alarm 12", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0xD, new DeviceEventInfoV1 { RawCode = "13", RawDescription = "Billing profile activated", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanActivation, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0xE, new DeviceEventInfoV1 { RawCode = "14", RawDescription = "Generic warning 14", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0xF, new DeviceEventInfoV1 { RawCode = "15", RawDescription = "Generic warning 15", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x10, new DeviceEventInfoV1 { RawCode = "16", RawDescription = "Too different time synchronization", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroTooHigh, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x11, new DeviceEventInfoV1 { RawCode = "17", RawDescription = "Generic warning 15", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x12, new DeviceEventInfoV1 { RawCode = "18", RawDescription = "Reverse flow detected", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasReverseFlow, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x13, new DeviceEventInfoV1 { RawCode = "19", RawDescription = "Overflow (flow above maximum failure)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasFlowAboveMaxPlannedThreshold, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x14, new DeviceEventInfoV1 { RawCode = "20", RawDescription = "Metrological subsystem checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x15, new DeviceEventInfoV1 { RawCode = "21", RawDescription = "Metrological subsystem RTC error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT }); //da mappare
            Add(0x16, new DeviceEventInfoV1 { RawCode = "22", RawDescription = "Valve wrong move", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveInvalidAction, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x17, new DeviceEventInfoV1 { RawCode = "23", RawDescription = "Generic warning 23", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x18, new DeviceEventInfoV1 { RawCode = "24", RawDescription = "Status change", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x19, new DeviceEventInfoV1 { RawCode = "25", RawDescription = "Possible RTC error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT }); //da mappare
            Add(0x1A, new DeviceEventInfoV1 { RawCode = "26", RawDescription = "Unknown valve status", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveStatusUnknown, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x1B, new DeviceEventInfoV1 { RawCode = "27", RawDescription = "Open valve", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x1C, new DeviceEventInfoV1 { RawCode = "28", RawDescription = "Close valve", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x1D, new DeviceEventInfoV1 { RawCode = "29", RawDescription = "Time synchronized", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x1E, new DeviceEventInfoV1 { RawCode = "30", RawDescription = "Image downloaded", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DownloadedFirmware, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x1F, new DeviceEventInfoV1 { RawCode = "31", RawDescription = "Image activated", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwareActivationOK, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x20, new DeviceEventInfoV1 { RawCode = "32", RawDescription = "RF comunication failure", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedCommunicationDriver, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x21, new DeviceEventInfoV1 { RawCode = "33", RawDescription = "Generic warning 33", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x22, new DeviceEventInfoV1 { RawCode = "34", RawDescription = "Generic warning 34", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x23, new DeviceEventInfoV1 { RawCode = "35", RawDescription = "Generic warning 35", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x24, new DeviceEventInfoV1 { RawCode = "36", RawDescription = "Open valve enabled", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ReadyToBeOpenedValve, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x25, new DeviceEventInfoV1 { RawCode = "37", RawDescription = "Temperature out of range", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.OutOfRangeTemperature, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x26, new DeviceEventInfoV1 { RawCode = "38", RawDescription = "Generic warning 38", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x27, new DeviceEventInfoV1 { RawCode = "39", RawDescription = "Battery very low (10%)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryLevelBelow10, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x28, new DeviceEventInfoV1 { RawCode = "40", RawDescription = "Internal Battery Under Stress", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x29, new DeviceEventInfoV1 { RawCode = "41", RawDescription = "External Battery Under Stress", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x2A, new DeviceEventInfoV1 { RawCode = "42", RawDescription = "Billing Period End", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BillingPeriodClosure, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x2B, new DeviceEventInfoV1 { RawCode = "43", RawDescription = "Billing Period change", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x2C, new DeviceEventInfoV1 { RawCode = "44", RawDescription = "Battery change", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryToBeChanged, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x30, new DeviceEventInfoV1 { RawCode = "48", RawDescription = "External Battery Under Stress", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
            Add(0x32, new DeviceEventInfoV1 { RawCode = "50", RawDescription = "New Tarrif Plan Activated", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanActivation, ResourceKeyPrefix = EventsResourcePrefixes.METERSIT });
        }
    }
}
