using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.IO;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public interface ITrnFileWritableOptions<out T> : ITrnWritableOptions<T>
    where T : TrnOptions, new()
{
}

public class TrnFileWritableOptions<T> : TrnWritableOptions<T>, ITrnFileWritableOptions<T>
    where T : TrnOptions, new()
{
    private readonly string _pathFileName;

    public TrnFileWritableOptions(IOptionsMonitor<T> options,
                                    IConfigurationRoot configuration,
                                    string section,
                                    string pathFileName)
        : base(options, configuration, section)
    {
        _pathFileName = pathFileName;
    }

    protected override void OnUpdate(Action<T> applyChanges)
    {
        T settings = default;
        string json;
        try
        {
            json = File.ReadAllText(_pathFileName);
            settings = json.DeserializeJson<T>(TrnJsonSettings.Default);
        }
        catch (Exception ex)
        {
            _ = ex;
            settings = new T();
        }

        applyChanges(settings);

        json = settings.SerializeAsJson(TrnJsonSettings.Default.With(x => x.Formatting(Newtonsoft.Json.Formatting.Indented)));
        File.WriteAllText(_pathFileName, json);
    }
}
