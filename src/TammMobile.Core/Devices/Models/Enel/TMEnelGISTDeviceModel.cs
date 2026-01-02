using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public class TMEnelGistDeviceModel : TMEnelDeviceModel
    {
        public TMEnelGistDeviceModel()
            : base(DeviceModelKind.EnelGist, MdmServiceKind.Electric, TMSwFeatureCodes.Model_EnelGist_X951)
        {
        }
    }
}