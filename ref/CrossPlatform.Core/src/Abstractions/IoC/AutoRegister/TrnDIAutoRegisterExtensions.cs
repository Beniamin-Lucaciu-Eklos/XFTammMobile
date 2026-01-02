using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class TrnDIAutoRegisterExtensions
    {
        /// <summary>
        /// Registers all the public, non-generic, non-nested classes in an assembly in the provided assemblies.
        /// If no assemblies provided then it scans the assembly that called the method
        /// </summary>
        /// <param name="services"></param>
        /// <param name="assemblyMarkers"></param>
        /// <returns></returns>
        public static void TrnDIRegisterAssemblies
        (
            this IServiceCollection services, params Type[] assemblyMarkers
        )
        {
            Assembly[] assemblies;

            if (assemblyMarkers.Length > 0)
            {
                assemblies = assemblyMarkers.Select(t => t.Assembly).Distinct().ToArray();
            }
            else
            {
                assemblies = new Assembly[] { Assembly.GetCallingAssembly() };
            }

            var allPublicTypes = assemblies.SelectMany(x => x.GetExportedTypes().Where(t => t.IsClass && !t.IsAbstract));

            allPublicTypes.Each(x =>
            {
                var attrRegisterService = x.GetCustomAttributeOrDefault<TrnDIRegisterServiceAttribute>();
                if (attrRegisterService is not null)
                    RegisterService(services, x, attrRegisterService);
            });
        }

        private static void RegisterService(IServiceCollection services, Type implementationType, TrnDIRegisterServiceAttribute attrRegisterService)
        {
            services.Add(new ServiceDescriptor
            (
               serviceType: implementationType,
               implementationType: implementationType,
               lifetime: attrRegisterService.Lifetime
            ));

            var serviceTypes = attrRegisterService.ServiceTypes.Where(t => t != implementationType).Distinct();

            foreach (var serviceType in serviceTypes)
            {
                services.Add(new ServiceDescriptor
                (
                    serviceType: serviceType,
                    factory: sp => sp.GetRequiredService(implementationType),
                    lifetime: attrRegisterService.Lifetime
                ));
            }
        }
    }
}
