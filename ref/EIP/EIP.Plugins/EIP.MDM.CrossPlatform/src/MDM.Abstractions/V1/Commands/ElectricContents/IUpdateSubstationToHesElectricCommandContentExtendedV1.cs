namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IUpdateSubstationToHesElectricCommandContentExtendedV1 : IUpdateSubstationToHesElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
