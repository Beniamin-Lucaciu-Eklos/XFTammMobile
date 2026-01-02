using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Abstractions.IO;

[ExcludeFromCodeCoverage]
public class TrnFileStorageOptions : TrnOptions, ITrnAcquireService<TrnFileStorageOptions>, ITrnCloneService<TrnFileStorageOptions>
{
    public virtual TrnFileStorageOptions Acquire(TrnFileStorageOptions other)
    {
        if (other is not null && other != this)
        {
            AppPath = other.AppPath;
            TemporaryPath = other.TemporaryPath;
            PersistentPath = other.PersistentPath;
        }

        return this;
    }

    public virtual TrnFileStorageOptions Clone()
    {
        return new TrnFileStorageOptions().Acquire(this);
    }

    /// <summary>
    /// AppPath
    /// </summary>
    public string AppPath { get; set; }

    /// <summary>
    /// PersistentPath
    /// </summary>
    public string PersistentPath { get; set; }

    /// <summary>
    /// TemporaryPath
    /// </summary>
    public string TemporaryPath { get; set; }
}

[ExcludeFromCodeCoverage]
public class TrnFileStorageOptions<TOptions> : TrnFileStorageOptions, ITrnAcquireService<TOptions>, ITrnCloneService<TOptions>
    where TOptions : TrnFileStorageOptions<TOptions>, new()
{
    public virtual TOptions Acquire(TOptions other)
    {
        base.Acquire(other);

        return (TOptions)this;
    }

    public override TrnFileStorageOptions Acquire(TrnFileStorageOptions other)
    {
        if (other is TOptions tOptions)
            Acquire(tOptions);
        else
            base.Acquire(other);

        return this;
    }

    public override TrnFileStorageOptions Clone()
    {
        return new TOptions().Acquire((TOptions)this);
    }

    TOptions ITrnCloneService<TOptions>.Clone()
    {
        return (TOptions)Clone();
    }
}