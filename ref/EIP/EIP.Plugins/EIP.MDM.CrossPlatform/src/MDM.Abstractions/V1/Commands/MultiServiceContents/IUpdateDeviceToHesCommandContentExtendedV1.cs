namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IUpdateDeviceToHesCommandContentExtendedV1 : IDeviceInfoCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
