using Microsoft.Extensions.DependencyInjection;
using System;
using TammMobile.Comm.Enel.SMPR;

namespace TammMobile.Droid.Devices.Enel.SMPR
{
    public class SMPRAndroidLauncherServiceFactory : ISMPRLauncherServiceFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public SMPRAndroidLauncherServiceFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public ISMPRLauncherService Create()
        {
#if !DEBUG_TEST_FEATURES
            return _serviceProvider.GetRequiredService<SMPRAndroidLauncherService>();
#else
            var debugOptions = _serviceProvider.GetRequiredService<Core.Debugging.ITMDebugSettingsService>();

            if (debugOptions.IsCommDemo)
            {
                return _serviceProvider.GetRequiredService<SMPRSimulationLauncherService>();
            }
            else
                return _serviceProvider.GetRequiredService<SMPRAndroidLauncherService>();
#endif
        }
    }
}