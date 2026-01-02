using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceSubstitutionTriggerInfo
    {
        public InternalDeviceRemovalTriggerInfo RemovalInfo;

        public InternalDeviceInstallationTriggerInfo InstallationInfo;

        public string RemovalSupplyPointDeviceId;
    }
}
