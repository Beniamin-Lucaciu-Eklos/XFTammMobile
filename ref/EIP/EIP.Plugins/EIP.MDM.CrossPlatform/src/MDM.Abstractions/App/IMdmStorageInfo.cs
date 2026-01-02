using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.WebApi.App;

namespace Terranova.EIP.Plugin.MDM.Abstractions.App
{
    public interface IMdmStorageInfo : ITrnWebApiStorageInfo
    {
        ITrnStoragePath TemplatesPath { get; set; }
    }
}
