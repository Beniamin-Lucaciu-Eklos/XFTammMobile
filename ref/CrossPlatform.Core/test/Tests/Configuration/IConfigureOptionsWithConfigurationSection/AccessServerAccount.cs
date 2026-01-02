using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public class AccessServerAccount : ITrnAcquireService<AccessServerAccountElement, AccessServerAccount>
{
    public AccessServerAccount Acquire(AccessServerAccountElement other)
    {
        if (other is not null)
        {
            Addr = other.Addr;
            Disco = other.Disco;
            Name = other.Name;
        }

        return this;
    }

    public string Addr { get; set; }

    public string Disco { get; set; }

    public string Name { get; set; }
}