using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.AccessServer;

public class AccessServerOptions : TrnOptions, ITrnAcquireService<AccessServerOptions>
{
    public const string SectionKey = "AccessServerSection";

    public AccessServerOptions Acquire(AccessServerOptions other)
    {
        if (other is not null && other != this)
        {
            AccessServerMembers = new List<AccessServerAccount>(other.AccessServerMembers ?? new List<AccessServerAccount>());
        }

        return this;
    }

    public List<AccessServerAccount> AccessServerMembers { get; set; }
}
