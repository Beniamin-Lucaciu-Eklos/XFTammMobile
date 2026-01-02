using Microsoft.Extensions.DependencyInjection;
using System;
using TammMobile.Comm.Enel.SMPR;

namespace TammMobile.iOS.Devices.Enel.SMPR;

public class SMPRiOSLauncherServiceFactory : ISMPRLauncherServiceFactory
{
    private readonly IServiceProvider _serviceProvider;

    public SMPRiOSLauncherServiceFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ISMPRLauncherService Create()
    {
#if !DEBUG_TEST_FEATURES
        return _serviceProvider.GetRequiredService<SMPRiOSLauncherService>();
#else
        var debugOptions = _serviceProvider.GetRequiredService<Core.Debugging.ITMDebugSettingsService>();

        if (debugOptions.IsCommDemo)
        {
            return _serviceProvider.GetRequiredService<SMPRSimulationLauncherService>();
        }
        else
            return _serviceProvider.GetRequiredService<SMPRiOSLauncherService>();
#endif
    }
}