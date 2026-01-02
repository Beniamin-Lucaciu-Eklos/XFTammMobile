using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;
using static System.FormattableString;

namespace Terranova.CrossPlatform.Core.Data
{
    [ExcludeFromCodeCoverage]
    public partial class TrnDbQueryBuilder : ITrnQueryBuilder
    {
        private ITrnUnitOfWork _uow;
        private QueryBuilder _ormBuilder;
        private StringBuilder _sbQuery;
        private int _parameterIndex;
        private IParameters _ormBuilderLastParameters;
        private Lazy<List<TrnQueryParameter>> _lastParameters;

        public TrnDbQueryBuilder(ITrnUnitOfWork uow, QueryBuilder ormBuilder)
        {
            _uow = uow;
            _ormBuilder = ormBuilder;
            Initialize();
        }

        private void Initialize()
        {
            _lastParameters = new Lazy<List<TrnQueryParameter>>(() => new List<TrnQueryParameter>());

            Reset();
        }

        public ITrnQueryBuilder Append(string sql)
        {
            _sbQuery.Append(sql);
            return this;
        }

        public ITrnQueryBuilder AppendSelectQuery<T>()
        {
            return AppendSelectQuery<T>(true);
        }

        public ITrnQueryBuilder AppendSelectQuery<T>(bool withWhereClause)
        {
            string sql = $"select * from {typeof(T).Name}";
            if (withWhereClause)
                sql += " where 1=1";

            return Append(sql);
        }

        public ITrnQueryBuilder AddLine(string sql)
        {
            _sbQuery.AppendLine();
            _sbQuery.Append(sql);
            _sbQuery.AppendLine();
            return this;
        }

        public ITrnQueryBuilder AddParam(string name, object value, DbType? kind = null)
        {
            Parameters.Add(new TrnQueryParameter(name, value, kind));
            return this;
        }

        public ITrnQueryBuilder AddParam(string name, DateTime value, StringDateMode stringDateMode)
        {
            return AddParam(name, value.GetDbValue(stringDateMode), GetCurrentDbStringType());
        }

        public ITrnQueryBuilder AddParams(object pocoParametersContainer)
        {
            ParametersContainer = pocoParametersContainer;
            return this;
        }

        public ITrnQueryBuilder ApplyTopClause(int maxItems)
        {
            return ApplyTopClause(maxItems, false);
        }

        public ITrnQueryBuilder ApplyTopClause(int maxItems, bool addWhereClause)
        {
            string sql = BuildTopClause(_sbQuery.ToString(), maxItems, addWhereClause);

            if (!sql.IsNullOrEmpty())
                _sbQuery = new StringBuilder(sql);

            return this;
        }

        public string BuildTopClause(string sql, int maxItems)
        {
            return BuildTopClause(sql, maxItems, false);
        }

        public string BuildTopClause(string sql, int maxItems, bool withWhereClause)
        {
            if (maxItems == 0 || sql.IsNullOrWhiteSpace())
                return null;

            switch (_uow.Context.Data.Options.DatabaseKind)
            {
                case TrnDatabaseKind.SqlServer:
                    Regex regexSelect;
                    string verb;

                    verb = "select distinct";
                    regexSelect = new Regex(verb, RegexOptions.IgnoreCase);

                    if (!regexSelect.IsMatch(sql))
                    {
                        verb = "select";
                        regexSelect = new Regex(verb, RegexOptions.IgnoreCase);
                    }

                    if (regexSelect.IsMatch(sql))
                        sql = regexSelect.Replace(sql, Invariant($"{verb} top {maxItems}"), 1);
                    break;

                case TrnDatabaseKind.Oracle:
                    string whereWithRowNumClause = $" where 1=1 and rownum<={maxItems}";
                    if (withWhereClause)
                        sql += whereWithRowNumClause;
                    else
                    {
                        Regex regexWhereClause;
                        string verbWhereClause;

                        verbWhereClause = "where 1=1";
                        regexWhereClause = new Regex(verbWhereClause, RegexOptions.IgnoreCase);

                        if (!regexWhereClause.IsMatch(sql))
                        {
                            verbWhereClause = "where";
                            regexWhereClause = new Regex(verbWhereClause, RegexOptions.IgnoreCase);
                            whereWithRowNumClause += " and";
                        }

                        if (regexWhereClause.IsMatch(sql))
                            sql = regexWhereClause.Replace(sql, whereWithRowNumClause, 1);
                        break;
                    }
                    break;

                case TrnDatabaseKind.PostgreSQL:
                    sql += Invariant($" limit {maxItems}");
                    break;

                default:
                    throw new TrnNotSupportedException($"Unsupported database {_uow.Context.Data.Options.DatabaseKind}");
            }

            return sql;
        }

        public string TranslateSqlTokenStringConcat()
        {
            return TranslateSqlToken(SqlTokens.STRING_CONCAT);
        }

        public string TranslateSqlTokenSelectIdentity()
        {
            return TranslateSqlToken(SqlTokens.SELECT_IDENTITY);
        }

        public string TranslateSqlTokenDboSchemaPrefix()
        {
            return TranslateSqlToken(SqlTokens.DBO_SCHEMA_PREFIX);
        }

        public string TranslateSqlTokenTop()
        {
            return TranslateSqlToken(SqlTokens.TOP);
        }

        public string TranslateSqlTokenTableWithLock()
        {
            return TranslateSqlToken(SqlTokens.TABLE_WITH_LOCK);
        }

        public string TranslateSqlTokenRowNum()
        {
            return TranslateSqlToken(SqlTokens.ROWNUM);
        }

        public string TranslateSqlTokenLimit()
        {
            return TranslateSqlToken(SqlTokens.LIMIT);
        }

        public string TranslateSqlTokenForUpdate()
        {
            return TranslateSqlToken(SqlTokens.FOR_UPDATE);
        }

        private string TranslateSqlToken(string token)
        {
            string translatedToken = _ormBuilder.Connection.TranslateSqlToken(token);
            return translatedToken;
        }

        private DbType GetCurrentDbStringType()
        {
            return _uow.Context.Data.Options.MapperBehaviourKind.GetDbStringParameterKind();
        }

        public List<TrnQueryParameter> Parameters { get; private set; }

        public object ParametersContainer { get; private set; }

        public string CurrentQuery => _sbQuery.ToString();

        public string LastQuery { get; private set; }

        public List<TrnQueryParameter> LastParameters => _lastParameters.Value;

        public int Timeout { get; set; }
    }
}