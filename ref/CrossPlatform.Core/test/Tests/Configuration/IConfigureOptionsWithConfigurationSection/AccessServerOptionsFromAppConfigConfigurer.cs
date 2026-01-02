using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class AccessServerOptionsFromAppConfigConfigurer : TrnDIOptionsConfigurer<AccessServerOptions>
{
    public AccessServerOptionsFromAppConfigConfigurer(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override void OnConfigure(AccessServerOptions accessServerOptions, IServiceProvider scopedProvider)
    {
        accessServerOptions.AccessServerMembers = new List<AccessServerAccount>();

        var section = (AccessServerConfigurationSection)System.Configuration.ConfigurationManager.GetSection(AccessServerOptions.SectionKey);

        if (section is not null)
        {
            foreach (var item in section.AccessServerMembers)
            {
                accessServerOptions.AccessServerMembers.Add(new AccessServerAccount().Acquire((AccessServerAccountElement)item));
            }
        }
    }
}
