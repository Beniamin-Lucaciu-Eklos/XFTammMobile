using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Extensions
{
    public class CommandExtensionsTest : MdmParallelTester
    {
        public static IEnumerable<object[]> BuildCommandSettingsApplicableFeaturesTestData()
        {
            yield return new object[] { MdmCommandCode.DeviceReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.DeviceReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.DeviceReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.DeviceReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.LoadProfileReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.LoadProfileReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.LoadProfileReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.LoadProfileReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.SupplyActivation, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.SupplyActivation, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.SupplyActivation, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.SupplyActivation, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.SupplyDisconnection, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.SupplyDisconnection, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.SupplyDisconnection, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.SupplyDisconnection, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.ContractDataVariations, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.ContractDataVariations, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.ContractDataVariations, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.ContractDataVariations, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.AccountTransfer, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.AccountTransfer, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.AccountTransfer, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AccountTransfer, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.SupplyReductionForArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.SupplyReductionForArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.SupplyReductionForArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.SupplyReductionForArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.SupplyDisconnectionForArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.SupplyDisconnectionForArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.SupplyDisconnectionForArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.SupplyDisconnectionForArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.SupplyActivationPostArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.SupplyActivationPostArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.SupplyActivationPostArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.SupplyActivationPostArrearage, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.Installation, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.Installation, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.Installation, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.Installation, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.Removal, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.Removal, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.Removal, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.Removal, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.DataReadingLoadCurves, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.DataReadingLoadCurves, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.DataReadingLoadCurves, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.DataReadingLoadCurves, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.LoadProfilesReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.LoadProfilesReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.LoadProfilesReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.LoadProfilesReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Atlantica, true, false };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Atlantica, false, false };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Zecca, true, false };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Zecca, false, false };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.IBM, true, false };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.IBM, false, false };

            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Atlantica, true, false };
            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Atlantica, false, false };
            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Zecca, true, false };
            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Zecca, false, false };
            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.IBM, true, false };
            yield return new object[] { MdmCommandCode.TotalizersReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.IBM, false, false };

            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Atlantica, true, false };
            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Atlantica, false, false };
            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Zecca, true, false };
            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Zecca, false, false };
            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.IBM, true, false };
            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.IBM, false, false };

            yield return new object[] { MdmCommandCode.InterruptionsReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.InterruptionsReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.InterruptionsReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.InterruptionsReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.VoltageVariationsReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.VoltageVariationsReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.VoltageVariationsReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.VoltageVariationsReading, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.AddDeviceinHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddDeviceinHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.AddDeviceinHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddDeviceinHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.AddDeviceToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddDeviceToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.AddDeviceToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddDeviceToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.UpdateDeviceinHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.UpdateDeviceinHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.UpdateDeviceinHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.UpdateDeviceinHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.UpdateDeviceToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.UpdateDeviceToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.UpdateDeviceToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.UpdateDeviceToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.RemoveDeviceFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.RemoveDeviceFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.RemoveDeviceFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.RemoveDeviceFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.DiagnosticsReset, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.DiagnosticsReset, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.DiagnosticsReset, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.DiagnosticsReset, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.MeasurementReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.MeasurementReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.MeasurementReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.MeasurementReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.DeviceDisplayLanguageReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.DeviceDisplayLanguageReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.DeviceDisplayLanguageReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.DeviceDisplayLanguageReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.DeviceDisplayReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.DeviceDisplayReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.DeviceDisplayReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.DeviceDisplayReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.TariffReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, true };
            yield return new object[] { MdmCommandCode.TariffReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, true };
            yield return new object[] { MdmCommandCode.TariffReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.TariffReprogramming, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.AddSubstationToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddSubstationToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.AddSubstationToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddSubstationToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.UpdateSubstationToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.UpdateSubstationToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.UpdateSubstationToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.UpdateSubstationToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.RemoveSubstationFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.RemoveSubstationFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.RemoveSubstationFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.RemoveSubstationFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.AddTransformerToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddTransformerToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.AddTransformerToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddTransformerToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.RemoveTransformerFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.RemoveTransformerFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.RemoveTransformerFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.RemoveTransformerFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.AddSupplyPointToTransformerLinkToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddSupplyPointToTransformerLinkToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.AddSupplyPointToTransformerLinkToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.AddSupplyPointToTransformerLinkToHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, false, false };
            yield return new object[] { MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, true, false };
            yield return new object[] { MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.EnelTwoBeat, false, false };

            yield return new object[] { MdmCommandCode.OutboundCallingSlotsConfiguration, CommandFeature.OutboundCallingSlotsConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true, true };
            yield return new object[] { MdmCommandCode.OutboundCallingSlotsConfiguration, CommandFeature.OutboundCallingSlotsConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, false, false };
            yield return new object[] { MdmCommandCode.OutboundCallingSlotsConfiguration, CommandFeature.OutboundCallingSlotsConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.Terranova, true, false };
            yield return new object[] { MdmCommandCode.OutboundCallingSlotsConfiguration, CommandFeature.OutboundCallingSlotsConfigurationStoring, MdmServiceKind.Gas, MdmHesPluginKind.Terranova, false, false };

            yield return new object[] { MdmCommandCode.ClockSynchronization, CommandFeature.OutboundCallingSlotsConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true, false };
            yield return new object[] { MdmCommandCode.ClockSynchronization, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true, false };
            yield return new object[] { MdmCommandCode.OutboundCall, CommandFeature.OutboundCallingSlotsConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true, false };
            yield return new object[] { MdmCommandCode.OutboundCall, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true, false };
            yield return new object[] { MdmCommandCode.PartialLoadProfileRecovery, CommandFeature.OutboundCallingSlotsConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true, false };
            yield return new object[] { MdmCommandCode.PartialLoadProfileRecovery, CommandFeature.TariffConfigurationStoring, MdmServiceKind.Electric, MdmHesPluginKind.Terranova, true, false };
        }

        [Theory, MemberData(nameof(BuildCommandSettingsApplicableFeaturesTestData))]
        public void CommandSettingsApplicableFeaturesTest(string code, CommandFeature feature, MdmServiceKind service, MdmHesPluginKind hesPlugin, bool remoteExecutionMode, bool isApplicable)
        {
            var config = CommandExtensions.GetCommandCodeSettings(code);

            bool result = remoteExecutionMode ? config.HasApplicableFeatureForRemoteExecutionMode(feature, service, hesPlugin) : config.HasApplicableFeatureForWorkForceExecutionMode(feature, service, hesPlugin);

            Assert.True(result == isApplicable, $"{code} - {feature} - {service} - Remote {remoteExecutionMode} Failed");
        }

        public static IEnumerable<object[]> BuildCommandSettingsTestData()
        {
            yield return new object[] { MdmCommandCode.AddSubstationToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.UpdateSubstationToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.RemoveSubstationFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.AddTransformerToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.RemoveTransformerFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.AddSupplyPointToTransformerLinkToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.AddLineToTransformerLinkToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.RemoveLineToTransformerLinkFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };

            yield return new object[] { MdmCommandCode.InterruptionsReading, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.VoltageVariationsReading, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.LoadProfileReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.MeasurementReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            
            yield return new object[] { MdmCommandCode.DeviceReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.DeviceDisplayLanguageReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.DeviceDisplayReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.TariffReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.DiagnosticsReset, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.SupplyActivation, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.SupplyDisconnection, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.ContractDataVariations, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.AccountTransfer, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.SupplyReductionForArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.SupplyDisconnectionForArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.SupplyActivationPostArrearage, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.Installation, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.Removal, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.DataReadingLoadCurves, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaReadings } };
            yield return new object[] { MdmCommandCode.LoadProfilesReading, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaReadings, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaReadings } };
            yield return new object[] { MdmCommandCode.TotalizersReading, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaReadings, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica }, new string[] { MdmErpCode.Tamm, MdmErpCode.TerranovaReadings, MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.Substitution, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.SubstitutionWithoutReprogramming, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } };
            yield return new object[] { MdmCommandCode.UnplannedSubstitution, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce } }; 
            yield return new object[] { MdmCommandCode.EmergencySubstitution, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce, MdmWorkOrderSoftwareCode.HesGeneric } };
            yield return new object[] { MdmCommandCode.EmergencyInstallation, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce, MdmWorkOrderSoftwareCode.HesGeneric } };
            yield return new object[] { MdmCommandCode.EmergencyRemoval, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.TerranovaWorkForce, MdmWorkOrderSoftwareCode.HesGeneric } };

            yield return new object[] { MdmCommandCode.AddDeviceinHes, new MdmServiceKind[] { MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM, MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.AddDeviceToHes, new MdmServiceKind[] { MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM, MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.UpdateDeviceinHes, new MdmServiceKind[] { MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM, MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.UpdateDeviceToHes, new MdmServiceKind[] { MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM, MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.RemoveDeviceFromHes, new MdmServiceKind[] { MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.EnelTwoBeat, MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM, MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.AddSupplyPointToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.UpdateSupplyPointToHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.RemoveSupplyPointFromHes, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.AddDeviceToSupplyPointLinkToHes, new MdmServiceKind[] { MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM, MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes, new MdmServiceKind[] { MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM, MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes, new MdmServiceKind[] { MdmServiceKind.Electric, MdmServiceKind.Gas }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM, MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.AddWorkForceOperatorToHes, new MdmServiceKind[] { MdmServiceKind.All }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.UpdateWorkForceOperatorToHes, new MdmServiceKind[] { MdmServiceKind.All }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.RemoveWorkForceOperatorFromHes, new MdmServiceKind[] { MdmServiceKind.All }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.AddOperationalUnitToHes, new MdmServiceKind[] { MdmServiceKind.All }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.UpdateOperationalUnitToHes, new MdmServiceKind[] { MdmServiceKind.All }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica, MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.RemoveOperationalUnitFromHes, new MdmServiceKind[] { MdmServiceKind.All }, new MdmHesPluginKind[] { MdmHesPluginKind.Atlantica,MdmHesPluginKind.Zecca, MdmHesPluginKind.IBM }, new string[] { MdmErpCode.Tamm } };

            yield return new object[] { MdmCommandCode.OutboundCallingSlotsConfiguration, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.ClockSynchronization, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.OutboundCall, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
            yield return new object[] { MdmCommandCode.PartialLoadProfileRecovery, new MdmServiceKind[] { MdmServiceKind.Electric }, new MdmHesPluginKind[] { MdmHesPluginKind.Terranova }, new string[] { MdmErpCode.Tamm } };
        }

        [Theory, MemberData(nameof(BuildCommandSettingsTestData))]
        public void CommandSettingsTest(string code, IEnumerable<MdmServiceKind> expectedServices, IEnumerable<MdmHesPluginKind> expectedHesPlugins, IEnumerable<string> expectedErpCodes)
        {
            var config = CommandExtensions.GetCommandCodeSettings(code);

            Assert.True(config.Services.Count() == expectedServices.Count(), $"{code} - Expected services Count check Failed");
            foreach (var service in expectedServices)
            {
                string failedMessage = $"{code} - Expected service {service} Check Failed";
                Assert.True(config.Services.Contains(service), failedMessage);
                Assert.True(code.IsSupportedServiceForCommand(service), failedMessage);
            }

            Assert.True(config.HesPlugins.Count() == expectedHesPlugins.Count(), $"{code} - Expected hes plugins Count check Failed");
            foreach (var hesPlugin in expectedHesPlugins)
            {
                string failedMessage = $"{code} - Expected hes plugin {hesPlugin} Check Failed";
                Assert.True(config.HesPlugins.Contains(hesPlugin), failedMessage);
                Assert.True(code.IsSupportedHesPluginForCommand(hesPlugin), failedMessage);
            }

            Assert.True(config.Erps.Count() == expectedErpCodes.Count(), $"{code} - Expected erp codes Count check Failed");
            foreach (var erpCode in expectedErpCodes)
            {
                string failedMessage = $"{code} - Expected erp code {erpCode} Check Failed";
                Assert.True(config.Erps.Contains(erpCode), failedMessage);
                Assert.True(code.IsSupportedErpCodeForCommand(erpCode), failedMessage);
            }
        }

        [Fact]
        public void MdmCommadSearch()
        {
            var commandWithDeviceIdValidation = CommandExtensions.SearchForMdmCommand(new List<MdmCommandTargetKind> { MdmCommandTargetKind.Meter }, true, true, false);
            AssertTrue(commandWithDeviceIdValidation.Count() > 0);

            var commandWithSupplyPointIdIdValidation = CommandExtensions.SearchForMdmCommand(Enum.GetValues(typeof(MdmCommandTargetKind)).Cast<MdmCommandTargetKind>().ToList(), true, false, true);
            AssertTrue(commandWithSupplyPointIdIdValidation.Count() > 0);

            var commandWithTargetIdAndSupplyPointIdIdValidation = CommandExtensions.SearchForMdmCommand(new List<MdmCommandTargetKind> { MdmCommandTargetKind.Meter }, true, true, true);
            AssertTrue(commandWithTargetIdAndSupplyPointIdIdValidation.Count() > 0);
        }

        [Fact]
        public void GetSupportedHesPluginTest()
        {
            var plugins = MdmCommandCode.OutboundCallingSlotsConfiguration.GetSupportedHesPluginsForCommand();
            AssertTrue(plugins != null && plugins.Count() == 1 && plugins.First() == MdmHesPluginKind.Terranova);

            plugins = "NotSupportedCommand".GetSupportedHesPluginsForCommand();
            AssertTrue(plugins == null);
        }

        public static IEnumerable<object[]> BuildIsSupportedHesPluginTestData()
        {
            yield return new object[] { MdmCommandCode.AddSubstationToHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.AddSubstationToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.AddSubstationToHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.UpdateSubstationToHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.UpdateSubstationToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.UpdateSubstationToHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.RemoveSubstationFromHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.RemoveSubstationFromHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.RemoveSubstationFromHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.AddTransformerToHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.AddTransformerToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.AddTransformerToHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.RemoveTransformerFromHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.RemoveTransformerFromHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.RemoveTransformerFromHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.AddSupplyPointToTransformerLinkToHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.AddSupplyPointToTransformerLinkToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.AddSupplyPointToTransformerLinkToHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.AddLineToTransformerLinkToHes, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.AddLineToTransformerLinkToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.AddLineToTransformerLinkToHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.RemoveLineToTransformerLinkFromHes, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.RemoveLineToTransformerLinkFromHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.RemoveLineToTransformerLinkFromHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.InterruptionsReading, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.InterruptionsReading, MdmHesPluginKind.Atlantica, false };
            yield return new object[] { MdmCommandCode.InterruptionsReading, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.VoltageVariationsReading, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.VoltageVariationsReading, MdmHesPluginKind.Atlantica, false };
            yield return new object[] { MdmCommandCode.VoltageVariationsReading, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.LoadProfileReprogramming, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.LoadProfileReprogramming, MdmHesPluginKind.Atlantica, false };
            yield return new object[] { MdmCommandCode.LoadProfileReprogramming, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.MeasurementReprogramming, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.MeasurementReprogramming, MdmHesPluginKind.Atlantica, false };
            yield return new object[] { MdmCommandCode.MeasurementReprogramming, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.SupplyActivation, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.SupplyActivation, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.SupplyActivation, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.SupplyDisconnection, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.SupplyDisconnection, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.SupplyDisconnection, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.ContractDataVariations, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.ContractDataVariations, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.ContractDataVariations, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.AccountTransfer, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.AccountTransfer, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.AccountTransfer, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.DeviceReprogramming, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.DeviceReprogramming, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.DeviceReprogramming, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.DeviceDisplayLanguageReprogramming, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.DeviceDisplayLanguageReprogramming, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.DeviceDisplayLanguageReprogramming, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.DeviceDisplayReprogramming, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.DeviceDisplayReprogramming, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.DeviceDisplayReprogramming, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.TariffReprogramming, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.TariffReprogramming, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.TariffReprogramming, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.DiagnosticsReset, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.DiagnosticsReset, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.DiagnosticsReset, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.DataReadingLoadCurves, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.DataReadingLoadCurves, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.DataReadingLoadCurves, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.LoadProfilesReading, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.LoadProfilesReading, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.LoadProfilesReading, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.DataReadingTotalizers, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.DataReadingTotalizers, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.TotalizersReading, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.TotalizersReading, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.TotalizersReading, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.CompleteMeasuresReading, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.SupplyReductionForArrearage, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.SupplyReductionForArrearage, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.SupplyReductionForArrearage, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.SupplyDisconnectionForArrearage, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.SupplyDisconnectionForArrearage, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.SupplyDisconnectionForArrearage, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.SupplyActivationPostArrearage, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.SupplyActivationPostArrearage, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.SupplyActivationPostArrearage, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.Installation, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.Installation, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.Installation, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.Removal, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.Removal, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.Removal, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.Substitution, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.Substitution, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.Substitution, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.EmergencySubstitution, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.EmergencySubstitution, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.EmergencySubstitution, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.SubstitutionWithoutReprogramming, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.UnplannedSubstitution, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.UnplannedSubstitution, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.UnplannedSubstitution, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.EmergencyInstallation, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.EmergencyInstallation, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.EmergencyInstallation, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.EmergencyRemoval, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.EmergencyRemoval, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.EmergencyRemoval, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.AddDeviceinHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.AddDeviceinHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.AddDeviceinHes, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmCommandCode.AddDeviceToHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.AddDeviceToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.AddDeviceToHes, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmCommandCode.UpdateDeviceinHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.UpdateDeviceinHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.UpdateDeviceinHes, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmCommandCode.UpdateDeviceToHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.UpdateDeviceToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.UpdateDeviceToHes, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmCommandCode.RemoveDeviceFromHes, MdmHesPluginKind.EnelTwoBeat, true };
            yield return new object[] { MdmCommandCode.RemoveDeviceFromHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.RemoveDeviceFromHes, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmCommandCode.OutboundCallingSlotsConfiguration, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.OutboundCallingSlotsConfiguration, MdmHesPluginKind.Atlantica, false };
            yield return new object[] { MdmCommandCode.OutboundCallingSlotsConfiguration, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmCommandCode.ClockSynchronization, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.ClockSynchronization, MdmHesPluginKind.Atlantica, false };
            yield return new object[] { MdmCommandCode.ClockSynchronization, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmCommandCode.OutboundCall, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.OutboundCall, MdmHesPluginKind.Atlantica, false };
            yield return new object[] { MdmCommandCode.OutboundCall, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmCommandCode.PartialLoadProfileRecovery, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.PartialLoadProfileRecovery, MdmHesPluginKind.Atlantica, false };
            yield return new object[] { MdmCommandCode.PartialLoadProfileRecovery, MdmHesPluginKind.Terranova, true };

            yield return new object[] { "NotSupportedCommand", MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { "NotSupportedCommand", MdmHesPluginKind.Atlantica, false };
            yield return new object[] { "NotSupportedCommand", MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.AddSupplyPointToHes, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.UpdateSupplyPointToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.RemoveSupplyPointFromHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.AddDeviceToSupplyPointLinkToHes, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes, MdmHesPluginKind.Terranova, true };

            yield return new object[] { MdmCommandCode.AddWorkForceOperatorToHes, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.UpdateWorkForceOperatorToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.RemoveWorkForceOperatorFromHes, MdmHesPluginKind.Terranova, false };

            yield return new object[] { MdmCommandCode.AddOperationalUnitToHes, MdmHesPluginKind.EnelTwoBeat, false };
            yield return new object[] { MdmCommandCode.UpdateOperationalUnitToHes, MdmHesPluginKind.Atlantica, true };
            yield return new object[] { MdmCommandCode.RemoveOperationalUnitFromHes, MdmHesPluginKind.Terranova, false };
        }

        [Theory, MemberData(nameof(BuildIsSupportedHesPluginTestData))]
        public void IsSupportedHesPluginTest(string code, MdmHesPluginKind hesPlugin, bool isSupported)
        {
            Assert.True(code.IsSupportedHesPluginForCommand(hesPlugin) == isSupported, $"{code} with Hes plugin {hesPlugin} Check Failed. Expected: {isSupported}");
        }

        [Fact]
        public void GetSupportedErpCodeTest()
        {
            var erps = MdmCommandCode.OutboundCallingSlotsConfiguration.GetSupportedErpCodesForCommand();
            AssertTrue(erps != null && erps.Count() == 1 && erps.First() == MdmErpCode.Tamm);

            erps = MdmCommandCode.AddSubstationToHes.GetSupportedErpCodesForCommand();
            AssertTrue(erps != null && erps.Count() == 2 && erps.Contains(MdmErpCode.Tamm) && erps.Contains(MdmErpCode.TerranovaWorkForce));

            erps = "NotSupportedCommand".GetSupportedErpCodesForCommand();
            AssertTrue(erps == null);
        }

        [Fact]
        public void GetSupportedServiceTest()
        {
            var services = MdmCommandCode.OutboundCallingSlotsConfiguration.GetSupportedServicesForCommand();
            AssertTrue(services != null && services.Count() == 1 && services.First() == MdmServiceKind.Electric);

            services = "NotSupportedCommand".GetSupportedServicesForCommand();
            AssertTrue(services == null);
        }

        [Fact]
        public void IsAlloweCommandCode()
        {
            MdmCommandCode.KnownCommandCodes.ForEach(x =>
            {
                Assert.True(x.IsSupportedCommandCode(), $"{x} Check failed");
            });
        }
    }
}
