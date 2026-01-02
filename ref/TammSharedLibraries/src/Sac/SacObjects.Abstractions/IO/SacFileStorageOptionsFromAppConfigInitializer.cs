using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using AppConfig = System.Configuration.ConfigurationManager;

namespace SACObjects.Abstractions.IO;

public class SacFileStorageOptionsFromAppConfigInitializer : ITrnDIInitializeService
{
    public const string ApplicationFolderName = $"{nameof(SacApplication)}Folder";
    private static readonly Assembly ExecutingAssembly = Assembly.GetExecutingAssembly();
    private static readonly string AppPath = ExecutingAssembly.GetPath();

    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new SacFileStorageOptions();
        options.AppPath = Path.Combine(AppPath, ApplicationFolderName);
        Directory.CreateDirectory(options.AppPath);
        options.PersistentPath = options.AppPath;
        options.TemporaryPath = Path.Combine(options.AppPath, "Temp");
        Directory.CreateDirectory(options.TemporaryPath);

        options.PdrStorePath = AppConfig.AppSettings[SacFileStorageOptions.KEY_PDRSTOREFOLDER];
        options.ResultsPath = AppConfig.AppSettings[SacFileStorageOptions.KEY_RESULTSFOLDER];
        options.CommunicationsPath = AppConfig.AppSettings[SacFileStorageOptions.KEY_COMMUNICATIONSFOLDER];
        options.DirectivesPath = AppConfig.AppSettings[SacFileStorageOptions.KEY_DIRECTIVESFOLDER];
        options.NetworkPath = AppConfig.AppSettings[SacFileStorageOptions.KEY_NETWORKFOLDER];
        options.PushPath = AppConfig.AppSettings[SacFileStorageOptions.KEY_PUSHFOLDER];
        options.CommandsPath = AppConfig.AppSettings[SacFileStorageOptions.KEY_COMMANDFOLDER];
        options.AfterNotifyAction = AppConfig.AppSettings[SacFileStorageOptions.KEY_AFTERNOTIFYACTION];

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(SacFileStorageOptions.SectionKey, options);
    }
}