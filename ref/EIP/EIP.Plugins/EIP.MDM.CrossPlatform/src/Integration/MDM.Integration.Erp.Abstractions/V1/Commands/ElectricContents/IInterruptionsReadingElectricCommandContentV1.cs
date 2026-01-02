namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IInterruptionsReadingElectricCommandContentV1 : ICommandContent
    {
        MdmInterruptionsReadingPeriod? Period { get; set; }
    }
}
