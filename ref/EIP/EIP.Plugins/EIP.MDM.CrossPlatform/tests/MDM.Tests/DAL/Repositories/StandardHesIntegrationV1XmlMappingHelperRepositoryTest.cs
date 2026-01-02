using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class StandardHesIntegrationV1XmlMappingHelperRepositoryTest : MdmParallelTester
    {
        public static IEnumerable<object[]> GetDatForSusbstitution1G2GTest()
        {
            yield return new object[] { "ENEL_1G_GISM", "GISM", false };
            yield return new object[] { "ENEL_1G_GISM", "GIST", false };
            yield return new object[] { "ENEL_1G_GISM", "GISS", false };
            yield return new object[] { "ENEL_1G_GIST", "GISM", false };
            yield return new object[] { "ENEL_1G_GIST", "GIST", false };
            yield return new object[] { "ENEL_1G_GIST", "GISS", false };
            yield return new object[] { "ENEL_1G_GISS", "GISM", false };
            yield return new object[] { "ENEL_1G_GISS", "GIST", false };
            yield return new object[] { "ENEL_1G_GISS", "GISS", false };
            yield return new object[] { string.Empty, "GISM", false };
            yield return new object[] { string.Empty, "GIST", false };
            yield return new object[] { string.Empty, "GISS", false };
            yield return new object[] { null, "GISM", false };
            yield return new object[] { null, "GIST", false };
            yield return new object[] { null, "GISS", false };
            yield return new object[] { "ENEL_1G_GISS", "FAKE", false };
            yield return new object[] { "ENEL_1G_GISS", string.Empty, false };
            yield return new object[] { "ENEL_1G_GISS", null, false };
            yield return new object[] { null, null, false };
            yield return new object[] { "ENEL_2G_GEMIS", "GEMIS", false };
            yield return new object[] { "ENEL_2G_GETIS", "GEMIS", false };
            yield return new object[] { "ENEL_2G_GESIS", "GEMIS", false };
            yield return new object[] { "ENEL_2G_GEMIS", "GETIS", false };
            yield return new object[] { "ENEL_2G_GETIS", "GETIS", false };
            yield return new object[] { "ENEL_2G_GESIS", "GETIS", false };
            yield return new object[] { "ENEL_2G_GEMIS", "GESIS", false };
            yield return new object[] { "ENEL_2G_GETIS", "GESIS", false };
            yield return new object[] { "ENEL_2G_GESIS", "GESIS", false };
            yield return new object[] { string.Empty, string.Empty, false };


            yield return new object[] { "ENEL_1G_GISM", "GEMIS", true };
            yield return new object[] { "ENEL_1G_GIST", "GEMIS", true };
            yield return new object[] { "ENEL_1G_GISS", "GEMIS", true };
            yield return new object[] { "ENEL_1G_GISM", "GETIS", true };
            yield return new object[] { "ENEL_1G_GIST", "GETIS", true };
            yield return new object[] { "ENEL_1G_GISS", "GETIS", true };
            yield return new object[] { "ENEL_1G_GISM", "GESIS", true };
            yield return new object[] { "ENEL_1G_GIST", "GESIS", true };
            yield return new object[] { "ENEL_1G_GISS", "GESIS", true };
            yield return new object[] { "ACTARIS", "GEMIS", true };
            yield return new object[] { "ACTARIS", "GETIS", true };
            yield return new object[] { "ACTARIS", "GESIS", true };
            yield return new object[] { null, "GEMIS", true };
            yield return new object[] { null, "GETIS", true };
            yield return new object[] { null, "GESIS", true };
            yield return new object[] { string.Empty, "GEMIS", true };
            yield return new object[] { string.Empty, "GETIS", true };
            yield return new object[] { string.Empty, "GESIS", true };
        }

        [Theory, MemberData(nameof(GetDatForSusbstitution1G2GTest))]
        public void IsSusbstitution1G2GTest(string removedMeterHesProtocolCode, string installedMeterExpectedCode, bool expectedResult)
        {
            var is1G2GSubstitution = StandardHesIntegrationV1XmlMappingHelper.IsSusbstitution1G2G(removedMeterHesProtocolCode, installedMeterExpectedCode);

            Assert.True(expectedResult == is1G2GSubstitution, $"Failed check: Removed meter Hes Protocol Code {removedMeterHesProtocolCode} - Installed meter (expected code): {installedMeterExpectedCode}, Expected result: {expectedResult})");
        }
    }
}
