using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data
{
    //WARNING: When a new filter is added, add also a case in BuildFilterClause<T> method
    public partial class TrnDbQueryBuilder
    {
        private class FilterClause
        {
            public FilterClause()
            {
                Query = new StringBuilder();
                Parameters = new List<TrnQueryParameter>();
            }

            public void Append(FilterClause clause)
            {
                Query.Append(clause.Query);
                clause.Parameters.Each(x => Parameters.Add(new TrnQueryParameter(x.Name, x.Value, x.Kind)));
            }

            public StringBuilder Query { get; private set; }

            public List<TrnQueryParameter> Parameters { get; private set; }

            public bool IsValid => !Query.ToString().IsNullOrEmpty();

            public override string ToString()
            {
                return new TrnStringBuilder(Query).Add(nameof(Parameters), Parameters.Count);
            }
        }

        private FilterClause BuildFilterEqualClause(object value, string name, DbType? kind)
        {
            var clause = new FilterClause();

            string paramName = BuildParamName(name);
            clause.Query.Append($" and {name} = @{paramName}");
            clause.Parameters.Add(new TrnQueryParameter(paramName, value, kind));

            return clause;
        }

        private FilterClause BuildFilterClause<T>(DbModelKeyArrayFilter<T> filter)
            where T : ITrnModelKey, new()
        {
            Func<ITrnFilter, FilterClause> resolveFilterClause = flt =>
            {
                var fc = new FilterClause();

                if (flt is ITrnEnumFilter)
                {
                    fc = BuildFilterClause((ITrnEnumFilter)flt, flt.Text, null);
                }
                else if (flt is TrnStringFilter)
                {
                    fc = BuildFilterClause((TrnStringFilter)flt, flt.Text, null);
                }
                else if (flt is TrnIntFilter)
                {
                    fc = BuildFilterClause((TrnIntFilter)flt, flt.Text);
                }
                else if (flt is TrnLongFilter)
                {
                    fc = BuildFilterClause((TrnLongFilter)flt, flt.Text);
                }
                else if (flt is TrnFloatFilter)
                {
                    fc = BuildFilterClause((TrnFloatFilter)flt, flt.Text);
                }
                else if (flt is TrnDateTimeFilter)
                {
                    var fltDateTime = (TrnDateTimeFilter)flt;
                    fc = BuildFilterClause(fltDateTime, fltDateTime.StringDateMode, flt.Text, null);
                }
                else if (flt is TrnDateTimeOffsetFilter)
                {
                    var fltDateTimeOffset = (TrnDateTimeOffsetFilter)flt;
                    fc = BuildFilterClause(fltDateTimeOffset, flt.Text, null);
                }
                else
                    throw new TrnNotSupportedException($"Filter of type:{flt}");

                return fc;
            };

            var clause = new FilterClause();

            clause.Query.Append(filter.Value.Count > 1 ? " and (" : " and ");

            bool includeOr = false;

            for (int iTuple = 0; iTuple < filter.Value.Count; iTuple++)
            {
                var tuple = filter.Value[iTuple];
                var tupleClause = new FilterClause();

                tupleClause.Query.Append(includeOr ? " or (1=1" : "(1=1");

                for (int iItem = 0; iItem < tuple.Count; iItem++)
                {
                    var item = tuple[iItem];
                    tupleClause.Append(resolveFilterClause(item));
                }

                tupleClause.Query.Append(")");

                clause.Append(tupleClause);
                includeOr = true;
            }

            if (filter.Value.Count > 1)
                clause.Query.Append(")");

            return clause;
        }

        private FilterClause BuildFilterClause(TrnStringFilter filter, string name, DbType? kind)
        {
            var clause = new FilterClause();

            var paramName = BuildParamName(name);

            var concatenationOperator = GetConcatenationOperator();

            switch (filter.Mode)
            {
                case TrnFilterMode.Null:
                    clause.Query.Append($" and {name} is null");
                    break;

                case TrnFilterMode.NotNull:
                    clause.Query.Append($" and {name} is not null");
                    break;

                case TrnFilterMode.Like:
                    clause.Query.Append($" and {name} like '%' {concatenationOperator} @{paramName} {concatenationOperator} '%'");
                    clause.Parameters.Add(new TrnQueryParameter(paramName, filter.Value, kind));
                    break;

                case TrnFilterMode.StartsWith:
                    clause.Query.Append($" and {name} like @{paramName} {concatenationOperator} '%'");
                    clause.Parameters.Add(new TrnQueryParameter(paramName, filter.Value, kind));
                    break;

                case TrnFilterMode.EndsWith:
                    clause.Query.Append($" and {name} like '%' {concatenationOperator} @{paramName}");
                    clause.Parameters.Add(new TrnQueryParameter(paramName, filter.Value, kind));
                    break;

                case TrnFilterMode.NotEqual:
                    clause.Query.Append($" and {name} <> @{paramName}");
                    clause.Parameters.Add(new TrnQueryParameter(paramName, filter.Value, kind));
                    break;

                case TrnFilterMode.Equal:
                    clause.Query.Append($" and {name} = @{paramName}");
                    clause.Parameters.Add(new TrnQueryParameter(paramName, filter.Value, kind));
                    break;
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnStringArrayFilter filter, string name, DbType? kind)
        {
            FilterClause clause;

            switch (filter.Mode)
            {
                case TrnFilterMode.Like:
                case TrnFilterMode.StartsWith:
                case TrnFilterMode.EndsWith:
                    clause = BuildFilterContainsClause(filter, name, kind);
                    break;

                default:
                    var nonNullValues = filter.Value.Where(x => !x.IsNullOrWhiteSpace()).ToList();
                    clause = BuildFilterINClause(nonNullValues, filter.Mode, name, kind);
                    break;
            }

            return clause;
        }

        private string GetConcatenationOperator()
        {
            var concatOperator = _uow.Context.Data.Options.DatabaseKind == TrnDatabaseKind.Oracle ? " || " : " + ";
            return concatOperator;
        }

        private FilterClause BuildFilterContainsClause(TrnStringArrayFilter filter, string name, DbType? kind)
        {
            var clause = new FilterClause();

            var nonNullValues = filter.Value.Where(x => !x.IsNullOrWhiteSpace());

            if (nonNullValues.Count() > 0)
            {
                var numberedParameters = BuildNumberedParamNames(name, nonNullValues.Count());

                string sqlOperator = "like";
                string concatenationOperator = GetConcatenationOperator();

                clause.Query.Append(" and (");

                string or = string.Empty;

                string percentStart = filter.Mode == TrnFilterMode.StartsWith ? string.Empty : $"'%' {concatenationOperator}";

                string percentEnd = filter.Mode == TrnFilterMode.EndsWith ? string.Empty : $"{concatenationOperator} '%'";

                for (int i = 0; i < numberedParameters.Count; i++)
                {
                    if (i > 0)
                        or = " or ";

                    clause.Query.Append($"{or}{name} {sqlOperator} {percentStart} @{numberedParameters[i]} {percentEnd}");
                    clause.Parameters.Add(new TrnQueryParameter(numberedParameters[i], nonNullValues.ElementAt(i), kind));
                }

                clause.Query.Append(")");
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnBooleanFilter filter, string trueDbValue, string falseDbValue, string name, DbType? kind)
        {
            // filter.value   |  filter.mode  |  comparison 
            //    true           Equal           if trueDbValue is not null ? " = trueDbValue" : IS NULL         
            //    true           NotEqual        if trueDbValue is not null ? " <> trueDbValue" : IS NOT NULL 
            //    false          Equal           if falseDbValue is not null ? " = falseDbValue" : IS NULL
            //    false          NotEqual        if falseDbValue is not null ? " <> falseDbValue" : IS NOT NULL  

            var clause = new FilterClause();

            string paramName = BuildParamName(name);

            if (filter.Value.Value)
            {
                if (filter.Mode == TrnFilterMode.Equal)
                {
                    if (!trueDbValue.IsNullOrEmpty())
                    {
                        clause.Query.Append($" and {name} = @{paramName}");
                        clause.Parameters.Add(new TrnQueryParameter(paramName, trueDbValue, kind));
                    }
                    else
                    {
                        clause.Query.Append($" and {name} IS NULL");
                    }
                }
                else
                {
                    if (!trueDbValue.IsNullOrEmpty())
                    {
                        clause.Query.Append($" and {name} <> @{paramName}");
                        clause.Parameters.Add(new TrnQueryParameter(paramName, trueDbValue, kind));
                    }
                    else
                    {
                        clause.Query.Append($" and {name} IS NOT NULL");
                    }
                }
            }
            else
            {
                if (filter.Mode == TrnFilterMode.Equal)
                {
                    if (!falseDbValue.IsNullOrEmpty())
                    {
                        clause.Query.Append($" and {name} = @{paramName}");
                        clause.Parameters.Add(new TrnQueryParameter(paramName, falseDbValue, kind));
                    }
                    else
                    {
                        clause.Query.Append($" and {name} IS NULL");
                    }
                }
                else
                {
                    if (!falseDbValue.IsNullOrEmpty())
                    {
                        clause.Query.Append($" and {name} <> @{paramName}");
                        clause.Parameters.Add(new TrnQueryParameter(paramName, falseDbValue, kind));
                    }
                    else
                    {
                        clause.Query.Append($" and {name} IS NOT NULL");
                    }
                }
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnDateTimeFilter filter, StringDateMode stringDateMode, string name, DbType? kind)
        {
            var clause = new FilterClause();

            if (filter.Mode == TrnFilterMode.Null)
            {
                clause.Query.Append($" and {name} IS NULL");
            }
            else if (filter.Mode == TrnFilterMode.NotNull)
            {
                clause.Query.Append($" and {name} IS NOT NULL");
            }
            else if (filter.Mode == TrnFilterMode.Between)
            {
                string dbFrom = filter.FromValue.Value.GetDbValue(stringDateMode);
                string dbTo = filter.ToValue.Value.GetDbValue(stringDateMode);
                string fromParamName = BuildParamName("dbFrom");
                string toParamName = BuildParamName("dbTo");

                clause.Query.Append($" and {name} between @{fromParamName} and @{toParamName}");
                clause.Parameters.Add(new TrnQueryParameter(fromParamName, dbFrom.ToDbString(true), kind));
                clause.Parameters.Add(new TrnQueryParameter(toParamName, dbTo.ToDbString(true), kind));
            }
            else
            {
                string dbValue = filter.Value.Value.GetDbValue(stringDateMode);
                string paramName = BuildParamName(name);
                clause.Query.Append($" and {name} {filter.Mode.ToSqlOperator()} @{paramName}");
                clause.Parameters.Add(new TrnQueryParameter(paramName, dbValue.ToDbString(true), kind));
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnDateTimeOffsetFilter filter, string name, DbType? kind)
        {
            var clause = new FilterClause();

            if (filter.Mode == TrnFilterMode.Null)
            {
                clause.Query.Append($" and {name} IS NULL");
            }
            else if (filter.Mode == TrnFilterMode.NotNull)
            {
                clause.Query.Append($" and {name} IS NOT NULL");
            }
            else if (filter.Mode == TrnFilterMode.Between)
            {
                string fromParamName = BuildParamName("dbFrom");
                string toParamName = BuildParamName("dbTo");

                clause.Query.Append($" and {name} between @{fromParamName} and @{toParamName}");
                clause.Parameters.Add(new TrnQueryParameter(fromParamName, filter.FromValue.Value, kind));
                clause.Parameters.Add(new TrnQueryParameter(toParamName, filter.ToValue.Value, kind));
            }
            else
            {
                string paramName = BuildParamName(name);

                clause.Query.Append($" and {name} {filter.Mode.ToSqlOperator()} @{paramName}");
                clause.Parameters.Add(new TrnQueryParameter(paramName, filter.Value.Value, kind));
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnTimeSpanFilter filter, string name)
        {
            var doubleFilter = new TrnDoubleFilter()
            {
                Value = filter.Value?.TotalSeconds,
                FromValue = filter.FromValue?.TotalSeconds,
                ToValue = filter.ToValue?.TotalSeconds,
                Text = filter.Text,
                Mode = filter.Mode
            };

            var clause = BuildFilterClause(doubleFilter, name);
            return clause;
        }

        private FilterClause BuildFilterClause(ITrnEnumFilter filter, string name, DbType? kind)
        {
            var clause = new FilterClause();

            string paramName = BuildParamName(name);

            switch (filter.Mode)
            {
                case TrnFilterMode.Null:
                    clause.Query.Append($" and {name} IS NULL");
                    break;

                case TrnFilterMode.NotNull:
                    clause.Query.Append($" and {name} IS NOT NULL");
                    break;

                case TrnFilterMode.NotEqual:
                    clause.Query.Append($" and {name} <> @{paramName}");
                    clause.Parameters.Add(new TrnQueryParameter(paramName, filter.GetDbValue(), kind));
                    break;

                case TrnFilterMode.Equal:
                    clause.Query.Append($" and {name} = @{paramName}");
                    clause.Parameters.Add(new TrnQueryParameter(paramName, filter.GetDbValue(), kind));
                    break;
            }

            return clause;
        }

        private FilterClause BuildFilterClause<T>(TrnEnumArrayFilter<T> filter, string name, DbType? kind)
            where T : struct, IConvertible
        {
            var nonNullValues = filter.Value.Where(x => !x.IsNullOrWhiteSpace()).Select(x => x.GetDbValue()).ToList();

            var clause = BuildFilterINClause(nonNullValues, filter.Mode, name, kind);
            return clause;
        }


        private FilterClause BuildFilterContainsClause<T>(TrnEnumArrayFilter<T> filter, string name, DbType? kind)
            where T : struct, IConvertible
        {
            var clause = new FilterClause();

            var nonNullValues = filter.Value.Where(x => !x.IsNullOrWhiteSpace()).Select(x => x.GetDbValue());

            if (nonNullValues.Count() > 0)
            {
                var numberedParameters = BuildNumberedParamNames(name, nonNullValues.Count());

                string sqlOperator = filter.Mode == TrnFilterMode.Equal ? "like" : "not like";
                string concatenationOperator = GetConcatenationOperator();

                clause.Query.Append(" and (");

                string or = string.Empty;

                for (int i = 0; i < numberedParameters.Count(); i++)
                {
                    if (i > 0)
                        or = " or ";

                    clause.Query.Append($"{or}{name} {sqlOperator} '%' {concatenationOperator} @{numberedParameters[i]} {concatenationOperator} '%'");
                    clause.Parameters.Add(new TrnQueryParameter(numberedParameters[i], nonNullValues.ElementAt(i), kind));
                }

                clause.Query.Append(")");
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnIntFilter filter, string name)
        {
            var clause = BuildFilterNumericClause(filter.Mode, filter.Value, filter.FromValue, filter.ToValue, name);
            return clause;
        }

        private FilterClause BuildFilterClause(TrnIntArrayFilter filter, string name, DbType? kind)
        {
            FilterClause clause;

            switch (filter.Mode)
            {
                case TrnFilterMode.Between:
                    {
                        var nonNullValues = new List<Tuple<int, int>>();

                        if (!filter.FromValue.IsNullOrEmpty() && !filter.ToValue.IsNullOrEmpty())
                        {
                            int minIndex = Math.Min(filter.FromValue.Count, filter.ToValue.Count);

                            for (int i = 0; i < minIndex; i++)
                            {
                                if (filter.FromValue[i].HasValue && filter.ToValue[i].HasValue)
                                {
                                    var nonNullValue = new Tuple<int, int>(filter.FromValue[i].Value, filter.ToValue[i].Value);
                                    nonNullValues.Add(nonNullValue);
                                }
                            }
                        }

                        clause = BuildFilterBetweenNumericClause(nonNullValues, name, kind);
                    }
                    break;

                default:
                    {
                        var nonNullValues = filter.Value.Where(x => x.HasValue).ToList();
                        clause = BuildFilterDefaultNumericClause(nonNullValues, filter.Mode, name, kind);
                    }
                    break;
            }

            return clause;
        }

        private FilterClause BuildFilterBetweenNumericClause<T>(IReadOnlyList<Tuple<T, T>> nonNullValues, string name, DbType? kind)
        {
            var clause = new FilterClause();

            if (nonNullValues.Count() > 0)
            {
                var values = nonNullValues.ToArray();

                string sqlOperator = TrnFilterMode.Between.ToSqlOperator();

                clause.Query.Append(" and (");

                string or = string.Empty;

                for (int i = 0; i < values.Count(); i++)
                {
                    if (i > 0)
                        or = " or ";

                    var numberedParamFrom = BuildParamName(name);
                    var numberedParamTo = BuildParamName(name);
                    var paramFromValue = values.ElementAt(i).Item1;
                    var paramToValue = values.ElementAt(i).Item2;

                    clause.Query.Append($"{or}{name} {sqlOperator} @{numberedParamFrom} and @{numberedParamTo}");
                    clause.Parameters.Add(new TrnQueryParameter(numberedParamFrom, paramFromValue, kind));
                    clause.Parameters.Add(new TrnQueryParameter(numberedParamTo, paramToValue, kind));
                }

                clause.Query.Append(")");
            }

            return clause;
        }

        private FilterClause BuildFilterDefaultNumericClause<T>(IReadOnlyList<T> nonNullValues, TrnFilterMode mode, string name, DbType? kind)
        {
            var clause = new FilterClause();

            switch (mode)
            {
                case TrnFilterMode.Null:
                    {
                        clause.Query.Append($" and ({name} IS NULL)");
                    }
                    break;

                case TrnFilterMode.NotNull:
                    {
                        clause.Query.Append($" and ({name} IS NOT NULL)");
                    }
                    break;

                default:
                    {
                        if (nonNullValues.Count() > 0)
                        {
                            var numberedParameters = BuildNumberedParamNames(name, nonNullValues.Count());

                            string sqlOperator = mode.ToSqlOperator();

                            clause.Query.Append(" and (");

                            string querySeparator = string.Empty;

                            for (int i = 0; i < numberedParameters.Count; i++)
                            {
                                if (i > 0)
                                    querySeparator = mode == TrnFilterMode.NotEqual ? " and " : " or ";

                                clause.Query.Append($"{querySeparator}{name} {sqlOperator} @{numberedParameters[i]}");
                                clause.Parameters.Add(new TrnQueryParameter(numberedParameters[i], nonNullValues.ElementAt(i), kind));
                            }

                            clause.Query.Append(")");
                        }
                    }
                    break;
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnLongFilter filter, string name)
        {
            var clause = BuildFilterNumericClause(filter.Mode, filter.Value, filter.FromValue, filter.ToValue, name);
            return clause;
        }

        private FilterClause BuildFilterClause(TrnLongArrayFilter filter, string name, DbType? kind)
        {
            FilterClause clause;

            switch (filter.Mode)
            {
                case TrnFilterMode.Between:
                    {
                        var nonNullValues = new List<Tuple<long, long>>();

                        if (!filter.FromValue.IsNullOrEmpty() && !filter.ToValue.IsNullOrEmpty())
                        {
                            int minIndex = Math.Min(filter.FromValue.Count, filter.ToValue.Count);

                            for (int i = 0; i < minIndex; i++)
                            {
                                if (filter.FromValue[i].HasValue && filter.ToValue[i].HasValue)
                                {
                                    var nonNullValue = new Tuple<long, long>(filter.FromValue[i].Value, filter.ToValue[i].Value);
                                    nonNullValues.Add(nonNullValue);
                                }
                            }
                        }

                        clause = BuildFilterBetweenNumericClause(nonNullValues, name, kind);
                    }
                    break;

                default:
                    {
                        var nonNullValues = filter.Value.Where(x => x.HasValue).ToList();
                        clause = BuildFilterDefaultNumericClause(nonNullValues, filter.Mode, name, kind);
                    }
                    break;
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnFloatFilter filter, string name)
        {
            var clause = BuildFilterNumericClause(filter.Mode, filter.Value, filter.FromValue, filter.ToValue, name);
            return clause;
        }

        private FilterClause BuildFilterClause(TrnFloatArrayFilter filter, string name, DbType? kind)
        {
            FilterClause clause;

            switch (filter.Mode)
            {
                case TrnFilterMode.Between:
                    {
                        var nonNullValues = new List<Tuple<float, float>>();

                        if (!filter.FromValue.IsNullOrEmpty() && !filter.ToValue.IsNullOrEmpty())
                        {
                            int minIndex = Math.Min(filter.FromValue.Count, filter.ToValue.Count);

                            for (int i = 0; i < minIndex; i++)
                            {
                                if (filter.FromValue[i].HasValue && filter.ToValue[i].HasValue)
                                {
                                    var nonNullValue = new Tuple<float, float>(filter.FromValue[i].Value, filter.ToValue[i].Value);
                                    nonNullValues.Add(nonNullValue);
                                }
                            }
                        }

                        clause = BuildFilterBetweenNumericClause(nonNullValues, name, kind);
                    }
                    break;

                default:
                    {
                        var nonNullValues = filter.Value.Where(x => x.HasValue).ToList();
                        clause = BuildFilterDefaultNumericClause(nonNullValues, filter.Mode, name, kind);
                    }
                    break;
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnDoubleArrayFilter filter, string name, DbType? kind)
        {
            FilterClause clause;

            switch (filter.Mode)
            {
                case TrnFilterMode.Between:
                    {
                        var nonNullValues = new List<Tuple<double, double>>();

                        if (!filter.FromValue.IsNullOrEmpty() && !filter.ToValue.IsNullOrEmpty())
                        {
                            int minIndex = Math.Min(filter.FromValue.Count, filter.ToValue.Count);

                            for (int i = 0; i < minIndex; i++)
                            {
                                if (filter.FromValue[i].HasValue && filter.ToValue[i].HasValue)
                                {
                                    var nonNullValue = new Tuple<double, double>(filter.FromValue[i].Value, filter.ToValue[i].Value);
                                    nonNullValues.Add(nonNullValue);
                                }
                            }
                        }

                        clause = BuildFilterBetweenNumericClause(nonNullValues, name, kind);
                    }
                    break;

                default:
                    {
                        var nonNullValues = filter.Value.Where(x => x.HasValue).ToList();
                        clause = BuildFilterDefaultNumericClause(nonNullValues, filter.Mode, name, kind);
                    }
                    break;
            }

            return clause;
        }

        private FilterClause BuildFilterClause(TrnDoubleFilter filter, string name)
        {
            var clause = BuildFilterNumericClause(filter.Mode, filter.Value, filter.FromValue, filter.ToValue, name);
            return clause;
        }

        private FilterClause BuildFilterNumericClause<T>(TrnFilterMode mode, T? value, T? fromValue, T? toValue, string name)
            where T : struct
        {
            var clause = new FilterClause();

            if (mode == TrnFilterMode.Null)
            {
                clause.Query.Append($" and {name} IS NULL");
            }
            else if (mode == TrnFilterMode.NotNull)
            {
                clause.Query.Append($" and {name} IS NOT NULL");
            }
            else if (mode == TrnFilterMode.Between)
            {
                string fromParamName = BuildParamName("dbFrom");
                string toParamName = BuildParamName("dbTo");

                clause.Query.Append($" and {name} between @{fromParamName} and @{toParamName}");
                clause.Parameters.Add(new TrnQueryParameter(fromParamName, fromValue.Value, null));
                clause.Parameters.Add(new TrnQueryParameter(toParamName, toValue.Value, null));
            }
            else
            {
                string paramName = BuildParamName(name);
                clause.Query.Append($" and {name} {mode.ToSqlOperator()} @{paramName}");
                clause.Parameters.Add(new TrnQueryParameter(paramName, value.Value, null));
            }

            return clause;
        }

        private FilterClause BuildFilterINClause(IReadOnlyList<string> nonNullValues, TrnFilterMode mode, string name, DbType? kind)
        {
            var clause = new FilterClause();

            if (nonNullValues.Count() > 0)
            {
                //TODO [CR] check for max items in IN clause
                var numberedParameters = BuildNumberedParamNames(name, nonNullValues.Count());

                var parametersForInClause = numberedParameters.Select(x => $"@{x}").SafeJoin(",");

                string sqlInOperator = mode == TrnFilterMode.Equal ? "in" : "not in";

                clause.Query.Append($" and {name} {sqlInOperator} ({parametersForInClause})");

                for (int i = 0; i < numberedParameters.Count(); i++)
                {
                    clause.Parameters.Add(new TrnQueryParameter(numberedParameters[i], nonNullValues.ElementAt(i), kind));
                }
            }

            return clause;
        }
    }
}