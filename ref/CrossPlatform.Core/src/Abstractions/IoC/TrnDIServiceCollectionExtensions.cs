using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection ConfigureTrnDIFactories(this IServiceCollection services)
        {
            services.TryAdd(ServiceDescriptor.Transient(typeof(ITrnDILazy<>), typeof(TrnDILazy<>)));
            services.TryAdd(ServiceDescriptor.Transient(typeof(ITrnDI<,>), typeof(TrnDI<,>)));

            return services;
        }

        public static IServiceCollection ConfigureTrnFactoriesImplementers<TAssemblyMarker>(this IServiceCollection services)
            where TAssemblyMarker : ITrnAssemblyMarker
        {
            ConfigureTypeImplementers<TAssemblyMarker>(services, typeof(ITrnDI<,>));
            return services;
        }

        public static IServiceCollection ConfigureTypeImplementers<T>(this IServiceCollection services, Type type)
            where T : ITrnAssemblyMarker
        {
            foreach (var publicClass in typeof(T).Assembly.GetExportedTypes().Where(x => x.IsClass && !x.IsAbstract))
            {
                foreach (Type interfaceType in publicClass.GetInterfaces()
                                                .Where(x => x.IsGenericType
                                                        && !x.ContainsGenericParameters
                                                        && type.IsAssignableFrom(x.GetGenericTypeDefinition())))
                {
                    services.AddTransient(interfaceType, publicClass);
                }
            }

            return services;
        }
    }
}
