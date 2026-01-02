using Microsoft.Extensions.DependencyInjection;
using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.Services;
using SACObjects.Communications;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class SacAppBuilderFake : SacAppBuilder
{
    public SacAppBuilderFake()
        : base(new ServiceCollection(), new SacPlatformService(), true)
    {
    }

    protected override void Configure(ISacApplication application)
    {
        base.Configure(application);

        LoggerManager.Adapter = new TUFLoggerManagerAdapter();

        Services.AddDateTimeService(sp => new DateTimeService())
                .AddSharedDataStoreDefaults()
                .AddPersistentStoreDefaults()
                .AddSacRedis<SacRedisFake>()
                .AddDataStore(sp => new RedisDataStore(sp.GetRequiredService<ISacRedis>()))
                .AddDalDefaults()
                .AddCommonDefaults()
                .AddCommunicationsDefaults();
    }
}