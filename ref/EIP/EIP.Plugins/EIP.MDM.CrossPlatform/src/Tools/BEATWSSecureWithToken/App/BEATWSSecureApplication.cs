using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics.TUF.Log;
using Unity;
using Unity.Microsoft.DependencyInjection;

namespace BEATWSSecure
{
    public class BEATWSSecureApplication
    {
        private static readonly Lazy<BEATWSSecureApplication> _instance = new Lazy<BEATWSSecureApplication>(() => new BEATWSSecureApplication());

        private readonly TrnDIServiceProvider _provider;

        public BEATWSSecureApplication()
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

        public static BEATWSSecureApplication Current => _instance.Value;

        public ITrnLogger Logger { get; }
    }
}
