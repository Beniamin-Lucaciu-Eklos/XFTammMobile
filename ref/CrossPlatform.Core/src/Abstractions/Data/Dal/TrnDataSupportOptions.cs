using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

[ExcludeFromCodeCoverage]
public class TrnDataSupportOptions : TrnOptions, ITrnAcquireService<TrnDataSupportOptions>, ITrnCloneService<TrnDataSupportOptions>
{
    public TrnDataSupportOptions()
    {
        FastQueryTimeout = DataDefaults.DefaultFastQueryTimeout;
        SlowQueryTimeout = DataDefaults.DefaultSlowQueryTimeout;
    }

    public TrnDataSupportOptions Acquire(TrnDataSupportOptions other)
    {
        if (other is not null && other != this)
        {
            Name = other.Name;
            Idn = other.Idn;
            AppCode = other.AppCode;
            ConnectionIdn = other.ConnectionIdn;
            ConnectionString = other.ConnectionString;
            DatabaseName = other.DatabaseName;
            DatabaseKind = other.DatabaseKind;
            DatabaseVersion = other.DatabaseVersion;
            MapperBehaviourKind = other.MapperBehaviourKind;
            FastQueryTimeout = other.FastQueryTimeout;
            SlowQueryTimeout = other.SlowQueryTimeout;
            Dto = new TrnDtoSettings();
            Dto.Json = other.Dto?.Json?.Clone();
        }

        return this;
    }

    public TrnDataSupportOptions Clone()
    {
        return new TrnDataSupportOptions().Acquire(this);
    }

    /// <summary>
    /// Name
    /// </summary>
    public virtual string Name { get; set; }

    /// <summary>
    /// Idn
    /// </summary>
    public virtual string Idn { get; set; }

    /// <summary>
    /// AppCode
    /// </summary>
    public virtual string AppCode { get; set; }

    /// <summary>
    /// ConnectionIdn
    /// </summary>
    public virtual string ConnectionIdn { get; set; }

    /// <summary>
    /// ConnectionString
    /// </summary>
    public virtual string ConnectionString { get; set; }

    /// <summary>
    /// DatabaseName
    /// </summary>
    public virtual string DatabaseName { get; set; }

    /// <summary>
    /// DatabaseKind
    /// </summary>
    public virtual TrnDatabaseKind DatabaseKind { get; set; }

    /// <summary>
    /// DatabaseVersion 
    /// </summary>
    public virtual string DatabaseVersion { get; set; }

    /// <summary>
    /// MapperBehaviourKind
    /// </summary>
    public virtual TrnMapperBehaviourKind MapperBehaviourKind { get; set; }

    /// <summary>
    /// FastQueryTimeout
    /// </summary>
    public int FastQueryTimeout { get; set; }

    /// <summary>
    /// SlowQueryTimeout
    /// </summary>
    public int SlowQueryTimeout { get; set; }

    /// <summary>
    /// Dto
    /// </summary>
    public virtual TrnDtoSettings Dto { get; set; }

    public override string ToString()
    {
        return new TrnStringBuilder(Name).Add(ConnectionString);
    }
}
