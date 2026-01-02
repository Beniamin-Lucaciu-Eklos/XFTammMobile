using System;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.Tamm.Abstractions.App;
using Terranova.Tamm.Abstractions.UnitsOfWork;
using Terranova.Tamm.SharedLibraries.Test.App;

namespace Terranova.Tamm.SharedLibraries.Test;

public interface ITslUnitOfWorkFactory<TUnitOfWork, TContext> : ITrnUnitOfWorkFactory<TslDataSupportOptionsBuilder,
                                                                                TContext,
                                                                                TslContextOptions,
                                                                                TslContextBuilder<TContext>,
                                                                                TslUnitOfWorkOptions<TContext>,
                                                                                TUnitOfWork,
                                                                                TslUnitOfWorkOptionsBuilder<TContext>>
    where TUnitOfWork : ITslUnitOfWork<TContext>
    where TContext : ITslContext
{
}

public class TslUnitOfWorkFactory<TUnitOfWork, TContext> : TrnUnitOfWorkFactory<TslDataSupportOptionsBuilder,
                                                                                TContext,
                                                                                TslContextOptions,
                                                                                TslContextBuilder<TContext>,
                                                                                TslUnitOfWorkOptions<TContext>,
                                                                                TUnitOfWork,
                                                                                TslUnitOfWorkOptionsBuilder<TContext>>,
                                                            ITslUnitOfWorkFactory<TUnitOfWork, TContext>
    where TUnitOfWork : ITslUnitOfWork<TContext>
    where TContext : ITslContext
{
    public TslUnitOfWorkFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override TslUnitOfWorkOptionsBuilder<TContext> CreateBuilder()
    {
        return new TslUnitOfWorkOptionsBuilder<TContext>(ServiceProvider);
    }
}