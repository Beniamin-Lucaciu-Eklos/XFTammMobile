namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IInterruptionsReadingElectricCommandContentExtendedV1 : IInterruptionsReadingElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
