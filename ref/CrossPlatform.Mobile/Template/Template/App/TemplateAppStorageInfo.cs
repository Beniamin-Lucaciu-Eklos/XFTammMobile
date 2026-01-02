using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Mobile.Core.App;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public class TemplateAppStorageInfo : TrnMobileAppStorageInfo
    {
        public ITrnStoragePath ImportPath { get; set; }
    }
}
