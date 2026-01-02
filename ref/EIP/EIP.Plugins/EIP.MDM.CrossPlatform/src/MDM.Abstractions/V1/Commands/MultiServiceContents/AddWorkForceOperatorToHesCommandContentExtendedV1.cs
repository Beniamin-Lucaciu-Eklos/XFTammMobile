using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class AddWorkForceOperatorToHesCommandContentExtendedV1 : AddWorkForceOperatorToHesCommandContentV1, IAddWorkForceOperatorToHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
