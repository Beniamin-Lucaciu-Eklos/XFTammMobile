
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Widget;
using Terranova.CrossPlatform.Mobile.Core.Events;

namespace Terranova.CrossPlatform.Mobile.Template.Droid
{
    [Activity(Label = "Terranova.CrossPlatform.Mobile.Template", Icon = "@mipmap/icon", Theme = "@style/MainTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        protected override async void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            TabLayoutResource = Resource.Layout.Tabbar;
            ToolbarResource = Resource.Layout.Toolbar;

            Xamarin.Essentials.Platform.Init(this, savedInstanceState);
            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);

            var initializer = new TemplateAndroidPlatformInitializer(this);
            await initializer.InitializeAsync(false, Android.OS.Environment.ExternalStorageDirectory.AbsolutePath);

            var app = new Terranova.CrossPlatform.Mobile.Template.App(initializer);

            LoadApplication(app);

            await TrnToastEvent.ResolveAndSubscribeAsync(message =>
            {
                Toast.MakeText(Xamarin.Essentials.Platform.CurrentActivity, message, ToastLength.Short).Show();
            });

        }
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
    }
}