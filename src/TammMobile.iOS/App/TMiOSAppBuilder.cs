using Microsoft.Extensions.DependencyInjection;
using TammMobile.App;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.App;
using TammMobile.iOS.Devices.Enel.SMPR;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.iOS.App;

public class TMiOSAppBuilder : TMAppBuilder
{
    public TMiOSAppBuilder(ITMPlatformService platformService, bool isAppToApp)
        : base(platformService, isAppToApp)
    {
    }

    public new TMApplication Build()
    {
        var application = (TMApplication)base.Build();
        return application;
    }

    protected override void InitializeTsm()
    {
        global::Tsm.Ios.TsmFactory.Create();
    }

    protected override void ConfigureServices(ITMApplication application, IServiceCollection services)
    {
        base.ConfigureServices(application, services);

        services.AddTransient<ITrnBundleFactory, SMPRiOSBundleFactory>();

#if DEBUG_TEST_FEATURES
        services.AddSingleton<SMPRSimulationLauncherService>();
        services.AddSingleton<ISMPRSimulationResponseProvider, ViewModels.Devices.Electric.SMPR.Simulation.SMPRSimulationResponseProvider>();
#endif
        services.AddSingleton<SMPRiOSLauncherService>();
        services.AddTransient<ISMPRLauncherServiceFactory, SMPRiOSLauncherServiceFactory>();
        services.AddTransient<ISMPRLauncherService>(sp => sp.GetRequiredService<ISMPRLauncherServiceFactory>().Create());
    }
}
