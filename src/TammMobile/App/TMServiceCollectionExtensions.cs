using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TammMobile.Comm;
using TammMobile.Comm.Device;
using TammMobile.Comm.Physical;
using TammMobile.Core.App;
using TammMobile.Core.Comm;
using TammMobile.Core.Data;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.IO;
using TammMobile.Core.Services.Db;
using TammMobile.Core.Services.Tsm;
using TammMobile.Core.Services.Web;
using TammMobile.Core.SoftwareOptions;
using TammMobile.Services;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Data.Sqlite;
using Terranova.CrossPlatform.Mobile.Core.App;

namespace TammMobile.App;

public static class TMServiceCollectionExtensions
{
    public static IServiceCollection AddPhysicalLayer(this IServiceCollection services)
    {
#if DEBUG_TEST_FEATURES
        services.AddTransient<PhysicalLayerFake>();
#endif
        services.AddTransient<PhysicalLayer>();
        services.AddTransient<IPhysicalLayerFactory, PhysicalLayerFactory>();
        services.AddTransient<IPhysicalLayer>(sp => sp.GetRequiredService<IPhysicalLayerFactory>().Create());

        return services;
    }

    public static IServiceCollection AddDeviceCommunication(this IServiceCollection services)
    {
#if DEBUG_TEST_FEATURES
        //services.AddTransient<ITSMTestService,TSMTestService>();
#endif
        services.AddTransient<ITsmService, TsmService>();

        services.AddTransient<IDeviceAdapterFactory, DeviceAdapterFactory>();

        services.AddSingleton<IDeviceCommContext, DeviceCommContext>();

        return services;
    }

    public static IServiceCollection AddDbService(this IServiceCollection services)
    {
#if DEBUG_TEST_FEATURES
        services.AddTransient<DbServiceFake>();
#endif
        services.AddTransient<DbService>();
        services.AddTransient<IDbServiceFactory, DbServiceFactory>();
        services.AddTransient<IDbService>(sp => sp.GetRequiredService<IDbServiceFactory>().Create());

        return services;
    }

    public static IServiceCollection AddAppOptions(this IServiceCollection services)
    {
        services.AddOptionsSingleton<TMAppOptions>();

        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TMAppOptionsInitializer>());
        services.AddSingleton<ITMAppOptionsService, TMAppOptionsService>();
        services.AddSingleton<ITrnAppOptionsService>(sp => sp.GetRequiredService<ITMAppOptionsService>());
        services.AddSingleton<ITrnMobileAppOptionsService>(sp => sp.GetRequiredService<ITMAppOptionsService>());

        return services;
    }

    public static IServiceCollection AddFileStorageOptions(this IServiceCollection services, ITrnConfiguration configuration)
    {
        services.AddOptionsSingleton<TMFileStorageOptions>();
        services.AddSingleton<ITMFileStorageOptionsService, TMFileStorageOptionsService>();
        services.AddSingleton<ITrnFileStorageOptionsService>(sp => sp.GetRequiredService<ITMFileStorageOptionsService>());
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TMFileStorageOptionsInitializer>());

        return services;
    }

    public static IServiceCollection AddSoftwareOptions(this IServiceCollection services, ITrnConfiguration configuration)
    {
        services.AddOptionsSingleton<TMSoftwareOptions>();
        services.AddSingleton<ITMSoftwareOptionsService, TMSoftwareOptionsService>();

        return services;
    }

    public static IServiceCollection AddDiagnosticsOptions(this IServiceCollection services, ITrnConfiguration configuration)
    {
        services.AddOptionsSingleton<TMDiagnosticsOptions>();
        services.AddSingleton<ITMDiagnosticsSettingsService, TMDiagnosticsOptionsService>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TMDiagnosticsOptionsInitializer>());

        return services;
    }

    public static IServiceCollection AddDataSupportOptions(this IServiceCollection services, ITrnConfiguration configuration)
    {
        services.Configure<TrnDataSupportOptions>(TMDataSupportOptionsService.SqLiteDbSectionKey,
                                                            configuration.GetSection(TMDataSupportOptionsService.SqLiteDbSectionKey));

        services.AddSingleton<ITMDataSupportOptionsServiceFactory, TMDataSupportOptionsServiceFactory>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TMDataSupportOptionsInitializer>());

        services.AddScoped<ITrnUndefinedDataSupport, TrnUndefinedDataSupport>();
        services.AddScoped<ITrnSqliteSupport, TrnSqliteSupport>();

        services.AddScoped<ITMDataSupportFactory, TMDataSupportFactory>();
        services.AddScoped<ITrnDataSupportFactory<TMDataSupportOptionsBuilder>, TMDataSupportFactory>();

        return services;
    }

#if DEBUG_TEST_FEATURES
    public static IServiceCollection AddDebugOptions(this IServiceCollection services, ITrnConfiguration configuration)
    {
        services.AddOptionsSingleton<Core.Debugging.TMDebugOptions>();
        services.AddSingleton<Core.Debugging.ITMDebugSettingsService, Core.Debugging.TMDebugOptionsService>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TMDebugOptionsInitializer>());

        return services;
    }
#endif
}
