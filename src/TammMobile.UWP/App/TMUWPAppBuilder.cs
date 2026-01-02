using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TammMobile.App;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.App;
using TammMobile.UWP.Devices.Enel.SMPR;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.UWP;

public class TMUWPAppBuilder : TMAppBuilder
{
    public TMUWPAppBuilder(ITMPlatformService platformService, bool isAppToApp)
        : base(platformService, isAppToApp)
    {
    }

    public new TMApplication Build()
    {
        return (TMApplication)base.Build();
    }

    protected override void InitializeTsm()
    {
        global::Tsm.Uwp.TsmFactory.Create();
    }

    protected override void ConfigureServices(ITMApplication application, IServiceCollection services)
    {
        base.ConfigureServices(application, services);

        services.TryAddTransient<ITrnBundleFactory, SMPRUWPBundleFactory>();

#if DEBUG_TEST_FEATURES
        services.AddSingleton<ISMPRLauncherService, SMPRSimulationLauncherService>();
        services.AddSingleton<ISMPRSimulationResponseProvider, ViewModels.Devices.Electric.SMPR.Simulation.SMPRSimulationResponseProvider>();
#endif
    }
}
