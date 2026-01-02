using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public interface ITrnConfiguration : IConfigurationRoot, IConfigurationBuilder, IDisposable
{
    IConfigurationBuilder AddSource(string key, ITrnConfigurationSource source);

    ITrnConfigurationSource GetSource(string key);

    ITrnConfigurationSource TryGetSource(string key);

    ITrnConfigurationProvider GetProvider(string key);
}

public class TrnConfiguration : ITrnConfiguration
{
    private readonly ConfigurationManager _configurationManager;

    private readonly Dictionary<string, ITrnConfigurationSource> _keyedSources;

    public TrnConfiguration(ConfigurationManager configurationManager)
    {
        _configurationManager = configurationManager;
        _configurationManager.Sources.ToList().Each(x => _configurationManager.Sources.RemoveAt(0));

        _keyedSources = new Dictionary<string, ITrnConfigurationSource>();
    }

    public IDictionary<string, object> Properties => ((IConfigurationBuilder)_configurationManager).Properties;

    public IList<IConfigurationSource> Sources => _configurationManager.Sources;

    public IConfigurationBuilder Add(IConfigurationSource source) => ((IConfigurationBuilder)_configurationManager).Add(source);

    public IConfigurationBuilder AddSource(string key, ITrnConfigurationSource source)
    {
        _keyedSources.Add(key, source);
        return Add(source);
    }

    public ITrnConfigurationSource GetSource(string key) => _keyedSources[key];

    public ITrnConfigurationSource TryGetSource(string key)
    {
        return _keyedSources.ContainsKey(key) ? _keyedSources[key] : null;
    }

    public ITrnConfigurationProvider GetProvider(string key) => _keyedSources[key].Provider;

    public IConfigurationRoot Build() => ((IConfigurationBuilder)_configurationManager).Build();

    public IEnumerable<IConfigurationSection> GetChildren() => _configurationManager.GetChildren();

    public IChangeToken GetReloadToken() => ((IConfigurationRoot)_configurationManager).GetReloadToken();

    public IConfigurationSection GetSection(string key) => _configurationManager.GetSection(key);

    public void Reload() => ((IConfigurationRoot)_configurationManager).Reload();

    public string this[string key] { get => _configurationManager[key]; set => _configurationManager[key] = value; }

    public IEnumerable<IConfigurationProvider> Providers => ((IConfigurationRoot)_configurationManager).Providers;

    public void Dispose()
    {
        _keyedSources.Clear();
        _configurationManager?.Dispose();
    }
}
