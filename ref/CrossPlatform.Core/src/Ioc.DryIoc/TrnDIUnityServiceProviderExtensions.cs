using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using Unity;
using Unity.Microsoft.DependencyInjection;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class TrnDIUnityServiceProviderExtensions
    {
        public static ITrnDIServiceProvider BuildUnityServiceProvider(this ITrnDIServiceCollection services, IUnityContainer container)
        {
            var unityServiceProvider = services.BuildServiceProvider(container);

            var serviceProvider = new TrnDIServiceProvider(unityServiceProvider);
            return serviceProvider;
        }

        public static ITrnDIServiceProvider GetTrnDIServiceProviderFromUnity(this Unity.IUnityContainer container)
        {
            var provider = (ITrnDIServiceProvider)Unity.UnityContainerExtensions.Resolve(container, typeof(ITrnDIServiceProvider));
            return provider;
        }
    }
}
