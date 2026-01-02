using System.Collections.Generic;
using System.Linq;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class FIORENTINI_DLMS_UNITS_12_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        return DLMS_UNITS_12_TestData.BuildEventInfoTestData().Concat(BuildSpecificDeviceEventInfoTestData());
    }

    private static IEnumerable<object[]> BuildSpecificDeviceEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 200, RawCode = "200", RawDescription = "Apertura valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 201, RawCode = "201", RawDescription = "Chiusura valvola da scheduler", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 202, RawCode = "202", RawDescription = "Chiusura valvola per tamper", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveClosureMaxTamperingAttempts } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 203, RawCode = "203", RawDescription = "Chiusura valvola da comando", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 204, RawCode = "204", RawDescription = "Chiusura valvola timeout cambio batteria", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveClosedDueToBatteryRemoval } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 205, RawCode = "205", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.BatteryToBeChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 206, RawCode = "206", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.BatteryToBeChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 207, RawCode = "207", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 208, RawCode = "208", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 210, RawCode = "210", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 211, RawCode = "211", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.Generic } };
    }
}
