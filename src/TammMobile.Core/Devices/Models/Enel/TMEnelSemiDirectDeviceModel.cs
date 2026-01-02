using TammMobile.Core.Devices.Models;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public class TMEnelSemiDirectDeviceModel : TMEnelDeviceModel
    {
        public TMEnelSemiDirectDeviceModel()
            : base(DeviceModelKind.EnelSemiDirect, MdmServiceKind.Electric)
        {
        }
    }
}