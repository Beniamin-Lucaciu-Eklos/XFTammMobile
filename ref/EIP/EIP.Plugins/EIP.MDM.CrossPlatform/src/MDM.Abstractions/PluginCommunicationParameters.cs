using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public class PluginCommunicationParameters
    {
        public string ApiUrl { get; set; }
        public string EIPMode { get; set; }

        public bool IsValid()
        {
            return !ApiUrl.IsNullOrWhiteSpace() && !EIPMode.IsNullOrWhiteSpace();
        }
    }
}
