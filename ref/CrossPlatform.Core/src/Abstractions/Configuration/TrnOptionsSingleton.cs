using Microsoft.Extensions.Options;
using System;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public interface ITrnOptionsSingleton<TOptions>
    where TOptions : class, new()
{
    TOptions Value { get; }

    void NotifyChange(string name = "");
}

public class TrnOptionsSingleton<TOptions> : IOptions<TOptions>, IOptionsSnapshot<TOptions>, IOptionsMonitor<TOptions>, ITrnOptionsSingleton<TOptions>
    where TOptions : class, new()
{
    private readonly TOptions _singleton;

    private Action<TOptions, string> _onChange;

    public TrnOptionsSingleton()
    {
        _singleton = new TOptions();
    }

    public TOptions Value => _singleton;

    public TOptions CurrentValue => _singleton;

    public TOptions Get(string name) => _singleton;

    public IDisposable OnChange(Action<TOptions, string> listener)
    {
        _onChange += listener;
        return new TrnDisposableAction(() => _onChange -= listener);
    }

    public void NotifyChange(string name = "")
    {
        _onChange?.Invoke(_singleton, name);
    }
}
