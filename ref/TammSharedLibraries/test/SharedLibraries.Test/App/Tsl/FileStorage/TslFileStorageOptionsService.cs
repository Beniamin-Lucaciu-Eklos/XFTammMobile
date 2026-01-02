using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public interface IFileStorageOptionsService : ITrnFileStorageOptionsService
{
    string CustomPath { get; }
}

public class TslFileStorageOptionsService : TrnFileStorageOptionsService<TslFileStorageOptions>, IFileStorageOptionsService
{
    public TslFileStorageOptionsService(IOptionsMonitor<TslFileStorageOptions> settings)
        : base(settings)
    {
    }

    public string CustomPath => Options.CustomPath;
}
