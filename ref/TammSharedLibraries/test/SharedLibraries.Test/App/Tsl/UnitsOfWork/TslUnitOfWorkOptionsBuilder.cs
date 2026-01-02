using System;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.Tamm.Abstractions.App;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TslUnitOfWorkOptionsBuilder<TContext> : TrnUnitOfWorkOptionsBuilder<TslDataSupportOptionsBuilder,
                                                                            TContext,
                                                                            TslContextOptions,
                                                                            TslContextBuilder<TContext>,
                                                                            TslUnitOfWorkOptions<TContext>,
                                                                            TslUnitOfWorkOptionsBuilder<TContext>>
    where TContext : ITslContext
{
    public TslUnitOfWorkOptionsBuilder(IServiceProvider serviceProvider, TslUnitOfWorkOptions<TContext> settings = null)
        : base(serviceProvider, settings)
    {
    }

    protected override TslContextBuilder<TContext> CreateContextBuilder()
    {
        return new TslContextBuilder<TContext>(new TslDataSupportOptionsBuilder(ServiceProvider));
    }
}
