using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class LANDISGYR_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x02, RawCode = "2", RawDescription = "All energy registers cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03, RawCode = "3", RawDescription = "Stored values and/or load profile cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x04, RawCode = "4", RawDescription = "Event log profile cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x05, RawCode = "5", RawDescription = "Battery voltage low", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.BatteryLevelBelow10 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x07, RawCode = "7", RawDescription = "Battery ok", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.BatteryLevelBelow10 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x08, RawCode = "8", RawDescription = "Billing period reset", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x09, RawCode = "9", RawDescription = "Daylight saving time enabled or disabled", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0A, RawCode = "A", RawDescription = "Clock adjusted (old time/date)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0B, RawCode = "B", RawDescription = "Clock adjusted (new time/date)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0C, RawCode = "C", RawDescription = "Status of control input changed to OFF", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0D, RawCode = "D", RawDescription = "Status of control input changed to ON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x11, RawCode = "11", RawDescription = "Undervoltage L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x12, RawCode = "12", RawDescription = "Undervoltage L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x13, RawCode = "13", RawDescription = "Undervoltage L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x14, RawCode = "14", RawDescription = "Overvoltage L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x15, RawCode = "15", RawDescription = "Overvoltage L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x16, RawCode = "16", RawDescription = "Overvoltage L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x17, RawCode = "17", RawDescription = "Power down", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x18, RawCode = "18", RawDescription = "Power up", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x19, RawCode = "19", RawDescription = "Overcurrent L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1A, RawCode = "1A", RawDescription = "Overcurrent L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1B, RawCode = "1B", RawDescription = "Overcurrent L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1C, RawCode = "1C", RawDescription = "Overcurrent neutral", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1F, RawCode = "1F", RawDescription = "Power factor monitor 1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x20, RawCode = "20", RawDescription = "Power factor monitor 2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x21, RawCode = "21", RawDescription = "Demand monitor 1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x22, RawCode = "22", RawDescription = "Demand monitor 2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x23, RawCode = "23", RawDescription = "Demand monitor 3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x24, RawCode = "24", RawDescription = "Demand monitor 4", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x25, RawCode = "25", RawDescription = "Demand monitor 5", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x26, RawCode = "26", RawDescription = "Demand monitor 6", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x27, RawCode = "27", RawDescription = "Demand monitor 7", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x28, RawCode = "28", RawDescription = "Demand monitor 8", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2D, RawCode = "2D", RawDescription = "Error register cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DiagnosticRegisterReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x31, RawCode = "31", RawDescription = "Missing voltage L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x32, RawCode = "32", RawDescription = "Missing voltage L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x33, RawCode = "33", RawDescription = "Missing voltage L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x37, RawCode = "37", RawDescription = "Current without voltage L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x38, RawCode = "38", RawDescription = "Current without voltage L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x39, RawCode = "39", RawDescription = "Current without voltage L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x3B, RawCode = "3B", RawDescription = "All registers and profiles cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x42, RawCode = "42", RawDescription = "Invalid clock", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4A, RawCode = "4A", RawDescription = "Backup memory access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MemoryError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4B, RawCode = "4B", RawDescription = "Measuring system access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4C, RawCode = "4C", RawDescription = "Time device access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4D, RawCode = "4D", RawDescription = "Load profile memory access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4F, RawCode = "4F", RawDescription = "Communication unit access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.RemoteCommunicationModuleError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x50, RawCode = "50", RawDescription = "Display board access error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x51, RawCode = "51", RawDescription = "Program checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x52, RawCode = "52", RawDescription = "Backup data checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x53, RawCode = "53", RawDescription = "Parameter checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x54, RawCode = "54", RawDescription = "Load profile checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x55, RawCode = "55", RawDescription = "Stored values checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x56, RawCode = "56", RawDescription = "Event log checksum error", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x59, RawCode = "59", RawDescription = "Invalid power down", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x5D, RawCode = "5D", RawDescription = "Expired watchdog", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x5E, RawCode = "5E", RawDescription = "Communication locked", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x60, RawCode = "60", RawDescription = "Wrong extension board identification", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x68, RawCode = "68", RawDescription = "Count registers cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x6A, RawCode = "6A", RawDescription = "Alert occurred", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x7C, RawCode = "7C", RawDescription = "Compensation values changed", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x80, RawCode = "80", RawDescription = "Energy total and rate register cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x86, RawCode = "86", RawDescription = "DC Field detected ON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xBC, RawCode = "BC", RawDescription = "DC Field detected OFF", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
    }
}