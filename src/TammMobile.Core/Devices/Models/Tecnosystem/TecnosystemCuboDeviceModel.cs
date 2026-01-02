using TammMobile.Core.Devices.Models.Fiorentini;
using TammMobile.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices.Models.Tecnosystem
{
    public class TecnosystemCuboDeviceModel : FiorentiniExplorerPlusDeviceModel
    {
        public TecnosystemCuboDeviceModel()
            : base()
        {
            Service = MdmServiceKind.Gas;
            ManufacturerDescription = TMManufacturer.TECNOSYSTEM;
            Kind = DeviceModelKind.TecnosystemCubo;
            _swFeature = TMSwFeatureCodes.Model_TecnosystemCubo_X049;
        }
    }
}
