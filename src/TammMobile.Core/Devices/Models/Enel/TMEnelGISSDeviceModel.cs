using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public class TMEnelGissDeviceModel : TMEnelDeviceModel
    {
        public TMEnelGissDeviceModel()
            : base(DeviceModelKind.EnelGiss, MdmServiceKind.Electric, TMSwFeatureCodes.Model_EnelGiss_X952)
        {
        }
    }
}