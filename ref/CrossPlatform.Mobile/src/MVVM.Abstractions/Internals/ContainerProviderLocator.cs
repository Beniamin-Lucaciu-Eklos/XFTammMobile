using System.ComponentModel;


#nullable enable
namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc.Internals;

[EditorBrowsable(EditorBrowsableState.Never)]
public class ContainerProviderLocator
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    public IContainerProvider? Current { get; set; }
}
