using SharedDataStore;
using System.Collections.Generic;
using Terranova.Tamm.Abstractions.Helpers;
using Xunit;

namespace Terranova.Tamm.SharedLibraries.Test.Abstractions
{
    public class DeviceHesProtocolCodeHelperTester : TslTester
    {
        public static IEnumerable<object[]> BuildMapToRemoteReadingIdTestData()
        {
            yield return new object[] { "XXX", null, null, null, "XXX" };
            yield return new object[] { "XXX", "UNKNOWNHPC", null, null, "XXX" };

            yield return new object[] { "76004136", Costruttore.ACTARIS, null, null, "76004136" };
            yield return new object[] { "96100246", Costruttore.ACTARIS, null, "SL7000", "SLB761MA96100246" };
            yield return new object[] { "96100246", Costruttore.ACTARIS, null, "ACE6000", "ACE661MA96100246" };

            yield return new object[] { "1595303", Costruttore.CEWE, null, null, "1595303" };
            yield return new object[] { "CW009854", Costruttore.CEWE, null, null, "CW009854" };
            yield return new object[] { "1608003", Costruttore.CEWE, null, null, "1608003" };

            yield return new object[] { "12050023", Costruttore.DPEE, null, null, "12050023" };

            yield return new object[] { "46005945", Costruttore.ELSTER_A1700, null, null, "46005945" };

            yield return new object[] { "04775627", Costruttore.EMH, null, null, "04775627" };

            yield return new object[] { "68797689", Costruttore.ISKRA_DLMS, null, null, "68797689" };

            yield return new object[] { "75001539", Costruttore.ISKRA_DLMS_HDLC, null, null, "75001539" };

            yield return new object[] { "75001539", Costruttore.ISKRA_IEC62056, null, null, "75001539" };

            yield return new object[] { "56114971", Costruttore.LANDISGYR, null, null, "LGZ56114971" };
            yield return new object[] { "LGZ84705377", Costruttore.LANDISGYR, null, null, "LGZ84705377" };

            yield return new object[] { "56112896", Costruttore.LANDISGYR_IEC62056, null, null, "56112896" };

            yield return new object[] { "54003242", Costruttore.SIEMENS, null, null, "54003242" };
        }

        [Theory, MemberData(nameof(BuildMapToRemoteReadingIdTestData))]
        public void MapToRemoteReadingIdTest(string deviceSerialNumber, string hesProtocolCode, string brand, string model, string expectedRemoteReadingId)
        {
            string remoteReadingId = DeviceHesProtocolCodeHelper.TryComputeRemoteReadingIdFromDeviceInfo(deviceSerialNumber, hesProtocolCode, brand, model);
            Assert.True(remoteReadingId == expectedRemoteReadingId, $"Hes protocol code {hesProtocolCode} - Serial number {deviceSerialNumber} - Mapped Remote reading id {remoteReadingId} - Expected Remote reading id {expectedRemoteReadingId}");
        }
    }
}
