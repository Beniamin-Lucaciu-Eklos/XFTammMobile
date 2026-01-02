using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.Tamm.Abstractions.App;
using Terranova.Tamm.SharedLibraries.Test.App;

namespace Terranova.Tamm.SharedLibraries.Test;

public interface ITslContextFactory<TContext> : ITrnContextFactory<TslDataSupportOptionsBuilder, TslContextOptions, TContext, TslContextBuilder<TContext>>
    where TContext : ITslContext
{
}

public class TslContextFactory<TContext> : TrnContextFactory<TslDataSupportOptionsBuilder, TslContextOptions, TContext, TslContextBuilder<TContext>>,
                                    ITslContextFactory<TContext>
    where TContext : ITslContext
{
    public TslContextFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override TslContextBuilder<TContext> CreateBuilder()
    {
        return new TslContextBuilder<TContext>(new TslDataSupportOptionsBuilder(ServiceProvider));
    }

    public TContext Create(Lazy<ITrnDataSupport> dataSupport)
    {
        return CreateCore(dataSupport);
    }
}