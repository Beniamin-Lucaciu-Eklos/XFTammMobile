using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    /// <summary>
    /// It contains hes configuration changes.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class InternalHesConfigurationTriggerInfo
    {
        public string Id { get; set; }
        public MdmHesPluginKind Kind { get; set; }
        public IEnumerable<string> OldHesProtocolCodesEnabled { get; set; }
        public IEnumerable<string> HesProtocolCodesEnabled { get; set; }
    }
}
