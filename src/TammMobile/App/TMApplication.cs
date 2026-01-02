using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using TammMobile.Core.App;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.IO;
using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Xamarin.Forms;

namespace TammMobile.App;

public class TMApplication : TrnMobileApplication, ITMApplication
{
    private readonly Lazy<ITrnConfigurationProvider> _rootProvider;
    private readonly Lazy<ITMAppOptionsService> _options;
    private readonly Lazy<ITMFileStorageOptionsService> _fileStorageOptions;
    private readonly Lazy<ITMSoftwareOptionsService> _softwareOptions;
    private readonly Lazy<ITMDiagnosticsSettingsService> _diagnosticsOptions;
    private readonly Lazy<ITMSacRedis> _sacRedis;
#if DEBUG_TEST_FEATURES
    private readonly Lazy<Core.Debugging.ITMDebugSettingsService> _debugOptions;
#endif
    public new static TMApplication Current => Application.Current as TMApplication;

    /* 
     * The Xamarin Forms XAML Previewer in Visual Studio uses System.Activator.CreateInstance.
     * This imposes a limitation in which the App class must have a default constructor. 
     * App(IPlatformInitializer initializer = null) cannot be handled by the Activator.
     */
    public TMApplication()
        : this(default, false)
    {
    }

    public TMApplication(ITMPlatformService platformService, bool isAppToApp)
        : base(platformService, isAppToApp)
    {
        _rootProvider = new Lazy<ITrnConfigurationProvider>(() => Configuration.GetProvider(TMAppOptions.ApplicationName));
        _options = new Lazy<ITMAppOptionsService>(() => Services.GetRequiredService<ITMAppOptionsService>());
        _fileStorageOptions = new Lazy<ITMFileStorageOptionsService>(() => Services.GetRequiredService<ITMFileStorageOptionsService>());
        _softwareOptions = new Lazy<ITMSoftwareOptionsService>(() => Services.GetRequiredService<ITMSoftwareOptionsService>());
        _diagnosticsOptions = new Lazy<ITMDiagnosticsSettingsService>(() => Services.GetRequiredService<ITMDiagnosticsSettingsService>());
        _sacRedis = new Lazy<ITMSacRedis>(() => Services.GetRequiredService<ITMSacRedis>());

#if DEBUG_TEST_FEATURES
        _debugOptions = new Lazy<Core.Debugging.ITMDebugSettingsService>(() => Services.GetRequiredService<Core.Debugging.ITMDebugSettingsService>());
#endif

        AppToApp = new AppToApp(this);
    }

    public async Task RunAsync()
    {
        //TMBL [SHARING]
        string mode = IsAppToApp ? "AppToApp" : "Stand-alone";
        var payload = new { InstanceId = InstanceId, Version = Options.Version.FullVersion, Mode = mode };
        Logger.WriteEntry(new TMLogEntry(TMLogDetail.Start, null, null, payload, TMLogTag.ApplicationStart));

        await Services.GetRequiredService<ITrnNavigationService>().NavigateToStartPageAsync();
    }

    public ITrnConfigurationProvider RootConfigurationProvider => _rootProvider.Value;

    public new ITMAppOptionsService Options => _options.Value;

    public new ITMFileStorageOptionsService FileStorageOptions => _fileStorageOptions.Value;

    public ITMSoftwareOptionsService SoftwareOptions => _softwareOptions.Value;

    public ITMDiagnosticsSettingsService DiagnosticsOptions => _diagnosticsOptions.Value;

#if DEBUG_TEST_FEATURES
    public Core.Debugging.ITMDebugSettingsService DebugOptions => _debugOptions.Value;
#endif

    public new ITMPlatformService PlatformService => (ITMPlatformService)base.PlatformService;

    //equivale a onstop di android
    protected override void OnSleep()
    {
        try
        {
            base.OnSleep();
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
            throw;
        }
    }

    //equivale a OnCreate di Android
    protected override void OnStart()
    {
        try
        {
            base.OnStart();
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
            throw;
        }
    }

    //equivale a OnRestart di android
    protected override void OnResume()
    {
        try
        {
            base.OnResume();
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
            throw;
        }
    }

    public override void Terminate() => PlatformService.Terminate();

    public AppToApp AppToApp { get; private set; }

    public ITMSacRedis SacRedis => _sacRedis.Value;
}