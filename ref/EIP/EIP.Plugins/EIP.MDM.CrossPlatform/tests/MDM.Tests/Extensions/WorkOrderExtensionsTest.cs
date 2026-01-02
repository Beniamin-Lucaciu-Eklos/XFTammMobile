using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Extensions
{
    public class WorkOrderExtensionsTest : MdmParallelTester
    {
        public static IEnumerable<object[]> BuildWorkOrderSettingsTestData()
        {
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.AccountTransfer, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM, MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, new MdmServiceKind[] { MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmWorkOrderCode.DataReading, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaReadings } };
            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.Installation, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.Removal, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.Shifting, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.Substitution, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce, MdmWorkOrderSoftwareCode.HesGeneric } };
            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmWorkOrderCode.HesUpdate, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmWorkOrderCode.EmergencyInstallation, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce, MdmWorkOrderSoftwareCode.HesGeneric } };
            yield return new object[] { MdmWorkOrderCode.EmergencyRemoval, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce, MdmWorkOrderSoftwareCode.HesGeneric } };
        }

        [Theory, MemberData(nameof(BuildWorkOrderSettingsTestData))]
        public void WorkOrderSettingsTest(string code, IEnumerable<MdmServiceKind> expectedServices, IEnumerable<MdmHesPluginKind> expectedHesPlugins, IEnumerable<string> expectedErpCodes)
        {
            var config = WorkOrderExtensions.GetWorkOrderCodeSettings(code);

            Assert.True(config.Services.Count() == expectedServices.Count(), $"{code} - Expected services Count check Failed");
            foreach (var service in expectedServices)
            {
                string failedMessage = $"{code} - Expected service {service} Check Failed";
                Assert.True(config.Services.Contains(service), failedMessage);
                Assert.True(code.IsSupportedServiceForWorkOrder(service), failedMessage);
            }

            Assert.True(config.HesPlugins.Count() == expectedHesPlugins.Count(), $"{code} - Expected hes plugins Count check Failed");
            foreach (var hesPlugin in expectedHesPlugins)
            {
                string failedMessage = $"{code} - Expected hes plugin {hesPlugin} Check Failed";
                Assert.True(config.HesPlugins.Contains(hesPlugin), failedMessage);
                Assert.True(code.IsSupportedHesPluginForWorkOrder(hesPlugin), failedMessage);
            }

            Assert.True(config.Erps.Count() == expectedErpCodes.Count(), $"{code} - Expected erp codes Count check Failed");
            foreach (var erpCode in expectedErpCodes)
            {
                string failedMessage = $"{code} - Expected erp code {erpCode} Check Failed";
                Assert.True(config.Erps.Contains(erpCode), failedMessage);
                Assert.True(code.IsSupportedErpCodeForWorkOrder(erpCode), failedMessage);
            }
        }

        public static IEnumerable<object[]> BuildIsSupportedWorkOrderCodeTestData()
        {
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, true };
            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, true };
            yield return new object[] { MdmWorkOrderCode.AccountTransfer, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, true };
            yield return new object[] { MdmWorkOrderCode.DataReading, true };
            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, true };
            yield return new object[] { MdmWorkOrderCode.Installation, true };
            yield return new object[] { MdmWorkOrderCode.Removal, true };
            yield return new object[] { MdmWorkOrderCode.Shifting, true };
            yield return new object[] { MdmWorkOrderCode.Substitution, true };
            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, true };
            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, true };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, true };
            yield return new object[] { MdmWorkOrderCode.HesUpdate, true };
            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, true };
            yield return new object[] { "NotSupportedWorkOrder", false };
        }

        [Theory, MemberData(nameof(BuildIsSupportedWorkOrderCodeTestData))]
        public void IsSupportedWorkOrderCodeTest(string code, bool isSupported)
        {
            Assert.True(code.IsSupportedWorkOrderCode() == isSupported, $"{code} Check Failed. Expected: {isSupported}");
        }

        [Fact]
        public void GetWorkOrderCodeSettingsTest()
        {
            var settings = MdmWorkOrderCode.OutboundCallingSlotsConfiguration.GetWorkOrderCodeSettings();
            AssertTrue(settings != null && settings.Services.Count > 0 && settings.Erps.Count > 0 && settings.HesPlugins.Count > 0);

            settings = "NotSupportedWorkOrder".GetWorkOrderCodeSettings();
            AssertTrue(settings == null);
        }

        [Fact]
        public void GetSupportedHesPluginTest()
        {
            var plugins = MdmWorkOrderCode.OutboundCallingSlotsConfiguration.GetSupportedHesPluginsForWorkOrder();
            AssertTrue(plugins != null && plugins.Count() == 1 && plugins.First() == MdmHesPluginKind.Terranova);

            plugins = "NotSupportedWorkOrder".GetSupportedHesPluginsForWorkOrder();
            AssertTrue(plugins == null);
        }

        public static IEnumerable<object[]> BuildIsSupportedHesPluginTestData()
        {
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.AccountTransfer, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.AccountTransfer, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmWorkOrderCode.DataReading, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.DataReading, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.Installation, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.Installation, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.Removal, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.Removal, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.Shifting, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.Shifting, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.HesUpdate, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmWorkOrderCode.HesUpdate, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, MdmHesPluginKind.Terranova, true };

            yield return new object[] { "NotSupportedWorkOrder", MdmHesPluginKind.Terranova, false };
        }

        [Theory, MemberData(nameof(BuildIsSupportedHesPluginTestData))]
        public void IsSupportedHesPluginTest(string code, MdmHesPluginKind hesPlugin, bool isSupported)
        {
            Assert.True(code.IsSupportedHesPluginForWorkOrder(hesPlugin) == isSupported, $"{code} with Hes plugin {hesPlugin} Check Failed. Expected: {isSupported}");
        }

        [Fact]
        public void GetSupportedErpCodeTest()
        {
            var erps = MdmWorkOrderCode.OutboundCallingSlotsConfiguration.GetSupportedErpCodesForWorkOrder();
            AssertTrue(erps != null && erps.Count() == 1 && erps.First() == MdmErpCode.Tamm);

            erps = "NotSupportedWorkOrder".GetSupportedErpCodesForWorkOrder();
            AssertTrue(erps == null);
        }

        public static IEnumerable<object[]> BuildIsSupportedErpCodeTestData()
        {
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.AccountTransfer, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.AccountTransfer, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.AccountTransfer, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, MdmErpCode.TerranovaWorkForce, false };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.DataReading, MdmErpCode.TerranovaWorkForce, false };
            yield return new object[] { MdmWorkOrderCode.DataReading, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.DataReading, MdmErpCode.TerranovaReadings, true };

            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.Installation, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.Installation, MdmErpCode.Tamm, false };
            yield return new object[] { MdmWorkOrderCode.Installation, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.Removal, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.Removal, MdmErpCode.Tamm, false };
            yield return new object[] { MdmWorkOrderCode.Removal, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.Shifting, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.Shifting, MdmErpCode.Tamm, false };
            yield return new object[] { MdmWorkOrderCode.Shifting, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.Substitution, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmErpCode.Tamm, false };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, MdmErpCode.Tamm, false };
            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, MdmErpCode.Tamm, false };
            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmErpCode.TerranovaWorkForce, true };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmErpCode.Tamm, false };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.HesUpdate, MdmErpCode.TerranovaWorkForce, false };
            yield return new object[] { MdmWorkOrderCode.HesUpdate, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.HesUpdate, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, MdmErpCode.TerranovaWorkForce, false };
            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, MdmErpCode.Tamm, true };
            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, MdmErpCode.TerranovaReadings, false };

            yield return new object[] { "NotSupportedWorkOrder", MdmErpCode.Tamm, false };
        }

        [Theory, MemberData(nameof(BuildIsSupportedErpCodeTestData))]
        public void IsSupportedErpCodeTest(string code, string erp, bool isSupported)
        {
            Assert.True(code.IsSupportedErpCodeForWorkOrder(erp) == isSupported, $"{code} with Erp Code {erp} Check Failed. Expected: {isSupported}");
        }

        [Fact]
        public void GetSupportedServiceTest()
        {
            var services = MdmWorkOrderCode.OutboundCallingSlotsConfiguration.GetSupportedServicesForWorkOrder();
            AssertTrue(services != null && services.Count() == 1 && services.First() == MdmServiceKind.Electric);

            services = "NotSupportedWorkOrder".GetSupportedServicesForWorkOrder();
            AssertTrue(services == null);
        }

        public static IEnumerable<object[]> BuildIsSupportedServiceTestData()
        {
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.AccountTransfer, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.AccountTransfer, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.AccountTransfer, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, MdmServiceKind.Gas, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, MdmServiceKind.Electric, false };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, MdmServiceKind.Gas, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogrammingCustom, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.DataReading, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.DataReading, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.DataReading, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.Installation, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.Installation, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.Installation, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.Removal, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.Removal, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.Removal, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.Shifting, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.Shifting, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.Shifting, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.Substitution, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.Substitution, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.HesUpdate, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.HesUpdate, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.HesUpdate, MdmServiceKind.Water, false };

            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, MdmServiceKind.Electric, true };
            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, MdmServiceKind.Gas, false };
            yield return new object[] { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, MdmServiceKind.Water, false };

            yield return new object[] { "NotSupportedWorkOrder", MdmServiceKind.Electric, false };
            yield return new object[] { "NotSupportedWorkOrder", MdmServiceKind.Gas, false };
            yield return new object[] { "NotSupportedWorkOrder", MdmServiceKind.Water, false };
        }

        [Theory, MemberData(nameof(BuildIsSupportedServiceTestData))]
        public void IsSupportedServicesTest(string code, MdmServiceKind service, bool isSupported)
        {
            Assert.True(code.IsSupportedServiceForWorkOrder(service) == isSupported, $"{code} with Service {service} Check Failed. Expected: {isSupported}");
        }

        [Fact]
        public void IsSupportedWorkOrderCode()
        {
            MdmWorkOrderCode.KnownWorkOrderCodes.ForEach(x =>
            {
                Assert.True(x.IsSupportedWorkOrderCode(), $"{x} Check failed");
            });
        }
        public static IEnumerable<object[]> BuildWorkOrderSettingsApplicableFeaturesTestData()
        {
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.SupplyActivation, true };
            yield return new object[] { MdmWorkOrderCode.SupplyActivation, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, MdmCommandCode.SupplyActivation, true }; 
            
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnection, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.SupplyDisconnection, false };
            
            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.ContractDataVariations, true };
            yield return new object[] { MdmWorkOrderCode.ContractDataVariations, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, MdmCommandCode.ContractDataVariations, true };

            
            yield return new object[] { MdmWorkOrderCode.AccountTransfer, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.AccountTransfer, false };
            
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.DiagnosticsReset, false };
            
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.DeviceReprogramming, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, MdmCommandCode.DeviceReprogramming, true };

            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.DeviceDisplayReprogramming, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, MdmCommandCode.DeviceDisplayReprogramming, true }; 
            
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.DeviceDisplayLanguageReprogramming, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, MdmCommandCode.DeviceDisplayLanguageReprogramming, true };

            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.TariffReprogramming, true };
            yield return new object[] { MdmWorkOrderCode.DeviceReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, MdmCommandCode.TariffReprogramming, true };

            yield return new object[] { MdmWorkOrderCode.DataReading, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.TotalizersReading, false };
            
            yield return new object[] { MdmWorkOrderCode.DataReading, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.LoadProfilesReading, false };
            
            yield return new object[] { MdmWorkOrderCode.DeviceDataReading, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.TotalizersReading, false };
            
            yield return new object[] { MdmWorkOrderCode.DeviceDataReading, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.LoadProfilesReading, false };
            
            yield return new object[] { MdmWorkOrderCode.SupplyReductionForArrearage, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.SupplyReductionForArrearage, false };
            
            yield return new object[] { MdmWorkOrderCode.SupplyDisconnectionForArrearage, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.SupplyDisconnectionForArrearage, false };
            
            yield return new object[] { MdmWorkOrderCode.SupplyActivationPostArrearage, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.SupplyActivationPostArrearage, false };
            
            yield return new object[] { MdmWorkOrderCode.Installation, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.Installation, true };
            yield return new object[] { MdmWorkOrderCode.Installation, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, MdmCommandCode.Installation, true };

            yield return new object[] { MdmWorkOrderCode.Removal, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, MdmCommandCode.Removal, false };
            
            yield return new object[] { MdmWorkOrderCode.Shifting, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, null, true };
            yield return new object[] { MdmWorkOrderCode.Shifting, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, null, true };

            yield return new object[] { MdmWorkOrderCode.Substitution, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, null, true };
            yield return new object[] { MdmWorkOrderCode.Substitution, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, null, true };

            yield return new object[] { MdmWorkOrderCode.EmergencySubstitution, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, null, false };

            yield return new object[] { MdmWorkOrderCode.EmergencyInstallation, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, null, false };

            yield return new object[] { MdmWorkOrderCode.EmergencyRemoval, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, null, false };

            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, null, true };
            yield return new object[] { MdmWorkOrderCode.UnplannedSubstitution, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, null, true };

            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, null, true };
            yield return new object[] { MdmWorkOrderCode.SubstitutionWithoutReprogramming, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, null, true };

            yield return new object[] { MdmWorkOrderCode.HesUpdate, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, null, false };

            yield return new object[] { MdmWorkOrderCode.EndDeviceConfiguration, WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, null, false };
        }


        [Theory, MemberData(nameof(BuildWorkOrderSettingsApplicableFeaturesTestData))]
        public void WorkOrderSettingsApplicableFeaturesTest(string code, WorkOrderFeature feature, MdmServiceKind service, MdmHesPluginKind hesPlugin, bool remoteExecutionMode, string primaryCommandCode, bool isApplicable)
        {
            var config = WorkOrderExtensions.GetWorkOrderCodeSettings(code);

            bool result = remoteExecutionMode ? config.HasApplicableFeatureForRemoteExecutionMode(feature, service, hesPlugin, primaryCommandCode) : config.HasApplicableFeatureForWorkForceExecutionMode(feature, service, hesPlugin, primaryCommandCode);

            Assert.True(result == isApplicable, $"{code} - {feature} - {service} - {primaryCommandCode} - Remote {remoteExecutionMode} Failed");
        }
    }
}
