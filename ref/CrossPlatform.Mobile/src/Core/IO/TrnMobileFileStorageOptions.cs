using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace Terranova.CrossPlatform.Mobile.Core.IO
{
    public class TrnMobileFileStorageOptions<TOptions> : TrnFileStorageOptions<TOptions>,
                                                            ITrnAcquireService<TOptions>,
                                                            ITrnCloneService<TOptions>
        where TOptions : TrnMobileFileStorageOptions<TOptions>, new()
    {
        public override TOptions Acquire(TOptions other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);

                LogPath = other.LogPath;
                DatabasePath = other.DatabasePath;
            }

            return (TOptions)this;
        }

        public string LogPath { get; set; }

        public string DatabasePath { get; set; }
    }
}
