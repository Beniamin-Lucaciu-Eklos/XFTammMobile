using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace Terranova.CrossPlatform.Mobile.Core.IO
{
    public interface ITrnMobileFileStorageOptionsService : ITrnFileStorageOptionsService
    {
        string LogPath { get; }

        string DatabasePath { get; }
    }

    public abstract class TrnMobileFileStorageOptionsService<TSettings> : TrnFileStorageOptionsService<TSettings>,
                                                                            ITrnMobileFileStorageOptionsService
        where TSettings : TrnMobileFileStorageOptions<TSettings>, new()
    {
        protected TrnMobileFileStorageOptionsService(IOptionsMonitor<TSettings> options)
            : base(options)
        {
        }

        public string LogPath => Options.LogPath;

        public string DatabasePath => Options.DatabasePath;
    }
}
