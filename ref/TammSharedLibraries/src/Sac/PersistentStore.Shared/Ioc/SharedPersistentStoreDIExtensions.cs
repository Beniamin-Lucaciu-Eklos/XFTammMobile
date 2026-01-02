using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SACObjects.Abstractions;
using System;

namespace PersistentStore
{
    //TODO [SAC_SHARED] to be registered
    public static class SharedPersistentStoreDIExtensions
    {
        public static IServiceCollection AddLastKnownValueTimestamp<T>(this IServiceCollection services)
           where T : class, ILastKnownValueTimestamp
        {
            services.TryAddTransient<ILastKnownValueTimestamp, T>();
            return services;
        }

        public static ILastKnownValueTimestamp GetLastKnownValueTimestamp(this ISacApplication application) => application.Services.GetRequiredService<ILastKnownValueTimestamp>();

        public static IServiceCollection AddFRMW<T>(this IServiceCollection services)
            where T : class, IFRMW
        {
            services.TryAddTransient<IFRMW, T>();
            return services;
        }

        public static IFRMW GetFRMW(this ISacApplication application) => application.Services.GetRequiredService<IFRMW>();

        public static IServiceCollection AddComandiDB<T>(this IServiceCollection services)
            where T : class, IComandiDB
        {
            services.TryAddSingleton<IComandiDB, T>();
            return services;
        }

        public static IComandiDB GetComandiDB(this ISacApplication application) => application.Services.GetRequiredService<IComandiDB>();

        public static IServiceCollection AddLKVTDB<T>(this IServiceCollection services)
            where T : class, ILKVTDB
        {
            services.TryAddSingleton<ILKVTDB, T>();
            return services;
        }

        public static ILKVTDB GetLKVTDB(this ISacApplication application) => application.Services.GetRequiredService<ILKVTDB>();

        public static IServiceCollection AddFirmwareDB<T>(this IServiceCollection services)
            where T : class, IFirmwareDB
        {
            services.TryAddSingleton<IFirmwareDB, T>();
            return services;
        }

        public static IFirmwareDB GetFirmwareDB(this ISacApplication application) => application.Services.GetRequiredService<IFirmwareDB>();

        public static IServiceCollection AddRegistryReader<T>(this IServiceCollection services, Func<IServiceProvider, T> implementationFactory)
            where T : class, IRegistryReader
        {
            services.TryAddSingleton<IRegistryReader>(implementationFactory);
            return services;
        }

        public static IRegistryReader GetRegistryReader(this ISacApplication application) => application.Services.GetRequiredService<IRegistryReader>();

        public static IServiceCollection AddRegistryWriter<T>(this IServiceCollection services, Func<IServiceProvider, T> implementationFactory)
            where T : class, IRegistryWriter
        {
            services.TryAddSingleton<IRegistryWriter>(implementationFactory);
            return services;
        }

        public static IRegistryWriter GetRegistryWriter(this ISacApplication application) => application.Services.GetRequiredService<IRegistryWriter>();

        public static IServiceCollection AddTraceMeasuresReader<T>(this IServiceCollection services, Func<IServiceProvider, T> implementationFactory)
            where T : class, ITraceMeasuresReader
        {
            services.TryAddSingleton<ITraceMeasuresReader>(implementationFactory);
            return services;
        }

        public static ITraceMeasuresReader GetTraceMeasuresReader(this ISacApplication application) => application.Services.GetRequiredService<ITraceMeasuresReader>();

        public static IServiceCollection AddTraceMeasureWriter<T>(this IServiceCollection services, Func<IServiceProvider, T> implementationFactory)
            where T : class, ITraceMeasureWriter
        {
            services.TryAddTransient<ITraceMeasureWriter>(implementationFactory);
            return services;
        }

        public static ITraceMeasureWriter GetTraceMeasureWriter(this ISacApplication application) => application.Services.GetRequiredService<ITraceMeasureWriter>();

        public static ISacRedis GetRedis(this ISacApplication application) => application.Services.GetRequiredService<ISacRedis>();

        public static IDataStore GetDataStore(this ISacApplication application) => application.Services.GetRequiredService<IDataStore>();
    }
}
