using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Mobile.Core.Views
{
    public class TrnUIEnumValue<T> : TrnUIValue<T> where T : struct, IConvertible
    {
        public TrnUIEnumValue()
        {
        }

        public TrnUIEnumValue(T value, ITrnResourcesService resources)
            : base(value, BuildDescription(value, resources))
        {
        }

        private static string BuildDescription(T value, ITrnResourcesService resources)
        {
            string description;

            try
            {
                description = resources.GetConstantResource(value);
                description = !description.IsNullOrWhiteSpace() ? description : value.ToString();
            }
            catch
            {
                description = value.ToString();
            }

            return description;
        }
    }

    public static class TrnUIEnumValueExtensions
    {
        public static bool? IsEqualTo<T>(this TrnUIEnumValue<T> uiValue, T value) where T : struct, IConvertible
        {
            if (uiValue is null)
                return null;

            var isEqual = EqualityComparer<T>.Default.Equals(uiValue.Value, value);
            return isEqual;
        }
    }
}