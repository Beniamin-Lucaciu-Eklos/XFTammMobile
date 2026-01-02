using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Mobile.Core.App;

namespace Terranova.CrossPlatform.Mobile.Template.Data
{

    public interface ITemplateAppStorageInfo : ITrnMobileAppStorageInfo
    {
        ITrnStoragePath ImportPath { get; set; }
    }

    public class TemplateAppStorageInfo : TrnMobileAppStorageInfo, ITemplateAppStorageInfo
    {
        public ITrnStoragePath ImportPath { get; set; }
    }

}
