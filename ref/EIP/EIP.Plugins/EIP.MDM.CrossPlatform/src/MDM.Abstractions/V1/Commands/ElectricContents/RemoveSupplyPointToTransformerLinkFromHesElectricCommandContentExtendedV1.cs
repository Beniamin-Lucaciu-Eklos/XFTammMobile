using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1 : RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentV1, IRemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
