using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmEndDeviceConfigurationKind
    {
        SystemTitle,
        MacAddress,
        ManagementKey,
        InitializationKey,
    }
}
