using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class UpdateDeviceToHesCommandContentV1 : IDeviceInfoCommandContentV1
    {
        public MdmDeviceStatusKind? DeviceStatusKind { get; set; }
    }
}
