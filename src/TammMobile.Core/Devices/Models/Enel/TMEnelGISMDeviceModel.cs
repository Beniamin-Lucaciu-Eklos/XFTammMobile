using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public class TMEnelGismDeviceModel : TMEnelDeviceModel
    {
        public TMEnelGismDeviceModel()
            : base(DeviceModelKind.EnelGism, MdmServiceKind.Electric, TMSwFeatureCodes.Model_EnelGism_X950)
        {
        }
    }
}