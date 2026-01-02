using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class CEWE_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0001, RawCode = "1", RawDescription = "Single phase reverse energy direction", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.WrongPhaseSequence } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0002, RawCode = "2", RawDescription = "Time set", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0003, RawCode = "3", RawDescription = "Registers cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0004, RawCode = "4", RawDescription = "Logger has been reset", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0005, RawCode = "5", RawDescription = "Supply lost", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0006, RawCode = "6", RawDescription = "Historical registers cleared (all billing periods cleared)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ResetHistoricalData } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0007, RawCode = "7", RawDescription = "Historical period finished and MD-registers reset (Billing period reset)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ResetHistoricalData } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0008, RawCode = "8", RawDescription = "All MD-registers cleared due to configuration changed", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0009, RawCode = "9", RawDescription = "Logger cleared due to configuration changed", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x000E, RawCode = "E", RawDescription = "Voltage interruption", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x000F, RawCode = "F", RawDescription = "Voltage sag", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0010, RawCode = "10", RawDescription = "Voltage swell", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0011, RawCode = "11", RawDescription = "Voltage below limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0012, RawCode = "12", RawDescription = "Voltage exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0013, RawCode = "13", RawDescription = "Power factor below limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0014, RawCode = "14", RawDescription = "Voltage unbalance", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0015, RawCode = "15", RawDescription = "Current unbalance", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0016, RawCode = "16", RawDescription = "Active power below limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0017, RawCode = "17", RawDescription = "Active power exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageVariation } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0018, RawCode = "18", RawDescription = "Voltage THD exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0019, RawCode = "19", RawDescription = "Current THD exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x001A, RawCode = "1A", RawDescription = "Single harmonic on voltage exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x001B, RawCode = "1B", RawDescription = "Single harmonic on current exceeding limit", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x001C, RawCode = "1C", RawDescription = "Digital input pulse length too long", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x001D, RawCode = "1D", RawDescription = "Digital input pulse length too short", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x001E, RawCode = "1E", RawDescription = "Voltage phase failure", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x002A, RawCode = "2A", RawDescription = "Meter configuration altered", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationChange } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x002B, RawCode = "2B", RawDescription = "Meter calibration altered", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationChange } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x002C, RawCode = "2C", RawDescription = "Meter initialised", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x002D, RawCode = "2D", RawDescription = "Reverse running", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.WrongPhaseSequence } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x002E, RawCode = "2E", RawDescription = "Meter firmware upgrade", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FirmwaresUpdatingStart } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x002F, RawCode = "2F", RawDescription = "Time to change battery", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryToBeChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03E8, RawCode = "3E8", RawDescription = "Energy registers corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03E9, RawCode = "3E9", RawDescription = "Communication module config.corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03EA, RawCode = "3EA", RawDescription = "I/O module config. corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03EB, RawCode = "3EB", RawDescription = "Measuring module config. corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03EC, RawCode = "3EC", RawDescription = "Measuring module initialisation corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03ED, RawCode = "3ED", RawDescription = "Measuring module calibration corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03EE, RawCode = "3EE", RawDescription = "Main module config. corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03EF, RawCode = "3EF", RawDescription = "Historical period corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03F0, RawCode = "3F0", RawDescription = "MD-register corrupt", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x03F1, RawCode = "3F1", RawDescription = "Measuring module faulty", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
    }
}
