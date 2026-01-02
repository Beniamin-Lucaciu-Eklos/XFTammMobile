using DryIoc;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;


namespace Terranova.CrossPlatform.Mobile.MVVM.Container.DryIoc;

public static class MvvmIocExtensions
{
    public static IContainer GetContainer(this IContainerProvider containerProvider) => ((IContainerExtension<IContainer>)containerProvider).Instance;

    public static IContainer GetContainer(this IContainerRegistry containerRegistry) => ((IContainerExtension<IContainer>)containerRegistry).Instance;
}
