using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.Tamm.Abstractions.App;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TslUnitOfWorkOptions<TContext> : TrnUnitOfWorkOptions<TContext>
    where TContext : ITslContext
{
}