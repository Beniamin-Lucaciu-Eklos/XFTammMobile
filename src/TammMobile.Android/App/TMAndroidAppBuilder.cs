using Microsoft.Extensions.DependencyInjection;
using TammMobile.App;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.App;
using TammMobile.Droid.Devices.Enel.SMPR;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Droid.App;

public class TMAndroidAppBuilder : TMAppBuilder
{
    public TMAndroidAppBuilder(ITMPlatformService platformService, bool isAppToApp)
        : base(platformService, isAppToApp)
    {
    }

    public new TMApplication Build()
    {
        var xamarinApplication = new TMAndroidApplication(PlatformService, IsAppToApp);
        TMApplication application = (TMApplication)base.BuildCore(xamarinApplication);
        return application;
    }

    protected override void InitializeTsm()
    {
        global::Tsm.Android.TsmFactory.Create();
    }

    protected override void ConfigureServices(ITMApplication application, IServiceCollection services)
    {
        base.ConfigureServices(application, services);

        services.AddTransient<ITrnBundleFactory, SMPRAndroidBundleFactory>();

#if DEBUG_TEST_FEATURES
        services.AddSingleton<SMPRSimulationLauncherService>();
        services.AddSingleton<ISMPRSimulationResponseProvider, ViewModels.Devices.Electric.SMPR.Simulation.SMPRSimulationResponseProvider>();
#endif

        services.AddSingleton<SMPRAndroidLauncherService>();
        services.AddTransient<ISMPRLauncherServiceFactory, SMPRAndroidLauncherServiceFactory>();
        services.AddTransient<ISMPRLauncherService>(sp => sp.GetRequiredService<ISMPRLauncherServiceFactory>().Create());
    }
}
