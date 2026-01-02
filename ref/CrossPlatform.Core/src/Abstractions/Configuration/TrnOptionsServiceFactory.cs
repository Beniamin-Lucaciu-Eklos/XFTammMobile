using System;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public interface ITrnOptionsServiceFactory<TOptionsService, TSectionKey, TOptions>
    where TOptions : class, ITrnAcquireService<TOptions>, new()
    where TOptionsService : ITrnOptionsService<TOptions>
{
    Func<TOptionsService> this[TSectionKey key] { get; }
}

public class TrnOptionsServiceFactory<TOptionsService, TSectionKey, TOptions> : ITrnOptionsServiceFactory<TOptionsService, TSectionKey, TOptions>
    where TOptions : class, ITrnAcquireService<TOptions>, new()
    where TOptionsService : ITrnOptionsService<TOptions>
{
    protected Dictionary<TSectionKey, Func<TOptionsService>> Factories { get; } = new Dictionary<TSectionKey, Func<TOptionsService>>();

    public Func<TOptionsService> this[TSectionKey key] => Factories[key];
}
