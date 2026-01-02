using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PersistentStore;
using SACObjects.Abstractions.Configuration.AccessServer;
using SACObjects.Abstractions.Configuration.TimeLimits;
using SACObjects.Abstractions.Configuration.WebApi.WebApiClients;
using SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;
using SACObjects.Abstractions.Configuration.WebApiSender;
using SACObjects.Abstractions.IO;
using SACObjects.Abstractions.Services;
using SACObjects.Communications;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace SACObjects.Abstractions;

public static class SacServiceCollectionExtensions
{
    public static IServiceCollection AddAppOptions<TInitializeService>(this IServiceCollection services,
                                                                        ITrnConfiguration configuration,
                                                                        Func<IServiceProvider, TInitializeService> implementationFactory)
        where TInitializeService : class, ITrnDIInitializeService
    {
        services.Configure<SacAppOptions>(configuration.GetSection(SacAppOptions.SectionKey));
        services.TryAddSingleton<ITrnAppOptionsService, SacAppOptionsService>();
        services.TryAddSingleton<ISacAppOptionsService, SacAppOptionsService>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService>(implementationFactory));

        return services;
    }

    public static IServiceCollection AddFileStorageOptions<TInitializeService>(this IServiceCollection services,
                                                                                ITrnConfiguration configuration,
                                                                                Func<IServiceProvider, TInitializeService> implementationFactory)
        where TInitializeService : class, ITrnDIInitializeService
    {
        services.Configure<SacFileStorageOptions>(configuration.GetSection(SacFileStorageOptions.SectionKey), b =>
        {
            b.BindNonPublicProperties = true;
        });

        services.TryAddSingleton<ITrnFileStorageOptionsService, SacFileStorageOptionsService>();
        services.TryAddSingleton<ISacFileStorageOptionsService, SacFileStorageOptionsService>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService>(implementationFactory));

        return services;
    }

    public static IServiceCollection AddResources<TResourcesService>(this IServiceCollection services,
                                                                        Func<IServiceProvider, TResourcesService> implementationFactory)
        where TResourcesService : ITrnResourcesService, new()
    {
        services.TryAddSingleton<ITrnResourcesService>(sp =>
        {
            var resources = new TResourcesService();
            var messageBuilder = sp.GetRequiredService<ITrnLogMessageBuilder>();
            messageBuilder.Use(resources);
            resources.Use(() => messageBuilder);

            return resources;
        });

        return services;
    }

    public static IServiceCollection AddAccessServerOptions<TInitializeService>(this IServiceCollection services,
                                                                                ITrnConfiguration configuration,
                                                                                Func<IServiceProvider, TInitializeService> implementationFactory)
        where TInitializeService : class, ITrnDIInitializeService
    {
        services.Configure<AccessServerOptions>(configuration.GetSection(AccessServerOptions.SectionKey));
        services.TryAddSingleton<IAccessServerOptionsService, AccessServerOptionsService>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService>(implementationFactory));

        return services;
    }

    public static IServiceCollection AddWebApiSenderOptions<TInitializeService>(this IServiceCollection services,
                                                                                ITrnConfiguration configuration,
                                                                                Func<IServiceProvider, TInitializeService> implementationFactory)
        where TInitializeService : class, ITrnDIInitializeService
    {
        void configure(string sectionKey) => services.Configure<WebApiSenderOptions>(sectionKey, configuration.GetSection(sectionKey));

        configure(WebApiSenderOptions.MdmSectionKey);
        configure(WebApiSenderOptions.PatavinaSectionKey);
        configure(WebApiSenderOptions.TtsSectionKey);
        configure(WebApiSenderOptions.ChsSectionKey);
        configure(WebApiSenderOptions.TPSManagerSectionKey);
        configure(WebApiSenderOptions.URMSenderSectionKey);
        configure(WebApiSenderOptions.NTMSenderSectionKey);

        services.AddSingleton<IWebApiSenderOptionsServiceFactory, WebApiSenderOptionsServiceFactory>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService>(implementationFactory));

        return services;
    }

    public static IServiceCollection AddWebApiLoginClientOptions<TInitializeService>(this IServiceCollection services,
                                                                                        ITrnConfiguration configuration,
                                                                                        Func<IServiceProvider, TInitializeService> implementationFactory)
        where TInitializeService : class, ITrnDIInitializeService
    {
        services.Configure<WebApiLoginClientOptions>(configuration.GetSection(WebApiLoginClientOptions.SectionKey));
        services.TryAddSingleton<IWebApiLoginClientOptionsService, WebApiLoginClientOptionsService>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService>(implementationFactory));

        return services;
    }

    public static IServiceCollection AddWebApiClientOptions<TInitializeService>(this IServiceCollection services,
                                                                                ITrnConfiguration configuration,
                                                                                Func<IServiceProvider, TInitializeService> implementationFactory)
        where TInitializeService : class, ITrnDIInitializeService
    {
        services.Configure<WebApiClientOptions>(configuration.GetSection(WebApiClientOptions.SectionKey));
        services.TryAddSingleton<IWebApiClientOptionsService, WebApiClientOptionsService>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService>(implementationFactory));

        return services;
    }

    public static IServiceCollection AddTimeLimitsOptions<TInitializeService>(this IServiceCollection services,
                                                                                ITrnConfiguration configuration,
                                                                                Func<IServiceProvider, TInitializeService> implementationFactory)
        where TInitializeService : class, ITrnDIInitializeService
    {
        services.Configure<TimeLimitsOptions>(configuration.GetSection(TimeLimitsOptions.SectionKey));
        services.TryAddSingleton<ITimeLimitsOptionsService, TimeLimitsOptionsService>();
        services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService>(implementationFactory));

        return services;
    }

    public static IServiceCollection AddDateTimeService<T>(this IServiceCollection services, Func<IServiceProvider, T> implementationFactory)
        where T : class, IDateTimeService
    {
        services.TryAddSingleton<IDateTimeService>(implementationFactory);
        return services;
    }

    public static IServiceCollection AddDataStore<T>(this IServiceCollection services, Func<IServiceProvider, T> implementationFactory)
        where T : class, IDataStore
    {
        services.AddSingleton<IDataStore>(implementationFactory);
        return services;
    }

    public static IServiceCollection AddSacRedis<T>(this IServiceCollection services)
        where T : class, ISacRedis
    {
        services.TryAddSingleton<ISacRedis, T>();
        return services;
    }

    public static IServiceCollection AddSacRedis<T>(this IServiceCollection services, Func<IServiceProvider, T> implementationFactory)
        where T : class, ISacRedis
    {
        services.TryAddSingleton<ISacRedis>(implementationFactory);
        return services;
    }

    public static IServiceCollection AddLimitedPdrInfoSource<T>(this IServiceCollection services, Func<IServiceProvider, T> implementationFactory)
        where T : class, IPdrInfoSource
    {
        services.TryAddSingleton<IPdrInfoSource>(implementationFactory);
        return services;
    }
    //-----------------------------------------


    public static IServiceCollection AddPdrInfoSource<T>(this IServiceCollection services)
    where T : class, IPdrInfoSource
    {
        services.TryAddSingleton<IPdrInfoSource, T>();
        return services;
    }

    public static IPdrInfoSource GetPdrInfoSource(this ISacApplication application) => application.Services.GetRequiredService<IPdrInfoSource>();

}
