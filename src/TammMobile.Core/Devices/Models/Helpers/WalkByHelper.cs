using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Devices.Models.Helpers
{
    public static class WalkByHelper
    {
        public static string GetManufacturerIDByLdn(string ldn)
        {
            return ldn.SubstringSafe(0, 3);
        }

        public static bool IsDeviceLicensed(string ldn, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            bool isLicensed = false;

            var manufacturerID = GetManufacturerIDByLdn(ldn);

            if (!manufacturerID.IsNullOrEmpty())
            {
                if (manufacturerID == KnownDeviceModels.ManufacturerFiorentini)
                {
                    isLicensed = softwareSettings.IsEnabled(companyId, MdmSwSettingConstants.TammMobileModuleCodeForRemoteReadingManagementForWalkByDriveByWMBusOMSWaterMeter)
                                || softwareSettings.IsEnabled(companyId, MdmSwSettingConstants.TammMobileModuleCodeForRemoteReadingOfWMBusOMSWaterMeterInWalkByDriveByOEM);
                }
                else
                {
                    isLicensed = softwareSettings.IsEnabled(companyId, MdmSwSettingConstants.TammMobileModuleCodeForRemoteReadingManagementForWalkByDriveByWMBusOMSWaterMeter);
                }
            }

            return isLicensed;
        }
    }
}
