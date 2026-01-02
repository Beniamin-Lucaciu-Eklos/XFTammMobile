using Microsoft.Extensions.DependencyInjection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TslAppBuilderFake : TrnAppBuilder<ITslPlatformServiceFake, ITslApplicationFake, TslAppOptions, TslAppBuilderFake>
{
    public TslAppBuilderFake()
        : base(new ServiceCollection(), new TslPlatformServiceFake(), true)
    {
    }

    public override ITslApplicationFake Build()
    {
        ITslApplicationFake application = base.BuildCore(new TslApplicationFake(PlatformService));
        return application;
    }

    protected override void Configure(ITslApplicationFake application)
    {
        Services.AddSingleton(typeof(ITslApplicationFake), application);
        Services.AddSingleton(typeof(ITslPlatformServiceFake), PlatformService);

        Services.AddTransient(typeof(ITslDI<>), typeof(TlsDI<>));

        Configuration.AddSource(TslAppOptions.ApplicationName, new TrnMemoryConfigurationSource());

        this.AddAppOptions();

        this.AddFileStorageOptions();

        this.AddResources();

        this.AddLogger();

        this.AddDataSupport();

        this.AddContext();

        this.AddUnitsOfWork();

        Services.TrnDIRegisterAssemblies
        (
            this.GetType()
        );
    }
}