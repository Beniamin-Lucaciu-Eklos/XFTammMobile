using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public interface ITrnWritableOptions<out T> : IOptions<T>
    where T : TrnOptions, new()
{
    void Update(Action<T> applyChanges);
}

public abstract class TrnWritableOptions<T> : ITrnWritableOptions<T>
    where T : TrnOptions, new()
{
    protected IOptionsMonitor<T> Options { get; }

    protected IConfigurationRoot Configuration { get; }

    protected string Section { get; }

    protected TrnWritableOptions(IOptionsMonitor<T> options, IConfigurationRoot configuration, string section)
    {
        Options = options;
        Configuration = configuration;
        Section = section;
    }

    protected abstract void OnUpdate(Action<T> applyChanges);

    public void Update(Action<T> applyChanges)
    {
        OnUpdate(applyChanges);

        Configuration.Reload();
    }

    public T Value => Options.CurrentValue;

    public T Get(string name) => Options.Get(name);
}
