namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IRemoveDeviceToSupplyPointLinkFromHesCommandContentExtendedV1 : IRemoveDeviceToSupplyPointLinkFromHesCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
