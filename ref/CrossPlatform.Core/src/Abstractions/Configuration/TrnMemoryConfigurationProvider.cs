using Microsoft.Extensions.Configuration.Memory;
using System;
using System.Text.Json;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

internal class TrnMemoryConfigurationProvider : MemoryConfigurationProvider, ITrnConfigurationProvider
{
    public TrnMemoryConfigurationProvider(MemoryConfigurationSource source)
        : base(source)
    {
        InstanceId = Guid.NewGuid().ToString("N");
    }

    public override void Load()
    {
    }

    public void Set(string key, object value)
    {
        Set(key, value, reload: true);
    }

    public void Set(string key, object value, bool reload)
    {
        var options = new JsonSerializerOptions();

        var doc = JsonSerializer.SerializeToDocument(value, options);

        TrnJsonConfigurationParser.Parse(doc, key, Data);

        if (reload)
            OnReload();
    }

    public string InstanceId { get; }
}