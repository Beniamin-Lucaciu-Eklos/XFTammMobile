using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class ELSTER_A1700_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x693010, RawCode = "693", RawDescription = "Start Phase fail on phase A", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x693020, RawCode = "693", RawDescription = "Start Phase fail on phase B", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x693030, RawCode = "693", RawDescription = "Start Phase fail on phase C", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x693011, RawCode = "693", RawDescription = "End Phase fail on phase A", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x693021, RawCode = "693", RawDescription = "End Phase fail on phase B", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x693031, RawCode = "693", RawDescription = "End Phase fail on phase C", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.VoltageRecovery } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x701000, RawCode = "701", RawDescription = "Power fail", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x701001, RawCode = "701", RawDescription = "Power fail", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x694000, RawCode = "694", RawDescription = "Power fail", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x694001, RawCode = "694", RawDescription = "Power fail", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x695000, RawCode = "695", RawDescription = "Reverse run", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.WrongPhaseSequence } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x695001, RawCode = "695", RawDescription = "Reverse run", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.WrongPhaseSequence } };
    }
}

