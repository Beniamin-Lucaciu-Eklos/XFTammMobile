using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Memory;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public class TrnMemoryConfigurationSource : MemoryConfigurationSource, ITrnConfigurationSource
{
    public ITrnConfigurationProvider Provider { get; private set; }

    public new IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        Provider = new TrnMemoryConfigurationProvider(this);
        return Provider;
    }
}
