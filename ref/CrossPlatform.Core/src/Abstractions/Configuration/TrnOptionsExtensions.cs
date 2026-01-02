using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public static class TrnOptionsExtensions
{
    public static IServiceCollection AddOptionsSingleton<TOptions>(this IServiceCollection services)
        where TOptions : class, new()
    {
        services.AddSingleton<TrnOptionsSingleton<TOptions>>();
        services.AddSingleton<ITrnOptionsSingleton<TOptions>>(sp => sp.GetRequiredService<TrnOptionsSingleton<TOptions>>());
        services.AddSingleton<IOptions<TOptions>>(sp => sp.GetRequiredService<TrnOptionsSingleton<TOptions>>());
        services.AddSingleton<IOptionsSnapshot<TOptions>>(sp => sp.GetRequiredService<TrnOptionsSingleton<TOptions>>());
        services.AddSingleton<IOptionsMonitor<TOptions>>(sp => sp.GetRequiredService<TrnOptionsSingleton<TOptions>>());

        return services;
    }

    public static void ConfigureFileWritableOptions<T>(this IServiceCollection services, IConfigurationSection section, string pathFileName = "appsettings.json")
        where T : TrnOptions, new()
    {
        services.Configure<T>(section);

        services.AddTransient<ITrnFileWritableOptions<T>>(provider =>
        {
            var configuration = (IConfigurationRoot)provider.GetRequiredService<IConfiguration>();
            var options = provider.GetService<IOptionsMonitor<T>>();
            return new TrnFileWritableOptions<T>(options, configuration, section.Key, pathFileName);
        });
    }
}
