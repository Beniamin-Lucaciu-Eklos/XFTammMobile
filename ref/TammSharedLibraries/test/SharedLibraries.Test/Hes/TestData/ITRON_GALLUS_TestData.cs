using System.Collections.Generic;
using System.Linq;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class ITRON_GALLUS_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        List<object[]> List = ITRON_COMPACT_TestData.BuildEventInfoTestData().Concat(BuildSpecificDeviceEventInfoTestData()).ToList();

        //Remove the events that are not present in the ITRON GALLUS device
        List.RemoveAll(x => x[0] is DeviceEventInfoV1ForTest eventInfo &&
                            (eventInfo.Code == 0x103 || // Synchro clock not necessary
                             eventInfo.Code == 0x14A || // Tariff plan activation
                             eventInfo.Code == 0x153 || // Tariff plan programming
                             eventInfo.Code == 0x154 || // Generic error
                             eventInfo.Code == 0x155 || // Updated firmware
                             eventInfo.Code == 0x156)); // Downloaded firmware

        return List;
    }

    private static IEnumerable<object[]> BuildSpecificDeviceEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4, RawCode = "4", RawDescription = "Oscillator failure in comm board", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x102, RawCode = "258", RawDescription = "Time synchronization applied", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x107, RawCode = "263", RawDescription = "Root block restored from mirror", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x116, RawCode = "278", RawDescription = "Unauthorized battery change event", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x117, RawCode = "279", RawDescription = "Battery Disconnection", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x146, RawCode = "326", RawDescription = "Non-MID event log 90%", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegister90 } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x147, RawCode = "327", RawDescription = "Non-MID event log full", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterFull } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x148, RawCode = "328", RawDescription = "Non-MID event log cleared", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.EventsRegisterReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x172, RawCode = "370", RawDescription = "Time synchronization status overflow", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedClockSynchro } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x173, RawCode = "371", RawDescription = "Meter Oscillator failure", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1F9, RawCode = "505", RawDescription = "Non authorized metrological battery disconnection event", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.NotAuthorisedBatteryRemoval } };
    }
}
