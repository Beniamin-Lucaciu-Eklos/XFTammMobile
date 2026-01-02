using Microsoft.Extensions.Configuration;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public interface ITrnConfigurationSource : IConfigurationSource
{
    ITrnConfigurationProvider Provider { get; }
}
