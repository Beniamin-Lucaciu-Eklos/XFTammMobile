using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    /// <summary>
    /// Info to provide to the Hes service to get the security token
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class InternalHesPluginV1TokenServiceInfo
    {
        public string Url { get; set; }

        public string UserId { get; set; }
    }
}
