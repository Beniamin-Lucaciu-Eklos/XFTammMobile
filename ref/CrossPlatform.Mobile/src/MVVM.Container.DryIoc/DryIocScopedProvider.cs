
using DryIoc;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc.Internals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

#nullable enable
namespace Terranova.CrossPlatform.Mobile.MVVM.Container.DryIoc;

internal class DryIocScopedProvider : IScopedProvider, IContainerProvider, IDisposable
{
    private readonly List<IScopedProvider> _children = new List<IScopedProvider>();

    public DryIocScopedProvider(IResolverContext resolver)
    {
        this.Resolver = resolver;
        this.Resolver.Resolve<ContainerProviderLocator>(IfUnresolved.Throw).Current = this;
    }

    public bool IsAttached { get; set; }

    public IResolverContext? Resolver { get; private set; }

    public IScopedProvider? CurrentScope => (IScopedProvider)this;

    public IScopedProvider CreateChildScope()
    {
        DryIocScopedProvider childScope = new DryIocScopedProvider(ResolverContext.OpenScope(this.Resolver));
        this._children.Add((IScopedProvider)childScope);
        return (IScopedProvider)childScope;
    }

    public IScopedProvider CreateScope() => ContainerLocator.Container.CreateScope();

    public void Dispose()
    {
        this._children.ForEach((IScopedProvider x) => x.Dispose());
        this._children.Clear();
        IResolverContext resolver = this.Resolver;
        if (resolver is not null)
        {
            resolver.Dispose();
        }
        else
        {
        }
        this.Resolver = null;
    }

    public object Resolve(Type type)
    {
        return this.Resolve(type, Array.Empty<ValueTuple<Type, object>>());
    }

    public object Resolve(Type type, string name)
    {
        return this.Resolve(type, name, Array.Empty<ValueTuple<Type, object>>());
    }

    public object Resolve(Type type, params (Type Type, object Instance)[] parameters)
    {
        object obj;
        try
        {
            List<object> list = (
                from x in (IEnumerable<ValueTuple<Type, object>>)parameters
                where !(x.Item2 is IContainerProvider)
                select x.Item2).ToList<object>();
            list.Add(this);
            obj = Resolver.Resolve(type, list.ToArray(),ifUnresolved: IfUnresolved.Throw, (Type)null,serviceKey: null);
        }
        catch (Exception exception)
        {
            throw new ContainerResolutionException(type, exception, this);
        }
        return obj;
    }

    public object Resolve(Type type, string name, params (Type Type, object Instance)[] parameters)
    {
        object obj;
        try
        {
            List<object> list = (
                from x in (IEnumerable<ValueTuple<Type, object>>)parameters
                where !(x.Item2 is IContainerProvider)
                select x.Item2).ToList<object>();
            list.Add(this);
            obj = this.Resolver.Resolve(type, name, IfUnresolved.Throw, (Type)null, list.ToArray());
        }
        catch (Exception exception)
        {
            throw new ContainerResolutionException(type, name, exception, this);
        }
        return obj;
    }
}
