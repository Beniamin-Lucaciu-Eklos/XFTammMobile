using Terranova.CrossPlatform.Mobile.MVVM.Container.DryIoc;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc.Internals;

namespace Terranova.CrossPlatform.Mobile.MVVM.Forms.App
{
    //TMBL [BOOTSTRAP]
    public interface IApplicationBootstrapper
    {
        string NavigationServiceName { get; }

        bool IsContainerExtensionAlreadySet { get; }

        DryIocContainerExtension DryIocContainerExtension { get; }

        IContainerExtension ContainerExtension { get; }
        IContainerProvider Container { get; }
        IContainerRegistry ContainerRegistry { get; }
        IContainerInfo ContainerInfo { get; }
        IServiceCollectionAware ServiceCollectionAware { get; }

        void FinalizeExtensionAndModuleCatalog();

        void FinalizeBootstrap();
    }
}
