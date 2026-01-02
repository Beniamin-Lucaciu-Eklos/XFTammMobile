
namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc;

public interface IContainerExtension : IContainerProvider, IContainerRegistry
{
    void FinalizeExtension();
}

public interface IContainerExtension<TContainer> :
  IContainerExtension,
  IContainerProvider,
  IContainerRegistry
{
    TContainer Instance { get; }
}
