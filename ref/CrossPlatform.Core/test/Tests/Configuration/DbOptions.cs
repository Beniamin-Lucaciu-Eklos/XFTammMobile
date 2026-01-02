using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class DbOptions : TrnOptions, ITrnAcquireService<DbOptions>, ITrnCloneService<DbOptions>
{
    public const string SectionKey = nameof(DbOptions);

    public string Name { get; set; }

    public bool Enabled { get; set; }

    public DbOptions Acquire(DbOptions other)
    {
        if (other is not null && other != this)
        {
            Name = other.Name;
            Enabled = other.Enabled;
        }

        return this;
    }

    public DbOptions Clone()
    {
        return new DbOptions().Acquire(this);
    }
}