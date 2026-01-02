using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications;
using SharedDataStore;
using System;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.App;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace TammMobile.App;

public static class TMServiceCollectionForSacExtensions
{
    public static IServiceCollection AddSac(this IServiceCollection services, ITrnConfiguration configuration)
    {
        var sacPlatformService = new SacPlatformService();
        var sacApplication = new SacApplication(sacPlatformService, false);

        services.AddSingleton<ISacApplication>(sp => sacApplication)
                .AddSingleton(typeof(ISacPlatformService), sacPlatformService)
                .TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TMSacInitializer>());

        var sacRedis = new Lazy<ITMSacRedis>(() => new TMSacRedis());

        services
                .AddAppOptions(configuration, sp => new TMSacAppOptionsInitializer())
                .AddFileStorageOptions(configuration, sp => new TMSacFileStorageOptionsInitializer())
                .AddAccessServerOptions(configuration, sp => new TMSacAccessServerOptionsInitializer())
                .AddWebApiSenderOptions(configuration, sp => new TMSacWebApiSenderOptionsInitializer())
                .AddWebApiLoginClientOptions(configuration, sp => new TMSacWebApiLoginClientOptionsInitializer())
                .AddWebApiClientOptions(configuration, sp => new TMSacWebApiClientOptionsInitializer())
                .AddTimeLimitsOptions(configuration, sp => new TMSacTimeLimitsOptionsInitializer())
                .AddDateTimeService(sp => new TMDateTimeService())
                .AddSacRedis(sp => sacRedis.Value)
                .AddDataStore(sp => new RedisDataStore(sp.GetRequiredService<ISacRedis>()))
                .AddSharedDataStoreDefaults()
                .AddPersistentStoreDefaults()
                .AddDalDefaults()
                .AddCommonDefaults()
                .AddCommunicationsDefaults();

        services.AddSingleton<ITMSacRedis>(sp => sacRedis.Value);

        services.AddTransient<IFirmwareCache, TMSacFirmwareCache>();

        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TMSacFinalizeLoadingOptionsInitializer>());

        return services;
    }

    public static IServiceCollection AddSharedDataStoreDefaults(this IServiceCollection services)
    {
        services
                .AddStrategyResultLite<TMSacStrategyResultLite>()
                .AddStrategyResultFactory<TMSacStrategyResultFactory>()
                .AddStatusCommand<TMSacStatusCommand>()
                .AddNetworkDetections<TMSacNetworkDetections>();

        return services;
    }

    public static IServiceCollection AddPersistentStoreDefaults(this IServiceCollection services)
    {
        services
                .AddLastKnownValueTimestamp<TMSacLastKnownValueTimestamp>()
                .AddRegistryReader(sp => TMSacStore.RegistryReader)
                .AddRegistryWriter(sp => TMSacStore.RegistryWriter);

        return services;
    }

    public static IServiceCollection AddDalDefaults(this IServiceCollection services)
    {
        services
                .AddComandiDB<TMSacComandiDBProxy>()
                .AddLKVTDB<TMSacLKVTDBProxy>()
                .AddFirmwareDB<TMSacFirmwareDBProxy>();

        return services;
    }

    public static IServiceCollection AddCommonDefaults(this IServiceCollection services)
    {
        services.AddFRMW<TMSacFRMW>();
        return services;
    }

    public static IServiceCollection AddCommunicationsDefaults(this IServiceCollection services)
    {
        services
                .AddPdrInfoSource<TMSacInfoSourceForReceivingService>()

                .AddCacheReader<TMSacCacheReaderProxy>()
                .AddModemPoolManager<TMSacModemPoolManagerProxy>()

                .AddSocketDeviceFactory<TMSacSocketDeviceFactory>()
                .AddSocketDeviceWrapperFactory<TMSacSocketDeviceWrapperFactory>()
                .AddNmsNetworkManagerFactory<TMSacNmsNetworkManagerFactory>()
                .AddNmsEnroller<TMSacNmsEnrollerProxy>()
                .AddDisconnectionProfiles<DisconnectionProfiles>();

        services.AddSingleton<TMSacPdrInfoSourceEx>();

        services.AddSingleton<ITMPdrInfoSourceEx>(sp => sp.GetRequiredService<TMSacPdrInfoSourceEx>());

        return services;
    }
}