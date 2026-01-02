using Microsoft.Extensions.DependencyInjection;
using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications;
using SharedDataStore;

namespace Terranova.Tamm.SharedLibraries.Test.App
{
    public static class SacServiceCollectionExtensions
    {
        public static IServiceCollection AddSharedDataStoreDefaults(this IServiceCollection services)
        {
            services.AddStrategyResultLite<StrategyResultLiteFake>()
                    .AddStrategyResultFactory<StrategyResultFactoryFake>()
                    .AddStatusCommand<StatusCommandFake>()
                    .AddNetworkDetections<NetworkDetectionsFake>();

            return services;
        }

        public static IServiceCollection AddPersistentStoreDefaults(this IServiceCollection services)
        {
            services
                    .AddLastKnownValueTimestamp<LastKnownValueTimestampFake>()
                    .AddRegistryReader(sp => StoreFake.RegistryReader)
                    .AddRegistryWriter(sp => StoreFake.RegistryWriter)
                    .AddTraceMeasuresReader(sp => StoreFake.TraceMeasuresReader)
                    .AddTraceMeasureWriter(sp => StoreFake.TraceMeasuresWriter);

            return services;
        }

        public static IServiceCollection AddDalDefaults(this IServiceCollection services)
        {
            services
                    .AddComandiDB<ComandiDBProxyFake>()
                    .AddLKVTDB<LKVTDBProxyFake>()
                    .AddFirmwareDB<FirmwareDBProxyFake>();

            return services;
        }

        public static IServiceCollection AddCommonDefaults(this IServiceCollection services)
        {
            services.AddFRMW<FRMWFake>();
            return services;
        }

        public static IServiceCollection AddCommunicationsDefaults(this IServiceCollection services)
        {
            services
                    .AddPdrInfoSource<PdrInfoSourceFake>()

                    .AddCacheReader<CacheReaderProxyFake>()
                    .AddModemPoolManager<ModemPoolManagerProxyFake>()

                    .AddSocketDeviceFactory<SocketDeviceFactoryFake>()
                    .AddSocketDeviceWrapperFactory<SocketDeviceWrapperFactoryFake>()
                    .AddNmsNetworkManagerFactory<NmsNetworkManagerFactoryFake>()
                    .AddNmsEnroller<NmsEnrollerProxyFake>()
                    .AddDisconnectionProfiles<DisconnectionProfiles>();

            return services;
        }
    }
}