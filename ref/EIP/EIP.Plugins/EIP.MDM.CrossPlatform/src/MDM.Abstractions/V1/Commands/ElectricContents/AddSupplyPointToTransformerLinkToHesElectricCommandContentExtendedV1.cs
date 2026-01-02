using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    [ExcludeFromCodeCoverage]
    public class AddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1 : AddSupplyPointToTransformerLinkToHesElectricCommandContentV1, IAddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
