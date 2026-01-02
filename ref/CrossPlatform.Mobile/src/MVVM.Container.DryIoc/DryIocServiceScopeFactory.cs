using DryIoc;
using Microsoft.Extensions.DependencyInjection;


namespace Terranova.CrossPlatform.Mobile.MVVM.Container.DryIoc;

internal sealed class DryIocServiceScopeFactory : IServiceScopeFactory
{
    private readonly IResolverContext _scopedResolver;

    public DryIocServiceScopeFactory(IResolverContext scopedResolver) => this._scopedResolver = scopedResolver;

    public IServiceScope CreateScope()
    {
        IResolverContext resolverContext = this._scopedResolver;
        return new DryIocServiceScope(resolverContext.WithCurrentScope((resolverContext.ScopeContext is null ? Scope.Of(resolverContext.OwnCurrentScope) : resolverContext.ScopeContext.SetCurrent((IScope p) => Scope.Of(p)))));
    }
}
