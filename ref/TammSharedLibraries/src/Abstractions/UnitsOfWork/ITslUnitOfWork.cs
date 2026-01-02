using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.Tamm.Abstractions.App;

namespace Terranova.Tamm.Abstractions.UnitsOfWork
{
    public interface ITslUnitOfWork<TContext> : ITrnUnitOfWork<TContext>
        where TContext : ITslContext
    {
    }
}
