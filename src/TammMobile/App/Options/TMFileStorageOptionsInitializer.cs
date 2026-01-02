using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using TammMobile.Core.App;
using TammMobile.Core.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace TammMobile.App;

public class TMFileStorageOptionsInitializer : ITrnDIInitializeService
{
    public const string ApplicationFolderName = "TAMM";

    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ITMApplication>();
        var optionsSingleton = application.Services.GetRequiredService<ITrnOptionsSingleton<TMFileStorageOptions>>();
        var options = optionsSingleton.Value;
        var platformService = application.PlatformService;

        options.AppPath = Path.Combine(platformService.ExternalStoragePath, ApplicationFolderName);
        Directory.CreateDirectory(options.AppPath);

        options.PersistentPath = options.AppPath;

        options.TemporaryPath = Path.Combine(options.AppPath, "Temp");
        Directory.CreateDirectory(options.TemporaryPath);

        options.LogPath = Path.Combine(options.AppPath, "Log");
        Directory.CreateDirectory(options.LogPath);

        options.DatabasePath = Path.Combine(options.AppPath, "Db");
        Directory.CreateDirectory(options.DatabasePath);

        options.DiagnosticsSettingsPathFileName = Path.Combine(options.DatabasePath, $"{TMAppOptions.ApplicationName}.json");

        options.ImportPath = Path.Combine(options.AppPath, "Import");
        Directory.CreateDirectory(options.ImportPath);

        options.ExportPath = Path.Combine(options.AppPath, "Export");
        Directory.CreateDirectory(options.ExportPath);

        options.ExportDeviceDataPath = Path.Combine(options.ExportPath, "DeviceData");
        Directory.CreateDirectory(options.ExportDeviceDataPath);

        options.FirmwarePath = Path.Combine(options.AppPath, "Firmware");
        Directory.CreateDirectory(options.FirmwarePath);

        options.DevicesMapsPath = Path.Combine(options.AppPath, "Devices", "Maps");
        Directory.CreateDirectory(options.DevicesMapsPath);

        options.DevicesWdbPath = Path.Combine(options.AppPath, "Devices", "Wdb");
        Directory.CreateDirectory(options.DevicesWdbPath);

        optionsSingleton.NotifyChange();
    }
}