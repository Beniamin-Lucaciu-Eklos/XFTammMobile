using System;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.App;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.UWP.App;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;
using Popup = Rg.Plugins.Popup.Popup;

namespace TammMobile.UWP
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public sealed partial class App : Application
    {
        private readonly TrnUwpPermissionsManager _permissionsManager;

        public TMApplication TammMobileApplication { get; private set; }

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
            this.Suspending += OnSuspending;
            _permissionsManager = new TrnUwpPermissionsManager();

            AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;
            TaskScheduler.UnobservedTaskException += TaskSchedulerOnUnobservedTaskException;
            UnhandledException += App_UnhandledException;
        }

        private void CurrentDomainOnUnhandledException(object sender, System.UnhandledExceptionEventArgs e)
        {
            //TrnLogger.Instance.WriteError(b => b.Add($"{e.ExceptionObject}").AddTag(TMLogTag.Unhandled));
        }

        private void TaskSchedulerOnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            if (!e.Exception.Flatten().InnerExceptions.Any(x => x is System.OperationCanceledException))
            {
                //TrnLogger.Instance.WriteError(e.Exception, b => b.AddTag(TMLogTag.Unhandled));
            }
        }

        private void App_UnhandledException(object sender, Windows.UI.Xaml.UnhandledExceptionEventArgs e)
        {
        }

        /// <summary>
        /// Invoked when the application is launched normally by the end user.  Other entry points
        /// will be used such as when the application is launched to open a specific file.
        /// </summary>
        /// <param name="e">Details about the launch request and process.</param>
        protected override async void OnLaunched(LaunchActivatedEventArgs e)
        {
            await OnLaunchedAsync(e);
        }

        private async Task OnLaunchedAsync(LaunchActivatedEventArgs e)
        {
#if DEBUG
            if (System.Diagnostics.Debugger.IsAttached)
            {
                this.DebugSettings.EnableFrameRateCounter = true;
            }
#endif
            try
            {
                bool isAppToApp = false;

                Frame rootFrame = Window.Current.Content as Frame;

                // Do not repeat app initialization when the Window already has content,
                // just ensure that the window is active
                if (rootFrame is null)
                {
                    // Create a Frame to act as the navigation context and navigate to the first page
                    rootFrame = new Frame();

                    rootFrame.NavigationFailed += OnNavigationFailed;

                    Popup.Init();
                    global::Xamarin.Forms.Forms.Init(e);

                    try
                    {
                        var platformService = new TMUWPPlatformService(this);

                        await platformService.InitializeAsync(_permissionsManager);

                        if (isAppToApp)
                        {
                            platformService.SetIncomingData(new AppToAppIncomingData(WorkForceActivityOrigin.App));
                        }
                        else
                        {
                            platformService.SetIncomingData(new AppToAppIncomingData(WorkForceActivityOrigin.App));
                        }


                        var builder = new TMUWPAppBuilder(platformService, isAppToApp);

                        TammMobileApplication = builder.Build();

                        await TammMobileApplication.RunAsync();

                        //XamarinApp = new AppTest();
                        //                    await DeployDatabaseFromAssetsAsync();

                        if (e.PreviousExecutionState == ApplicationExecutionState.Terminated)
                        {
                            //TODO: Load state from previously suspended application
                        }

                        // Place the frame in the current Window
                        Window.Current.Content = rootFrame;

                        if (rootFrame.Content is null)
                        {
                            // When the navigation stack isn't restored navigate to the first page,
                            // configuring the new page by passing required information as a navigation
                            // parameter
                            rootFrame.Navigate(typeof(MainPage), e.Arguments);
                        }
                        // Ensure the current window is active
                        Window.Current.Activate();
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        //public async Task DeployDatabaseFromAssetsAsync()
        //{
        //    var databaseFolder = TammMobileApplication.StorageInfo.DatabasePath.FullPath;
        //    var databaseName = TammMobileApplication.Initializer.DatabaseName;
        //    var databasePathFileName = System.IO.Path.Combine(databaseFolder, databaseName);

        //    string filename = @"Assets\TammMobile.db";
        //    StorageFile sFile = await Windows.ApplicationModel.Package.Current.InstalledLocation.GetFileAsync(filename);

        //    if (!System.IO.File.Exists(databasePathFileName))
        //    {
        //        using (System.IO.FileStream streamWrite = new System.IO.FileStream(databasePathFileName, System.IO.FileMode.OpenOrCreate, System.IO.FileAccess.Write))
        //        {
        //            using (var input = await sFile.OpenStreamForReadAsync())
        //            {
        //                await input.CopyToAsync(streamWrite);
        //            }
        //        }
        //    }
        //}

        /// <summary>
        /// Invoked when Navigation to a certain page fails
        /// </summary>
        /// <param name="sender">The Frame which failed navigation</param>
        /// <param name="e">Details about the navigation failure</param>
        void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new TrnCriticalException("Failed to load Page " + e.SourcePageType.FullName);
        }

        /// <summary>
        /// Invoked when application execution is being suspended.  Application state is saved
        /// without knowing whether the application will be terminated or resumed with the contents
        /// of memory still intact.
        /// </summary>
        /// <param name="sender">The source of the suspend request.</param>
        /// <param name="e">Details about the suspend request.</param>
        private void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
            //TODO: Save application state and stop any background activity
            deferral.Complete();
        }
    }
}
