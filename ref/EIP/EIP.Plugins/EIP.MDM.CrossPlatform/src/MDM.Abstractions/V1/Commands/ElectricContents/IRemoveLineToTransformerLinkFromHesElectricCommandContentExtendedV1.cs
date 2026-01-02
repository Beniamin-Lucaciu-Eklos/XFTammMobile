namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IRemoveLineToTransformerLinkFromHesElectricCommandContentExtendedV1 : IRemoveLineToTransformerLinkFromHesElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
