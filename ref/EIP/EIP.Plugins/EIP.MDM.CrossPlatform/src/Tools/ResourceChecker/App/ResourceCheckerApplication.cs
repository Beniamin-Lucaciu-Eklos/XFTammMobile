using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics.TUF.Log;
using Unity;
using Unity.Microsoft.DependencyInjection;

namespace ResourceChecker
{
    public class ResourceCheckerApplication
    {
        private static readonly Lazy<ResourceCheckerApplication> _instance = new Lazy<ResourceCheckerApplication>(() => new ResourceCheckerApplication());

        private readonly TrnDIServiceProvider _provider;

        public ResourceCheckerApplication()
        {
            var services = new TrnDIServiceCollection();

            services.AddSingleton<ITrnDIServiceProvider, TrnDIServiceProvider>();

            services.AddOptions<TrnTUFLogSettings>();

            services.TryAddSingleton<ITrnLogger>(sp =>
            {
                ITrnDIServiceProvider provider = sp.GetRequiredService<ITrnDIServiceProvider>();
                var factory = sp.GetRequiredService<TrnTUFLoggerFactory>();
                var logger = factory.Build(b => b.Build());
                return logger.Value;
            });

            _provider = new TrnDIServiceProvider(services.BuildServiceProvider(new UnityContainer()));

            Logger = _provider.GetRequiredService<ITrnLogger>();
        }

        public static ResourceCheckerApplication Current => _instance.Value;

        public ITrnLogger Logger { get; }
    }
}
