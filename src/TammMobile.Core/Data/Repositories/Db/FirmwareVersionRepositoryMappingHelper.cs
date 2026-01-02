using TammMobile.Core.BL.LocalStore;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Data
{
    public static class FirmwareVersionRepositoryMappingHelper
    {
        public static void MapDbFirmwareVersion(string firmwarePath, string idn, DeviceModelKind modelName, DbFirmwareVersion firmwareVersion, ITrnLogger logger)
        {
            if (modelName != DeviceModelKind.Undefined && !firmwareVersion.ImageFileName.IsNullOrEmpty())
            {
                FirmwareVersionsFolderManager mgr = new FirmwareVersionsFolderManager(firmwarePath, logger);
                firmwareVersion.ImagePathFileName = mgr.BuildStorePathFileName(idn, modelName, firmwareVersion.ImageFileName);
                firmwareVersion.IsFirmwareImageDownloaded = mgr.ExistsFile(idn, modelName, firmwareVersion.ImageFileName);
            }
            else
            {
                firmwareVersion.ImagePathFileName = firmwareVersion.ImageFileName;
                firmwareVersion.IsFirmwareImageDownloaded = false;
            }
        }

    }
}
