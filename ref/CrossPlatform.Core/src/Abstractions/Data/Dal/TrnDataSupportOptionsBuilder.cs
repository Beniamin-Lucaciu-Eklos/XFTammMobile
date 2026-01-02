using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

[ExcludeFromCodeCoverage]
public abstract class TrnDataSupportOptionsBuilder<TBuilder> : TrnDIOptionsBuilder<TrnDataSupportOptions, TBuilder>
    where TBuilder : TrnDataSupportOptionsBuilder<TBuilder>
{
    protected TrnDataSupportOptionsBuilder(IServiceProvider serviceProvider, TrnDataSupportOptions options = null)
        : base(options)
    {
        ServiceProvider = serviceProvider;
    }

    public override TBuilder ResetToDefaults()
    {
        return Name(null)
                .Idn(null)
                .AppCode(null)
                .ConnectionIdn(null)
                .ConnectionString(null)
                .DatabaseName(null)
                .DatabaseKind(TrnDatabaseKind.Undefined)
                .DatabaseVersion(null)
                .MapperBehaviourKind(TrnMapperBehaviourKind.TerranovaAnsiDefaultMapperBehaviour)
                .FastQueryTimeout(DataDefaults.DefaultFastQueryTimeout)
                .SlowQueryTimeout(DataDefaults.DefaultSlowQueryTimeout)
                .Dto(TrnDtoSettings.Default);
    }

    public TBuilder Name(string value) { Value.Name = value; return (TBuilder)this; }

    public TBuilder Idn(string value) { Value.Idn = value; return (TBuilder)this; }

    public TBuilder AppCode(string value) { Value.AppCode = value; return (TBuilder)this; }

    public TBuilder ConnectionIdn(string value) { Value.ConnectionIdn = value; return (TBuilder)this; }

    public TBuilder ConnectionString(string value) { Value.ConnectionString = value; return (TBuilder)this; }

    public TBuilder DatabaseName(string value) { Value.DatabaseName = value; return (TBuilder)this; }

    public TBuilder DatabaseKind(TrnDatabaseKind value) { Value.DatabaseKind = value; return (TBuilder)this; }

    public TBuilder DatabaseVersion(string value) { Value.DatabaseVersion = value; return (TBuilder)this; }

    public TBuilder MapperBehaviourKind(TrnMapperBehaviourKind value) { Value.MapperBehaviourKind = value; return (TBuilder)this; }

    public TBuilder FastQueryTimeout(int value) { Value.FastQueryTimeout = value; return (TBuilder)this; }

    public TBuilder SlowQueryTimeout(int value) { Value.SlowQueryTimeout = value; return (TBuilder)this; }

    public TBuilder Dto(TrnDtoSettings value) { Value.Dto = value; return (TBuilder)this; }

    public IServiceProvider ServiceProvider { get; }
}