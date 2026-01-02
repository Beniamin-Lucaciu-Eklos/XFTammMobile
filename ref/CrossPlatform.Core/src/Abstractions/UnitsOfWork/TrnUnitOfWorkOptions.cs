using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork
{
    [ExcludeFromCodeCoverage]
    public class TrnUnitOfWorkOptions<TContext> : ITrnAcquireService<TrnUnitOfWorkOptions<TContext>>
        where TContext : ITrnContext
    {
        public virtual TContext Context { get; set; }

        public virtual ITrnUnitOfWork<TContext> Parent { get; set; }

        public TrnUnitOfWorkOptions<TContext> Acquire(TrnUnitOfWorkOptions<TContext> other)
        {
            if (other is not null && other != this)
            {
                Context = other.Context;
                Parent = other.Parent;
            }

            return this;
        }
    }
}
