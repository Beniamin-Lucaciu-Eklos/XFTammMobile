using DryIoc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc.Internals;
using DryIocContainer = DryIoc.Container;

namespace Terranova.CrossPlatform.Mobile.MVVM.Container.DryIoc;

public class DryIocContainerExtension : IContainerExtension<IContainer>, IContainerExtension, IContainerProvider, IContainerRegistry, IContainerInfo, IServiceCollectionAware
{
    private DryIocScopedProvider? _currentScope;

    public IScopedProvider? CurrentScope
    {
        get
        {
            return this._currentScope;
        }
    }

    public static Rules DefaultRules
    {
        get
        {
            return Rules.Default.WithConcreteTypeDynamicRegistrations(null, Reuse.Transient).With(Made.Of(FactoryMethod.ConstructorWithResolvableArguments, null, null, false), false).WithFuncAndLazyWithoutRegistration().WithTrackingDisposableTransients().WithFactorySelector(Rules.SelectLastRegisteredFactory());
        }
    }

    public IContainer Instance
    {
        get;
    }

    public DryIocContainerExtension() : this(DryIocContainerExtension.DefaultRules)
    {
    }

    public DryIocContainerExtension(Rules rules) : this(new DryIocContainer(rules, null))
    {
    }

    public DryIocContainerExtension(IContainer container)
    {
        this.Instance = container;
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterInstance<IContainerExtension>(this, nullable, null, null);
        nullable = null;
        this.Instance.Register<ContainerProviderLocator>(Reuse.Scoped, null, null, nullable, null);
        nullable = null;
        this.Instance.RegisterDelegate<IContainerProvider>((IResolverContext r) =>
        {
            if (!r.IsScoped())
            {
                return this;
            }
            IContainerProvider current = r.Resolve<ContainerProviderLocator>(IfUnresolved.Throw).Current;
            if (current is null)
            {
                throw new InvalidOperationException("The Container has not been set for this Scope.");
            }
            return current;
        }, Reuse.Transient, null, nullable, null);
        ExceptionExtensions.RegisterFrameworkExceptionType(typeof(ContainerException));
    }

    public virtual IScopedProvider CreateScope()
    {
        return this.CreateScopeInternal();
    }

    protected IScopedProvider CreateScopeInternal()
    {
        IResolverContext resolverContext = this.Instance.OpenScope();
        this._currentScope = new DryIocScopedProvider(resolverContext);
        return this._currentScope;
    }

    public IServiceProvider CreateServiceProvider()
    {
        DryIocServiceProviderCapabilities dryIocServiceProviderCapability = new DryIocServiceProviderCapabilities(this.Instance);
        IScope singletonScope = this.Instance.SingletonScope;
        singletonScope.Use<IServiceProviderIsService>(dryIocServiceProviderCapability);
        singletonScope.Use<ISupportRequiredService>(dryIocServiceProviderCapability);
        singletonScope.UseFactory<IServiceScopeFactory>((IResolverContext r) => new DryIocServiceScopeFactory(r));
        return this.Instance;
    }

    public void FinalizeExtension()
    {
    }

    public bool IsRegistered(Type type)
    {
        return this.Instance.IsRegistered(type, null, FactoryType.Service, null);
    }

    public bool IsRegistered(Type type, string name)
    {
        if (this.Instance.IsRegistered(type, name, FactoryType.Service, null))
        {
            return true;
        }
        return this.Instance.IsRegistered(type, name, FactoryType.Wrapper, null);
    }

    public void Populate(IServiceCollection services)
    {
        foreach (ServiceDescriptor service in services)
        {
            DryIocContainerExtension.RegisterDescriptor(this.Instance, service);
        }
        this.Instance.Validate((Func<ServiceRegistrationInfo, bool>)null);
    }

