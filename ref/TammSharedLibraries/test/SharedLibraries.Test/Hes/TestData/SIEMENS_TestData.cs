using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class SIEMENS_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0001, RawCode = "1", RawDescription = "A fatal device error exists (legally relevant error)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0002, RawCode = "2", RawDescription = "Power reserve of the device clock is exhausted", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.BatteryLevelBelow10 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0004, RawCode = "4", RawDescription = "Disturbed reading", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0008, RawCode = "8", RawDescription = "Season change has occurred (summer time to winter time and vice versa)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0010, RawCode = "10", RawDescription = "Reset contatori consumi (Fine periodo di fatturazione)", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.UpdatedBillingPeriod } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0020, RawCode = "20", RawDescription = "Device clock was set", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0040, RawCode = "40", RawDescription = "Power UP", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0080, RawCode = "80", RawDescription = "Power DOWN", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0100, RawCode = "100", RawDescription = "A variable was altered by setting", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedParameters } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0200, RawCode = "200", RawDescription = "There is (at least) an unacceptable operating conditions", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0400, RawCode = "400", RawDescription = "Recognized end of impermissible operating conditions", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0800, RawCode = "800", RawDescription = "At least one invalid external control exists", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1000, RawCode = "1000", RawDescription = "Recognized end of impermissible external controls", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2000, RawCode = "2000", RawDescription = "Logbook has been completely erased", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4000, RawCode = "4000", RawDescription = "Load profile memory has been completely erased", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8000, RawCode = "8000", RawDescription = "Save before clock adjust", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
    }
}

