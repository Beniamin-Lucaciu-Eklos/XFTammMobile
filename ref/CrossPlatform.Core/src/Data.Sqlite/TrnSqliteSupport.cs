using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data.Sqlite
{
    public interface ITrnSqliteSupport : ITrnDataSupport
    {
    }

    [ExcludeFromCodeCoverage]
    public class TrnSqliteSupport : TrnDataSupport, ITrnSqliteSupport
    {
        public override ITrnConnection CreateConnection()
        {
            TerranovaORMOneShotSupportHelper.AddSQLiteSupport();
            var connection = new TrnDbConnection(() => new SqliteConnection(Options.ConnectionString).UseMapperBehaviour(Options.MapperBehaviourKind));
            return connection;
        }

        /// <summary>
        /// AdjustSessionSchema
        /// </summary>
        /// <param name="qb"></param>
        public override void AdjustSessionSchema(ITrnQueryBuilder qb)
        {
            //nothing to do here
        }

        public override string NewId(Action<TrnNewIdOptionsBuilder> buildSettings, IDbConnection connection, IDbTransaction transaction = null)
        {
            var settings = ExtractAndValidateNewIdOptions(buildSettings);
            return connection.NewId(settings.Idn, settings.Sequence, settings.Size, settings.HexFormat, settings.Count, transaction);
        }

        public override List<T> FillWithNewId<T>(IEnumerable<T> entities, Action<TrnBulkNewIdOptionsBuilder<T>> buildSettings, IDbConnection connection, IDbTransaction transaction = null)
        {
            var settings = ExtractAndValidateBulkNewIdSettings<T>(buildSettings);
            return connection.FillWithNewId(settings.Idn, settings.Sequence, settings.Size, settings.HexFormat, entities, settings.Property, transaction);
        }

        public override bool IsUniqueConstraintViolatedException(Exception ex)
        {
            //https://www.sqlite.org/rescode.html#constraint
            const int SqlLiteViolationInUniqueIndexErrorCode = 19;

            SqliteException exSql = ex.FindInner<SqliteException>();
            return exSql?.SqliteErrorCode == SqlLiteViolationInUniqueIndexErrorCode;
        }

        public override bool IsTimeoutException(Exception ex)
        {
            const int SqlLiteQueryTimeoutErrorCode = 733;

            SqliteException exSql = ex.FindInner<SqliteException>();
            return exSql?.SqliteErrorCode == SqlLiteQueryTimeoutErrorCode;
        }
    }
}
