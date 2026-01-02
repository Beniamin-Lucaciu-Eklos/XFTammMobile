using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.Core.App;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ITemplateApplicationEnvironment : ITrnMobileApplicationEnvironment
    {
        new TemplateAppStorageInfo StorageInfo { get; }
    }

    public class TemplateApplicationEnvironment : Terranova.CrossPlatform.Core.Abstractions.App.TrnApplicationEnvironment, ITemplateApplicationEnvironment
    {
        public TemplateApplicationEnvironment(string languageTag, TemplateAppStorageInfo storageInfo)
        {
            LanguageTag = languageTag;
            StorageInfo = storageInfo;
        }

        public new TemplateAppStorageInfo StorageInfo { get; private set; }

        TrnMobileAppStorageInfo ITrnMobileApplicationEnvironment.StorageInfo => StorageInfo;

        protected override Terranova.CrossPlatform.Core.Abstractions.App.TrnAppStorageInfo GetStorageInfo() => StorageInfo;
    }
}