using System.Reflection;
using System.Threading.Tasks;
using TammMobile.App;
using Terranova.CrossPlatform.Mobile.UWP.App;
using Windows.ApplicationModel.Activation;
using Xunit.Runners.UI;

namespace TammMobile.Tests.UWP
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public sealed partial class App : RunnerApplication
    {
        private readonly TrnUwpPermissionsManager _permissionsManager;

        public TMApplication TammMobileApplication { get; private set; }

        public App()
        {
            _permissionsManager = new TrnUwpPermissionsManager();
        }

        protected override void OnInitializeRunner()
        {
            AddTestAssembly(Assembly.GetExecutingAssembly());
        }

        protected override async void OnLaunched(LaunchActivatedEventArgs e)
        {
            base.OnLaunched(e);

            await OnLaunchedAsync(e);
        }

        private async Task OnLaunchedAsync(LaunchActivatedEventArgs e)
        {
            global::Xamarin.Forms.Forms.Init(e);

            //global::Xamarin.Forms.Forms.Init(e, Rg.Plugins.Popup.Popup.GetExtraAssemblies());
            //Rg.Plugins.Popup.Popup.Init();

            var platformService = new TMTestsUWPPlatformService(this);

            await platformService.InitializeAsync(_permissionsManager);

            var builder = new TMTestsUWPAppBuilder(platformService, false);

            TammMobileApplication = builder.Build();

            //var task = Task.Run(async () => await new DLMSTester().TestGetDeviceInfoAsync(40000));
            //var task = Task.Run(() => new Resources.ResourcesTester().TestResxMismatch());

            //global::Xamarin.Forms.Forms.Init(null);

            //await new ReadingsExportTester().ExportEventsToCsvAsync();

            //new LandisTester().GMESuperTest();
            //new LandisTester().ShortNameByFirmwareVersionWithSacXml();
            //new LandisTester().Test_LANDISGYRTotalizzatori();
            //await new LandisHistoricalTester().Landis_QuarterHour_ShouldSuccess();
            //new GMETester().ISKRA_Traces_ShouldSuccess();
            //new GMETester().ISKRA_Readout_ShouldSuccess();
            //new GMETester().Test_SIEMENS();
            //await new IECReadTester().TestReading();
        }
    }
}
