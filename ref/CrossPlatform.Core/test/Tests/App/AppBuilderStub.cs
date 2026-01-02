using Microsoft.Extensions.DependencyInjection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Tests.App;

public class AppBuilderStub : TrnAppBuilder<IPlatformServiceStub, IApplicationStub, AppOptionsStub, AppBuilderStub>
{
    public AppBuilderStub()
        : base(new ServiceCollection(), new PlatformServiceStub(), true)
    {
    }

    public override IApplicationStub Build()
    {
        IApplicationStub application = base.BuildCore(new ApplicationStub(PlatformService));
        return application;
    }

    protected override void Configure(IApplicationStub application)
    {
        Services.AddSingleton(typeof(IApplicationStub), application);
        Services.AddSingleton(typeof(IPlatformServiceStub), PlatformService);

        Services.AddTransient(typeof(IDIStub<>), typeof(DIStub<>));

        Configuration.AddSource(AppOptionsStub.ApplicationName, new TrnMemoryConfigurationSource());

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