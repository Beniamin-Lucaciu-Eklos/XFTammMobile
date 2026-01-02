namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IVoltageVariationsReadingElectricCommandContentExtendedV1 : IVoltageVariationsReadingElectricCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
