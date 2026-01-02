using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace Terranova.CrossPlatform.Core.Tests.Configuration;

public partial class ConfigurationTester
{
    public class FileStorageSettingsStub2 : TrnFileStorageOptions<FileStorageSettingsStub2>,
                                        ITrnAcquireService<FileStorageSettingsStub2>,
                                        ITrnCloneService<FileStorageSettingsStub2>
    {
        public override FileStorageSettingsStub2 Acquire(FileStorageSettingsStub2 other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);

                CustomPath2 = other.CustomPath2;
            }

            return this;
        }

        public string CustomPath2 { get; set; }
    }
}
