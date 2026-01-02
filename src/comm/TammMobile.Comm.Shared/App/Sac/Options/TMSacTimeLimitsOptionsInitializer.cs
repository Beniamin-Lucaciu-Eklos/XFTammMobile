using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.TimeLimits;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacTimeLimitsOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new TimeLimitsOptions();

        options.Limits = new List<TimeLimits>
        {
            new TimeLimits
            {
                Id = "1", Disco = "0000", Type = "GPRS", UpperLimitOfMinutes = 30, LowerLimitOfMinutes = 10
            },
            new TimeLimits
            {
                Id = "2", Disco = "0000", Type = "NBIOT", UpperLimitOfMinutes = 30, LowerLimitOfMinutes = 10
            },
            new TimeLimits
            {
                Id = "3", Disco = "0000", Type = "RF", UpperLimitOfMinutes = 30, LowerLimitOfMinutes = 10
            }
        };

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(TimeLimitsOptions.SectionKey, options, reload: false);
    }
}
