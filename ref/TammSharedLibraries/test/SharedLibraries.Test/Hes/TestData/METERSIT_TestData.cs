using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class METERSIT_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 1, RawCode = "1", RawDescription = "Battery missing", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.PrimaryPowerSupplyMissing } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 2, RawCode = "2", RawDescription = "Battery very low", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 3, RawCode = "3", RawDescription = "Log register almost full (90%)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegister90 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 4, RawCode = "4", RawDescription = "Generic alarm", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 5, RawCode = "5", RawDescription = "Log register full", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterFull } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 6, RawCode = "6", RawDescription = "Invalid clock", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 7, RawCode = "7", RawDescription = "Volume registers inconsistency", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 8, RawCode = "8", RawDescription = "Invalid database", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.CorruptedDB } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 9, RawCode = "9", RawDescription = "Valve closing interception", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveTestClosingFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 10, RawCode = "10", RawDescription = "Valve opening interception", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveTestOpeningFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 11, RawCode = "11", RawDescription = "Database creation", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 12, RawCode = "12", RawDescription = "Generic alarm 12", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 13, RawCode = "13", RawDescription = "Billing profile activated", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanActivation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 14, RawCode = "14", RawDescription = "Generic warning 14", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 15, RawCode = "15", RawDescription = "Generic warning 15", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 16, RawCode = "16", RawDescription = "Too different time synchronization", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroTooHigh } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 17, RawCode = "17", RawDescription = "Generic warning 15", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 18, RawCode = "18", RawDescription = "Reverse flow detected", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasReverseFlow } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 19, RawCode = "19", RawDescription = "Overflow (flow above maximum failure)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasFlowAboveMaxPlannedThreshold } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 20, RawCode = "20", RawDescription = "Metrological subsystem checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 21, RawCode = "21", RawDescription = "Metrological subsystem RTC error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 22, RawCode = "22", RawDescription = "Valve wrong move", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveInvalidAction } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 23, RawCode = "23", RawDescription = "Generic warning 23", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 24, RawCode = "24", RawDescription = "Status change", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 25, RawCode = "25", RawDescription = "Possible RTC error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 26, RawCode = "26", RawDescription = "Unknown valve status", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveStatusUnknown } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 27, RawCode = "27", RawDescription = "Open valve", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 28, RawCode = "28", RawDescription = "Close valve", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 29, RawCode = "29", RawDescription = "Time synchronized", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 30, RawCode = "30", RawDescription = "Image downloaded", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DownloadedFirmware } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 31, RawCode = "31", RawDescription = "Image activated", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwareActivationOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 32, RawCode = "32", RawDescription = "RF comunication failure", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedCommunicationDriver } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 33, RawCode = "33", RawDescription = "Generic warning 33", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 34, RawCode = "34", RawDescription = "Generic warning 34", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 35, RawCode = "35", RawDescription = "Generic warning 35", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 36, RawCode = "36", RawDescription = "Open valve enabled", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ReadyToBeOpenedValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 37, RawCode = "37", RawDescription = "Temperature out of range", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.OutOfRangeTemperature } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 38, RawCode = "38", RawDescription = "Generic warning 38", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 39, RawCode = "39", RawDescription = "Battery very low (10%)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryLevelBelow10 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 40, RawCode = "40", RawDescription = "Internal Battery Under Stress", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 41, RawCode = "41", RawDescription = "External Battery Under Stress", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 42, RawCode = "42", RawDescription = "Billing Period End", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BillingPeriodClosure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 43, RawCode = "43", RawDescription = "Billing Period change", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 44, RawCode = "44", RawDescription = "Battery change", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryToBeChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 48, RawCode = "48", RawDescription = "External Battery Under Stress", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryBelowCriticalLevel } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 50, RawCode = "50", RawDescription = "New Tarrif Plan Activated", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.TariffPlanActivation } };
    }
}