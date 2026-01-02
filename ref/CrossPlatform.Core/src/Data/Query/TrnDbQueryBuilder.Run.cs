using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data
{
    public partial class TrnDbQueryBuilder : ITrnQueryBuilder
    {
        private T Perform<T>(Func<T> query)
        {
            try
            {
                SetupOrmBuilder();
                T result = query();
                return result;
            }
            catch (Exception ex)
            {
                if (_uow.Context.Data.IsTimeoutException(ex))
                {
                    throw new TrnTimeoutException(_uow.Resources, null, null, ex);
                }

                if (_uow.ConnectionState != TrnConnectionState.Open)
                    throw new TrnCommunicationException(ex);

                throw;
            }
            finally
            {
                LastQuery = _ormBuilder.LastQuery;
                _ormBuilderLastParameters = _ormBuilder.LastParameters;
                _lastParameters = new Lazy<List<TrnQueryParameter>>(() => _ormBuilderLastParameters.ToTrnParameters());
                Reset();
            }
        }

        private async Task<T> PerformAsync<T>(Func<CancellationToken, Task<T>> query, CancellationToken cancellationToken)
        {
            try
            {
                SetupOrmBuilder();
                T result = await query(cancellationToken).ConfigureAwait(false);
                return result;
            }
            catch (Exception ex)
            {
                if (_uow.Context.Data.IsTimeoutException(ex))
                {
                    throw new TrnTimeoutException(_uow.Resources, null, null, ex);
                }

                if (ex.FindInner<TrnCommunicationException>() is not null)
                    throw;

                if (_uow.ConnectionState != TrnConnectionState.Open)
                    throw new TrnCommunicationException(ex);

                throw;
            }
            finally
            {
                LastQuery = _ormBuilder.LastQuery;
                _ormBuilderLastParameters = _ormBuilder.LastParameters;
                _lastParameters = new Lazy<List<TrnQueryParameter>>(() => _ormBuilderLastParameters.ToTrnParameters());
                Reset();
            }
        }

        private void SetupOrmBuilder()
        {
            _ormBuilder.Reset();
            _ormBuilder.Timeout = Timeout;

            if (_sbQuery.Length > 0)
                _ormBuilder.Append(_sbQuery.ToString());

            if (ParametersContainer is not null)
            {
                _ormBuilder.AddParams(ParametersContainer);
            }

            Parameters.Each(x =>
            {
                _ormBuilder.AddParam(x.Name, x.Value, x.Kind);
            });
        }

        public void Reset()
        {
            _ormBuilder.Reset();

            _sbQuery = new StringBuilder();
            Parameters = new List<TrnQueryParameter>();
            ParametersContainer = null;
            _parameterIndex = 0;
        }

        public int Execute()
        {
            return Perform(() => _ormBuilder.Execute());
        }

        public Task<int> ExecuteAsync(CancellationToken cancellationToken)
        {
            return PerformAsync(ct => _ormBuilder.ExecuteAsync(ct), cancellationToken);
        }

        public List<T> ExecuteWithOutput<T>() where T : class => Perform(() => _ormBuilder.ToList<T>());

        public T ExecuteScalar<T>() => Perform(() => _ormBuilder.ExecuteScalar<T>());

        public Task<T> ExecuteScalarAsync<T>(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.ExecuteScalarAsync<T>(ct), cancellationToken);

        public object ExecuteScalar() => Perform(() => _ormBuilder.ExecuteScalar());

        public Task<object> ExecuteScalarAsync(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.ExecuteScalarAsync(ct), cancellationToken);

        public IDataReader ExecuteReader() => Perform(() => _ormBuilder.ExecuteReader(CommandBehavior.Default));

        public Task<IDataReader> ExecuteReaderAsync(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.ExecuteReaderAsync(CommandBehavior.Default, ct), cancellationToken);

        public IDataReader ExecuteReader(CommandBehavior commandBehaviour) => Perform(() => _ormBuilder.ExecuteReader(commandBehaviour));

        public Task<IDataReader> ExecuteReaderAsync(CommandBehavior commandBehaviour, CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.ExecuteReaderAsync(commandBehaviour, ct), cancellationToken);

        public T Load<T>() where T : class => Perform(() => _ormBuilder.QueryMultiple().ReadFirstOrDefault<T>());

        public Task<T> LoadAsync<T>(CancellationToken cancellationToken) where T : class => PerformAsync(ct => _ormBuilder.QueryMultiple().ReadFirstOrDefaultAsync<T>(), cancellationToken);

        public List<T> Search<T>(bool nested = true) where T : class => Perform(() => _ormBuilder.ToList<T>(null, nested));

        public IEnumerable<T> Query<T>() => Perform(() => _ormBuilder.Query<T>());

        public Task<IEnumerable<T>> QueryAsync<T>(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryAsync<T>(ct), cancellationToken);

        public IEnumerable<dynamic> Query() => Perform(() => _ormBuilder.Query<dynamic>());

        public Task<IEnumerable<dynamic>> QueryAsync(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryAsync<dynamic>(ct), cancellationToken);

        public Task<IEnumerable<object>> QueryAsync(Type type, CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryAsync(type, ct), cancellationToken);

        public T QueryFirst<T>() => Perform(() => _ormBuilder.QueryFirst<T>());

        public Task<T> QueryFirstAsync<T>(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryFirstAsync<T>(ct), cancellationToken);

        public dynamic QueryFirst() => Perform(() => _ormBuilder.QueryFirst<dynamic>());

        public Task<dynamic> QueryFirstAsync(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryFirstAsync<dynamic>(ct), cancellationToken);

        public Task<object> QueryFirstAsync(Type type, CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryFirstAsync(type, ct), cancellationToken);

        public T QueryFirstOrDefault<T>() => Perform(() => _ormBuilder.QueryFirstOrDefault<T>());

        public Task<T> QueryFirstOrDefaultAsync<T>(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryFirstOrDefaultAsync<T>(ct), cancellationToken);

        public dynamic QueryFirstOrDefault() => Perform(() => _ormBuilder.QueryFirstOrDefault<dynamic>());

        public Task<dynamic> QueryFirstOrDefaultAsync(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryFirstOrDefaultAsync<dynamic>(ct), cancellationToken);

        public Task<object> QueryFirstOrDefaultAsync(Type type, CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryFirstOrDefaultAsync(type, ct), cancellationToken);

        public T QuerySingle<T>() => Perform(() => _ormBuilder.QuerySingle<T>());

        public Task<T> QuerySingleAsync<T>(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QuerySingleAsync<T>(ct), cancellationToken);

        public dynamic QuerySingle() => Perform(() => _ormBuilder.QuerySingle<dynamic>());

        public Task<dynamic> QuerySingleAsync(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QuerySingleAsync<dynamic>(ct), cancellationToken);

        public Task<object> QuerySingleAsync(Type type, CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QuerySingleAsync(type, ct), cancellationToken);

        public T QuerySingleOrDefault<T>() => Perform(() => _ormBuilder.QuerySingleOrDefault<T>());

        public Task<T> QuerySingleOrDefaultAsync<T>(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QuerySingleOrDefaultAsync<T>(ct), cancellationToken);

        public dynamic QuerySingleOrDefault() => Perform(() => _ormBuilder.QuerySingleOrDefault<dynamic>());

        public Task<dynamic> QuerySingleOrDefaultAsync(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QuerySingleOrDefaultAsync<dynamic>(ct), cancellationToken);

        public Task<object> QuerySingleOrDefaultAsync(Type type, CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QuerySingleOrDefaultAsync(type, ct), cancellationToken);

        public SqlMapper.GridReader QueryMultiple() => Perform(() => _ormBuilder.QueryMultiple());

        public Task<SqlMapper.GridReader> QueryMultipleAsync(CancellationToken cancellationToken) => PerformAsync(ct => _ormBuilder.QueryMultipleAsync(ct), cancellationToken);

        public bool QueryObjectExists(string type, string name) => Perform(() => QueryObjectExistsCore(type, name));

        public Task<bool> QueryObjectExistsAsync(string objectKind, string name, CancellationToken cancellationToken) => PerformAsync(ct => QueryObjectExistsCoreAsync(objectKind, name, ct), cancellationToken);

        public bool QueryTableExists(string name) => Perform(() => QueryObjectExistsCore("table", name));

        public Task<bool> QueryTableExistsAsync(string name, CancellationToken cancellationToken) => PerformAsync(ct => QueryObjectExistsCoreAsync("table", name, ct), cancellationToken);

        public bool QueryColumnExists(string tableName, string columnName) => Perform(() => QueryColumnExistsCore(tableName, columnName));

        public Task<bool> QueryColumnExistsAsync(string tableName, string columnName, CancellationToken cancellationToken) => PerformAsync(ct => QueryColumnExistsCoreAsync(tableName, columnName, ct), cancellationToken);

        private bool QueryObjectExistsCore(string objectKind, string name)
        {
            AppendObjectExistsQuery(objectKind, name);

            int count = ExecuteScalar<int>();
            return count > 0;
        }

        private async Task<bool> QueryObjectExistsCoreAsync(string objectKind, string name, CancellationToken cancellationToken)
        {
            AppendObjectExistsQuery(objectKind, name);

            int count = await ExecuteScalarAsync<int>(cancellationToken).ConfigureAwait(false);
            return count > 0;
        }

        private bool QueryColumnExistsCore(string tableName, string columnName)
        {
            AppendColumnExistsQuery(tableName, columnName);

            int count = ExecuteScalar<int>();
            return count > 0;
        }

        private async Task<bool> QueryColumnExistsCoreAsync(string tableName, string columnName, CancellationToken cancellationToken)
        {
            AppendColumnExistsQuery(tableName, columnName);

            int count = await ExecuteScalarAsync<int>(cancellationToken).ConfigureAwait(false);
            return count > 0;
        }

        private void AppendObjectExistsQuery(string objectKind, string name)
        {
            switch (_uow.Context.Data.Options.DatabaseKind)
            {
                case TrnDatabaseKind.SQLite:
                    Append("SELECT COUNT(1) FROM SQLITE_MASTER WHERE TYPE = @type AND NAME = @name");
                    AddParam("@type", objectKind, DbType.String);
                    AddParam("@name", name, DbType.String);
                    break;

                default:
                    throw new TrnNotSupportedException($"{_uow.Context.Data.Options.DatabaseKind}");
            }
        }

        private void AppendColumnExistsQuery(string tableName, string columnName)
        {
            switch (_uow.Context.Data.Options.DatabaseKind)
            {
                case TrnDatabaseKind.SQLite:
                    Append($"SELECT Count(*) FROM  PRAGMA_table_info('{tableName}') where name = '{columnName}'");
                    break;

                case TrnDatabaseKind.SqlServer:
                    Append($"SELECT COUNT(*) FROM sys.columns WHERE Name = '{tableName}' AND Object_ID = Object_ID('{columnName}')");
                    break;

                default:
                    throw new TrnNotSupportedException($"{_uow.Context.Data.Options.DatabaseKind}");
            }
        }

        public void BulkInsert<T>(List<T> entities, Action<TrnBulkSettingsBuilder<T>> buildBulkSettings, Action<TrnBulkNewIdOptionsBuilder<T>> buildNewIdSettings = null)
            where T : class, new()
        {
            Reset();

            var settingsBuilder = GetBulkInsertSettingsBuilder(entities, buildBulkSettings, buildNewIdSettings);
            var bs = settingsBuilder.Values;

            _ormBuilder.Connection.BulkInsert(entities, x =>
                                                x.BatchSize(bs.BatchSize)
                                                .BatchTimeout(bs.BatchTimeout)
                                                .TargetTable(bs.Table), _ormBuilder.Transaction);
        }

        public Task BulkInsertAsync<T>(List<T> entities, Action<TrnBulkSettingsBuilder<T>> buildBulkSettings, CancellationToken cancellationToken)
            where T : class, new()
        {
            return BulkInsertCoreAsync(entities, buildBulkSettings, null, cancellationToken);
        }

        public Task BulkInsertAsync<T>(List<T> entities, Action<TrnBulkSettingsBuilder<T>> buildBulkSettings, Action<TrnBulkNewIdOptionsBuilder<T>> buildNewIdSettings, CancellationToken cancellationToken)
                where T : class, new()
        {
            return BulkInsertCoreAsync(entities, buildBulkSettings, buildNewIdSettings, cancellationToken);
        }

        private async Task BulkInsertCoreAsync<T>(List<T> entities, Action<TrnBulkSettingsBuilder<T>> buildBulkSettings, Action<TrnBulkNewIdOptionsBuilder<T>> buildNewIdSettings = null, CancellationToken cancellationToken = default)
            where T : class, new()
        {
            Reset();

            var settingsBuilder = GetBulkInsertSettingsBuilder(entities, buildBulkSettings, buildNewIdSettings);
            var bs = settingsBuilder.Values;

            await _ormBuilder.Connection.BulkInsertAsync(entities, x =>
                                                            x.BatchSize(bs.BatchSize)
                                                            .BatchTimeout(bs.BatchTimeout)
                                                            .TargetTable(bs.Table), _ormBuilder.Transaction, cancellationToken)
                    .ConfigureAwait(false);
        }

        private TrnBulkSettingsBuilder<T> GetBulkInsertSettingsBuilder<T>(List<T> entities,
                                                                            Action<TrnBulkSettingsBuilder<T>> buildBulkSettings,
                                                                            Action<TrnBulkNewIdOptionsBuilder<T>> buildNewIdSettings = null)
            where T : class, new()
        {
            var bulkSettingsBuilder = new TrnBulkSettingsBuilder<T>();

            buildBulkSettings(bulkSettingsBuilder);

            if (!bulkSettingsBuilder.Values.IsValid)
                throw new ArgumentException("Invalid Bulk Options");

            if (buildNewIdSettings is not null)
            {
                var newIdSettingsBuilder = new TrnBulkNewIdOptionsBuilder<T>();
                buildNewIdSettings(newIdSettingsBuilder);

                newIdSettingsBuilder.Count(entities.Count);

                if (!newIdSettingsBuilder.Values.IsValid)
                    throw new ArgumentException("Invalid NewId Options");

                FillWithNewId(entities, x => x.Acquire(newIdSettingsBuilder.Values));
            }

            return bulkSettingsBuilder;
        }

        public string NewId(Action<TrnNewIdOptionsBuilder> buildSettings)
        {
            string id = _uow.Context.Data.NewId(buildSettings, _ormBuilder.Connection, _ormBuilder.Transaction);
            return id;
        }

        public void FillWithNewId<T>(List<T> entities, Action<TrnBulkNewIdOptionsBuilder<T>> buildSettings)
            where T : class, new()
        {
            _uow.Context.Data.FillWithNewId(entities, buildSettings, _ormBuilder.Connection, _ormBuilder.Transaction);
        }
    }
}