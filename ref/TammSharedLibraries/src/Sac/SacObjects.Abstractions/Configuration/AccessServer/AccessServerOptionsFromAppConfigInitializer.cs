using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SACObjects.Abstractions.Configuration.AccessServer;

public class AccessServerOptionsFromAppConfigInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var options = new AccessServerOptions();

        options.AccessServerMembers = new List<AccessServerAccount>();

        var section = (AccessServerSection)System.Configuration.ConfigurationManager.GetSection(AccessServerOptions.SectionKey);

        if (section is not null)
        {
            foreach (var item in section.AccessServerMembers)
            {
                options.AccessServerMembers.Add(new AccessServerAccount().Acquire((AccessServerAccountElement)item));
            }
        }

        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.RootConfigurationProvider.Set(AccessServerOptions.SectionKey, options);
    }
}
