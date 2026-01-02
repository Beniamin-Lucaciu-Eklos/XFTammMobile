using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Tests.App;

namespace Terranova.CrossPlatform.Core.Tests;

public interface IContextFactoryStub : ITrnContextFactory<DataSupportOptionsBuilderStub, ContextOptionsStub, IContextStub, ContextBuilderStub>
{
}

public class ContextFactoryStub : TrnContextFactory<DataSupportOptionsBuilderStub, ContextOptionsStub, IContextStub, ContextBuilderStub>,
                                    IContextFactoryStub
{
    public ContextFactoryStub(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override ContextBuilderStub CreateBuilder()
    {
        return new ContextBuilderStub(new DataSupportOptionsBuilderStub(ServiceProvider));
    }
}