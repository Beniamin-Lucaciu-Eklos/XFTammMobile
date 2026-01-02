using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Mobile.Core.IO;

namespace TammMobile.Core.IO;

public interface ITMFileStorageOptionsService : ITrnMobileFileStorageOptionsService
{
    string DiagnosticsSettingsPathFileName { get; }

    string ImportPath { get; }

    string ExportPath { get; }

    string ExportDeviceDataPath { get; }

    string FirmwarePath { get; }

    string DevicesMapsPath { get; }

    string DevicesWdbPath { get; }

    new TMFileStorageOptions GetOptions();
}

public class TMFileStorageOptionsService : TrnMobileFileStorageOptionsService<TMFileStorageOptions>, ITMFileStorageOptionsService
{
    public TMFileStorageOptionsService(IOptionsMonitor<TMFileStorageOptions> settings)
        : base(settings)
    {
    }

    public string DiagnosticsSettingsPathFileName => Options.DiagnosticsSettingsPathFileName;

    public string ImportPath => Options.ImportPath;

    public string ExportPath => Options.ExportPath;

    public string ExportDeviceDataPath => Options.ExportDeviceDataPath;

    public string FirmwarePath => Options.FirmwarePath;

    public string DevicesMapsPath => Options.DevicesMapsPath;

    public string DevicesWdbPath => Options.DevicesWdbPath;
}
