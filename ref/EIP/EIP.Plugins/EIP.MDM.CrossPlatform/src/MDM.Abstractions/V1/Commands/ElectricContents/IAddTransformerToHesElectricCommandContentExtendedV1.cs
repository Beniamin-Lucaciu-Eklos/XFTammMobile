namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IAddTransformerToHesElectricCommandContentExtendedV1 : IAddTransformerToHesElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
