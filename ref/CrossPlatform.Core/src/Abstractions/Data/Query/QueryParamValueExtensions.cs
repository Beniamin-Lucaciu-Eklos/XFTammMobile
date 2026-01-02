using System;
using System.Collections.Generic;
using System.Globalization;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public static class TrnQueryParamValueExtensions
    {
        private const string NullQueryValue = "NULL";

        public static string GetParamValue(this double? value)
        {
            string queryValue = value is not null ? GetParamValue(value.Value) : NullQueryValue;
            return queryValue;
        }

        public static string GetParamValue(this double value)
        {
            string queryValue = value.ToString(CultureInfo.InvariantCulture);
            return queryValue;
        }

        public static string GetParamValue(this float? value)
        {
            string queryValue = value is not null ? GetParamValue(value.Value) : NullQueryValue;
            return queryValue;
        }

        public static string GetParamValue(this float value)
        {
            string queryValue = value.ToString(CultureInfo.InvariantCulture);
            return queryValue;
        }

        public static string GetParamValue(this int? value)
        {
            string queryValue = value is not null ? GetParamValue(value.Value) : NullQueryValue;
            return queryValue;
        }

        public static string GetParamValue(this int value)
        {
            string queryValue = value.ToString(CultureInfo.InvariantCulture);
            return queryValue;
        }

        public static string GetParamValue(this bool? value, string trueDbValue, string falseDbValue)
        {
            string queryValue = value is not null ? GetParamValue(value.Value, trueDbValue, falseDbValue) : NullQueryValue;
            return queryValue;
        }

        public static string GetParamValue(this bool value, string trueDbValue, string falseDbValue)
        {
            string queryValue = value ? $"'{trueDbValue}'" : (!falseDbValue.IsNullOrEmpty() ? $"'{falseDbValue}'" : NullQueryValue);
            return queryValue;
        }

        public static string GetParamValue(this string value)
        {
            string queryValue = !value.IsNullOrEmpty() ? $"'{value.Replace("'", "''")}'" : NullQueryValue;
            return queryValue;
        }

        public static string GetParamValue(this DateTime? value, StringDateMode stringDateMode)
        {
            string queryValue = value is not null ? GetParamValue(value.Value, stringDateMode) : NullQueryValue;
            return queryValue;
        }

        public static string GetParamValue(this DateTime value, StringDateMode stringDateMode)
        {
            string queryValue = $"'{value.GetDbValue(stringDateMode)}'";
            return queryValue;
        }

        public static string GetParamValue(this Guid? value)
        {
            string queryValue = value is not null ? GetParamValue(value.Value) : NullQueryValue;
            return queryValue;
        }

        public static string GetParamValue(this Guid value)
        {
            string queryValue = $"'{value}'";
            return queryValue;
        }

        public static List<TrnQueryParameter> ToTrnParameters(this IParameters parameters)
        {
            var trnParameters = new List<TrnQueryParameter>();

            if (parameters is not null)
            {
                foreach (var parameterName in parameters.ParameterNames)
                {
                    object parameterValue = parameters.Get<object>(parameterName);
                    trnParameters.Add(new TrnQueryParameter(parameterName, parameterValue, null));
                }
            }

            return trnParameters;
        }
    }
}
