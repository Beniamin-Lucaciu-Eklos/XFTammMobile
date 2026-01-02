using Foundation;
using System;
using System.Threading.Tasks;
using TammMobile.App;
using TammMobile.Core;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.iOS.App;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Terranova.CrossPlatform.Mobile.iOS.Renderers;
using Terranova.CrossPlatform.Mobile.iOS.Toast;
using UIKit;

namespace TammMobile.iOS
{
    // The UIApplicationDelegate for the application. This class is responsible for launching the 
    // User Interface of the application, as well as listening (and optionally responding) to 
    // application events from iOS.
    [Register("AppDelegate")]
    public partial class AppDelegate : global::Xamarin.Forms.Platform.iOS.FormsApplicationDelegate
    {
        //
        // This method is invoked when the application has loaded and is ready to run. In this 
        // method you should instantiate the window, load the UI into it and then make the window
        // visible.
        //
        // You have 17 seconds to return from this method, or iOS will terminate your application.
        //

        //private readonly TrniOSPermissionsManager _permissionsManager;

        public override bool FinishedLaunching(UIApplication app, NSDictionary options)
        {
            //_permissionsManager = new TrniOSPermissionsManager(this);

            global::Xamarin.Forms.Forms.Init();
            Rg.Plugins.Popup.Popup.Init();

            SQLitePCL.Batteries_V2.Init();

            InitApplicationAsync().Wait();

            return base.FinishedLaunching(app, options);
        }

        async Task InitApplicationAsync()
        {
            RenderersInitializer.Initialize();

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            TaskScheduler.UnobservedTaskException += TaskSchedulerOnUnobservedTaskException;

            var platformService = new TMiOSPlatformService();

            await platformService.InitializeAsync(null);

            platformService.SetIncomingData(new AppToAppIncomingData(WorkForceActivityOrigin.App));

            TMiOSAppBuilder builder = new TMiOSAppBuilder(platformService, false);

            TammMobileApplication = builder.Build();

            LoadApplication(TammMobileApplication);

            await TrnToastEvent.ResolveAndSubscribeAsync(message =>
            {
                TrniOSToast.MakeToast(message).Show();

                //UIAlertView alert = new UIAlertView()
                //{
                //    Message = message
                //};
                //alert.AddButton();
                //alert.Show();


                //TaskCompletionSource<UNNotificationSettings> getSettings = new TaskCompletionSource<UNNotificationSettings>();
                //UNUserNotificationCenter.Current.GetNotificationSettings(s => getSettings.TrySetResult(s));
                //var settings = await getSettings.Task;
                //if (settings.AuthorizationStatus == UNAuthorizationStatus.NotDetermined)
                //{
                //    UNUserNotificationCenter.Current.RequestAuthorization(UNAuthorizationOptions.Alert | UNAuthorizationOptions.Badge | UNAuthorizationOptions.Sound, (granted, error) =>
                //    {
                //        ShowNotification(message);
                //    });//ask for permission
                //}
                //else if (settings.AuthorizationStatus == UNAuthorizationStatus.Authorized)
                //{
                //    ShowNotification(message);
                //}
            });

            await TammMobileApplication.RunAsync();
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                Exception ex = e.ExceptionObject as Exception;
                //TrnLogger.Instance.WriteError(ex);
                //var contextFactory = TammMobileApplication.Services.GetRequiredService<ITMContextFactory>();
                //var context = contextFactory.Create();
                //await  Navigation.ShowErrorAsync(ResourcesHelper.FindResourceString("General_ApplicationError"), ex);
            }
            catch (Exception ex)
            {
                //TrnLogger.Instance.WriteError(ex);
                //nothing to do
            }
        }

        private void TaskSchedulerOnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            //TrnLogger.Instance.WriteError(e.Exception);
        }

        public TMApplication TammMobileApplication { get; private set; }
    }
}