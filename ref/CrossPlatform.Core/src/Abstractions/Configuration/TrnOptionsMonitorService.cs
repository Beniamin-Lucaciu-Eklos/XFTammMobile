using Microsoft.Extensions.Options;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public abstract class TrnOptionsMonitorService<TOptions> : TrnOptionsMonitorService<TOptions, string>, ITrnOptionsService<TOptions>
    where TOptions : class, ITrnAcquireService<TOptions>, new()
{
    protected TrnOptionsMonitorService(IOptionsMonitor<TOptions> options)
        : base(options, null)
    {
    }
}

public abstract class TrnOptionsMonitorService<TOptions, TSectionKey> : TrnOptionsService<TOptions>, ITrnOptionsService<TOptions>
where TOptions : class, ITrnAcquireService<TOptions>, new()
{
    protected TSectionKey SectionKey { get; private set; }

    protected TrnOptionsMonitorService(IOptionsMonitor<TOptions> options, TSectionKey sectionKey = default)
    {
        SectionKey = sectionKey;
        Acquire(!SectionKey.IsNullOrWhiteSpace() ? options.Get($"{SectionKey}") : options.CurrentValue);
        options.OnChange(Acquire);
    }

    protected virtual void Acquire(TOptions other, TSectionKey sectionKey)
    {
        if (other is null)
            return;

        if (EqualityComparer<TSectionKey>.Default.Equals(SectionKey, sectionKey))
        {
            base.Acquire(other);
        }
    }
}