using System;


#nullable enable
namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc;

public static class IContainerRegistryExtensions
{
    public static IContainerRegistry TryRegister(
      this IContainerRegistry containerRegistry,
      Type from,
      Type to)
    {
        if (!containerRegistry.IsRegistered(from))
            containerRegistry.Register(from, to);
        return containerRegistry;
    }

    public static IContainerRegistry TryRegister<TFrom, TTo>(
      this IContainerRegistry containerRegistry)
      where TTo : TFrom
    {
        return containerRegistry.TryRegister(typeof(TFrom), typeof(TTo));
    }

    public static IContainerRegistry TryRegister<T>(this IContainerRegistry containerRegistry) where T : class => containerRegistry.TryRegister(typeof(T), typeof(T));

    public static IContainerRegistry TryRegisterScoped(
      this IContainerRegistry containerRegistry,
      Type from,
      Type to)
    {
        if (!containerRegistry.IsRegistered(from))
            containerRegistry.RegisterScoped(from, to);
        return containerRegistry;
    }

    public static IContainerRegistry TryRegisterScoped<T>(this IContainerRegistry containerRegistry) where T : class => containerRegistry.TryRegisterScoped(typeof(T), typeof(T));

    public static IContainerRegistry TryRegisterScoped<TFrom, TTo>(
      this IContainerRegistry containerRegistry)
      where TTo : TFrom
    {
        return containerRegistry.TryRegisterScoped(typeof(TFrom), typeof(TTo));
    }

    public static IContainerRegistry TryRegisterSingleton(
      this IContainerRegistry containerRegistry,
      Type from,
      Type to)
    {
        if (!containerRegistry.IsRegistered(from))
            containerRegistry.RegisterSingleton(from, to);
        return containerRegistry;
    }

    public static IContainerRegistry TryRegisterSingleton<TFrom, TTo>(
      this IContainerRegistry containerRegistry)
      where TTo : TFrom
    {
        return containerRegistry.TryRegisterSingleton(typeof(TFrom), typeof(TTo));
    }

    public static IContainerRegistry TryRegisterSingleton<T>(
      this IContainerRegistry containerRegistry)
      where T : class
    {
        return containerRegistry.TryRegisterSingleton(typeof(T), typeof(T));
    }

    public static IContainerRegistry TryRegisterInstance<T>(
      this IContainerRegistry containerRegistry,
      T instance)
    {
        if (!containerRegistry.IsRegistered<T>())
            containerRegistry.RegisterInstance<T>(instance);
        return containerRegistry;
    }

    public static IContainerRegistry RegisterInstance<TInterface>(
      this IContainerRegistry containerRegistry,
      TInterface instance)
    {
        return (object)instance is not null ? containerRegistry.RegisterInstance(typeof(TInterface), (object)instance) : throw new ArgumentNullException(nameof(instance));
    }

    public static IContainerRegistry RegisterInstance<TInterface>(
      this IContainerRegistry containerRegistry,
      TInterface instance,
      string name)
    {
        if ((object)instance is null)
            throw new ArgumentNullException(nameof(instance));
        return containerRegistry.RegisterInstance(typeof(TInterface), (object)instance, name);
    }

    public static IContainerRegistry RegisterSingleton(
      this IContainerRegistry containerRegistry,
      Type type)
    {
        return containerRegistry.RegisterSingleton(type, type);
    }

    public static IContainerRegistry RegisterSingleton<TFrom, TTo>(
      this IContainerRegistry containerRegistry)
      where TTo : TFrom
    {
        return containerRegistry.RegisterSingleton(typeof(TFrom), typeof(TTo));
    }

    public static IContainerRegistry RegisterSingleton<TFrom, TTo>(
      this IContainerRegistry containerRegistry,
      string name)
      where TTo : TFrom
    {
        return containerRegistry.RegisterSingleton(typeof(TFrom), typeof(TTo), name);
    }

