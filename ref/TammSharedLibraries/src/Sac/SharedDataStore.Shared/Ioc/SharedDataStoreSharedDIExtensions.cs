using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SACObjects.Abstractions;

namespace SharedDataStore
{
    //TODO [SAC_SHARED] to be registered
    public static class SharedDataStoreSharedDIExtensions
    {
        public static IServiceCollection AddStrategyResultLite<T>(this IServiceCollection services)
           where T : class, IStrategyResultLite
        {
            services.TryAddTransient<IStrategyResultLite, T>();
            return services;
        }

        public static IStrategyResultLite CreateStrategyResultLite(this ISacApplication application) => application.Services.GetRequiredService<IStrategyResultLite>();

        public static IServiceCollection AddStrategyResultFactory<T>(this IServiceCollection services)
           where T : class, IStrategyResultFactory
        {
            services.TryAddTransient<IStrategyResultFactory, T>();
            return services;
        }

        public static IStrategyResult CreateStrategyResult(this ISacApplication application)
        {
            IStrategyResultFactory factory = application.Services.GetRequiredService<IStrategyResultFactory>();
            return factory.Create();
        }

        public static IStrategyResult CreateStrategyResult(this ISacApplication application, IStrategyResultLite srl)
        {
            IStrategyResultFactory factory = application.Services.GetRequiredService<IStrategyResultFactory>();
            return factory.Create(srl);
        }

        public static IStrategyResult CreateStrategyResult(this ISacApplication application, DeviceConfiguration.tExtension eConf)
        {
            IStrategyResultFactory factory = application.Services.GetRequiredService<IStrategyResultFactory>();
            return factory.Create(eConf);
        }

        public static IServiceCollection AddStatusCommand<T>(this IServiceCollection services)
           where T : class, IStatusCommand
        {
            services.TryAddTransient<IStatusCommand, T>();
            return services;
        }

        public static IStatusCommand CreateStatusCommand(this ISacApplication application) => application.Services.GetRequiredService<IStatusCommand>();

        public static IServiceCollection AddNetworkDetections<T>(this IServiceCollection services)
           where T : class, INetworkDetections
        {
            services.TryAddTransient<INetworkDetections, T>();
            return services;
        }

        public static INetworkDetections GetNetworkDetections(this ISacApplication application) => application.Services.GetRequiredService<INetworkDetections>();
    }
}
