using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public class TMEnelGesisDeviceModel : TMEnelDeviceModel
    {
        public TMEnelGesisDeviceModel()
            : base(DeviceModelKind.EnelGesis, MdmServiceKind.Electric, TMSwFeatureCodes.Model_EnelGesis_X955)
        {
        }
    }
}