using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Threading;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class DbOptionsConfigurationProvider : ConfigurationProvider, IDisposable
{
    private DbSettingsConfigurationSource Source { get; }
    private readonly Timer _timer;

    public DbOptionsConfigurationProvider(DbSettingsConfigurationSource source)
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
        Dictionary<string, string> data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        data.Add($"{nameof(ConfigurationTester.FileStorageSettingsStub2)}:CustomPath2", @"C:\Dev\TAMMMobileX\ref\CrossPlatform.Core\test\Tests\bin\Debug_Test_Features\net472\Pippo");
        Data = data;
    }

    private static IDictionary<string, string> CreateAndSaveDefaultValues(DataContext context)
    {
        var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [$"{nameof(DbOptions)}:{nameof(DbOptions.Name)}"] = "pippo",
            [$"{nameof(DbOptions)}:{nameof(DbOptions.Enabled)}"] = "false"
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
