using Android.Content;
using Prism.Ioc;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Xamarin.Essentials;

namespace Terranova.CrossPlatform.Mobile.Template.Droid
{
    public class TemplateAndroidPlatformInitializer : TemplatePlatformInitializer
    {
        public TemplateAndroidPlatformInitializer(Context context)
        {
            AndroidContext = context;
        }

        public override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            Terranova.CrossPlatform.Mobile.Droid.Renderers.RenderersInitializer.Initialize();
        }

        protected override ITrnAppVersion GetVersion()
        {
            VersionTracking.Track();

            var versionItems = VersionTracking.CurrentVersion.SafeSplit(".");

            var version = new TrnAppVersion
            {
                Major = versionItems.FirstOrDefault().TryParseAsIntInvariant() ?? 0,
                Minor = versionItems.Skip(1).FirstOrDefault().TryParseAsIntInvariant() ?? 0,
                Build = versionItems.Skip(2).FirstOrDefault().TryParseAsIntInvariant() ?? 0,
                Revision = versionItems.Skip(3).FirstOrDefault(),
            };

            return version;
        }

        public Context AndroidContext { get; }
    }
}