using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public class TMEnelGetisDeviceModel : TMEnelDeviceModel
    {
        public TMEnelGetisDeviceModel()
            : base(DeviceModelKind.EnelGetis, MdmServiceKind.Electric, TMSwFeatureCodes.Model_EnelGetis_X954)
        {
        }
    }
}
