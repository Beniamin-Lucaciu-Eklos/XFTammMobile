using Terranova.EIP.Plugin.MDM.App;
using Terranova.WebApi.App;

namespace Terranova.EIP.Plugin.MDM.Abstractions.App
{
    public interface IMdmApplication : ITrnWebApiApplication
    {
        IMdmContextFactory ContextFactory { get; }

        new IMdmStorageInfo StorageInfo { get; }

        new MdmAppSettings Settings { get; }
    }
}
