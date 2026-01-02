using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

public interface ITrnUndefinedDataSupport : ITrnDataSupport
{
}

[ExcludeFromCodeCoverage]
public sealed class TrnUndefinedDataSupport : ITrnUndefinedDataSupport
{
    public void Use(Lazy<ITrnDataSupportOptionsService> dependency)
    {
        Options = new TrnDataSupportOptionsService(CreateOptionsFrom(dependency.Value));
    }

    public void Use(ITrnDataSupportOptionsService dependency)
    {
        Options = new TrnDataSupportOptionsService(CreateOptionsFrom(dependency));
    }

    private TrnUndefinedDataOptions CreateOptionsFrom(ITrnDataSupportOptionsService svcSettings)
    {
        var options = new TrnUndefinedDataOptions();

        options.Idn = svcSettings.Idn;
        options.AppCode = svcSettings.AppCode;
        options.ConnectionIdn = null;
        options.ConnectionString = null;
        options.DatabaseName = null;
        options.DatabaseKind = TrnDatabaseKind.Undefined;
        options.MapperBehaviourKind = svcSettings.MapperBehaviourKind;
        options.FastQueryTimeout = svcSettings.FastQueryTimeout;
        options.SlowQueryTimeout = svcSettings.SlowQueryTimeout;
        options.Dto = TrnDtoSettings.Default;

        return options;
    }

    /// <summary>
    /// CreateConnection
    /// </summary>
    /// <returns>ITrnConnection</returns>
    public ITrnConnection CreateConnection()
    {
        var connection = new TrnConnection();
        return connection;
    }

    /// <summary>
    /// AdjustSessionSchema
    /// </summary>
    /// <param name="qb"></param>
    public void AdjustSessionSchema(ITrnQueryBuilder qb)
    {
        //nothing to do here
    }

    /// <summary>
    /// NewId
    /// </summary>
    /// <param name="buildOptions">Action TrnNewIdOptionsBuilder buildSettings</param>
    /// <param name="connection">IDbConnection connection</param>
    /// <param name="transaction">IDbTransaction transaction</param>
    /// <returns>null</returns>
    public string NewId(Action<TrnNewIdOptionsBuilder> buildOptions, IDbConnection connection, IDbTransaction transaction = null)
    {
        return null;
    }

    /// <summary>
    /// FillWithNewId
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="entities">IEnumerable T entities</param>
    /// <param name="buildOptions">Action TrnBulkNewIdOptionsBuilder T buildSettings</param>
    /// <param name="connection">IDbConnection connection</param>
    /// <param name="transaction">IDbTransaction transaction</param>
    /// <returns>null</returns>
    public List<T> FillWithNewId<T>(IEnumerable<T> entities, Action<TrnBulkNewIdOptionsBuilder<T>> buildOptions, IDbConnection connection, IDbTransaction transaction = null) where T : class, new()
    {
        return null;
    }

    /// <summary>
    /// IsUniqueConstraintViolatedException
    /// </summary>
    /// <param name="ex">Exception ex</param>
    /// <returns>false</returns>
    public bool IsUniqueConstraintViolatedException(Exception ex)
    {
        return false;
    }

    /// <summary>
    /// IsTimeoutException
    /// </summary>
    /// <param name="ex">Exception ex</param>
    /// <returns>false</returns>
    public bool IsTimeoutException(Exception ex)
    {
        return false;
    }

    /// <summary>
    /// Options
    /// </summary>
    public ITrnDataSupportOptionsService Options { get; private set; }
}