using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.EIP.Plugin.MDM.Abstractions.App;
using Terranova.WebApi.App;

namespace Terranova.EIP.Plugin.MDM.App
{
    public class MdmAppStorageInfo : TrnWebApiStorageInfo, IMdmStorageInfo
    {
        public ITrnStoragePath TemplatesPath { get; set; }
    }
}