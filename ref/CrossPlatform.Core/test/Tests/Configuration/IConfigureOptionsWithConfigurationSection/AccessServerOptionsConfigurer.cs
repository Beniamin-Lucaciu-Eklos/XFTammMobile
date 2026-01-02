using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Tests.App;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class AccessServerOptionsConfigurer : TrnDIOptionsConfigurer<AccessServerOptions>
{
    public AccessServerOptionsConfigurer(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override void OnConfigure(AccessServerOptions accessServerOptions, IServiceProvider scopedProvider)
    {
        var application = scopedProvider.GetRequiredService<IApplicationStub>();

        var accounts = new List<AccessServerAccount>();

        accounts.Add(new AccessServerAccount { Addr = "Pippo" });
        accounts.Add(new AccessServerAccount { Addr = "Pluto" });

        accessServerOptions.AccessServerMembers = accounts;

        application.RootConfigurationProvider.Set(AccessServerOptions.SectionKey, accessServerOptions);
    }
}
