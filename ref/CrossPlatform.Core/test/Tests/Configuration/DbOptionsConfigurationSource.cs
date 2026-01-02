using Microsoft.Extensions.Configuration;
using System;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class DbSettingsConfigurationSource : IConfigurationSource
{
    public Action<DbOptionsRepository> OptionsRepository { get; set; }

    public bool ReloadPeriodically { get; set; }

    public int PeriodInSeconds { get; set; } = 5;

    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new DbOptionsConfigurationProvider(this);
    }
}
