using Microsoft.Extensions.Configuration;
using System;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class OtherOptionsConfigurationSource : IConfigurationSource
{
    public Func<DbOptionsRepository> OptionsRepository { get; set; }

    public bool ReloadPeriodically { get; set; }

    public int PeriodInSeconds { get; set; } = 5;

    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new OtherOptionsConfigurationProvider(this);
    }
}
