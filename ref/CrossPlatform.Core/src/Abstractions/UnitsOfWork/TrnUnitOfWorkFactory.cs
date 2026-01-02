using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

public interface ITrnUnitOfWorkFactory<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder, TOptions, TUnitOfWork, TBuilder>
                    : ITrnDIFactory<TUnitOfWork, TBuilder>
    where TDataSupportOptionsBuilder : TrnDataSupportOptionsBuilder<TDataSupportOptionsBuilder>
    where TContext : ITrnContext
    where TContextOptions : TrnContextOptions
    where TContextBuilder : TrnContextBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder>
    where TOptions : TrnUnitOfWorkOptions<TContext>, new()
    where TUnitOfWork : ITrnUnitOfWork<TContext>
    where TBuilder : TrnUnitOfWorkOptionsBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder, TOptions, TBuilder>
{
}

[ExcludeFromCodeCoverage]
public abstract class TrnUnitOfWorkFactory<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder, TOptions, TUnitOfWork, TBuilder>
                            : TrnDIFactory<TUnitOfWork, TBuilder>,
                            ITrnUnitOfWorkFactory<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder, TOptions, TUnitOfWork, TBuilder>
    where TDataSupportOptionsBuilder : TrnDataSupportOptionsBuilder<TDataSupportOptionsBuilder>
    where TContext : ITrnContext
    where TContextOptions : TrnContextOptions
    where TContextBuilder : TrnContextBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder>
    where TOptions : TrnUnitOfWorkOptions<TContext>, new()
    where TUnitOfWork : ITrnUnitOfWork<TContext>
    where TBuilder : TrnUnitOfWorkOptionsBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder, TOptions, TBuilder>
{
    public TrnUnitOfWorkFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected abstract TBuilder CreateBuilder();

    protected override TUnitOfWork OnCreate()
    {
        var contextFactory = ServiceProvider.GetRequiredService<ITrnContextFactory<TDataSupportOptionsBuilder, TContextOptions, TContext, TContextBuilder>>();

        var options = new TOptions();

        options.Context = contextFactory.Create().Value;

        return CreateCore(options);
    }

    protected override TUnitOfWork OnCreate(Action<TBuilder> build)
    {
        var builder = CreateBuilder();

        build(builder);

        var options = builder.Build();

        return CreateCore(options);
    }

    private TUnitOfWork CreateCore(TOptions options)
    {
        TUnitOfWork uow = ServiceProvider.GetRequiredService<TUnitOfWork>();

        if (options.Parent is not null)
        {
            uow.Use(options.Parent);
        }
        else
        {
            uow.Use(options.Context);
        }

        return uow;
    }
}