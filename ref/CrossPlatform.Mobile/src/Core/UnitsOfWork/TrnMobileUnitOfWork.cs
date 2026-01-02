using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.CrossPlatform.Mobile.Core.UnitsOfWork
{
    public interface ITrnMobileUnitOfWork : ITrnUnitOfWork
    {
        new ITrnMobileContext Context { get; }
    }

    public interface ITrnMobileUnitOfWork<TContext> : ITrnMobileUnitOfWork, ITrnUnitOfWork<TContext>
        where TContext : ITrnMobileContext
    {
        new TContext Context { get; }
    }

    public abstract class TrnMobileUnitOfWork<TContext> : TrnUnitOfWork<TContext>, ITrnMobileUnitOfWork<TContext>
        where TContext : ITrnMobileContext
    {
        ITrnMobileContext ITrnMobileUnitOfWork.Context => Context;
    }
}