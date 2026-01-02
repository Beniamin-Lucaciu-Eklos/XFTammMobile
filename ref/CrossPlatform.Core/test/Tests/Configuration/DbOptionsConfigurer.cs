using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class DbOptionsConfigurer : TrnDIOptionsConfigurer<DbOptions>
{
    public DbOptionsConfigurer(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override void OnConfigure(DbOptions settings, IServiceProvider scopedProvider)
    {
        var repository = scopedProvider.GetRequiredService<DbOptionsRepository>();

        var savedSettings = repository.Load();

        settings.Acquire(savedSettings);

        IConfiguration configuration = scopedProvider.GetRequiredService<IConfiguration>();
        var section = configuration.GetSection(nameof(DbOptions));

        section[nameof(DbOptions.Name)] = settings.Name;
        section[nameof(DbOptions.Enabled)] = settings.Enabled.ToString();
    }
}
