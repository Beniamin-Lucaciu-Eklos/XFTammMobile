using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data
{
    public partial class TrnDbQueryBuilder
    {
        public ITrnQueryBuilder AddFilterEqualClause(object value, string name, DbType? kind = null)
        {
            if (!name.IsNullOrWhiteSpace() && value is not null)
            {
                var clause = BuildFilterEqualClause(value, name, kind);
                ApplyClause(clause);
            }

            return this;
        }

        public ITrnQueryBuilder AddFilterClause<T>(T key, params string[] tableNames)
            where T : ITrnModelKey, new()
        {
            if (key is null)
                return this;

            var filter = new DbModelKeyArrayFilter<T>(_uow.Encryptor, key, tableNames);

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause<T>(TrnModelKeyArrayFilter<T> key, params string[] tableNames)
            where T : ITrnModelKey, new()
        {
            var filter = new DbModelKeyArrayFilter<T>(key, tableNames);

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnStringFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnStringArrayFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterContainsClause(TrnStringArrayFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterContainsClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnGuidFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            TrnStringFilter fltGuidAsString = filter.ToStringFilter();
            var clause = BuildFilterClause(fltGuidAsString, name, kind);

            ApplyClause(clause);
            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnGuidArrayFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            TrnStringArrayFilter fltGuidAsStringArray = filter.ToStringArrayFilter();
            var clause = BuildFilterClause(fltGuidAsStringArray, name, kind);

            ApplyClause(clause);
            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnBooleanFilter filter, string trueDbValue, string falseDbValue, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, trueDbValue, falseDbValue, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnDateTimeFilter filter, StringDateMode stringDateMode, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, stringDateMode, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnDateTimeOffsetFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnTimeSpanFilter filter, string name)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause<T>(TrnEnumFilter<T> filter, string name, DbType? kind = null)
            where T : struct, IConvertible
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause<T>(TrnEnumArrayFilter<T> filter, string name, DbType? kind = null)
            where T : struct, IConvertible
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterContainsClause<T>(TrnEnumArrayFilter<T> filter, string name, DbType? kind = null)
                    where T : struct, IConvertible
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterContainsClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnIntFilter filter, string name)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnIntArrayFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnLongFilter filter, string name)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnLongArrayFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnFloatFilter filter, string name)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnFloatArrayFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnDoubleFilter filter, string name)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name);
            ApplyClause(clause);

            return this;
        }

        public ITrnQueryBuilder AddFilterClause(TrnDoubleArrayFilter filter, string name, DbType? kind = null)
        {
            if (name.IsNullOrWhiteSpace())
                throw new ArgumentNullException("Name");

            if (!filter.IsApplicable())
                return this;

            var clause = BuildFilterClause(filter, name, kind);
            ApplyClause(clause);

            return this;
        }

        private void ApplyClause(FilterClause clause)
        {
            if (clause.IsValid)
            {
                Append(clause.Query.ToString());
                clause.Parameters.Each(x => AddParam(x.Name, x.Value, x.Kind));
            }
        }

        private string BuildParamName(string name)
        {
            return $"{ExtractColumnName(name)}{++_parameterIndex}";
        }

        private List<string> BuildNumberedParamNames(string name, int count)
        {
            var numberedParameters = Enumerable.Range(1, count).Select(i => $"{BuildParamName(name)}").ToList();
            return numberedParameters;
        }

        private static string ExtractColumnName(string tableColumn)
        {
            string[] elements = tableColumn.SafeSplit(TrnSeparators.TableColumnSeparator);
            return elements is not null ? (elements.Length > 1 ? elements[1] : elements[0]) : tableColumn;
        }
    }
}