using TammMobile.Core.Devices.Models;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public class TMEnelDirectDeviceModel : TMEnelDeviceModel
    {
        public TMEnelDirectDeviceModel()
            : base(DeviceModelKind.EnelDirect, MdmServiceKind.Electric)
        {
        }
    }
}