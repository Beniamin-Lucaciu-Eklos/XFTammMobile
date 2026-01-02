using Terranova.CrossPlatform.Mobile.MVVM.Mvvm;

namespace Terranova.CrossPlatform.Mobile.MVVM.Common;

public interface IRegistryAware
{
    IViewRegistry Registry { get; }
}