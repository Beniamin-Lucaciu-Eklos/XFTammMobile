using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

[ExcludeFromCodeCoverage]
public abstract class TrnUnitOfWorkOptionsBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder, TOptions, TBuilder> : TrnDIOptionsBuilder<TOptions, TBuilder>
    where TDataSupportOptionsBuilder : TrnDataSupportOptionsBuilder<TDataSupportOptionsBuilder>
    where TContext : ITrnContext
    where TContextOptions : TrnContextOptions
    where TContextBuilder : TrnContextBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder>
    where TOptions : TrnUnitOfWorkOptions<TContext>, new()
    where TBuilder : TrnUnitOfWorkOptionsBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TContextBuilder, TOptions, TBuilder>
{
    protected IServiceProvider ServiceProvider { get; private set; }

    public TrnUnitOfWorkOptionsBuilder(IServiceProvider serviceProvider, TOptions settings = null)
        : base(settings)
    {
        ServiceProvider = serviceProvider;
    }

    protected abstract TContextBuilder CreateContextBuilder();

    public override TBuilder ResetToDefaults()
    {
        Value = new TOptions();

        return (TBuilder)this;
    }

    public TBuilder UseContext(Action<TContextBuilder> buildContext)
    {
        Value.Parent = default;

        var contextBuilder = CreateContextBuilder();

        buildContext(contextBuilder);

        var settings = contextBuilder.Build();

        var dataSupportFactory = ServiceProvider.GetRequiredService<ITrnDataSupportFactory<TDataSupportOptionsBuilder>>();

        var dataSupport = dataSupportFactory.Create(b => b.Use(settings.Data));

        Value.Context = ServiceProvider.GetRequiredService<TContext>();

        Value.Context.Use(dataSupport);

        return (TBuilder)this;
    }

    public TBuilder UseParent(ITrnUnitOfWork<TContext> value)
    {
        Value.Context = default;

        Value.Parent = value;

        return (TBuilder)this;
    }
}