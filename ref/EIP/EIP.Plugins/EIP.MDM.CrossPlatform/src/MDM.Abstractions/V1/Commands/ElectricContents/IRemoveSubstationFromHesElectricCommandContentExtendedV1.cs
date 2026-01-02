namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IRemoveSubstationFromHesElectricCommandContentExtendedV1 : IRemoveSubstationFromHesElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
