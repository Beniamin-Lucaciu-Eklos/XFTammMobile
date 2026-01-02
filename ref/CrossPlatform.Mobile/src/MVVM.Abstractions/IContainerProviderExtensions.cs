using System;


#nullable enable
namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc;

public static class IContainerProviderExtensions
{
    public static T Resolve<T>(this IContainerProvider provider) => (T)provider.Resolve(typeof(T));

    public static T Resolve<T>(
      this IContainerProvider provider,
      params (Type Type, object Instance)[] parameters)
    {
        return (T)provider.Resolve(typeof(T), parameters);
    }

    public static T Resolve<T>(
      this IContainerProvider provider,
      string name,
      params (Type Type, object Instance)[] parameters)
    {
        return (T)provider.Resolve(typeof(T), name, parameters);
    }

    public static T Resolve<T>(this IContainerProvider provider, string name) => (T)provider.Resolve(typeof(T), name);

    public static bool IsRegistered<T>(this IContainerProvider containerProvider) => containerProvider.IsRegistered(typeof(T));

    internal static bool IsRegistered(this IContainerProvider containerProvider, Type type) => containerProvider is IContainerRegistry containerRegistry && containerRegistry.IsRegistered(type);

    public static bool IsRegistered<T>(this IContainerProvider containerProvider, string name) => containerProvider.IsRegistered(typeof(T), name);

    internal static bool IsRegistered(
      this IContainerProvider containerProvider,
      Type type,
      string name)
    {
        return containerProvider is IContainerRegistry containerRegistry && containerRegistry.IsRegistered(type, name);
    }
}
