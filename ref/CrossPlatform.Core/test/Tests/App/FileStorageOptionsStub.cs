using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace Terranova.CrossPlatform.Core.Tests.App;

public class FileStorageOptionsStub : TrnFileStorageOptions<FileStorageOptionsStub>,
                                        ITrnAcquireService<FileStorageOptionsStub>,
                                        ITrnCloneService<FileStorageOptionsStub>
{
    public override FileStorageOptionsStub Acquire(FileStorageOptionsStub other)
    {
        if (other is not null && other != this)
        {
            base.Acquire(other);

            CustomPath = other.CustomPath;
        }

        return this;
    }

    public string CustomPath { get; set; }

    public const string SectionKey = nameof(FileStorageOptionsStub);
}
