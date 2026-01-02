using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions;

[ExcludeFromCodeCoverage]
public class SacAppBuilder : TrnAppBuilder<SacPlatformService, ISacApplication, SacAppOptions, SacAppBuilder>
{
    public SacAppBuilder()
        : this(new ServiceCollection(), new SacPlatformService(), true)
    {
    }

    public SacAppBuilder(ServiceCollection services, SacPlatformService platformService, bool useDefaults)
        : base(services, platformService, useDefaults)
    {
    }

    public override ISacApplication Build()
    {
        ISacApplication application = base.BuildCore(new SacApplication(PlatformService, false));
        return application;
    }

    protected override void Configure(ISacApplication application)
    {
        Services.AddSingleton(typeof(ISacApplication), application);
        Services.AddSingleton(typeof(ISacPlatformService), PlatformService);

        Configuration.AddSource(SacAppOptions.ApplicationName, new TrnMemoryConfigurationSource());
    }
}
