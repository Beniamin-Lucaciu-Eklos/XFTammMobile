using Prism.Ioc;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Mobile.Template.App;
using Xamarin.Android.Net;
using Xamarin.Essentials;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Mobile.Template.Droid
{
    public class TemplateAndroidPlatformService : TemplatePlatformService
    {
        public TemplateAndroidPlatformService(MainActivity activity)
        {
            MainActivity = activity;
        }

        protected override async Task<PermissionStatus> TryGrantTMPermissionsAsync()
        {
            PermissionStatus status;

            status = await base.TryGrantTMPermissionsAsync();

            if (status == PermissionStatus.Granted)
            {
                status = await base.TryGrantPermissionAsync<TemplateAndroidPermissions>();
            }

            return status;
        }

        public override void RegisterTypes(IContainerRegistry containerRegistry)
        {
         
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

        public override HttpMessageHandler RetrieveHttpMessageHandler()
        {
            return new AndroidClientHandler();
        }

        public MainActivity MainActivity { get; }

        public object Source => MainActivity;

        public override void TerminateAppToApp()
        {
            if (MainActivity == null)
                return;
        }
    }
}