using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Tests.Configuration
{   
    public class WritableDbOptionsStub : TrnWritableOptions<DbOptions>
    {
        private readonly IServiceProvider _serviceProvider;

        public WritableDbOptionsStub(IServiceProvider serviceProvider, IOptionsMonitor<DbOptions> options, IConfigurationRoot configuration, string section)
            : base(options, configuration, section)
        {
            _serviceProvider = serviceProvider;
        }

        protected override void OnUpdate(Action<DbOptions> applyChanges)
        {
            var configurationSection = Configuration.GetSection(Section);
            var value = configurationSection.Get<DbOptions>();

            applyChanges(value);

            using var scope = _serviceProvider.CreateScope();

            var repository = scope.ServiceProvider.GetRequiredService<DbOptionsRepository>();

            repository.Save(value);

            //Configuration[$"{Section}:Name"] = value.Name;
            //Configuration[$"{Section}:Enabled"] = value.Enabled.ToString();
        }
    }
}
