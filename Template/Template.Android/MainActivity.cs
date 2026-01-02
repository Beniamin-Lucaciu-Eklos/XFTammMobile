
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Widget;
using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.Events;

namespace Terranova.CrossPlatform.Mobile.Template.Droid
{
    [Activity(Label = "Terranova.CrossPlatform.Mobile.Template", Icon = "@mipmap/icon", Theme = "@style/MainTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity
    {
        public TemplateApplication TemplateApplication { get; private set; }


        protected override async void OnCreate(Bundle savedInstanceState)
        {
            AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskSchedulerOnUnobservedTaskException;
            AndroidEnvironment.UnhandledExceptionRaiser += AndroidEnvironment_UnhandledExceptionRaiser;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            base.OnCreate(savedInstanceState);

            TabLayoutResource = Resource.Layout.Tabbar;
            ToolbarResource = Resource.Layout.Toolbar;

            global::Xamarin.Forms.Forms.Init(this, savedInstanceState);

            global::Rg.Plugins.Popup.Popup.Init(this);

            Xamarin.Essentials.Platform.Init(this, savedInstanceState);

            var platformService = new TemplateAndroidPlatformService(this);

            await platformService.InitializeAsync(Android.OS.Environment.ExternalStorageDirectory.AbsolutePath);


            TemplateApplication = new TemplateApplication(platformService, false);
            LoadApplication(TemplateApplication);

            await TrnToastEvent.ResolveAndSubscribeAsync(message =>
            {
                Toast.MakeText(this, message, ToastLength.Short).Show();
            });

            //TODO: Check app version by WebApi and move this to StartPage
            //DoBackgroundDownload();

        }
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            try
            {
                base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

                Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
            }
        }

        private void AndroidEnvironment_UnhandledExceptionRaiser(object sender, RaiseThrowableEventArgs e)
        {
            TrnLogger.Instance.WriteError(e.Exception);
        }

        private void TaskSchedulerOnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            TrnLogger.Instance.WriteError(e.Exception);
        }

        private void CurrentDomainOnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            TrnLogger.Instance.WriteError(b => b.Add($"{e.ExceptionObject}"));
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                Exception ex = e.ExceptionObject as Exception;
                TrnLogger.Instance.WriteError(ex);
                //var context = Container.Resolve<ITMContext>();
                //await Navigation.ShowErrorAsync(ResourcesHelper.FindResourceString("General_ApplicationError"), ex);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                //nothing to do
            }
        }
    }
}