using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class PAFAL_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0001, RawCode = "1", RawDescription = "Mancanza fase 1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0002, RawCode = "2", RawDescription = "Mancanza fase 2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0004, RawCode = "4", RawDescription = "Mancanza fase 3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0008, RawCode = "8", RawDescription = "Manipolazione coprimorsetto", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0010, RawCode = "10", RawDescription = "Tensione superiore alla soglia in L1", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0020, RawCode = "20", RawDescription = "Tensione superiore alla soglia in L2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0040, RawCode = "40", RawDescription = "Tensione superiore alla soglia in L3", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0080, RawCode = "80", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0100, RawCode = "100", RawDescription = "Accesso di lettura non permesso", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0200, RawCode = "200", RawDescription = "Accesso di scrittura non permesso", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0400, RawCode = "400", RawDescription = "Interruzione consumi", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ErrorOfMeasurementAlgorithm } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0800, RawCode = "800", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1000, RawCode = "1000", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2000, RawCode = "2000", RawDescription = "Log book cancellato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4000, RawCode = "4000", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8000, RawCode = "8000", RawDescription = "Unknown", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
    }
}