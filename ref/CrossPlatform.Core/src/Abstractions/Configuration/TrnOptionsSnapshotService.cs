using Microsoft.Extensions.Options;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public abstract class TrnOptionsSnapshotService<TOptions, TSectionKey> : TrnOptionsService<TOptions>
    where TOptions : class, ITrnAcquireService<TOptions>, new()
{
    protected TSectionKey SectionKey { get; private set; }

    protected TrnOptionsSnapshotService()
    {
    }

    protected TrnOptionsSnapshotService(IOptionsSnapshot<TOptions> options, TSectionKey sectionKey = default)
    {
        SectionKey = sectionKey;
        Acquire(!SectionKey.IsNullOrWhiteSpace() ? options.Get($"{SectionKey}") : options.Value);
    }
}