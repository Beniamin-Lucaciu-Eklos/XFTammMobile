using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Helpers
{
    [Collection(NonParallelCollection)]
    public class CommandContentHelperTest : MdmNonParallelTester
    {
        [Fact]
        public void GetDefaultCompanyCodeTest()
        {
            DefaultWorkOrderCommandSettingsV1 settings = null;

            MdmCommandCode.KnownCommandCodes.ForEach(x =>
            {
                AssertTrue(x.GetDefaultCompanyCode(settings).IsNullOrEmpty(), $"{x} Check failed with null settings");
            });

            settings = new DefaultWorkOrderCommandSettingsV1
            {
                EnabledCategoriesForCompanyCode = Enum.GetValues(typeof(MdmCommandCategory)).Cast<MdmCommandCategory>().ToList(),
                CompanyCode = null,
            };

            MdmCommandCode.KnownCommandCodes.ForEach(x =>
            {
                AssertTrue(x.GetDefaultCompanyCode(settings).IsNullOrEmpty(), $"{x} Check failed with null CompanyCode");
            });

            settings = new DefaultWorkOrderCommandSettingsV1
            {
                EnabledCategoriesForCompanyCode = Enum.GetValues(typeof(MdmCommandCategory)).Cast<MdmCommandCategory>().ToList(),
                CompanyCode = "CompanyCode",
            };

            MdmCommandCode.KnownCommandCodes.ForEach(x =>
            {
                string defaultValue = x.GetDefaultCompanyCode(settings);
                AssertTrue(settings.CompanyCode == defaultValue, $"{x} Check failed. Expected: {settings.CompanyCode} - Default: {defaultValue}");
            });

            settings = new DefaultWorkOrderCommandSettingsV1
            {
                EnabledCategoriesForCompanyCode = null,
                CompanyCode = "CompanyCode",
            };

            MdmCommandCode.KnownCommandCodes.ForEach(x =>
            {
                string defaultValue = x.GetDefaultCompanyCode(settings);
                AssertTrue(defaultValue.IsNullOrEmpty(), $"{x} Check failed. Expected null - Default: {defaultValue}");
            });

            settings = new DefaultWorkOrderCommandSettingsV1
            {
                EnabledCategoriesForCompanyCode = new List<MdmCommandCategory>() { MdmCommandCategory.DataReading },
                CompanyCode = "CompanyCode",
            };

            MdmCommandCode.KnownCommandCodes.ForEach(x =>
            {
                var cmdSettings = x.GetCommandCodeSettings();
                string defaultValue = x.GetDefaultCompanyCode(settings);
                if (settings.EnabledCategoriesForCompanyCode.Contains(cmdSettings.Category))
                {
                    AssertTrue(settings.CompanyCode == defaultValue, $"{x} Check failed. Expected: {settings.CompanyCode} - Default: {defaultValue}");
                }
                else
                    AssertTrue(defaultValue.IsNullOrEmpty(), $"{x} Check failed. Expected null - Default: {defaultValue}");
            });
        }

        public static IEnumerable<object[]> BuildValidateOutboundCallingSlotsConfigurationCommandContentTestData()
        {
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1(), MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 0 }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 0, EndTime = 1 }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 0, EndTime = 1, AttemptCallWindow = 1, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 0, EndTime = 1, InterruptWindow = 1, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 0, EndTime = 0, AttemptCallWindow = 1, InterruptWindow = 1, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 2, EndTime = 2, AttemptCallWindow = 1, InterruptWindow = 1, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 2, EndTime = 1, AttemptCallWindow = 1, InterruptWindow = 1, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 24, EndTime = 25, AttemptCallWindow = 1, InterruptWindow = 1, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 23, EndTime = 25, AttemptCallWindow = 1, InterruptWindow = 1, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false };

            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 0, EndTime = 24, AttemptCallWindow = 1, InterruptWindow = 1, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 23, EndTime = 24, AttemptCallWindow = 1, InterruptWindow = 1, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true };
            yield return new object[] { new OutboundCallingSlotsConfigurationElectricCommandContentV1() { StartTime = 5, EndTime = 7, AttemptCallWindow = 1, InterruptWindow = 0, }, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true };
        }

        [Theory, MemberData(nameof(BuildValidateOutboundCallingSlotsConfigurationCommandContentTestData))]
        public void ValidateOutboundCallingSlotsConfigurationCommandContentTest(IOutboundCallingSlotsConfigurationElectricCommandContentV1 content, MdmServiceKind service, MdmHesPluginKind? hesPlugin, bool isValid)
        {
            string condition = isValid ? "OK" : "KO";
            string errorMessage = $"Expected {condition} with Content {content.SerializeAsJson(TestContext)} and Service {service} and Hes {hesPlugin}";
            bool check = false;
            try
            {
                CommandContentV1Helper.ValidateContent(MdmCommandCode.OutboundCallingSlotsConfiguration, MdmServiceKind.Electric, content, MdmHesPluginKind.Terranova, TestContext);
                check = true;
            }
            catch (Exception ex)
            {
                _ = ex;
            }

            AssertTrue(check == isValid, errorMessage);
        }
    }
}
