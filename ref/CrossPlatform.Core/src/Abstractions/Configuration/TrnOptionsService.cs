using Microsoft.Extensions.Options;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public abstract class TrnOptionsService<TOptions> : ITrnOptionsService<TOptions>
    where TOptions : class, ITrnAcquireService<TOptions>, new()
{
    protected TOptions Options { get; } = new TOptions();

    protected TrnOptionsService()
    {
    }

    protected TrnOptionsService(IOptions<TOptions> options)
    {
        Acquire(options.Value);
    }

    protected virtual void Acquire(TOptions other)
    {
        if (other is null)
            return;

        Options.Acquire(other);
    }

    public virtual TOptions GetOptions()
    {
        var options = new TOptions();
        options.Acquire(Options);
        return options;
    }
}