using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Text.Json;
using TammMobile.Core.App;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace TammMobile.App;

public class TMDiagnosticsOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ITMApplication>();
        var optionsSingleton = application.Services.GetRequiredService<ITrnOptionsSingleton<TMDiagnosticsOptions>>();
        var options = optionsSingleton.Value;

        var svcFileStorageOptions = serviceProvider.GetRequiredService<ITMFileStorageOptionsService>();
        var pathFileName = svcFileStorageOptions.DiagnosticsSettingsPathFileName;

        try
        {
            string json = File.ReadAllText(pathFileName);
            var jsonOptions = new JsonSerializerOptions().Default(true).WithPrivateFields();
            jsonOptions.PropertyNameCaseInsensitive = true;
            var fileOptions = json.DeserializeJson<TMDiagnosticsOptions>(jsonOptions);
            options.Acquire(fileOptions);
        }
        catch (Exception ex)
        {
            _ = ex;
            options.LogTags.SetAllFlags();
            options.LogTags.SetFlag(TMLogTag.None, true);
            options.LogTags.SetFlag(TMLogTag.Navigation, false);
            options.LogTags.SetFlag(TMLogTag.Validation, false);
            options.LogTags.SetFlag(TMLogTag.TaskExecution, false);
            options.LogTags.SetFlag(TMLogTag.DeviceBackground, false);
            options.LogTags.SetFlag(TMLogTag.DeviceIO, false);
            options.LogTags.SetFlag(TMLogTag.Binding, false);

            string json = options.SerializeAsJson(new JsonSerializerOptions().Default(true));
            File.WriteAllText(pathFileName, json);
        }

        optionsSingleton.NotifyChange();
    }
}