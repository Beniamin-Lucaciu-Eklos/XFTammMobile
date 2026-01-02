using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TammMobile.App;
using TammMobile.Core.App;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Tests.UWP;

public class TMTestsUWPAppBuilder : TMAppBuilder
{
    public TMTestsUWPAppBuilder(ITMPlatformService platformService, bool isAppToApp)
        : base(platformService, isAppToApp)
    {
    }

    public new TMApplication Build()
    {
        return (TMApplication)base.Build();
    }

    protected override void InitializeTsm()
    {
        bool onFileLicense = false;
        global::Tsm.Uwp.TsmFactory.Create(onFileLicense);

#if DEBUG_TEST_FEATURES
        global::Tsm.Tsm.SaveActivationData(global::Tsm.Tsm.ActivationMode.DataCollectorClient,
                                            Core.Services.Tsm.BlackNova.SecretKey(global::Tsm.Tsm.LibraryVersion, global::Tsm.Tsm.ActivationMode.DataCollectorClient));
#endif
        //Tsm.Shared.TsmFactory.Logger = new TammMobile.Core.TsmLogListener();

    }

    protected override void ConfigureServices(ITMApplication application, IServiceCollection services)
    {
        base.ConfigureServices(application, services);

        //services.TryAddTransient<ITrnBundleFactory, SMPRUWPBundleFactory>();

#if DEBUG_TEST_FEATURES
        services.AddSingleton<Comm.Enel.SMPR.ISMPRLauncherService, Comm.Enel.SMPR.SMPRSimulationLauncherService>();
        services.AddSingleton<Comm.Enel.SMPR.ISMPRSimulationResponseProvider, ViewModels.Devices.Electric.SMPR.Simulation.SMPRSimulationResponseProvider>();
#endif
    }
}
