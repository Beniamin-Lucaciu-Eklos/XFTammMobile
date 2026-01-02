using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class AddDeviceToHesCommandContentV1 : IDeviceInfoCommandContentV1
    {
        public MdmDeviceStatusKind? DeviceStatusKind { get; set; }
    }
}
