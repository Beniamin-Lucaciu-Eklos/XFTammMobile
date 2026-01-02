using DryIoc;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Mobile.MVVM.AppModel;
using Terranova.CrossPlatform.Mobile.MVVM.Common;
using Terranova.CrossPlatform.Mobile.MVVM.Container.DryIoc;
using Terranova.CrossPlatform.Mobile.MVVM.Extensions;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc.Internals;
using Terranova.CrossPlatform.Mobile.MVVM.Modularity;
using Terranova.CrossPlatform.Mobile.MVVM.Mvvm;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace Terranova.CrossPlatform.Mobile.MVVM.Forms.App
{
    /// <summary>
    /// The Base implementation for a PrismApplication
    /// </summary>
    public abstract class MvvmApplication : Application, IApplicationBootstrapper
    {
        /// <summary>
        /// Gets the Current PrismApplication
        /// </summary>
        public new static MvvmApplication Current => (MvvmApplication)Application.Current;

        /// <summary>
        /// The registration name to create a new transient instance of the <see cref="INavigationService"/>
        /// </summary>
        public const string DefaultNavigationServiceName = "PageNavigationService";

        private IModuleCatalog _moduleCatalog;
        private Page _previousPage = null;

        /// <summary>
        /// Gets the <see cref="INavigationService"/> for the application.
        /// </summary>
        protected INavigationService NavigationService { get; set; }

        /// <summary>
        /// Initializes a new instance of <see cref="MvvmApplication" /> using the default constructor
        /// </summary>
        protected MvvmApplication()
            : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of <see cref="MvvmApplication" /> with a <see cref="IPlatformInitializer" />.
        /// Used when there are specific types that need to be registered on the platform.
        /// </summary>
        /// <param name="platformInitializer">The <see cref="IPlatformInitializer"/>.</param>
        protected MvvmApplication(IPlatformInitializer platformInitializer)
        {
            ModalPopping += PrismApplicationBase_ModalPopping;
            ModalPopped += PrismApplicationBase_ModalPopped;

            PlatformInitializer = platformInitializer;
            InitializeInternal();
        }

        /// <summary>
        /// Initializes a new instance of <see cref="MvvmApplication" /> with a <see cref="IPlatformInitializer" />.
        /// Used when there are specific types that need to be registered on the platform.
        /// Also determines whether to set the <see cref="DependencyResolver" /> for resolving Renderers and Platform Effects.
        /// </summary>
        /// <param name="platformInitializer">The <see cref="IPlatformInitializer"/>.</param>
        /// <param name="setFormsDependencyResolver">Should <see cref="MvvmApplication" /> set the <see cref="DependencyResolver" />.</param>
        [Obsolete]
        protected MvvmApplication(IPlatformInitializer platformInitializer, bool setFormsDependencyResolver)
            : this(platformInitializer)
        {
        }

        /// <summary>
        /// Run the initialization process.
        /// </summary>
        private void InitializeInternal()
        {
            ConfigureViewModelLocator();
            Initialize();
        }

        /// <summary>
        /// Configures the <see cref="ViewModelLocator"/> used by Prism.
        /// </summary>
        protected virtual void ConfigureViewModelLocator()
        {
            ViewModelLocationProvider.SetDefaultViewModelFactory((view, type) =>
            {
                List<(Type Type, object Instance)> overrides = new List<(Type, object)>();
                if (Container.IsRegistered<IResolverOverridesHelper>())
                {
                    var resolver = Container.Resolve<IResolverOverridesHelper>();
                    var resolverOverrides = resolver.GetOverrides();
                    if (resolverOverrides.Any())
                        overrides.AddRange(resolverOverrides);
                }

                if (!overrides.Any(x => x.Type == typeof(INavigationService)))
                {
                    var navService = CreateNavigationService(view);
                    overrides.Add((typeof(INavigationService), navService));
                }

                return Container.Resolve(type, overrides.ToArray());
            });
        }

        private INavigationService CreateNavigationService(object view)
        {
            if (view is Page page)
            {
                return Navigation.Xaml.Navigation.GetNavigationService(page);
            }
            else if (view is VisualElement visualElement && visualElement.TryGetParentPage(out var parent))
            {
                return Navigation.Xaml.Navigation.GetNavigationService(parent);
            }

            return Container.Resolve<INavigationService>();
        }

        //TMBL [BOOTSTRAP]
        /// <summary>
        /// Run the bootstrapper process.
        /// </summary>
        private void Initialize()
        {
            IsContainerExtensionAlreadySet = !ContainerLocator.TrySetContainerExtension(CreateContainerExtension());
            DryIocContainerExtension = (DryIocContainerExtension)ContainerLocator.Current;
            ContainerExtension = DryIocContainerExtension;
            Container = DryIocContainerExtension;
            ContainerRegistry = DryIocContainerExtension;
            ContainerInfo = DryIocContainerExtension;
            ServiceCollectionAware = DryIocContainerExtension;
        }

        public void FinalizeExtensionAndModuleCatalog()
        {
            ContainerExtension.FinalizeExtension();

            _moduleCatalog = Container.Resolve<IModuleCatalog>();
            ConfigureModuleCatalog(_moduleCatalog);
        }

        public void FinalizeBootstrap()
        {
            _moduleCatalog ??= Container.Resolve<IModuleCatalog>();

            ContainerExtension.CreateScope();
            NavigationService = ContainerExtension.Resolve<INavigationService>();

            InitializeModules();
        }

        /// <summary>
        /// Creates the container used by Prism.
        /// </summary>
        /// <returns>The container</returns>
        private DryIocContainerExtension CreateContainerExtension()
        {
            return new DryIocContainerExtension(CreateContainerRules());
        }

        /// <summary>
        /// Create <see cref="Rules" /> to alter behavior of <see cref="IContainer" />
        /// </summary>
        /// <returns>An instance of <see cref="Rules" /></returns>
        protected virtual Rules CreateContainerRules() => DryIocContainerExtension.DefaultRules;

        /// <summary>
        /// Used to register types with the container that will be used by your application.
        /// </summary>
        //protected abstract void RegisterTypes(IContainerRegistry containerRegistry);

        /// <summary>
        /// Configures the <see cref="IModuleCatalog"/> used by Prism.
        /// </summary>
        /// <param name="moduleCatalog">The ModuleCatalog to configure</param>
        protected virtual void ConfigureModuleCatalog(IModuleCatalog moduleCatalog) { }

        /// <summary>
        /// Initializes the modules.
        /// </summary>
        protected virtual void InitializeModules()
        {
            if (_moduleCatalog.Modules.Any())
            {
                IModuleManager manager = Container.Resolve<IModuleManager>();
                manager.Run();
            }
        }

        /// <summary>
        /// Application developers override this method to perform actions when the application
        /// resumes from a sleeping state
        /// </summary>
        /// <remarks>
        /// Be sure to call base.OnResume() or you will lose support for IApplicationLifecycleAware
        /// </remarks>
        protected override void OnResume()
        {
            if (MainPage is not null)
            {
                var page = PageUtilities.GetCurrentPage(MainPage);
                PageUtilities.InvokeViewAndViewModelAction<IApplicationLifecycleAware>(page, x => x.OnResume());
            }
        }

        /// <summary>
        /// Application developers override this method to perform actions when the application
        /// enters the sleeping state
        /// </summary>
        /// <remarks>
        /// Be sure to call base.OnSleep() or you will lose support for IApplicationLifecycleAware
        /// </remarks>
        protected override void OnSleep()
        {
            if (MainPage is not null)
            {
                var page = PageUtilities.GetCurrentPage(MainPage);
                PageUtilities.InvokeViewAndViewModelAction<IApplicationLifecycleAware>(page, x => x.OnSleep());
            }
        }

        private void PrismApplicationBase_ModalPopping(object sender, ModalPoppingEventArgs e)
        {
            if (PageNavigationService.NavigationSource == PageNavigationSource.Device)
            {
                _previousPage = PageUtilities.GetOnNavigatedToTarget(e.Modal, MainPage, true);
            }
        }

        private void PrismApplicationBase_ModalPopped(object sender, ModalPoppedEventArgs e)
        {
            if (PageNavigationService.NavigationSource == PageNavigationSource.Device)
            {
                PageUtilities.HandleSystemGoBack(e.Modal, _previousPage);
                _previousPage = null;
            }
        }

        /// <summary>
        /// Get the Platform Initializer
        /// </summary>
        protected IPlatformInitializer PlatformInitializer { get; }

        public abstract IServiceProvider Services { get; }

        public bool IsContainerExtensionAlreadySet { get; private set; }

        public DryIocContainerExtension DryIocContainerExtension { get; private set; }

        public IContainerExtension ContainerExtension { get; private set; }

        public IContainerProvider Container { get; private set; }

        public IContainerRegistry ContainerRegistry { get; private set; }

        public IContainerInfo ContainerInfo { get; private set; }

        public IServiceCollectionAware ServiceCollectionAware { get; private set; }

        public string NavigationServiceName => DefaultNavigationServiceName;
    }
}
