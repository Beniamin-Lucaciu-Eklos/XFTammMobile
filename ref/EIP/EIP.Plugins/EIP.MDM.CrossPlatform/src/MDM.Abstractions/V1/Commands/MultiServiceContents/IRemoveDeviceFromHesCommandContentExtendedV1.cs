namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IRemoveDeviceFromHesCommandContentExtendedV1 : IRemoveDeviceFromHesCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
