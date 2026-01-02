using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TslFileStorageOptions : TrnFileStorageOptions<TslFileStorageOptions>,
                                        ITrnAcquireService<TslFileStorageOptions>,
                                        ITrnCloneService<TslFileStorageOptions>
{
    public override TslFileStorageOptions Acquire(TslFileStorageOptions other)
    {
        if (other is not null && other != this)
        {
            base.Acquire(other);

            CustomPath = other.CustomPath;
        }

        return this;
    }

    public string CustomPath { get; set; }

    public const string SectionKey = nameof(TslFileStorageOptions);
}
