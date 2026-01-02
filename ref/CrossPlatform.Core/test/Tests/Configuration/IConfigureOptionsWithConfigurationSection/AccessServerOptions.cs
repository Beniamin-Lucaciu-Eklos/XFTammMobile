using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class AccessServerOptions
{
    public List<AccessServerAccount> AccessServerMembers { get; set; }

    public const string SectionKey = "AccessServerSection";
}
