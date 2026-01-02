using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Abstractions;

public interface ITrnContextFactory<TDataSupportOptionsBuilder, TContextOptions, TContext, TBuilder> : ITrnDIFactory<TContext, TBuilder>
    where TDataSupportOptionsBuilder : TrnDataSupportOptionsBuilder<TDataSupportOptionsBuilder>
    where TContextOptions : TrnContextOptions
    where TContext : ITrnContext
    where TBuilder : TrnContextBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TBuilder>
{
}

[ExcludeFromCodeCoverage]
public abstract class TrnContextFactory<TDataSupportOptionsBuilder, TContextOptions, TContext, TBuilder>
                                    : TrnDIFactory<TContext, TBuilder>,
                                        ITrnContextFactory<TDataSupportOptionsBuilder, TContextOptions, TContext, TBuilder>
    where TDataSupportOptionsBuilder : TrnDataSupportOptionsBuilder<TDataSupportOptionsBuilder>
    where TContextOptions : TrnContextOptions
    where TContext : ITrnContext
    where TBuilder : TrnContextBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TBuilder>
{
    public TrnContextFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected abstract TBuilder CreateBuilder();

    protected override TContext OnCreate()
    {
        var dataSupportFactory = ServiceProvider.GetRequiredService<ITrnDataSupportFactory<TDataSupportOptionsBuilder>>();
        
        var dataSupport = dataSupportFactory.Create();
        
        return CreateCore(dataSupport);
    }

    protected override TContext OnCreate(Action<TBuilder> build)
    {
        var builder = CreateBuilder();

        build(builder);

        var options = builder.Build();

        var dataSupportFactory = ServiceProvider.GetRequiredService<ITrnDataSupportFactory<TDataSupportOptionsBuilder>>();
        
        var dataSupport = dataSupportFactory.Create(b => b.Use(options.Data));
        
        return CreateCore(dataSupport);
    }

    protected virtual TContext CreateCore(Lazy<ITrnDataSupport> dataSupport)
    {
        TContext context = ServiceProvider.GetRequiredService<TContext>();
        context.Use(dataSupport);
        return context;
    }
}
