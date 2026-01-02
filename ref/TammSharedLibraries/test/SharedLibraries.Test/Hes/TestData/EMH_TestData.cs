using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class EMH_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0001, RawCode = "1", RawDescription = "There is a critical meter error (certification relevant error)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0002, RawCode = "2", RawDescription = "Running reserve of the meter clock is exhausted", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryLevelBelow10 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0004, RawCode = "4", RawDescription = "Measured value interfered", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0008, RawCode = "8", RawDescription = "Season change has taken place (summer time after winter time or vice versa)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0010, RawCode = "10", RawDescription = "Reset / Cumulation was carried out", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0020, RawCode = "20", RawDescription = "Meter clock was set, The status word was logged before execution of the last setting of the time setting", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0040, RawCode = "40", RawDescription = "Voltage return (1-phase) recognized after 3 phase voltage failure", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0080, RawCode = "80", RawDescription = "Voltage failure (3-phase) recognized", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0100, RawCode = "100", RawDescription = "A variable was changed by setting", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedParameters } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0200, RawCode = "200", RawDescription = "There is at least one illegal operating condition", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0400, RawCode = "400", RawDescription = "Reserved for future extensions (always 0)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0800, RawCode = "800", RawDescription = "There is at least one illegal external activation", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1000, RawCode = "1000", RawDescription = "Reserved for future extensions (always 0)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2000, RawCode = "2000", RawDescription = "Log book was completely deleted", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4000, RawCode = "4000", RawDescription = "Load profile memory was completely deleted", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8000, RawCode = "8000", RawDescription = "The status word was logged before execution of the last setting of the time setting", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
    }
}