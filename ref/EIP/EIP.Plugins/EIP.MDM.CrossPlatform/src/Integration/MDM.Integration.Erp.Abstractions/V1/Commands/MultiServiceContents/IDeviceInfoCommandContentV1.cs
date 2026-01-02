namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IDeviceInfoCommandContentV1 : ICommandContent
    {
        MdmDeviceStatusKind? DeviceStatusKind { get; set; }
    }
}
