using System;
using System.ComponentModel;

#nullable enable
namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc;


[EditorBrowsable(EditorBrowsableState.Never)]
public static class ContainerLocator
{
    private static IContainerExtension? _current;

    public static bool IsInitialized => ContainerLocator._current is not null;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public static IContainerExtension Current => ContainerLocator._current ?? throw new InvalidOperationException("You must initialize the Current Container.");

    public static IContainerProvider Container => (IContainerProvider)ContainerLocator.Current;

    public static void SetContainerExtension(IContainerExtension container) => ContainerLocator._current = container;

    public static bool TrySetContainerExtension(IContainerExtension container)
    {
        if (ContainerLocator._current is not null)
            return false;
        ContainerLocator._current = container;
        return true;
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public static void ResetContainer() => ContainerLocator._current = (IContainerExtension)null;
}
