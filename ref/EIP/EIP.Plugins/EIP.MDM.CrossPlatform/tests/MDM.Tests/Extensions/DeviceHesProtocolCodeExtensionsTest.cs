using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Extensions
{
    public class DeviceHesProtocolCodeExtensionsTest : MdmParallelTester
    {
        public static IEnumerable<object[]> BuildMapCodeToDescriptionTestData()
        {
            yield return new object[] { "UnknownProtocolCode", "UnknownProtocolCode" };
            yield return new object[] { null, null };
            yield return new object[] { DeviceHesProtocolCode.ACTARIS, "ACTARIS" };
            yield return new object[] { DeviceHesProtocolCode.CEWE, "CEWE" };
            yield return new object[] { DeviceHesProtocolCode.DPEE, "DPEE IEC62056" };
            yield return new object[] { DeviceHesProtocolCode.ELSTER_A1700, "ELSTER A1700" };
            yield return new object[] { DeviceHesProtocolCode.EMH, "EMH" };
            yield return new object[] { DeviceHesProtocolCode.ISKRA_DLMS, "ISKRA DLMS" };
            yield return new object[] { DeviceHesProtocolCode.ISKRA_IEC62056, "ISKRA IEC62056" };
            yield return new object[] { DeviceHesProtocolCode.LANDISGYR, "LANDISGYR DLMS" };
            yield return new object[] { DeviceHesProtocolCode.PAFAL, "PAFAL IEC62056" };
            yield return new object[] { DeviceHesProtocolCode.SIEMENS, "SIEMENS IEC62056" };
            yield return new object[] { DeviceHesProtocolCode.LANDISGYR_IEC62056, "LANDISGYR IEC62056" };
            yield return new object[] { DeviceHesProtocolCode.EMH_DLMS, "EMH DLMS" };
            yield return new object[] { DeviceHesProtocolCode.EMH_MODE_E_DLMS, "EMH Mode E DLMS" };
            yield return new object[] { DeviceHesProtocolCode.CHINT, "CHINT" };
            yield return new object[] { DeviceHesProtocolCode.LEVERTECH, "LEVERTECH" };
            yield return new object[] { DeviceHesProtocolCode.ISKRA_DLMS_HDLC, "ISKRA_DLMS_HDLC" };
        }

        [Theory, MemberData(nameof(BuildMapCodeToDescriptionTestData))]
        public void MapCodeToDescription(string code, string description)
        {
            var hesProtocol = code.ToDeviceHesProtocolV1();

            AssertTrue(hesProtocol != null, $"Returned null item");
            AssertTrue(hesProtocol.Code == code, $"Expected {code} returned {hesProtocol.Code}");
            AssertTrue(hesProtocol.Description == description, $"Expected {description} returned {hesProtocol.Description}");
        }
    }
}