    Type IContainerInfo.GetRegistrationType(string key)
    {
        ServiceRegistrationInfo serviceRegistrationInfo = this.Instance.GetServiceRegistrations().Where<ServiceRegistrationInfo>((ServiceRegistrationInfo r) =>
        {
            string str;
            string str1 = key;
            object optionalServiceKey = r.OptionalServiceKey;
            if (optionalServiceKey is not null)
            {
                str = optionalServiceKey.ToString();
            }
            else
            {
                str = null;
            }
            return str1.Equals(str, StringComparison.Ordinal);
        }).FirstOrDefault<ServiceRegistrationInfo>();
        if (serviceRegistrationInfo.OptionalServiceKey is null)
        {
            serviceRegistrationInfo = (
                from r in this.Instance.GetServiceRegistrations()
                where key.Equals(r.ImplementationType.Name, StringComparison.Ordinal)
                select r).FirstOrDefault<ServiceRegistrationInfo>();
        }
        return serviceRegistrationInfo.ImplementationType;
    }

    Type IContainerInfo.GetRegistrationType(Type serviceType)
    {
        ServiceRegistrationInfo serviceRegistrationInfo = (
            from x in this.Instance.GetServiceRegistrations()
            where x.ServiceType == serviceType
            select x).FirstOrDefault<ServiceRegistrationInfo>();
        if (serviceRegistrationInfo.ServiceType is null)
        {
            return null;
        }
        return serviceRegistrationInfo.ImplementationType;
    }

    public IContainerRegistry Register(Type from, Type to)
    {
        this.Instance.Register(from, to, Reuse.Transient);
        return this;
    }

    public IContainerRegistry Register(Type from, Type to, string name)
    {
        this.Instance.Register(from, to, Reuse.Transient, null, null, new IfAlreadyRegistered?(IfAlreadyRegistered.Replace), name);
        return this;
    }

    public IContainerRegistry Register(Type type, Func<object> factoryMethod)
    {
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterDelegate(type, (IResolverContext r) => factoryMethod(), Reuse.Transient, null, nullable, null);
        return this;
    }

    public IContainerRegistry Register(Type type, Func<IContainerProvider, object> factoryMethod)
    {
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterDelegate<IContainerProvider>(type, factoryMethod, Reuse.Transient, null, nullable, null);
        return this;
    }

    private static void RegisterDescriptor(IContainer container, ServiceDescriptor descriptor)
    {
        IfAlreadyRegistered? nullable;
        Type serviceType = descriptor.ServiceType;
        Type implementationType = descriptor.ImplementationType;
        if (implementationType is not null)
        {
            nullable = null;
            container.Register(ReflectionFactory.Of(implementationType, DryIocContainerExtension.ToReuse(descriptor.Lifetime)), serviceType, null, nullable, implementationType == serviceType);
            return;
        }
        if (descriptor.ImplementationFactory is not null)
        {
            nullable = null;
            container.Register(DelegateFactory.Of(new FactoryDelegate(descriptor.ImplementationFactory.ToFactoryDelegate<object>), DryIocContainerExtension.ToReuse(descriptor.Lifetime)), serviceType, null, nullable, true);
            return;
        }
        object implementationInstance = descriptor.ImplementationInstance;
        nullable = null;
        container.Register(InstanceFactory.Of(implementationInstance), serviceType, null, nullable, true);
        container.TrackDisposable(implementationInstance);
    }

    public IContainerRegistry RegisterInstance(Type type, object instance)
    {
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterInstance(type, instance, nullable, null, null);
        return this;
    }

    public IContainerRegistry RegisterInstance(Type type, object instance, string name)
    {
        this.Instance.RegisterInstance(type, instance, new IfAlreadyRegistered?(IfAlreadyRegistered.Replace), null, name);
        return this;
    }

    public IContainerRegistry RegisterMany(Type type, params Type[] serviceTypes)
    {
        if (serviceTypes.Length == 0)
        {
            serviceTypes = type.GetInterfaces();
        }
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterMany(serviceTypes, type, Reuse.Transient, null, null, nullable, null);
        return this;
    }

