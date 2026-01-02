using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data.Oracle
{
    public interface ITrnOracleSupport : ITrnDataSupport
    {
    }

    [ExcludeFromCodeCoverage]
    public class TrnOracleSupport : TrnDataSupport, ITrnOracleSupport
    {
        public override ITrnConnection CreateConnection()
        {
            TerranovaORMOneShotSupportHelper.AddOracleSupport();
            var connection = new TrnDbConnection(() => new OracleConnection(Options.ConnectionString).UseMapperBehaviour(Options.MapperBehaviourKind));
            return connection;
        }

        /// <summary>
        /// AdjustSessionSchema
        /// </summary>
        /// <param name="qb"></param>
        public override void AdjustSessionSchema(ITrnQueryBuilder qb)
        {
            string schema = Options.DatabaseName;

            if (schema.IsNullOrWhiteSpace())
            {
                schema = Options.ConnectionString.ExtractValueFromConnectionString("User ID");
            }

            qb.Append($"alter session set current_schema = {schema.Trim('\'')}");
            qb.Execute();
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
            const int OracleUniqueConstraintViolatedErrorCode = 00001;

            OracleException exOracle = ex.FindInner<OracleException>();
            return exOracle?.Number == OracleUniqueConstraintViolatedErrorCode;
        }

        public override bool IsTimeoutException(Exception ex)
        {
            const int OracleQueryTimeoutErrorCode = 03113;

            OracleException exOracle = ex.FindInner<OracleException>();
            return exOracle?.Number == OracleQueryTimeoutErrorCode;
        }
    }
}
