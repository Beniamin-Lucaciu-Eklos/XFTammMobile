using System;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.CrossPlatform.Core.Tests.App;

namespace Terranova.CrossPlatform.Core.Tests;

public interface IUnitOfWorkFactoryStub<TUnitOfWork> : ITrnUnitOfWorkFactory<DataSupportOptionsBuilderStub,
                                                                                IContextStub,
                                                                                ContextOptionsStub,
                                                                                ContextBuilderStub,
                                                                                UnitOfWorkOptionsStub,
                                                                                TUnitOfWork,
                                                                                UnitOfWorkOptionsBuilderStub>
    where TUnitOfWork : IUnitOfWorkStub
{
}

public class UnitOfWorkFactoryStub<TUnitOfWork> : TrnUnitOfWorkFactory<DataSupportOptionsBuilderStub,
                                                                        IContextStub,
                                                                        ContextOptionsStub,
                                                                        ContextBuilderStub,
                                                                        UnitOfWorkOptionsStub,
                                                                        TUnitOfWork,
                                                                        UnitOfWorkOptionsBuilderStub>,
                                                    IUnitOfWorkFactoryStub<TUnitOfWork>
    where TUnitOfWork : IUnitOfWorkStub
{
    public UnitOfWorkFactoryStub(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override UnitOfWorkOptionsBuilderStub CreateBuilder()
    {
        return new UnitOfWorkOptionsBuilderStub(ServiceProvider);
    }
}