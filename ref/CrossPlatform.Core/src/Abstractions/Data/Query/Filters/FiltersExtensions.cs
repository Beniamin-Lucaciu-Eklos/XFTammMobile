using System;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public static class FiltersExtensions
    {
        public static bool IsApplicable(this ITrnFilter filter)
        {
            return filter?.IsValid ?? false;
        }

        public static TrnStringFilter ToStringFilter(this TrnGuidFilter fltGuid)
        {
            if (fltGuid is null)
                return null;

            var fltString = new TrnStringFilter() { Value = fltGuid.Value?.ToString() };

            fltString.Validate(TrnFilterMode.Equal);

            return fltString;
        }

        public static TrnStringArrayFilter ToStringArrayFilter(this TrnGuidArrayFilter fltGuid)
        {
            if (fltGuid is null)
                return null;

            var values = fltGuid.Value?.Select(x => x?.ToString());

            var fltStringArray = new TrnStringArrayFilter() { Value = values.ToList() };

            fltStringArray.Validate(TrnFilterMode.Equal);

            return fltStringArray;
        }

        public static TrnEnumArrayFilter<T> ToArrayFilter<T>(this TrnEnumFilter<T> filter)
            where T : struct, IConvertible
        {
            if (filter is null)
                return null;

            var fltArray = new TrnEnumArrayFilter<T>()
            {
                Mode = filter.Mode,
                FromValue = filter.FromValue is not null ? new List<T>(new T[] { filter.FromValue.Value }) : null,
                ToValue = filter.ToValue is not null ? new List<T>(new T[] { filter.ToValue.Value }) : null,
                Value = filter.Value is not null ? new List<T>(new T[] { filter.Value.Value }) : null,
                Text = filter.Text
            };

            return fltArray;
        }

        public static string ToSqlOperator(this TrnFilterMode mode)
        {
            switch (mode)
            {
                case TrnFilterMode.Between:
                    return "between";
                case TrnFilterMode.GreaterOrEqual:
                    return ">=";
                case TrnFilterMode.Greater:
                    return ">";
                case TrnFilterMode.LesserOrEqual:
                    return "<=";
                case TrnFilterMode.Lesser:
                    return "<";
                case TrnFilterMode.NotEqual:
                    return "<>";
                case TrnFilterMode.Equal:
                default:
                    return "=";
            }
        }
    }
}