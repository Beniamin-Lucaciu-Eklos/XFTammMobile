using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.Tamm.Abstractions.App;
using Terranova.Tamm.Mappers.Erp.V1.EIP.MCDM;
using Terranova.Tamm.SharedLibraries.Test.App;

namespace Terranova.Tamm.SharedLibraries.Test;

public abstract class TslTester : BaseTester
{
    protected const string NonParallelCollection = "NonParallelCollection";

    private static readonly Lazy<ITslApplicationFake> _application = new Lazy<ITslApplicationFake>(() =>
    {
        var appBuilder = new TslAppBuilderFake();
        return appBuilder.Build();
    });

    protected ITslApplicationFake Application => _application.Value;

    protected ITslContextStub GetContext(IServiceScope scope)
    {
        var contextFactory = scope.ServiceProvider.GetRequiredService<ITslContextFactory<ITslContextStub>>();
        var context = contextFactory.Create().Value;
        return context;
    }

    protected IMcdmExchangeUnitOfWork GetMcdmExchangeUnitOfWork(IServiceScope scope)
    {
        var uowFactory = scope.ServiceProvider.GetRequiredService<ITslUnitOfWorkFactory<IMcdmExchangeUnitOfWork, ITslContext>>();

        var uow = uowFactory.Create(b => b.UseContext(c => c.Data.UseTwsURA_LACES())).Value;

        return uow;
    }

    protected ITslUnitOfWorkStub GetUnitOfWork(IServiceScope scope)
    {
        var uowFactory = scope.ServiceProvider.GetRequiredService<ITslUnitOfWorkFactory<ITslUnitOfWorkStub, ITslContextStub>>();

        var uow = uowFactory.Create(b => b.UseContext(c => c.Data.UseLocalSqlServer())).Value;

        return uow;
    }
}
