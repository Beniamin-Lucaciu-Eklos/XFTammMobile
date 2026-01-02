namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IAddOperationalUnitToHesCommandContentExtendedV1 : IOperationalUnitInfoCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
