using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data.SqlServer
{
    public interface ITrnSqlServerSupport : ITrnDataSupport
    {
    }

    [ExcludeFromCodeCoverage]
    public class TrnSqlServerSupport : TrnDataSupport, ITrnSqlServerSupport
    {
        public override ITrnConnection CreateConnection()
        {
            TerranovaORMOneShotSupportHelper.AddSqlServerSupport();
            var connection = new TrnDbConnection(() => new SqlConnection(Options.ConnectionString).UseMapperBehaviour(Options.MapperBehaviourKind));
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
            const int SqlViolationInUniqueIndexErrorCode = 2601;
            const int SqlViolationInUniqueConstraintErrorCode = 2627;

            SqlException exSql = ex.FindInner<SqlException>();
            return exSql?.Number == SqlViolationInUniqueIndexErrorCode
                        || exSql?.Number == SqlViolationInUniqueConstraintErrorCode;
        }

        public override bool IsTimeoutException(Exception ex)
        {
            const int SqlQueryTimeoutErrorCode = -2;

            SqlException exSql = ex.FindInner<SqlException>();
            return exSql?.Number == SqlQueryTimeoutErrorCode;
        }
    }
}
