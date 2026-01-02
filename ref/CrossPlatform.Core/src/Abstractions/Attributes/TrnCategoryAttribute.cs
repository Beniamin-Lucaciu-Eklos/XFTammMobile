using System;
using System.Linq;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class TrnCategoryAttribute : Attribute
    {
        public string Value { get; private set; }

        public TrnCategoryAttribute(object category)
        {
            Value = category?.ToString();
        }
    }

    public static class TrnCategoryAttributeExtensions
    {
        public static string GetTrnCategory(this Enum enumItem)
        {
            var attrCategory = enumItem.GetType().GetField(enumItem.ToString()).GetCustomAttributes<TrnCategoryAttribute>(false).FirstOrDefault();
            return attrCategory?.Value;
        }
    }
}