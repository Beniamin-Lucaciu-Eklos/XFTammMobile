namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IUpdateOperationalUnitToHesCommandContentExtendedV1 : IOperationalUnitInfoCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
