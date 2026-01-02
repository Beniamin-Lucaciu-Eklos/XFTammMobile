using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Widget;
using AndroidX.AppCompat.App;
using AndroidX.Core.Content;
using Java.IO;
using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using System;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.App;
using TammMobile.Core;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Security;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Droid.App;
using TammMobile.Droid.Devices.Enel.SMPR;
using TammMobile.Droid.WFM.WorkOrder;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Droid.App;
using Terranova.CrossPlatform.Mobile.MVVM.Popups;
using Xamarin.Forms;

namespace TammMobile.Droid
{
    [Activity(Name = "eu.terranovasoftware.tammmobile.MainActivity", Label = "TAMM Mobile", Icon = "@drawable/TAMMLogo", Theme = "@style/MainTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation/*, LaunchMode = LaunchMode.SingleTask,Process =":new_process"*/ /*, Exported = true, LaunchMode = LaunchMode.SingleTask*/)]
    [IntentFilter(new[] { "eu.terranovasoftware.tammmobile.WORK_ORDER" }, Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable })]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        private SMPRReceiverService _smprReceiverService;

        private readonly TrnAndroidPermissionsManager _permissionsManager;

        public MainActivity()
        {
            _permissionsManager = new TrnAndroidPermissionsManager(this);
        }

        protected override void OnNewIntent(Intent intent)
        {
            base.OnNewIntent(intent);
        }

        protected override async void OnCreate(Bundle bundle)
        {
            AppCompatDelegate.DefaultNightMode = AppCompatDelegate.ModeNightNo;

            AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskSchedulerOnUnobservedTaskException;
            AndroidEnvironment.UnhandledExceptionRaiser += AndroidEnvironment_UnhandledExceptionRaiser;

            base.OnCreate(bundle);

            try
            {
                if (!_permissionsManager.HasExternalStoragePermissions())
                {
                    if (!await _permissionsManager.RequestForExternalStoragePermissionsAsync())
                    {
                        Finish();
                    }
                }

                Forms.SetFlags("Shapes_Experimental");

                Forms.Init(this, bundle);

                global::Rg.Plugins.Popup.Popup.Init(this);

                Xamarin.Essentials.Platform.Init(this, bundle);

                Terranova.CrossPlatform.Mobile.Droid.Renderers.RenderersInitializer.Initialize();

                bool isAppToApp;
                Bundle bundleIncoming;
                isAppToApp = CallingActivity is not null;
                bundleIncoming = Intent?.Extras;

                //TMBL !![APP2APP]
                ISacApplication sacApplication;
                try
                {
                    sacApplication = SacApplication.Current;
                }
                catch
                {
                    sacApplication = null;
                }

                if (sacApplication is not null)
                {
                    var existingApplication = (TMApplication)sacApplication.Services.GetRequiredService<ITMApplication>();

                    existingApplication.Logger.WriteInfo($"Closing existing instance ({existingApplication.InstanceId})");

                    existingApplication.Terminate();
                }

                var platformService = new TMAndroidPlatformService(this);

                await platformService.InitializeAsync(_permissionsManager);

                InitializeAppToApp(platformService, bundleIncoming, isAppToApp);

                var builder = new TMAndroidAppBuilder(platformService, isAppToApp);

                TammMobileApplication = builder.Build();

                LoadApplication(TammMobileApplication);

                await TrnToastEvent.ResolveAndSubscribeAsync(message =>
                {
                    Toast.MakeText(this, message, ToastLength.Short).Show();
                });

                _smprReceiverService = new SMPRReceiverService();
                RegisterReceiver(_smprReceiverService, new IntentFilter(SMPRReceiverService.IntentFilterAction));

                //                    await DeployDatabaseFromAssetsIfNeededAsync();

                await TammMobileApplication.RunAsync();

                //TODO: Check app version by WebApi and move this to StartPage
                //DoBackgroundDownload();
            }
            catch (Exception ex)
            {
                TammMobileApplication?.Logger?.WriteError(ex, b => b.AddTag(TMLogTag.Unhandled));
                throw;
            }
        }

        private void InitializeAppToApp(TMAndroidPlatformService platformService, Bundle bundleIncoming, bool isAppToApp)
        {
            if (isAppToApp)
            {
                platformService.SetIncomingData(bundleIncoming.ExtractIncomingAppToAppData());
                RemoveSensitiveDataAndLogThirdPartyBundle(bundleIncoming);
            }
            else
            {
                platformService.SetIncomingData(new AppToAppIncomingData(WorkForceActivityOrigin.App));
            }
        }

        private void AndroidEnvironment_UnhandledExceptionRaiser(object sender, RaiseThrowableEventArgs e)
        {
            TammMobileApplication?.Logger?.WriteError(e.Exception, b => b.AddTag(TMLogTag.Unhandled));
        }

        private void TaskSchedulerOnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            if (!e.Exception.Flatten().InnerExceptions.Any(x => x is System.OperationCanceledException))
            {
                TammMobileApplication?.Logger?.WriteError(e.Exception, b => b.AddTag(TMLogTag.Unhandled));
            }
        }

