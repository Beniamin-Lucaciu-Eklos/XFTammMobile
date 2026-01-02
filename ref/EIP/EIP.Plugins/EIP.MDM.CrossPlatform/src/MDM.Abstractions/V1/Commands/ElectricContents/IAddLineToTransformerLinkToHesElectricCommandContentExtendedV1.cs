namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IAddLineToTransformerLinkToHesElectricCommandContentExtendedV1 : IAddLineToTransformerLinkToHesElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
