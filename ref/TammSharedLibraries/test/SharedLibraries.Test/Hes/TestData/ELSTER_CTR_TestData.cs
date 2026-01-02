using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class ELSTER_CTR_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 128, RawCode = "128", RawDescription = "Programmazione fallita o mancata chiusura della stessa", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationProgrammingSessionClosingFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 129, RawCode = "129", RawDescription = "Guasto apparato", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 130, RawCode = "130", RawDescription = "Guasto", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.InternalFailure } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 131, RawCode = "131", RawDescription = "Guasto T", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GasTemperatureSensorError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 132, RawCode = "132", RawDescription = "Apparato da configurare", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ConfigurationFailed } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 133, RawCode = "133", RawDescription = "Apparato funzionante : stato Normale", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 134, RawCode = "134", RawDescription = "Apparato in configurazione", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ChangedStatus } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 251, RawCode = "251", RawDescription = "EK155 Setup Change: A value was written in setup archive", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 252, RawCode = "252", RawDescription = "MX3000 Setup Change: A value was written in setup archive", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 253, RawCode = "253", RawDescription = "EK155 Status Change: A value was written in status archive", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 254, RawCode = "254", RawDescription = "MX3000 Status Change: A value was written in status archive", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
    }
}


