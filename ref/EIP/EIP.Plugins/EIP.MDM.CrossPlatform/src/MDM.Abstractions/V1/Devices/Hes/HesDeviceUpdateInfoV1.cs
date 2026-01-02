using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes
{
    [ExcludeFromCodeCoverage]
    public class HesDeviceUpdateInfoV1 : HesDeviceMainInfoV1
    {
        public HesDeviceUpdateInfoV1()
        {
        }

        public HesDeviceUpdateInfoV1(HesDeviceMainInfoV1 mainInfo) : base(mainInfo)
        {
        }
    }
}
