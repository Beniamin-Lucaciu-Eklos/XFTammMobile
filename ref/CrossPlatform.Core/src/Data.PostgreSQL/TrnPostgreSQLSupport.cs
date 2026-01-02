using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data.PostgreSQL
{
    public interface ITrnPostgreSQLSupport : ITrnDataSupport
    {
    }

    [ExcludeFromCodeCoverage]
    public class TrnPostgreSQLSupport : TrnDataSupport, ITrnPostgreSQLSupport
    {
        public override ITrnConnection CreateConnection()
        {
            TerranovaORMOneShotSupportHelper.AddPostgreSQLSupport();
            var connection = new TrnDbConnection(() => new NpgsqlConnection(Options.ConnectionString).UseMapperBehaviour(Options.MapperBehaviourKind));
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
            const string PostgreSqlUniqueConstraintViolatedErrorCode = "23505";

            PostgresException exPostgreSql = ex.FindInner<PostgresException>();
            return exPostgreSql?.SqlState == PostgreSqlUniqueConstraintViolatedErrorCode;
        }

        public override bool IsTimeoutException(Exception ex)
        {
            const string PostgreSqlQueryTimeoutErrorCode = "08006";

            PostgresException exPostgreSql = ex.FindInner<PostgresException>();
            return exPostgreSql?.SqlState == PostgreSqlQueryTimeoutErrorCode;
        }
    }
}
