using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public static class ServiceCollectionExtensions
{
    public static void ConfigureWritableDbSettings(this IServiceCollection services, IConfigurationSection section)
    {
        services.Configure<DbOptions>(section);

        services.AddTransient<ITrnWritableOptions<DbOptions>>(provider =>
        {
            var configuration = (IConfigurationRoot)provider.GetRequiredService<IConfiguration>();
            var options = provider.GetService<IOptionsMonitor<DbOptions>>();
            return new WritableDbOptionsStub(provider, options, configuration, section.Key);
        });
    }
}
