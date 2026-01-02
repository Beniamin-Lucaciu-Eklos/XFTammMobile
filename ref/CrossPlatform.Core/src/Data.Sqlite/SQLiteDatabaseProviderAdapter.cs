using System;
using System.Diagnostics.CodeAnalysis;
using TUFramework.TerranovaORM.Generator;

namespace TUFramework.TerranovaORM
{
    /// <summary>
    /// SQLite implementation for <see cref="IDatabaseProviderAdapter"/>
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class SqliteDatabaseProviderAdapter : DatabaseProviderAdapterBase
    {
        private const string SELECT_SCOPE_IDENTITY = "select last_insert_rowid()";//"; SELECT SCOPE_IDENTITY()";
        private const string ENGINE_TYPE = "SQLITE";

        /// <inheritdoc />
        public override string EngineType => ENGINE_TYPE;

        protected override string ParameterPrefix => ":";

        /// <inheritdoc />
        protected override string GetInsertedIdentityValueSql(string identityColumnName) => SELECT_SCOPE_IDENTITY;

        /// <inheritdoc />
        public override string GetColumnName(string columnName)
        {
            return columnName;
        }

        /// <inheritdoc />
        public override string TranslateSqlToken(string token)
        {
            switch (token)
            {
                case SqlTokens.STRING_CONCAT:
                    return "||";

                case SqlTokens.SELECT_IDENTITY:
                    return "select last_insert_rowid()";

                case SqlTokens.DBO_SCHEMA_PREFIX:
                    return "main.";

                case SqlTokens.TABLE_WITH_LOCK:
                    return string.Empty;

                case SqlTokens.ROWNUM:
                    return "ROW_NUMBER()";

                case SqlTokens.TOP:
                case SqlTokens.LIMIT:
                    return "LIMIT";
                case SqlTokens.FOR_UPDATE:
                    return string.Empty;

                default:
                    throw new ArgumentException($"Unknown SQLite token \"{token}\"");
            }
        }

        protected override ISqlGenerator<T> CreateSqlGenerator<T>(DatabaseAction action)
        {
            throw new NotImplementedException();
        }

        protected override string ComposeIdentityQuery(string sqlStatement, string sqlValues, string identityColumnName)
        {
            throw new NotImplementedException();
        }
    }
}
