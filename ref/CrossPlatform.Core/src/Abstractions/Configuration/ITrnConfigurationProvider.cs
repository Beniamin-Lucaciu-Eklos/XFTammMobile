using Microsoft.Extensions.Configuration;

namespace Terranova.CrossPlatform.Core.Abstractions.Configuration;

public interface ITrnConfigurationProvider : IConfigurationProvider
{
    void Set(string key, object value);

    void Set(string key, object value, bool reload);

    string InstanceId { get; }
}