        private void CurrentDomainOnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            TammMobileApplication?.Logger?.WriteError(b => b.Add($"{e.ExceptionObject}").AddTag(TMLogTag.Unhandled));
        }

        private void RemoveSensitiveDataAndLogThirdPartyBundle(Bundle incomingBundle)
        {
            Bundle cleanBundle = incomingBundle.GetBundle("SECURITY");

            //string password = cleanBundle?.GetString("PASSWORD");
            cleanBundle?.PutString("PASSWORD", null);

            var logBundle = new TrnAndroidBundle(incomingBundle);

            //TrnLogger.Instance.WriteEntry(TMLogTag.ThirdParty, TMLogDetail.Request, null, null, logBundle.SerializeAsJson());
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            try
            {
                base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

                _permissionsManager.OnRequestPermissionsResult(requestCode, permissions, grantResults);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
                //TrnLogger.Instance.WriteError(ex);
            }
        }

        protected override void OnActivityResult(int requestCode, Result resultCode, Intent data)
        {
            try
            {
                base.OnActivityResult(requestCode, resultCode, data);

                _permissionsManager.OnActivityResult(requestCode, resultCode, data);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
                //TrnLogger.Instance.WriteError(ex);
            }
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            base.OnSaveInstanceState(outState);
        }

        protected override void OnPause()
        {
            base.OnPause();
        }

        protected override void OnRestart()
        {
            base.OnRestart();
        }

        protected override void OnStop()
        {
            base.OnStop();
        }

        protected override void OnResume()
        {
            base.OnResume();
        }

        protected override void OnDestroy()
        {
            //TMBL [App2App]
            try
            {
                TammMobileApplication?.Logger?.WriteInfo("Destroying");

                if (_smprReceiverService is not null)
                    UnregisterReceiver(_smprReceiverService);

                base.OnDestroy();
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
                //TrnLogger.Instance.WriteError(ex);
            }
        }

        public override void OnBackPressed()
        {
            //TMBL [App2App]
            var contextFactory = TammMobileApplication.Services.GetRequiredService<ITMContextFactory>();
            var context = contextFactory.Create();

            if (context.Value.CanGoBack)
            {
                PopupPlugin.OnBackPressed();
            }
        }

        public void OpenDownloadedFile(File file)
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                bool canInstall = _permissionsManager.HasManageUnknownAppSourcesPermissions();

                if (!canInstall)
                {
                    await _permissionsManager.RequestManageUnknownAppSourcesPermissionsAsync();

                    canInstall = this.PackageManager.CanRequestPackageInstalls();
                }

                if (canInstall)
                {
                    Android.Net.Uri uri;
                    if (Build.VERSION.SdkInt >= BuildVersionCodes.N)
                    {
                        var authority = "eu.terranovasoftware.tammmobile.fileprovider";
                        uri = FileProvider.GetUriForFile(this, authority, file);
                    }
                    else
                        uri = Android.Net.Uri.FromFile(file);

                    var intent = new Intent(Intent.ActionView);
                    intent.SetDataAndType(uri, "application/vnd.android.package-archive");
                    intent.SetFlags(ActivityFlags.NewTask);
                    intent.AddFlags(ActivityFlags.GrantReadUriPermission);

                    StartActivity(intent);
                }
            });
        }

        void DoBackgroundDownload()
        {
            //            string destination = Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads) + "/";
            //            string fileName = "eu.terranovasoftware.tammmobile";
            //            var localFile = $"{destination}{fileName}.apk";
            //            Android.Net.Uri uri = Android.Net.Uri.Parse($"file://{localFile}");
            //            Java.IO.File file = new Java.IO.File(localFile);
            //            int i = 1;
            //#if DEBUG
            //            if (file.Exists())
            //            {
            //                OpenDownloadedFile(file);
            //                return;
            //            }
            //#endif
            //            while (file.Exists())
            //            {
            //                localFile = $"{destination}{fileName}({i++}).apk";
            //                uri = Android.Net.Uri.Parse($"file://{localFile}");
            //                file = new Java.IO.File(localFile);
            //            }
            //            //get url of app on server
            //            string url = "https://apkdownload.file.core.windows.net/terranova/eu.terranovasoftware.tammmobile.apk?st=2019-07-29T14%3A32%3A38Z&se=2019-08-31T14%3A32%3A00Z&sp=rl&sv=2018-03-28&sr=f&sig=Ab7aE%2BnXOBhVIr9Rl5HUG3AWMWGyafuUf9yYwBrfW04%3D";

            //            DownloadManager.Request request = new DownloadManager.Request(Android.Net.Uri.Parse(url));
            //            //DA CAMBIARE CON STRINGHE LOCALIZZATE
            //            request.SetDescription("Downloading update...");
            //            request.SetTitle("TAMM Mobile");
            //            request.SetDestinationUri(uri);

            //            DownloadManager manager = (DownloadManager)GetSystemService(Context.DownloadService);
            //            long downloadId = manager.Enqueue(request);

            //            RegisterReceiver(new UpdateReceiver(this, file), new IntentFilter(DownloadManager.ActionDownloadComplete));
        }

        public Task DeployDatabaseFromAssetsIfNeededAsync()
        {
            return Task.CompletedTask;
            //if (false)
            //{
            //    var databaseFolder = TammMobileApplication.StorageInfo.DatabasePath.FullPath;
            //    var databaseName = TammMobileApplication.Configuration.DatabaseName;
            //    var databasePathFileName = System.IO.Path.Combine(databaseFolder, databaseName);

            //    if (!System.IO.File.Exists(databasePathFileName))
            //    {
            //        using (System.IO.FileStream streamWrite = new System.IO.FileStream(databasePathFileName, System.IO.FileMode.OpenOrCreate, System.IO.FileAccess.Write))
            //        {
            //            await Assets.Open(databaseName).CopyToAsync(streamWrite);
            //        }
            //    }
            //}
        }

        public TMApplication TammMobileApplication { get; private set; }
    }
}