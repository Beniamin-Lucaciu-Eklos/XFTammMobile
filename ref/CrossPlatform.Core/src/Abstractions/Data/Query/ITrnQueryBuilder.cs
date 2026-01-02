using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public interface ITrnQueryBuilder
    {
        ITrnQueryBuilder AddFilterEqualClause(object value, string name, DbType? kind = null);

        ITrnQueryBuilder AddFilterClause<T>(T key, params string[] tableNames)
            where T : ITrnModelKey, new();

        ITrnQueryBuilder AddFilterClause<T>(TrnModelKeyArrayFilter<T> key, params string[] tableNames)
            where T : ITrnModelKey, new();

        ITrnQueryBuilder AddFilterClause(TrnStringFilter filter, string name, DbType? kind = null);
        ITrnQueryBuilder AddFilterClause(TrnStringArrayFilter filter, string name, DbType? kind = null);
        ITrnQueryBuilder AddFilterContainsClause(TrnStringArrayFilter filter, string name, DbType? kind = null);

        ITrnQueryBuilder AddFilterClause(TrnGuidFilter filter, string name, DbType? kind = null);
        ITrnQueryBuilder AddFilterClause(TrnGuidArrayFilter filter, string name, DbType? kind = null);

        ITrnQueryBuilder AddFilterClause(TrnBooleanFilter filter, string trueDbValue, string falseDbValue, string name, DbType? kind = null);

        ITrnQueryBuilder AddFilterClause(TrnDateTimeFilter filter, StringDateMode stringDateMode, string name, DbType? kind = null);
        ITrnQueryBuilder AddFilterClause(TrnDateTimeOffsetFilter filter, string name, DbType? kind = null);
        ITrnQueryBuilder AddFilterClause(TrnTimeSpanFilter filter, string name);

        ITrnQueryBuilder AddFilterClause<T>(TrnEnumFilter<T> filter, string name, DbType? kind = null) where T : struct, IConvertible;
        ITrnQueryBuilder AddFilterClause<T>(TrnEnumArrayFilter<T> filter, string name, DbType? kind = null) where T : struct, IConvertible;
        ITrnQueryBuilder AddFilterContainsClause<T>(TrnEnumArrayFilter<T> filter, string name, DbType? kind = null) where T : struct, IConvertible;

        ITrnQueryBuilder AddFilterClause(TrnIntFilter filter, string name);
        ITrnQueryBuilder AddFilterClause(TrnIntArrayFilter filter, string name, DbType? kind = null);

        ITrnQueryBuilder AddFilterClause(TrnLongFilter filter, string name);
        ITrnQueryBuilder AddFilterClause(TrnLongArrayFilter filter, string name, DbType? kind = null);

        ITrnQueryBuilder AddFilterClause(TrnFloatFilter filter, string name);
        ITrnQueryBuilder AddFilterClause(TrnFloatArrayFilter filter, string name, DbType? kind = null);

        ITrnQueryBuilder AddFilterClause(TrnDoubleFilter filter, string name);
        ITrnQueryBuilder AddFilterClause(TrnDoubleArrayFilter filter, string name, DbType? kind = null);

        ITrnQueryBuilder AppendSelectQuery<T>();
        ITrnQueryBuilder AppendSelectQuery<T>(bool withWhereClause);

        ITrnQueryBuilder ApplyTopClause(int maxItems);
        ITrnQueryBuilder ApplyTopClause(int maxItems, bool addWhereClause);
        string BuildTopClause(string sql, int maxItems);
        string BuildTopClause(string sql, int maxItems, bool withWhereClause);

        //ITrnQueryBuilder AddParam(string name, object value);
        ITrnQueryBuilder AddParam(string name, object value, DbType? kind = null);
        ITrnQueryBuilder AddParam(string name, DateTime value, StringDateMode stringDateMode);

        ITrnQueryBuilder AddParams(object pocoParametersContainer);

        ITrnQueryBuilder Append(string sql);
        ITrnQueryBuilder AddLine(string sql);

        int Execute();
        Task<int> ExecuteAsync(CancellationToken cancellationToken);
        List<T> ExecuteWithOutput<T>() where T : class;
        //TFRM
        //Task<List<T>> ExecuteWithOutputAsync<T>() where T : class;

        T ExecuteScalar<T>();
        Task<T> ExecuteScalarAsync<T>(CancellationToken cancellationToken);

        object ExecuteScalar();
        Task<object> ExecuteScalarAsync(CancellationToken cancellationToken);

        IDataReader ExecuteReader();
        IDataReader ExecuteReader(CommandBehavior commandBehaviour);
        Task<IDataReader> ExecuteReaderAsync(CancellationToken cancellationToken);
        Task<IDataReader> ExecuteReaderAsync(CommandBehavior commandBehaviour, CancellationToken cancellationToken);

        T Load<T>() where T : class;
        Task<T> LoadAsync<T>(CancellationToken cancellationToken) where T : class;

        List<T> Search<T>(bool nested = true) where T : class;
        //TFRM
        //Task<List<T>> SearchAsync<T>(bool nested = true) where T : class;

        IEnumerable<T> Query<T>();
        Task<IEnumerable<T>> QueryAsync<T>(CancellationToken cancellationToken);
        IEnumerable<dynamic> Query();
        Task<IEnumerable<dynamic>> QueryAsync(CancellationToken cancellationToken);
        Task<IEnumerable<object>> QueryAsync(Type type, CancellationToken cancellationToken);

        T QueryFirst<T>();
        Task<T> QueryFirstAsync<T>(CancellationToken cancellationToken);
        dynamic QueryFirst();
        Task<dynamic> QueryFirstAsync(CancellationToken cancellationToken);
        Task<object> QueryFirstAsync(Type type, CancellationToken cancellationToken);
        T QueryFirstOrDefault<T>();
        Task<T> QueryFirstOrDefaultAsync<T>(CancellationToken cancellationToken);
        dynamic QueryFirstOrDefault();
        Task<dynamic> QueryFirstOrDefaultAsync(CancellationToken cancellationToken);
        Task<object> QueryFirstOrDefaultAsync(Type type, CancellationToken cancellationToken);

        T QuerySingle<T>();
        Task<T> QuerySingleAsync<T>(CancellationToken cancellationToken);
        dynamic QuerySingle();
        Task<dynamic> QuerySingleAsync(CancellationToken cancellationToken);
        Task<object> QuerySingleAsync(Type type, CancellationToken cancellationToken);
        T QuerySingleOrDefault<T>();
        Task<T> QuerySingleOrDefaultAsync<T>(CancellationToken cancellationToken);
        dynamic QuerySingleOrDefault();
        Task<dynamic> QuerySingleOrDefaultAsync(CancellationToken cancellationToken);
        Task<object> QuerySingleOrDefaultAsync(Type type, CancellationToken cancellationToken);
        SqlMapper.GridReader QueryMultiple();
        Task<SqlMapper.GridReader> QueryMultipleAsync(CancellationToken cancellationToken);

        bool QueryObjectExists(string objectKind, string name);
        Task<bool> QueryObjectExistsAsync(string objectKind, string name, CancellationToken cancellationToken);
        bool QueryTableExists(string name);
        Task<bool> QueryTableExistsAsync(string name, CancellationToken cancellationToken);
        bool QueryColumnExists(string tableName, string columnName);
        Task<bool> QueryColumnExistsAsync(string tableName, string columnName, CancellationToken cancellationToken);

        void BulkInsert<T>(List<T> entities, Action<TrnBulkSettingsBuilder<T>> buildBulkSettings, Action<TrnBulkNewIdOptionsBuilder<T>> buildNewIdSettings = null) where T : class, new();
        Task BulkInsertAsync<T>(List<T> entities, Action<TrnBulkSettingsBuilder<T>> buildBulkSettings, CancellationToken cancellationToken) where T : class, new();
        Task BulkInsertAsync<T>(List<T> entities, Action<TrnBulkSettingsBuilder<T>> buildBulkSettings, Action<TrnBulkNewIdOptionsBuilder<T>> buildNewIdSettings, CancellationToken cancellationToken) where T : class, new();

        string NewId(Action<TrnNewIdOptionsBuilder> buildSettings);
        void FillWithNewId<T>(List<T> entities, Action<TrnBulkNewIdOptionsBuilder<T>> buildSettings) where T : class, new();

        string TranslateSqlTokenStringConcat();
        string TranslateSqlTokenSelectIdentity();
        string TranslateSqlTokenDboSchemaPrefix();
        string TranslateSqlTokenTop();
        string TranslateSqlTokenTableWithLock();
        string TranslateSqlTokenRowNum();
        string TranslateSqlTokenLimit();
        string TranslateSqlTokenForUpdate();

        void Reset();

        List<TrnQueryParameter> Parameters { get; }
        object ParametersContainer { get; }
        string CurrentQuery { get; }

        /// <summary>
        /// Parameters of last executed query
        /// </summary>
        List<TrnQueryParameter> LastParameters { get; }

        /// <summary>
        /// Last executed query
        /// </summary>
        string LastQuery { get; }

        int Timeout { get; set; }
    }
}