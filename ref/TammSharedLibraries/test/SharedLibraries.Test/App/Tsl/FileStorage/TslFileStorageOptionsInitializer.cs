using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TslFileStorageOptionsInitializer : ITrnDIInitializeService
{
    public const string ApplicationFolderName = $"{nameof(TslApplicationFake)}Folder";
    private static readonly Assembly ExecutingAssembly = Assembly.GetExecutingAssembly();
    private static readonly string AppPath = ExecutingAssembly.GetPath();

    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new TslFileStorageOptions();

        options.AppPath = Path.Combine(AppPath, ApplicationFolderName);
        Directory.CreateDirectory(options.AppPath);

        options.TemporaryPath = Path.Combine(options.AppPath, "Temp");
        Directory.CreateDirectory(options.TemporaryPath);

        options.PersistentPath = options.AppPath;

        var application = serviceProvider.GetRequiredService<ITslApplicationFake>();
        application.RootConfigurationProvider.Set(TslFileStorageOptions.SectionKey, options);
    }
}