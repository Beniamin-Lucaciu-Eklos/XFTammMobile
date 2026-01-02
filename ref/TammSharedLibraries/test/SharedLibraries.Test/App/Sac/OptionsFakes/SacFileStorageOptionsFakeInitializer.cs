using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.IO;
using System;
using System.IO;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class SacFileStorageOptionsFakeInitializer : ITrnDIInitializeService
{
    public const string ApplicationFolderName = $"{nameof(SacApplication)}Folder";
    private static readonly Assembly ExecutingAssembly = Assembly.GetExecutingAssembly();
    private static readonly string AppPath = ExecutingAssembly.GetPath();

    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new SacFileStorageOptions();

        options.AppPath = Path.Combine(AppPath, ApplicationFolderName);
        Directory.CreateDirectory(options.AppPath);

        options.TemporaryPath = Path.Combine(options.AppPath, "Temp");
        Directory.CreateDirectory(options.TemporaryPath);
        
        options.PersistentPath = options.AppPath;

        options.PdrStorePath = "..\\..\\..\\Deploy\\SACData\\Registries";
        options.ResultsPath = "..\\..\\..\\Deploy\\SACData\\Results";
        options.CommunicationsPath = "..\\..\\..\\Deploy\\SACData\\Communications";
        options.DirectivesPath = "..\\..\\..\\Deploy\\SACData\\Directives";
        options.NetworkPath = "..\\..\\..\\Deploy\\SACData\\Network";
        options.PushPath = "..\\..\\..\\Deploy\\SACData\\Pushes";
        options.CommandsPath = "..\\..\\..\\Deploy\\SACData\\Commands";

        options.AfterNotifyAction = SacFileStorageOptions.VALUE_MOVE_AFTERNOTIFYACTION;

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(SacFileStorageOptions.SectionKey, options);
    }
}