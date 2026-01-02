namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IAddSubstationToHesElectricCommandContentExtendedV1 : IAddSubstationToHesElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
