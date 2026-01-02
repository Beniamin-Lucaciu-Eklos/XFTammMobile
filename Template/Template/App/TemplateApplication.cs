using Prism.Events;
using System;
using System.IO;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Template.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Core.Data.Sqlite;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Xamarin.Forms;
using Prism.Plugin.Popups;
using Prism.Ioc;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Template.Views;
using Terranova.CrossPlatform.Mobile.Template.ViewModels;
using Terranova.CrossPlatform.Mobile.Core.Users;
using Terranova.CrossPlatform.Mobile.Template.Data;

[assembly: ExportFont("MaterialIcons-Regular.ttf", Alias = "MaterialIcons")]
namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ITemplateApplication : ITrnMobileApplication
    {
        new ITemplateAppConfiguration Configuration { get; }

        new ITemplatePlatformService PlatformService { get; }

        new ITemplateAppStorageInfo StorageInfo { get; }
    }

    public class TemplateApplication : TrnMobileApplication, ITemplateApplication
    {
        public TemplateApplication()
              : this(default, false)
        {
        }

        public TemplateApplication(ITrnMobilePlatformService platformService, bool isAppToApp)
            : base(platformService, isAppToApp)
        {
        }


        protected override void Initialize()
        {
            base.Initialize();

            try
            {
                string mode = IsAppToApp ? "AppToApp" : "Stand-alone";
                var payload = new { Version = Configuration.Version.FullVersion, Mode = mode };
                TrnLogger.Instance.WriteEntry(new TemplateLogEntry(TemplateLogTags.ApplicationStart, null, null, null, payload));


                Resources.Add(new ResourceDictionaries.AppStyles());

                Title = TemplateResourceManager.Instance.GetResource("General_AppTitle");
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
            Container.RegisterFactory<ITemplateContext>(c => context.Value);

            Container.RegisterType(typeof(IConfigurationUnitOfWork), typeof(ConfigurationUnitOfWork));
            Container.RegisterType(typeof(ITemplateUnitOfWork), typeof(TestPageUnitOfWork));
            Container.RegisterType<ITrnNavigationService, TrnNavigationService>();

            var containerRegistry = Container.ContainerRegistry;

            containerRegistry.RegisterPopupNavigationService();
            containerRegistry.RegisterPopupDialogService();

            containerRegistry.RegisterDialog<TrnMessageBoxDialog, TrnMessageBoxViewModel>();
            containerRegistry.RegisterDialog<TrnProgressDialog, TrnProgressViewModel>();

            containerRegistry.RegisterForNavigation<NavigationPage>();
            containerRegistry.RegisterForNavigation<LoginPage, LoginViewModel>();
            containerRegistry.RegisterForNavigation<TestPage, TestPageViewModel>();

            containerRegistry.RegisterDialog<AppVersionPage, AppVersionPageViewModel>();
        }


        protected override async void OnInitialized()
        {
            base.OnInitialized();

            await Container.Resolve<ITrnNavigationService>().NavigateToLoginPageAsync();
            return;
        }




        public ITemplateContext BuildContext()
        {
            var databasePathFileName = Path.Combine(StorageInfo.DatabasePath.FullPath, Configuration.DatabaseName);
            var connectionString = $"Data Source={databasePathFileName}";

            var dbSupport = new TrnSqliteSupport(new TrnSQLiteDataSettings()
            {
                ConnectionString = connectionString,
                DatabaseName = Configuration.DatabaseName,
                MapperBehaviourKind = TrnMapperBehaviourKind.TerranovaMapperBehaviour,
                Dto = TrnDtoSettings.Default
            });

            var context = new TemplateContext
            (
                new Lazy<ITrnMobileUser>(() => new TrnMobileUser()),
                new Lazy<ITemplateApplication>(() => this),
                new Lazy<ITrnDataSupport>(() => dbSupport),
                new Lazy<ITrnLogger>(() => TrnLogger.Instance),
                new Lazy<IEventAggregator>(() => Container.Resolve<IEventAggregator>())
            );

            return context;
        }

        //equivale a onstop di android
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

        //equivale a OnCreate di Android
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

        //equivale a OnRestart di android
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

        public override void TerminateAppToApp() => PlatformService.TerminateAppToApp();

        public new ITemplateAppConfiguration Configuration => (ITemplateAppConfiguration)base.Configuration;

        public new ITemplatePlatformService PlatformService => (ITemplatePlatformService)base.PlatformService;

        public new ITemplateAppStorageInfo StorageInfo => (ITemplateAppStorageInfo)base.StorageInfo;

    }
}