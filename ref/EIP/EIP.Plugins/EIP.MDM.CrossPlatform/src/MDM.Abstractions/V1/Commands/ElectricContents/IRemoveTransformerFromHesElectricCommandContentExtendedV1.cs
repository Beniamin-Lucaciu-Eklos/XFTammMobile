namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IRemoveTransformerFromHesElectricCommandContentExtendedV1 : IRemoveTransformerFromHesElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
