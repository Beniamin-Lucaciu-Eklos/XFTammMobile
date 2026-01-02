using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Tests.App;

public class FileStorageOptionsInitializerStub : ITrnDIInitializeService
{
    public const string ApplicationFolderName = $"{nameof(ApplicationStub)}Folder";
    private static readonly Assembly ExecutingAssembly = Assembly.GetExecutingAssembly();
    private static readonly string AppPath = ExecutingAssembly.GetPath();

    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new FileStorageOptionsStub();

        options.AppPath = Path.Combine(AppPath, ApplicationFolderName);
        Directory.CreateDirectory(options.AppPath);

        options.PersistentPath = options.AppPath;

        options.TemporaryPath = Path.Combine(options.AppPath, "Temp");
        Directory.CreateDirectory(options.TemporaryPath);

        var application = serviceProvider.GetRequiredService<IApplicationStub>();
        application.RootConfigurationProvider.Set(FileStorageOptionsStub.SectionKey, options);
    }
}