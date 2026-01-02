using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Abstractions.App;

public interface ITrnAppOptionsService : ITrnOptionsService<TrnAppOptions>
{
    string Name { get; }

    string Description { get; }

    TrnAppVersion Version { get; }

    string HostId { get; }
}

[ExcludeFromCodeCoverage]
public abstract class TrnAppOptionsService<TOptions> : TrnOptionsMonitorService<TOptions>, ITrnAppOptionsService
    where TOptions : TrnAppOptions, ITrnAcquireService<TOptions>, new()
{
    protected TrnAppOptionsService(IOptionsMonitor<TOptions> options)
        : base(options)
    {
    }

    TrnAppOptions ITrnOptionsService<TrnAppOptions>.GetOptions()
    {
        return base.GetOptions();
    }

    /// <inheritdoc/>
    public string Name => Options.Name;

    /// <inheritdoc/>
    public string Description => Options.Description;

    /// <inheritdoc/>
    public TrnAppVersion Version => Options.Version;

    /// <inheritdoc/>
    public string HostId => Options.HostId;
}