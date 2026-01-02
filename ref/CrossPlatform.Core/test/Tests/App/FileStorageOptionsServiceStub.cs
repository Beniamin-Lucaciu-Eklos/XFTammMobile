using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace Terranova.CrossPlatform.Core.Tests.App;

public interface IFileStorageOptionsServiceStub : ITrnFileStorageOptionsService
{
    string CustomPath { get; }
}

public class FileStorageOptionsServiceStub : TrnFileStorageOptionsService<FileStorageOptionsStub>, IFileStorageOptionsServiceStub
{
    public FileStorageOptionsServiceStub(IOptionsMonitor<FileStorageOptionsStub> settings)
        : base(settings)
    {
    }

    public string CustomPath => Options.CustomPath;
}
