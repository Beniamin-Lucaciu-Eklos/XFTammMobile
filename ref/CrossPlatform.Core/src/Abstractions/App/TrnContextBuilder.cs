using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public abstract class TrnContextBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TBuilder> : TrnDIOptionsBuilder<TrnContextOptions, TBuilder>
    where TDataSupportOptionsBuilder : TrnDataSupportOptionsBuilder<TDataSupportOptionsBuilder>
    where TContext : ITrnContext
    where TContextOptions : TrnContextOptions
    where TBuilder : TrnContextBuilder<TDataSupportOptionsBuilder, TContext, TContextOptions, TBuilder>
{
    protected TrnContextBuilder(TDataSupportOptionsBuilder dataSupportOptionsBuilder)
    {
        Data = dataSupportOptionsBuilder;
    }

    public override TBuilder ResetToDefaults()
    {
        Value = new TrnContextOptions();

        return (TBuilder)this;
    }

    public override TrnContextOptions Build()
    {
        Value.Data = Data.Build();
        
        return base.Build();
    }

    public TDataSupportOptionsBuilder Data { get; }
}