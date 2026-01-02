using System;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.CrossPlatform.Core.Tests.App;

public class UnitOfWorkOptionsBuilderStub : TrnUnitOfWorkOptionsBuilder<DataSupportOptionsBuilderStub,
                                                                            IContextStub,
                                                                            ContextOptionsStub,
                                                                            ContextBuilderStub,
                                                                            UnitOfWorkOptionsStub,
                                                                            UnitOfWorkOptionsBuilderStub>
{
    public UnitOfWorkOptionsBuilderStub(IServiceProvider serviceProvider, UnitOfWorkOptionsStub settings = null) 
        : base(serviceProvider, settings)
    {
    }

    protected override ContextBuilderStub CreateContextBuilder()
    {
        return new ContextBuilderStub(new DataSupportOptionsBuilderStub(ServiceProvider));
    }
}
