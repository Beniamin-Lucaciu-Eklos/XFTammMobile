namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IAddDeviceToSupplyPointLinkToHesCommandContentExtendedV1 : IDeviceToSupplyPointLinkInfoCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
