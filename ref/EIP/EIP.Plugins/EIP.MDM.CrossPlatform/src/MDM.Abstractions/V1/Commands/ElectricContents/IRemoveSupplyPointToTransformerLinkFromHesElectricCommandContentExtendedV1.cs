namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IRemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1 : IRemoveSupplyPointToTransformerLinkFromHesElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
