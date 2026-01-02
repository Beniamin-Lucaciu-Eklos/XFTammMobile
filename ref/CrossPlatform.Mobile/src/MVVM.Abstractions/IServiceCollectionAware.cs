using Microsoft.Extensions.DependencyInjection;
using System;


#nullable enable
namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc
{
  public interface IServiceCollectionAware : 
    IContainerExtension,
    IContainerProvider,
    IContainerRegistry
  {
    void Populate(IServiceCollection services);

    IServiceProvider CreateServiceProvider();
  }
}
