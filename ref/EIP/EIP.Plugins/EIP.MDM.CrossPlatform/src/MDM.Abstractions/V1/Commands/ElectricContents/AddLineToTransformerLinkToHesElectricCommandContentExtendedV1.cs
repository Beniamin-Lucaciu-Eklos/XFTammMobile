using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class AddLineToTransformerLinkToHesElectricCommandContentExtendedV1 : AddLineToTransformerLinkToHesElectricCommandContentV1, IAddLineToTransformerLinkToHesElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
