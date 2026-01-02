namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IAddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1 : IAddSupplyPointToTransformerLinkToHesElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
