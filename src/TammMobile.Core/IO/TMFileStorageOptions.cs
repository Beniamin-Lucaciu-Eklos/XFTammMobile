using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.IO;

namespace TammMobile.Core.IO;

public class TMFileStorageOptions : TrnMobileFileStorageOptions<TMFileStorageOptions>,
                                        ITrnAcquireService<TMFileStorageOptions>,
                                        ITrnCloneService<TMFileStorageOptions>
{
    public override TMFileStorageOptions Acquire(TMFileStorageOptions other)
    {
        if (other is not null && other != this)
        {
            base.Acquire(other);

            DiagnosticsSettingsPathFileName = other.DiagnosticsSettingsPathFileName;
            ImportPath = other.ImportPath;
            ExportPath = other.ExportPath;
            ExportDeviceDataPath = other.ExportDeviceDataPath;
            FirmwarePath = other.FirmwarePath;
            DevicesMapsPath = other.DevicesMapsPath;
            DevicesWdbPath = other.DevicesWdbPath;
        }

        return this;
    }

    public string DiagnosticsSettingsPathFileName { get; set; }

    public string ImportPath { get; set; }

    public string ExportPath { get; set; }

    public string ExportDeviceDataPath { get; set; }

    public string FirmwarePath { get; set; }

    public string DevicesMapsPath { get; set; }

    public string DevicesWdbPath { get; set; }
}
