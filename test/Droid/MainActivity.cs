using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using System;
using System.Reflection;
using System.Threading.Tasks;
using TammMobile.App;
using TammMobile.Droid.Services;
using TammMobile.Tests.Droid.AquoEv;
using Terranova.CrossPlatform.Mobile.Droid.App;
using Xunit.Runners.UI;
using Xunit.Sdk;

namespace TammMobile.Tests.Droid
{
    [Activity(Label = "TAMM Mobile Tests", MainLauncher = true, Theme = "@android:style/Theme.Material.Light")]
    public class MainActivity : RunnerActivity
    {
        private readonly TrnAndroidPermissionsManager _permissionsManager;

        public MainActivity()
        {
            _permissionsManager = new TrnAndroidPermissionsManager(this);
        }

        protected override async void OnCreate(Bundle bundle)
        {
            // you cannot add more assemblies once calling base
            base.OnCreate(bundle);

            global::Xamarin.Forms.Forms.Init(this, bundle);
            Xamarin.Essentials.Platform.Init(this, bundle);

            Activity = this;

            if (!_permissionsManager.HasExternalStoragePermissions())
            {
                if (!await _permissionsManager.RequestForExternalStoragePermissionsAsync())
                {
                    this.Finish();
                }
            }

            TsmHelper.SetupTSMForTest();

            //var platformService = new TestAndroidPlatformService(this);

            //await platformService.InitializeAsync(_permissionsManager, Android.OS.Environment.ExternalStorageDirectory.AbsolutePath);

#if false
            // you can use the default or set your own custom writer (e.g. save to web site and tweet it ;-)
            Writer = new TcpTextWriter ("10.0.1.2", 16384);
            // start running the test suites as soon as the application is loaded
            AutoStart = true;
            // crash the application (to ensure it's ended) and return to springboard
            TerminateAfterExecution = true;
#endif

            AddTestAssembly(Assembly.GetExecutingAssembly());

            AddExecutionAssembly(typeof(ExtensibilityPointFactory).Assembly);

            //await new TammMobile.Tests.Core.Devices.WaterTech.WaterTechTester().ManagementConnectionAndGetInfoAsync();
            //await new TammMobile.Tests.Core.Devices.Siconia.SiconiaNBIoTMeteritaliaTester().ManagementConnectionAndGetInfoAsync();
            //await new TammMobile.Tests.Core.Devices.ReadingsExportTester().ExportEventsToCsvAsync();
            //await new Core.Devices.Zenner.ZennerTester().PublicConnectionAndGetInfoAsync();
            //await new Core.Devices.Zenner.ZennerTester().ManagementConnectionAndGetInfoAsync();
            //await new Core.Devices.Zenner.ZennerTester().ManagementConnectionAndWriteInfoAsync();
            //await new Core.Devices.Siconia.SiconiaNBIoTMeteritaliaTester().ManagementConnectionAndWriteInfoAsync();

            //await new Core.Devices.ItronGallus.ItronGallusNetHTester().ManagementConnectionAndGetInfoAsync();
            //zawait new Core.Devices.ItronGallus.ItronGallusCellTester().ManagementConnectionAndGetInfoAsync();
            //await new Core.Devices.Elster.ElsterThemisplusTester().ManagementConnectionOnlyAsync(); 
            //await new Core.Devices.ItronCorus.ItronCorusTester().ConnectionWithPasswordAndGetInfoAsync();
            //var aquaTest = new AquoEvTester();
            //aquaTest.TestAppAquoEv();
            //aquaTest.ConnectionAquoEv();
            //aquaTest.St25ChannelCreateAquoEv();
            //aquaTest.SsmChannelCreateAquoEv();
            //aquaTest.SsmDisgnosticCmdAquoEv();
            //aquaTest.SsmValveCmdAquoEv();

            await Task.Delay(0);
        }

        protected override void OnActivityResult(int requestCode, Result resultCode, Intent data)
        {
            base.OnActivityResult(requestCode, resultCode, data);

            _permissionsManager.OnActivityResult(requestCode, resultCode, data);
        }

        public static MainActivity Activity { get; private set; }

        public TMApplication TammMobileApplication { get; private set; }
    }
}
