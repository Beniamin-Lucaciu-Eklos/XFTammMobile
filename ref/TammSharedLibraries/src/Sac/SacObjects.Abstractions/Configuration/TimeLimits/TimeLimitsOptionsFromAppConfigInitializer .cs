using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SACObjects.Abstractions.Configuration.TimeLimits;

public class TimeLimitsOptionsFromAppConfigInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new TimeLimitsOptions();

        options.Limits = new List<TimeLimits>();

        var section = (TimeLimitsSection)System.Configuration.ConfigurationManager.GetSection(TimeLimitsOptions.SectionKey);

        if (section is not null)
        {
            foreach (var item in section.Limits)
            {
                options.Limits.Add(new TimeLimits().Acquire((TimeLimitsElement)item));
            }
        }

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(TimeLimitsOptions.SectionKey, options);
    }
}
