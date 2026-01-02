using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

public interface ITrnDataSupport : ITrnDIDependent<ITrnDataSupportOptionsService>
{
    ITrnDataSupportOptionsService Options { get; }

    ITrnConnection CreateConnection();

    /// <summary>
    /// Adjust the schema according to <see cref="TrnDataSupportOptions.DatabaseName"/>
    /// (For Oracle, if the DatabaseName is null, the schema will be the value of User ID in <see cref="TrnDataSupportOptions.ConnectionString"/>
    /// </summary>
    /// <param name="qb"></param>
    void AdjustSessionSchema(ITrnQueryBuilder qb);

    string NewId(Action<TrnNewIdOptionsBuilder> buildSettings, IDbConnection connection, IDbTransaction transaction = null);

    List<T> FillWithNewId<T>(IEnumerable<T> entities, Action<TrnBulkNewIdOptionsBuilder<T>> buildOptions, IDbConnection connection, IDbTransaction transaction = null)
        where T : class, new();

    bool IsUniqueConstraintViolatedException(Exception ex);

    bool IsTimeoutException(Exception ex);
}

[ExcludeFromCodeCoverage]
public abstract class TrnDataSupport : ITrnDataSupport
{
    private Lazy<ITrnDataSupportOptionsService> _options;

    public virtual void Use(Lazy<ITrnDataSupportOptionsService> dependency)
    {
        _options = dependency;
    }

    public virtual void Use(ITrnDataSupportOptionsService dependency)
    {
        Use(dependency.AsLazy());
    }

    protected TrnNewIdOptions ExtractAndValidateNewIdOptions(Action<TrnNewIdOptionsBuilder> buildOptions)
    {
        var builder = new TrnNewIdOptionsBuilder();
        buildOptions.Invoke(builder);
        var values = builder.Values;

        if (!values.IsValid)
            throw new ArgumentException("Invalid Bulk Options");

        return values;
    }

    protected TrnBulkNewIdOptions<T> ExtractAndValidateBulkNewIdSettings<T>(Action<TrnBulkNewIdOptionsBuilder<T>> buildOptions)
        where T : class, new()
    {
        var builder = new TrnBulkNewIdOptionsBuilder<T>();
        buildOptions.Invoke(builder);
        var values = builder.Values;

        if (!values.IsValid)
            throw new ArgumentException("Invalid Bulk Options");

        return values;
    }

    /// <summary>
    /// CreateConnection
    /// </summary>
    /// <returns></returns>
    public abstract ITrnConnection CreateConnection();

    /// <summary>
    /// AdjustSessionSchema
    /// </summary>
    /// <param name="qb"></param>
    public abstract void AdjustSessionSchema(ITrnQueryBuilder qb);

    /// <summary>
    /// NewId
    /// </summary>
    /// <param name="buildOptions">Action TrnNewIdOptionsBuilder buildOptions</param>
    /// <param name="connection">IDbConnection connection</param>
    /// <param name="transaction">IDbTransaction transaction</param>
    /// <returns>string</returns>
    public abstract string NewId(Action<TrnNewIdOptionsBuilder> buildOptions, IDbConnection connection, IDbTransaction transaction = null);

    /// <summary>
    /// FillWithNewId
    /// </summary>
    /// <typeparam name="T">T type of items</typeparam>
    /// <param name="entities">IEnumerable T entities</param>
    /// <param name="buildOptions">buildOptions</param>
    /// <param name="connection">IDbConnection connection</param>
    /// <param name="transaction">IDbTransaction transaction</param>
    /// <returns>List T</returns>
    public abstract List<T> FillWithNewId<T>(IEnumerable<T> entities, Action<TrnBulkNewIdOptionsBuilder<T>> buildOptions, IDbConnection connection, IDbTransaction transaction = null)
        where T : class, new();

    /// <summary>
    /// IsUniqueConstraintViolatedException
    /// </summary>
    /// <param name="ex">Exception ex</param>
    /// <returns>bool</returns>
    public abstract bool IsUniqueConstraintViolatedException(Exception ex);

    /// <summary>
    /// IsTimeoutException
    /// </summary>
    /// <param name="ex">Exception ex</param>
    /// <returns>bool</returns>
    public abstract bool IsTimeoutException(Exception ex);

    /// <summary>
    /// Options
    /// </summary>
    public ITrnDataSupportOptionsService Options => _options.Value;
}