using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmCommandCode
    {
        public const string ResourcePrefix = nameof(MdmCommandCode);

        public const string SupplyManagement = "SupplyManagement";

        public const string DeviceReprogramming = "DeviceReprogramming";

        public const string LoadProfileReprogramming = "LoadProfileReprogramming";

        public const string PrimaryHesReference = "PrimaryHesReference";

        public const string SecondaryHesReference = "SecondaryHesReference";

        public const string AutoConnect = "AutoConnect";

        public const string SupplyActivation = "SupplyActivation";

        public const string SupplyDisconnection = "SupplyDisconnection";

        public const string ContractDataVariations = "ContractDataVariations";

        public const string AccountTransfer = "AccountTransfer";

        public const string SupplyReductionForArrearage = "SupplyReductionForArrearage";

        public const string SupplyDisconnectionForArrearage = "SupplyDisconnectionForArrearage";

        public const string SupplyActivationPostArrearage = "SupplyActivationPostArrearage";

        public const string Installation = "Installation";

        public const string Removal = "Removal";

        [Obsolete("Use LoadProfilesReading")]
        public const string DataReadingLoadCurves = "LoadCurves";

        public const string LoadProfilesReading = "LoadProfilesReading";

        [Obsolete("Use TotalizersReading")]
        public const string DataReadingTotalizers = "Totalizers";

        public const string TotalizersReading = "TotalizersReading";

        public const string InterruptionsReading = "InterruptionsReading";

        public const string VoltageVariationsReading = "VoltageVariationsReading";

        [Obsolete("Use AddDeviceToHes")]
        public const string AddDeviceinHes = "AddDeviceinHes";

        public const string AddDeviceToHes = "AddDeviceToHes";

        [Obsolete("Use UpdateDeviceToHes")]
        public const string UpdateDeviceinHes = "UpdateDeviceinHes";

        public const string UpdateDeviceToHes = "UpdateDeviceToHes";

        public const string RemoveDeviceFromHes = "RemoveDeviceFromHes";

        public const string DiagnosticsReset = "DiagnosticsReset";

        public const string FirmwareUpdate = "FirmwareUpdate";

        public const string MeasurementReprogramming = "MeasurementReprogramming";

        public const string DeviceDisplayLanguageReprogramming = "DeviceDisplayLanguageReprogramming";

        public const string DeviceDisplayReprogramming = "DeviceDisplayReprogramming";

        public const string TariffReprogramming = "TariffReprogramming";

        public const string AddSubstationToHes = "AddSubstationToHes";

        public const string UpdateSubstationToHes = "UpdateSubstationToHes";

        public const string RemoveSubstationFromHes = "RemoveSubstationFromHes";

        public const string AddTransformerToHes = "AddTransformerToHes";

        public const string RemoveTransformerFromHes = "RemoveTransformerFromHes";

        public const string AddSupplyPointToTransformerLinkToHes = "AddSupplyPointToTransformerLinkToHes";

        public const string RemoveSupplyPointToTransformerLinkFromHes = "RemoveSupplyPointToTransformerLinkFromHes";

        public const string OutboundCallingSlotsConfiguration = "OutboundCallingSlotsConfiguration";

        public const string ClockSynchronization = "ClockSynchronization";

        public const string OutboundCall = "OutboundCall";

        public const string PartialLoadProfileRecovery = "PartialLoadProfileRecovery";

        public const string AddLineToTransformerLinkToHes = "AddLineToTransformerLinkToHes";

        public const string RemoveLineToTransformerLinkFromHes = "RemoveLineToTransformerLinkFromHes";

        public const string AddOperationalUnitToHes = "AddOperationalUnitToHes";

        public const string RemoveOperationalUnitFromHes = "RemoveOperationalUnitFromHes";

        public const string UpdateOperationalUnitToHes = "UpdateOperationalUnitToHes";

        public const string AddWorkForceOperatorToHes = "AddWorkForceOperatorToHes";

        public const string RemoveWorkForceOperatorFromHes = "RemoveWorkForceOperatorFromHes";

        public const string UpdateWorkForceOperatorToHes = "UpdateWorkForceOperatorToHes";

        public const string AddDeviceToSupplyPointLinkToHes = "AddDeviceToSupplyPointLinkToHes";

        public const string RemoveDeviceToSupplyPointLinkFromHes = "RemoveDeviceToSupplyPointLinkFromHes";

        public const string UpdateDeviceToSupplyPointLinkToHes = "UpdateDeviceToSupplyPointLinkToHes";

        public const string AddSupplyPointToHes = "AddSupplyPointToHes";

        public const string RemoveSupplyPointFromHes = "RemoveSupplyPointFromHes";

        public const string UpdateSupplyPointToHes = "UpdateSupplyPointToHes";

        public const string CompleteMeasuresReading = "CompleteMeasuresReading";

        public const string Shifting = "Shifting";

        public const string Substitution = "Substitution";

        public const string EmergencySubstitution = "EmergencySubstitution";

        public const string UnplannedSubstitution = "UnplannedSubstitution";

        public const string EmergencyInstallation = "EmergencyInstallation";

        public const string EmergencyRemoval = "EmergencyRemoval";

        public const string SubstitutionWithoutReprogramming = "SubstitutionWithoutReprogramming";

        public const string Cancellation = "Cancellation";

        public const string EndDeviceConfiguration = "EndDeviceConfiguration";

        public static readonly List<string> KnownCommandCodes = new List<string> {
                DeviceReprogramming,
                LoadProfileReprogramming,
                SupplyActivation,
                SupplyDisconnection,
                ContractDataVariations,
                AccountTransfer,
                SupplyReductionForArrearage,
                SupplyDisconnectionForArrearage,
                SupplyActivationPostArrearage,
                Installation,
                Removal,
                DataReadingLoadCurves,
                LoadProfilesReading,
                DataReadingTotalizers,
                TotalizersReading,
                InterruptionsReading,
                VoltageVariationsReading,
                AddDeviceinHes,
                AddDeviceToHes,
                UpdateDeviceinHes,
                UpdateDeviceToHes,
                RemoveDeviceFromHes,
                DiagnosticsReset,
                MeasurementReprogramming,
                DeviceDisplayLanguageReprogramming,
                DeviceDisplayReprogramming,
                TariffReprogramming,
                AddSubstationToHes,
                UpdateSubstationToHes,
                RemoveSubstationFromHes,
                AddTransformerToHes,
                RemoveTransformerFromHes,
                AddSupplyPointToTransformerLinkToHes,
                RemoveSupplyPointToTransformerLinkFromHes,
                OutboundCallingSlotsConfiguration,
                ClockSynchronization,
                OutboundCall,
                PartialLoadProfileRecovery,
                AddLineToTransformerLinkToHes,
                RemoveLineToTransformerLinkFromHes,
                AddOperationalUnitToHes,
                RemoveOperationalUnitFromHes,
                UpdateOperationalUnitToHes,
                AddWorkForceOperatorToHes,
                RemoveWorkForceOperatorFromHes,
                UpdateWorkForceOperatorToHes,
                AddDeviceToSupplyPointLinkToHes,
                RemoveDeviceToSupplyPointLinkFromHes,
                UpdateDeviceToSupplyPointLinkToHes,
                AddSupplyPointToHes,
                RemoveSupplyPointFromHes,
                UpdateSupplyPointToHes,
                CompleteMeasuresReading,
                Shifting,
                Substitution,
                EmergencySubstitution,
                UnplannedSubstitution,
                EmergencyInstallation,
                SubstitutionWithoutReprogramming,
                EmergencyRemoval,
                EndDeviceConfiguration,
        };

        public static readonly List<string> SubstitutionCommandCodes = new List<string>
        {
            Substitution,
            EmergencySubstitution,
            UnplannedSubstitution,
            SubstitutionWithoutReprogramming,
        };

        public static readonly List<string> InstallationCommandCodes = new List<string>
        {
            Installation,
            EmergencyInstallation,
        };
    }

   

    public static class MdmCommandCodeExtensions
    {
        public static string GetCommandCodeResource(this string commandCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string commandCodeResource = manager.GetConstantResource(MdmCommandCode.ResourcePrefix, commandCode, culture);
            return commandCodeResource;
        }

        public static bool IsKnownCommandCode(this string commandCode)
        {
            return !commandCode.IsNullOrWhiteSpace() && MdmCommandCode.KnownCommandCodes.Contains(commandCode);
        }

        public static bool IsSubstitutionCommandCode(this string commandCode)
        {
            return !commandCode.IsNullOrWhiteSpace() && MdmCommandCode.SubstitutionCommandCodes.Contains(commandCode);
        }

        public static bool IsInstallationCommandCode(this string commandCode)
        {
            return !commandCode.IsNullOrWhiteSpace() && MdmCommandCode.InstallationCommandCodes.Contains(commandCode);
        }
    }
}
