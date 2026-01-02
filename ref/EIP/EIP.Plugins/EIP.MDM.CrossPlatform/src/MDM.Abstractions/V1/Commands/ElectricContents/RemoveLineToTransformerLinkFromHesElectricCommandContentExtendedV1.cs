using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class RemoveLineToTransformerLinkFromHesElectricCommandContentExtendedV1 : RemoveLineToTransformerLinkFromHesElectricCommandContentV1, IRemoveLineToTransformerLinkFromHesElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