    public static IContainerRegistry RegisterSingleton<T>(this IContainerRegistry containerRegistry) => containerRegistry.RegisterSingleton(typeof(T));

    public static IContainerRegistry RegisterSingleton<T>(
      this IContainerRegistry containerRegistry,
      Func<object> factoryMethod)
    {
        return containerRegistry.RegisterSingleton(typeof(T), factoryMethod);
    }

    public static IContainerRegistry RegisterSingleton<T>(
      this IContainerRegistry containerRegistry,
      Func<IContainerProvider, object> factoryMethod)
    {
        return containerRegistry.RegisterSingleton(typeof(T), factoryMethod);
    }

    public static IContainerRegistry RegisterManySingleton<T>(
      this IContainerRegistry containerRegistry,
      params Type[] serviceTypes)
    {
        return containerRegistry.RegisterManySingleton(typeof(T), serviceTypes);
    }

    public static IContainerRegistry Register(this IContainerRegistry containerRegistry, Type type) => containerRegistry.Register(type, type);

    public static IContainerRegistry Register<T>(this IContainerRegistry containerRegistry) => containerRegistry.Register(typeof(T));

    public static IContainerRegistry Register(
      this IContainerRegistry containerRegistry,
      Type type,
      string name)
    {
        return containerRegistry.Register(type, type, name);
    }

    public static IContainerRegistry Register<T>(
      this IContainerRegistry containerRegistry,
      string name)
    {
        return containerRegistry.Register(typeof(T), name);
    }

    public static IContainerRegistry Register<TFrom, TTo>(this IContainerRegistry containerRegistry) where TTo : TFrom => containerRegistry.Register(typeof(TFrom), typeof(TTo));

    public static IContainerRegistry Register<TFrom, TTo>(
      this IContainerRegistry containerRegistry,
      string name)
      where TTo : TFrom
    {
        return containerRegistry.Register(typeof(TFrom), typeof(TTo), name);
    }

    public static IContainerRegistry Register<T>(
      this IContainerRegistry containerRegistry,
      Func<object> factoryMethod)
    {
        return containerRegistry.Register(typeof(T), factoryMethod);
    }

    public static IContainerRegistry Register<T>(
      this IContainerRegistry containerRegistry,
      Func<IContainerProvider, object> factoryMethod)
    {
        return containerRegistry.Register(typeof(T), factoryMethod);
    }

    public static IContainerRegistry RegisterMany<T>(
      this IContainerRegistry containerRegistry,
      params Type[] serviceTypes)
    {
        return containerRegistry.RegisterMany(typeof(T), serviceTypes);
    }

    public static IContainerRegistry RegisterScoped(
      this IContainerRegistry containerRegistry,
      Type type)
    {
        return containerRegistry.RegisterScoped(type, type);
    }

    public static IContainerRegistry RegisterScoped<T>(this IContainerRegistry containerRegistry) => containerRegistry.RegisterScoped(typeof(T));

    public static IContainerRegistry RegisterScoped<TFrom, TTo>(
      this IContainerRegistry containerRegistry)
      where TTo : TFrom
    {
        return containerRegistry.RegisterScoped(typeof(TFrom), typeof(TTo));
    }

    public static IContainerRegistry RegisterScoped<T>(
      this IContainerRegistry containerRegistry,
      Func<object> factoryMethod)
    {
        return containerRegistry.RegisterScoped(typeof(T), factoryMethod);
    }

    public static IContainerRegistry RegisterScoped<T>(
      this IContainerRegistry containerRegistry,
      Func<IContainerProvider, object> factoryMethod)
    {
        return containerRegistry.RegisterScoped(typeof(T), factoryMethod);
    }

    public static bool IsRegistered<T>(this IContainerRegistry containerRegistry) => containerRegistry.IsRegistered(typeof(T));

    public static bool IsRegistered<T>(this IContainerRegistry containerRegistry, string name) => containerRegistry.IsRegistered(typeof(T), name);
}