    public IContainerRegistry RegisterManySingleton(Type type, params Type[] serviceTypes)
    {
        if (serviceTypes.Length == 0)
        {
            serviceTypes = type.GetInterfaces();
        }
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterMany(serviceTypes, type, Reuse.Singleton, null, null, nullable, null);
        return this;
    }

    public IContainerRegistry RegisterScoped(Type from, Type to)
    {
        this.Instance.Register(from, to, Reuse.ScopedOrSingleton);
        return this;
    }

    public IContainerRegistry RegisterScoped(Type type, Func<object> factoryMethod)
    {
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterDelegate(type, (IResolverContext r) => factoryMethod(), Reuse.ScopedOrSingleton, null, nullable, null);
        return this;
    }

    public IContainerRegistry RegisterScoped(Type type, Func<IContainerProvider, object> factoryMethod)
    {
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterDelegate<IContainerProvider>(type, factoryMethod, Reuse.ScopedOrSingleton, null, nullable, null);
        return this;
    }

    public IContainerRegistry RegisterSingleton(Type from, Type to)
    {
        this.Instance.Register(from, to, Reuse.Singleton);
        return this;
    }

    public IContainerRegistry RegisterSingleton(Type from, Type to, string name)
    {
        this.Instance.Register(from, to, Reuse.Singleton, null, null, new IfAlreadyRegistered?(IfAlreadyRegistered.Replace), name);
        return this;
    }

    public IContainerRegistry RegisterSingleton(Type type, Func<object> factoryMethod)
    {
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterDelegate(type, (IResolverContext r) => factoryMethod(), Reuse.Singleton, null, nullable, null);
        return this;
    }

    public IContainerRegistry RegisterSingleton(Type type, Func<IContainerProvider, object> factoryMethod)
    {
        IfAlreadyRegistered? nullable = null;
        this.Instance.RegisterDelegate<IContainerProvider>(type, factoryMethod, Reuse.Singleton, null, nullable, null);
        return this;
    }

    public object Resolve(Type type)
    {
        return this.Resolve(type, Array.Empty<ValueTuple<Type, object>>());
    }

    public object Resolve(Type type, string name)
    {
        return this.Resolve(type, name, Array.Empty<ValueTuple<Type, object>>());
    }

    public object Resolve(Type type, params ValueTuple<Type, object>[] parameters)
    {
        object obj;
        try
        {
            List<object> list = (
                from x in (IEnumerable<ValueTuple<Type, object>>)parameters
                where !(x.Item2 is IContainerProvider)
                select x.Item2).ToList<object>();
            list.Add(this);
            obj = this.Instance.Resolve(type, list.ToArray(), IfUnresolved.Throw, (Type)null, (object)null);
        }
        catch (Exception exception)
        {
            throw new ContainerResolutionException(type, exception, this);
        }
        return obj;
    }

    public object Resolve(Type type, string name, params ValueTuple<Type, object>[] parameters)
    {
        object obj;
        try
        {
            List<object> list = (
                from x in (IEnumerable<ValueTuple<Type, object>>)parameters
                where !(x.Item2 is IContainerProvider)
                select x.Item2).ToList<object>();
            list.Add(this);
            obj = this.Instance.Resolve(type, name, IfUnresolved.Throw, (Type)null, list.ToArray());
        }
        catch (Exception exception)
        {
            throw new ContainerResolutionException(type, name, exception, this);
        }
        return obj;
    }

    private static IReuse ToReuse(ServiceLifetime lifetime)
    {
        if (lifetime == ServiceLifetime.Singleton)
        {
            return Reuse.Singleton;
        }
        if (lifetime != ServiceLifetime.Scoped)
        {
            return Reuse.Transient;
        }
        return Reuse.ScopedOrSingleton;
    }
}
