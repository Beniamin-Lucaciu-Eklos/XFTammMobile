using System.Collections.Generic;
using System.Linq;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData
{
    internal class DIGICOM_DLMS_UNITS_11_TestData
    {
        public static IEnumerable<object[]> BuildEventInfoTestData()
        {
            return DLMS_UNITS_11_TestData.BuildEventInfoTestData().Concat(BuildSpecificDeviceEventInfoTestData());
        }

        private static IEnumerable<object[]> BuildSpecificDeviceEventInfoTestData()
        {
            yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xCD, RawCode = "205", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.DeviceReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 } };
            yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xCE, RawCode = "206", RawDescription = "Apertura finestra cambio batteria", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 } };
            yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xCF, RawCode = "207", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 } };
            yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xD0, RawCode = "208", RawDescription = "Apertura finestra GSM", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 } };
            yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xD2, RawCode = "210", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 } };
            yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xD3, RawCode = "211", RawDescription = "Apertura finestra I/M", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.EventsRegisterReset, ResourceKeyPrefix = EventsResourcePrefixes.DIGICOM_DLMS_UNITS_11 } };
        }
    }
}
