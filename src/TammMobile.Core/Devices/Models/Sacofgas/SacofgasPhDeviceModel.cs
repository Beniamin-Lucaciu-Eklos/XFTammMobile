using TammMobile.Core.Devices.Models.Cpl;
using TammMobile.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices.Models.Tecnosystem
{
    public class SacofgasPhDeviceModel : CplConcordiaEGDeviceModel
    {
        public SacofgasPhDeviceModel()
            : base()
        {
            Service = MdmServiceKind.Gas;
            ManufacturerDescription = TMManufacturer.SACOFGAS;
            Kind = DeviceModelKind.SacofgasPh;
            _swFeature = TMSwFeatureCodes.Model_SacofgasPh_X047;
        }
    }
}
