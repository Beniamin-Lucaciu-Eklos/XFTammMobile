using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Abstractions.App;

[ExcludeFromCodeCoverage]
public class TrnAppOptions : TrnOptions, ITrnAcquireService<TrnAppOptions>, ITrnCloneService<TrnAppOptions>
{
    public virtual TrnAppOptions Acquire(TrnAppOptions other)
    {
        if (other is not null && other != this)
        {
            Name = other.Name;
            Description = other.Description;
            Version = new TrnAppVersion().Acquire(other.Version);
            HostId = other.HostId;
        }

        return this;
    }

    public virtual TrnAppOptions Clone()
    {
        return new TrnAppOptions().Acquire(this);
    }

    public string Name { get; set; }

    public string Description { get; set; }

    public TrnAppVersion Version { get; set; }

    public string HostId { get; set; }
}