using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public static class WorkOrderExtensions
    {
        private static readonly Dictionary<string, WorkOrderSettingsV1> WorkOrderConfigurations = new Dictionary<string, WorkOrderSettingsV1>
        {
            { MdmWorkOrderCode.SupplyActivation, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce }, new WorkOrderFeatureSettingsV1[] { new WorkOrderFeatureSettingsV1(WorkOrderFeature.MeasurementReprogramming, true, true, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, MdmServiceKind.Electric) } ) },
            { MdmWorkOrderCode.SupplyDisconnection, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce }, null ) },
            { MdmWorkOrderCode.ContractDataVariations, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } , new WorkOrderFeatureSettingsV1[] { new WorkOrderFeatureSettingsV1(WorkOrderFeature.MeasurementReprogramming, true, true, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, MdmServiceKind.Electric) }) },
            { MdmWorkOrderCode.AccountTransfer, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce }, null ) },
            { MdmWorkOrderCode.DeviceReprogramming, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Terranova, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce }, new WorkOrderFeatureSettingsV1[] { new WorkOrderFeatureSettingsV1(WorkOrderFeature.MeasurementReprogramming, true, true, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, MdmServiceKind.Electric, MdmCommandCode.DeviceReprogramming, MdmCommandCode.DeviceDisplayLanguageReprogramming, MdmCommandCode.DeviceDisplayReprogramming, MdmCommandCode.TariffReprogramming) } ) },
            { MdmWorkOrderCode.DeviceReprogrammingCustom, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Gas }, new MdmHesPluginKind[]{ MdmHesPluginKind.Terranova }, new string[]{ MdmErpCode.Tamm }, null ) },
            { MdmWorkOrderCode.DataReading, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica , MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM}, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaReadings }, null ) },
            { MdmWorkOrderCode.DeviceDataReading, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } , null) },
            { MdmWorkOrderCode.SupplyReductionForArrearage, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce }, null ) },
            { MdmWorkOrderCode.SupplyDisconnectionForArrearage, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce }, null ) },
            { MdmWorkOrderCode.SupplyActivationPostArrearage, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce }, null ) },
            { MdmWorkOrderCode.Installation, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.TerranovaWorkForce }, new WorkOrderFeatureSettingsV1[] { new WorkOrderFeatureSettingsV1(WorkOrderFeature.MeasurementReprogramming, true, true, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, MdmServiceKind.Electric) } ) },
            { MdmWorkOrderCode.EmergencyInstallation, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.TerranovaWorkForce, MdmWorkOrderSoftwareCode.HesGeneric }, null ) },
            { MdmWorkOrderCode.Removal, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.TerranovaWorkForce }, null) },
            { MdmWorkOrderCode.EmergencyRemoval, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.TerranovaWorkForce, MdmWorkOrderSoftwareCode.HesGeneric }, null ) },
            { MdmWorkOrderCode.Shifting, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.TerranovaWorkForce }, new WorkOrderFeatureSettingsV1[] { new WorkOrderFeatureSettingsV1(WorkOrderFeature.MeasurementReprogramming, true, true, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, MdmServiceKind.Electric) } ) },
            { MdmWorkOrderCode.Substitution, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.TerranovaWorkForce } , new WorkOrderFeatureSettingsV1[] { new WorkOrderFeatureSettingsV1(WorkOrderFeature.MeasurementReprogramming, true, true, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, MdmServiceKind.Electric) }) },
            { MdmWorkOrderCode.EmergencySubstitution, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.TerranovaWorkForce, MdmWorkOrderSoftwareCode.HesGeneric }, null ) },
            { MdmWorkOrderCode.UnplannedSubstitution, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica , MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM}, new string[]{ MdmErpCode.TerranovaWorkForce }, new WorkOrderFeatureSettingsV1[] { new WorkOrderFeatureSettingsV1(WorkOrderFeature.MeasurementReprogramming, true, true, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, MdmServiceKind.Electric) } ) },
            { MdmWorkOrderCode.SubstitutionWithoutReprogramming, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[]{ MdmErpCode.TerranovaWorkForce }, new WorkOrderFeatureSettingsV1[] { new WorkOrderFeatureSettingsV1(WorkOrderFeature.MeasurementReprogramming, true, true, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, MdmServiceKind.Electric) } ) },
            { MdmWorkOrderCode.HesUpdate, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat }, new string[]{ MdmErpCode.Tamm }, null ) },
            { MdmWorkOrderCode.OutboundCallingSlotsConfiguration, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.Terranova }, new string[]{ MdmErpCode.Tamm }, null ) },
            { MdmWorkOrderCode.EndDeviceConfiguration, new WorkOrderSettingsV1(new MdmServiceKind[]{ MdmServiceKind.Electric }, new MdmHesPluginKind[]{ MdmHesPluginKind.EnelTwoBeat }, new string[]{ MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce }, null ) },
        };

        public static WorkOrderSettingsV1 GetWorkOrderCodeSettings(this string code)
        {
            if (code.IsNullOrEmpty())
                return null;

            var config = WorkOrderConfigurations.ContainsKey(code) ? WorkOrderConfigurations[code] : null;
            return config;
        }

        public static bool IsSupportedWorkOrderCode(this string code)
        {
            bool isKnown = code.IsKnownWorkOrderCode();
            return isKnown && WorkOrderConfigurations.ContainsKey(code);
        }

        public static IEnumerable<MdmHesPluginKind> GetSupportedHesPluginsForWorkOrder(this string code)
        {
            var settings = GetWorkOrderCodeSettings(code);
            return settings != null ? settings.HesPlugins : null;
        }

        public static bool IsSupportedHesPluginForWorkOrder(this string code, MdmHesPluginKind hesPlugin)
        {
            var supportedHesPlugins = GetSupportedHesPluginsForWorkOrder(code);
            return supportedHesPlugins != null && supportedHesPlugins.Contains(hesPlugin);
        }

        public static IEnumerable<string> GetSupportedErpCodesForWorkOrder(this string code)
        {
            var settings = GetWorkOrderCodeSettings(code);
            return settings != null ? settings.Erps : null;
        }

        public static bool IsSupportedErpCodeForWorkOrder(this string code, string erpCode)
        {
            var supportedErps = GetSupportedErpCodesForWorkOrder(code);
            return supportedErps != null && supportedErps.Contains(erpCode);
        }

        public static IEnumerable<MdmServiceKind> GetSupportedServicesForWorkOrder(this string code)
        {
            var settings = GetWorkOrderCodeSettings(code);
            return settings != null ? settings.Services : null;
        }

        public static bool IsSupportedServiceForWorkOrder(this string code, MdmServiceKind service)
        {
            var supportedServices = GetSupportedServicesForWorkOrder(code);
            return supportedServices != null && supportedServices.Contains(service);
        }
    }
}
