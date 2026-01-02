namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IUpdateDeviceToSupplyPointLinkToHesCommandContentExtendedV1 : IDeviceToSupplyPointLinkInfoCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
