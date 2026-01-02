using Prism.Ioc;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Template.ViewModels;
using Terranova.CrossPlatform.Mobile.Template.Views;
using Xamarin.Forms;

[assembly: ExportFont("MaterialIcons-Regular.ttf", Alias = "MaterialIcons")]
namespace Terranova.CrossPlatform.Mobile.Template
{
    public class App : TemplateApplication
    {
        /* 
         * The Xamarin Forms XAML Previewer in Visual Studio uses System.Activator.CreateInstance.
         * This imposes a limitation in which the App class must have a default constructor. 
         * App(IPlatformInitializer initializer = null) cannot be handled by the Activator.
         */

        public App(ITemplatePlatformInitializer initializer)
            : base(initializer)
        {
        }

        protected override async void OnInitialize()
        {
            try
            {
                base.OnInitialize();

                Resources.Add(new Terranova.CrossPlatform.Mobile.Template.ResourceDictionaries.AppStyles());

                Environment = new TemplateApplicationEnvironment(Initializer.LanguageTag, Initializer.StorageInfo);

                SetLanguage(Initializer.LanguageTag);

                Version = Initializer.Configuration.Version;

                await NavigationService.NavigateToTestPageAsync();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        protected override void OnRegisterTypes()
        {
            var context = new Lazy<ITemplateContext>(() => BuildContext());
            DependencyResolver.RegisterFactory<ITemplateContext>(c => context.Value);

            var containerRegistry = DependencyResolver.ContainerRegistry;

            DependencyResolver.RegisterType(typeof(ITemplateUnitOfWork), typeof(TestPageUnitOfWork));

            containerRegistry.RegisterDialog<TrnMessageBoxDialog, TrnMessageBoxViewModel>();
            containerRegistry.RegisterDialog<TrnProgressDialog, TrnProgressViewModel>();

            containerRegistry.RegisterForNavigation<NavigationPage>();
            containerRegistry.RegisterForNavigation<LoginPage, LoginViewModel>();
            containerRegistry.RegisterForNavigation<TestPage, TestPageViewModel>();

            containerRegistry.RegisterDialog<AppVersionPage, AppVersionPageViewModel>();
        }

        //Android OnStop
        protected override void OnSleep()
        {
            try
            {
                base.OnSleep();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        //Android OnCreate
        protected override void OnStart()
        {
            try
            {
                base.OnStart();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        //Android OnRestart
        protected override void OnResume()
        {
            try
            {
                base.OnResume();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }
    }
}