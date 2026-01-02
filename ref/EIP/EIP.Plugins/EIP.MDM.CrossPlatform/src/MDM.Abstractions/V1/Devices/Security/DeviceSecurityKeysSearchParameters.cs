using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    [ExcludeFromCodeCoverage]
    public class DeviceSecurityKeysSearchParameters
    {
        public DeviceSecurityTokenOnHesOutcomeV1 GetTokenOutcome { get; set; }

        public string Company { get; set; }
    }
}
