using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class UpdateWorkForceOperatorToHesCommandContentExtendedV1 : UpdateWorkForceOperatorToHesCommandContentV1, IUpdateWorkForceOperatorToHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
