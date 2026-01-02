using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices
{
    public class TMEnelGemisDeviceModel : TMEnelDeviceModel
    {
        public TMEnelGemisDeviceModel()
            : base(DeviceModelKind.EnelGemis, MdmServiceKind.Electric, TMSwFeatureCodes.Model_EnelGemis_X953)
        {
        }
    }
}