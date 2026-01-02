using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Configuration.TimeLimits;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TimeLimitsOptionsFakeInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new TimeLimitsOptions
        {
            Limits = new List<TimeLimits>
            {
                new() { Id = "1", Disco = "0000", UpperLimitOfMinutes = 30, LowerLimitOfMinutes = 10, Type = "GPRS"  },
                new() { Id = "2", Disco = "0000", UpperLimitOfMinutes = 30, LowerLimitOfMinutes = 10, Type = "NBIOT" },
                new() { Id = "3", Disco = "0000", UpperLimitOfMinutes = 30, LowerLimitOfMinutes = 10, Type = "RF"    }
            }
        };

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(TimeLimitsOptions.SectionKey, options);
    }
}
