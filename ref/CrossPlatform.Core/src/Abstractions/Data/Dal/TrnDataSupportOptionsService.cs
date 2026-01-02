using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

public interface ITrnDataSupportOptionsService : ITrnOptionsService<TrnDataSupportOptions>
{
    string Name { get; }

    string Idn { get; }

    string AppCode { get; }

    string ConnectionIdn { get; }

    string ConnectionString { get; }

    string DatabaseName { get; }

    string DatabaseVersion { get; }

    TrnDatabaseKind DatabaseKind { get; }

    TrnMapperBehaviourKind MapperBehaviourKind { get; }

    int FastQueryTimeout { get; }

    int SlowQueryTimeout { get; }

    TrnDtoSettings Dto { get; }
}

public class TrnDataSupportOptionsService : ITrnDataSupportOptionsService
{
    protected TrnDataSupportOptions Options { get; }

    public TrnDataSupportOptionsService(TrnDataSupportOptions options)
    {
        Options = options;
    }

    public TrnDataSupportOptions GetOptions()
    {
        return new TrnDataSupportOptions().Acquire(Options);
    }

    ///<inheritdoc/>
    public virtual string Name => Options.Name;

    ///<inheritdoc/>
    public virtual string Idn => Options.Idn;

    ///<inheritdoc/>
    public virtual string AppCode => Options.AppCode;

    ///<inheritdoc/>
    public virtual string ConnectionIdn => Options.ConnectionIdn;

    ///<inheritdoc/>
    public virtual string ConnectionString => Options.ConnectionString;

    ///<inheritdoc/>
    public virtual string DatabaseName => Options.DatabaseName;

    ///<inheritdoc/>
    public string DatabaseVersion => Options.DatabaseVersion;

    ///<inheritdoc/>
    public virtual TrnDatabaseKind DatabaseKind => Options.DatabaseKind;

    ///<inheritdoc/>
    public virtual TrnMapperBehaviourKind MapperBehaviourKind => Options.MapperBehaviourKind;

    ///<inheritdoc/>
    public int FastQueryTimeout => Options.FastQueryTimeout;

    ///<inheritdoc/>
    public int SlowQueryTimeout => Options.SlowQueryTimeout;

    ///<inheritdoc/>
    public virtual TrnDtoSettings Dto => Options.Dto;
}
