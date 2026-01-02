namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IVoltageVariationsReadingElectricCommandContentV1 : ICommandContent
    {
        MdmVoltageVariationsReadingPeriod? Period { get; set; }
    }
}
