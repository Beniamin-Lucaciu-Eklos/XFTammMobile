using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    [ExcludeFromCodeCoverage]
    public class InternalHesPluginMainInfoV1 : ITrnDto
    {
        public string Id { get; set; }

        public string CompanyId { get; set; }

        public string CompanyInternalId { get; set; }

        public MdmHesPluginKind Kind { get; set; }

        public bool IsPrimary { get; set; }

        public string PrimaryAddress { get; set; }
    }
}