using Microsoft.Extensions.Options;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.AccessServer;

public interface IAccessServerOptionsService : ITrnOptionsService<AccessServerOptions>
{
    IReadOnlyList<AccessServerAccount> AccessServerMembers { get; }
}

public class AccessServerOptionsService : TrnOptionsMonitorService<AccessServerOptions>, IAccessServerOptionsService
{
    public AccessServerOptionsService(IOptionsMonitor<AccessServerOptions> options)
        : base(options)
    {
    }

    public IReadOnlyList<AccessServerAccount> AccessServerMembers => Options.AccessServerMembers;
}
