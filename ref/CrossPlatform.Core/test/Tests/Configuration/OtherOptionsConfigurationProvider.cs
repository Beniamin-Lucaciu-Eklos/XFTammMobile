using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Threading;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class OtherOptionsConfigurationProvider : ConfigurationProvider, IDisposable
{
    private OtherOptionsConfigurationSource Source { get; }
    private readonly Timer _timer;

    public OtherOptionsConfigurationProvider(OtherOptionsConfigurationSource source)
    {
        Source = source;

        if (Source.ReloadPeriodically)
        {
            _timer = new Timer
            (
                callback: ReloadSettings,
                dueTime: TimeSpan.FromSeconds(10),
                period: TimeSpan.FromSeconds(Source.PeriodInSeconds),
                state: null
            );
        }
    }

    public override void Load()
    {
        //var repository = new AppSettingsRepository();
        //Source.OptionsAction(repository);

    }

    private static IDictionary<string, string> CreateAndSaveDefaultValues()
    {
        var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [$"{nameof(OtherOptions)}:{nameof(OtherOptions.OtherName)}"] = "other pippo",
            [$"{nameof(OtherOptions)}:{nameof(OtherOptions.OtherEnabled)}"] = "true"
        };


        //context.StarfishSettings.AddRange(
        //    settings.Select(kvp => new StarfishSettings(kvp.Key, kvp.Value))
        //        .ToArray());

        //context.SaveChanges();

        return settings;
    }

    private void ReloadSettings(object state)
    {
        Load();
        OnReload();
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}
