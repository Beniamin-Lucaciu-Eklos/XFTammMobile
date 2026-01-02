using System.Collections.Generic;
using System.Linq;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class ELSTER_THEMIS_UNO_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        IEnumerable<object[]> Enum = DLMS_UNITS_11_TestData.BuildEventInfoTestData();

        //delete elements with code 30 and 31
        Enum = Enum.Where(e => !(e[0] is DeviceEventInfoV1ForTest info && (info.Code == 30 || info.Code == 31)));
        return Enum.Concat(BuildSpecificDeviceEventInfoTestData());
    }

    public static IEnumerable<object[]> BuildSpecificDeviceEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 30, RawCode = "30", RawDescription = "Valvola chiusa su comando", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClosedValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 31, RawCode = "31", RawDescription = "Valvola aperta", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 192, RawCode = "192", RawDescription = "Errore posizione valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.StuckValve } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 193, RawCode = "193", RawDescription = "Valvola abilitata all'apertura", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveOpening } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 194, RawCode = "194", RawDescription = "Modifica del bit 8 del PGV della configurazione valvola", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ValveConfigurationChanged } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 195, RawCode = "195", RawDescription = "Fallimento Miser Mode", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
    }
}