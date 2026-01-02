using System;
using System.Linq;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class TrnIsoCodeAttribute : Attribute
    {
        public TrnIsoCodeAttribute(string value)
        {
            Value = value;
        }

        public string Value { get; set; }

        /// <summary>
        /// ToString
        /// </summary>
        /// <returns>TrnIsoCodeAttribute|Value:{Value}</returns>
        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Value), Value);
        }
    }

    public static class TrnIsoCodeAttributeExtensions
    {
        /// <summary>
        /// GetIsoCode
        /// </summary>
        /// <param name="enumItem">TrnLanguage</param>
        /// <returns>TrnIsoCode attribute value</returns>
        public static string GetIsoCode(this TrnLanguage enumItem)
        {
            var isoCode = enumItem.GetEnumCustomAttribute<TrnLanguage, TrnIsoCodeAttribute>()?.Value;
            return isoCode;
        }
    }
}
