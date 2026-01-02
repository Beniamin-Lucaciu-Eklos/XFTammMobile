using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Work order code
    /// </summary>
    [ExcludeFromCodeCoverage]
    public abstract class MdmWorkOrderCode
    {
        public const string ResourcePrefix = "MdmInternalWorkOrderCode";

        /// <summary>
        /// Supply Activation
        /// </summary>
        public const string SupplyActivation = "SupplyActivation";

        /// <summary>
        /// Supply Disconnection
        /// </summary>
        public const string SupplyDisconnection = "SupplyDisconnection";

        /// <summary>
        /// Contract data variations
        /// </summary>
        public const string ContractDataVariations = "ContractDataVariations";

        /// <summary>
        /// Account transfer
        /// </summary>
        public const string AccountTransfer = "AccountTransfer";

        /// <summary>
        /// Device reprogramming
        /// </summary>
        public const string DeviceReprogramming = "DeviceReprogramming";
        
        /// <summary>
        /// Device reprogramming custom
        /// </summary>
        public const string DeviceReprogrammingCustom = "DeviceReprogrammingCustom";

        /// <summary>
        /// Data reading
        /// </summary>
        public const string DataReading = "DataReading";

        /// <summary>
        /// Device data reading
        /// </summary>
        public const string DeviceDataReading = "DeviceDataReading";

        /// <summary>
        /// Supply reduction for arrearage
        /// </summary>
        public const string SupplyReductionForArrearage = "SupplyReductionForArrearage";

        /// <summary>
        /// Supply disconnection for arrearage
        /// </summary>
        public const string SupplyDisconnectionForArrearage = "SupplyDisconnectionForArrearage";

        /// <summary>
        /// Supply activation post arrearage
        /// </summary>
        public const string SupplyActivationPostArrearage = "SupplyActivationPostArrearage";

        /// <summary>
        /// Installation
        /// </summary>
        public const string Installation = "Installation";

        /// <summary>
        /// Emergency Installation
        /// </summary>
        public const string EmergencyInstallation = "EmergencyInstallation";

        /// <summary>
        /// Removal
        /// </summary>
        public const string Removal = "Removal";

        /// <summary>
        /// Emergency Removal
        /// </summary>
        public const string EmergencyRemoval = "EmergencyRemoval";

        /// <summary>
        /// Shifting
        /// </summary>
        public const string Shifting = "Shifting";

        /// <summary>
        /// Substitution
        /// </summary>
        public const string Substitution = "Substitution";

        /// <summary>
        /// Emergency substitution
        /// </summary>
        public const string EmergencySubstitution = "EmergencySubstitution";

        /// <summary>
        /// Unplanned substitution
        /// </summary>
        public const string UnplannedSubstitution = "UnplannedSubstitution";

        /// <summary>
        /// Substitution without reprogramming
        /// </summary>
        public const string SubstitutionWithoutReprogramming = "SubstitutionWithoutReprogramming";

        /// <summary>
        /// Hes Alignment
        /// </summary>
        public const string HesUpdate = "HesUpdate";

        /// <summary>
        /// Outbound calling slots configuration
        /// </summary>
        public const string OutboundCallingSlotsConfiguration = "OutboundCallingSlotsConfiguration";

        /// <summary>
        /// End device configuration
        /// </summary>
        public const string EndDeviceConfiguration = "EndDeviceConfiguration";


        /// <summary>
        /// Valve closing
        /// </summary>
        public const string ValveClosing = "ValveClosing";

        /// <summary>
        /// Valve Opening Authorization
        /// </summary>
        public const string ValveOpeningAuthorization = "ValveOpeningAuthorization";

        /// <summary>
        /// Totalizers Reading - 269
        /// </summary>
        public const string TotalizersReading269 = "TotalizersReading269";



        public static readonly List<string> KnownWorkOrderCodes = new List<string> {
            SupplyActivation,
            SupplyDisconnection,
            ContractDataVariations,
            AccountTransfer,
            DeviceReprogramming,
            DeviceReprogrammingCustom,
            DataReading,
            DeviceDataReading,
            SupplyReductionForArrearage,
            SupplyDisconnectionForArrearage,
            SupplyActivationPostArrearage,
            Installation,
            Removal,
            Shifting,
            Substitution,
            EmergencySubstitution,
            UnplannedSubstitution,
            SubstitutionWithoutReprogramming,
            HesUpdate,
            OutboundCallingSlotsConfiguration,
            EmergencyInstallation,
            EmergencyRemoval,
            EndDeviceConfiguration,
        };

        public static readonly List<string> TammMobileAdditionalAllowedWorkOrderCodes = new List<string> {
            ValveClosing,
            ValveOpeningAuthorization,
            TotalizersReading269,
        };

        public static readonly List<string> HesUnplannedWorkOrderCodes = new List<string> {    
            EmergencySubstitution,
            EmergencyInstallation,
            EmergencyRemoval,
        };

        public static readonly List<string> KnownWorkForceOrderCodes = new List<string> {
            SupplyActivation,
            SupplyDisconnection,
            ContractDataVariations,
            AccountTransfer,
            DeviceReprogramming,
            DataReading,
            SupplyReductionForArrearage,
            SupplyDisconnectionForArrearage,
            SupplyActivationPostArrearage,
            Installation,
            EmergencyInstallation,
            Removal
        };
    }
}
