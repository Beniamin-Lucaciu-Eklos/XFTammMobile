using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class METERGATE_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 205, RawCode = "205", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.BatteryToBeChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 206, RawCode = "206", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.BatteryToBeChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 207, RawCode = "207", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 208, RawCode = "208", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 210, RawCode = "210", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 211, RawCode = "211", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic } };
    }
}
