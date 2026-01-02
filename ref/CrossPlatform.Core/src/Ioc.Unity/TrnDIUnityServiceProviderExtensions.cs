using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics.CodeAnalysis;
using Unity;
using Unity.Microsoft.DependencyInjection;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class TrnDIUnityServiceProviderExtensions
    {
        public static IServiceProvider BuildUnityServiceProvider(this IServiceCollection services, IUnityContainer container)
        {
            var unityServiceProvider = services.BuildServiceProvider(container);

            return unityServiceProvider;
        }

        public static IServiceProvider GetTrnDIServiceProviderFromUnity(this Unity.IUnityContainer container)
        {
            var provider = (IServiceProvider)Unity.UnityContainerExtensions.Resolve(container, typeof(IServiceProvider));
            return provider;
        }
    }
}
