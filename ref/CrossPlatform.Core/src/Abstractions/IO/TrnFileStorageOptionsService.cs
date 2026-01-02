using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Abstractions.IO;

public interface ITrnFileStorageOptionsService : ITrnOptionsService<TrnFileStorageOptions>
{
    /// <summary>
    /// AppPath
    /// </summary>
    string AppPath { get; }

    /// <summary>
    /// PersistentPath
    /// </summary>
    string PersistentPath { get; }

    /// <summary>
    /// TemporaryPath
    /// </summary>
    string TemporaryPath { get; }
}

public abstract class TrnFileStorageOptionsService<TOptions> : TrnOptionsMonitorService<TOptions>, ITrnFileStorageOptionsService
    where TOptions : TrnFileStorageOptions<TOptions>, new()
{
    protected TrnFileStorageOptionsService(IOptionsMonitor<TOptions> options)
        : base(options)
    {
    }

    TrnFileStorageOptions ITrnOptionsService<TrnFileStorageOptions>.GetOptions()
    {
        return base.GetOptions();
    }

    /// <inheritdoc/>
    public string AppPath => Options.AppPath;

    /// <inheritdoc/>
    public string PersistentPath => Options.PersistentPath;

    /// <inheritdoc/>
    public string TemporaryPath => Options.TemporaryPath;
}