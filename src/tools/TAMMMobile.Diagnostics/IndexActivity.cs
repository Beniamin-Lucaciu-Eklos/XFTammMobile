using Android.App;
using Android.OS;
using Android.Runtime;
using Android.Widget;
using System;
using System.IO;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Diagnostics;
using Xamarin.Essentials;

namespace TAMMMobile.Diagnostics
{
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme.NoActionBar", MainLauncher = true)]
    public class IndexActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        protected async override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_index);

            var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            //Rg.Plugins.Popup.Popup.Init(this, savedInstanceState);
            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);

            if (await IndexActivity.InitializePermissions())
            {
                string[] activityScreens = Resources.GetStringArray(Resource.Array.activity_screens);

                var listView = FindViewById<ListView>(Resource.Id.navigation_listview);
                listView.Adapter = new ArrayAdapter<string>(this, Android.Resource.Layout.SimpleListItem1, activityScreens);
                listView.ItemClick += ListView_ItemClick;

                var appPath = new TrnStoragePath(Android.OS.Environment.ExternalStorageDirectory.AbsolutePath, "TAMMLauncher");

                Directory.CreateDirectory(appPath.FullPath);

                var logPath = new TrnStoragePath(appPath.Root, Path.Combine(appPath.Path, "Log"));

                Directory.CreateDirectory(logPath.FullPath);

                var fileName = "TAMMMobileLauncher_${date:format=yyyyMMdd}.log";
                var logPathFileName = Path.Combine(logPath.FullPath, fileName);
                TrnLogger.Setup(logPathFileName, true, true);

                ImportPath = new TrnStoragePath(appPath.Root, Path.Combine(appPath.Path, "Import"));

                Directory.CreateDirectory(ImportPath.FullPath);
            }
        }

        private void ListView_ItemClick(object sender, AdapterView.ItemClickEventArgs e)
        {
            switch (e.Position)
            {
                case 1:
                    StartActivity(typeof(AppToAppIncomingDataBuilderEditorActivity));
                    break;
                case 2:
                    StartActivity(typeof(LogFileAnalyserActivity));
                    break;
                default:
                    StartActivity(typeof(MainActivity));
                    break;
            }
        }

        public static TrnStoragePath ImportPath { get; private set; }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            try
            {
                Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);
                //     Plugin.Permissions.PermissionsImplementation.Current.OnRequestPermissionsResult(requestCode, permissions, grantResults);
                base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
            }
        }

        public static async Task<bool> InitializePermissions()
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
                if (status != PermissionStatus.Granted)
                    status = await Permissions.RequestAsync<Permissions.StorageWrite>();
                if (status != PermissionStatus.Granted)
                    return false;

                status = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
                if (status != PermissionStatus.Granted)
                    status = await Permissions.RequestAsync<Permissions.StorageRead>();
                return status == PermissionStatus.Granted;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(TrnLogger.Instance.GetBaseAndExceptionMessage(ex));
                throw;
            }
        }
    }
}