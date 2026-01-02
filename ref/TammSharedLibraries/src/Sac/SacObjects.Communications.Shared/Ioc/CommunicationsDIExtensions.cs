using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using System;
using System.Net.Sockets;

namespace SACObjects.Communications
{
    //TODO [SAC_SHARED] to be registered
    public static class CommunicationsDIExtensions
    {
        public static IPdrInfoSource GetLimitedPdrInfoSource(this ISacApplication application) => application.Services.GetRequiredService<IPdrInfoSource>();

        public static IServiceCollection AddCacheReader<T>(this IServiceCollection services)
            where T : class, ICacheReader
        {
            services.TryAddSingleton<ICacheReader, T>();
            return services;
        }

        public static ICacheReader GetCacheReader(this ISacApplication application) => application.Services.GetRequiredService<ICacheReader>();

        public static IServiceCollection AddModemPoolManager<T>(this IServiceCollection services)
            where T : class, IModemPoolManager
        {
            services.TryAddSingleton<IModemPoolManager, T>();
            return services;
        }

        public static IModemPoolManager GetModemPoolManager(this ISacApplication application) => application.Services.GetRequiredService<IModemPoolManager>();

        public static IServiceCollection AddSocketDeviceFactory<T>(this IServiceCollection services)
            where T : class, ISocketDeviceFactory
        {
            services.TryAddTransient<ISocketDeviceFactory, T>();
            return services;
        }

        public static ISocketDevice CreateSocketDevice(this ISacApplication application, Socket socket)
        {
            ISocketDeviceFactory factory = application.Services.GetRequiredService<ISocketDeviceFactory>();
            return factory.Create(socket);
        }

        public static IServiceCollection AddSocketDeviceWrapperFactory<T>(this IServiceCollection services)
            where T : class, ISocketDeviceWrapperFactory
        {
            services.TryAddTransient<ISocketDeviceWrapperFactory, T>();
            return services;
        }

        public static ISocketDeviceWrapper CreateSocketDeviceWrapper(this ISacApplication application, Socket socket, BaseProtocol.TraficMeter traficMeter)
        {
            ISocketDeviceWrapperFactory factory = application.Services.GetRequiredService<ISocketDeviceWrapperFactory>();
            return factory.Create(socket, traficMeter);
        }

        public static IServiceCollection AddNmsNetworkManagerFactory<T>(this IServiceCollection services)
            where T : class, INmsNetworkManagerFactory
        {
            services.TryAddTransient<INmsNetworkManagerFactory, T>();
            return services;
        }

        public static INmsNetworkManager CreateNmsNetworkManager(this ISacApplication application, IEnrollManager manager, TimeZoneHelper timeConverter)
        {
            INmsNetworkManagerFactory factory = application.Services.GetRequiredService<INmsNetworkManagerFactory>();
            return factory.Create(manager, timeConverter);
        }

        public static IServiceCollection AddNmsEnroller<T>(this IServiceCollection services)
            where T : class, INmsEnroller
        {
            services.TryAddSingleton<INmsEnroller, T>();
            return services;
        }

        public static INmsEnroller GetNmsEnroller(this ISacApplication application) => application.Services.GetRequiredService<INmsEnroller>();


        public static IServiceCollection AddDisconnectionProfiles<T>(this IServiceCollection services, Func<IServiceProvider, T> implementationFactory)
            where T : DisconnectionProfiles
        {
            services.TryAddSingleton<DisconnectionProfiles>(implementationFactory);
            return services;
        }

        public static IServiceCollection AddDisconnectionProfiles<T>(this IServiceCollection services)
            where T : DisconnectionProfiles
        {
            services.TryAddTransient<DisconnectionProfiles, T>();
            return services;
        }

        public static DisconnectionProfiles CreateDisconnectionProfiles(this ISacApplication application) => application.Services.GetRequiredService<DisconnectionProfiles>();
    }
}
