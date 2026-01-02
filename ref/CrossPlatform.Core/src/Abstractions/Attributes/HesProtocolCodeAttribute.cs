using System;
using System.Linq;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [Serializable]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class HesProtocolCodeAttribute : Attribute
    {
        /// <summary>
        /// Value
        /// </summary>
        public string Value { get; private set; }

        /// <summary>
        /// HesProtocolCodeAttribute
        /// </summary>
        /// <param name="hesProtocolCode">string hesProtocolCode</param>
        public HesProtocolCodeAttribute(string hesProtocolCode)
        {
            Value = hesProtocolCode;
        }
    }

    public static class HesProtocolCodeAttributeExtensions
    {
        /// <summary>
        /// GetHesProtocolCode
        /// </summary>
        /// <param name="enumItem">Enum enumItem</param>
        /// <returns>HesProtocolCode attribute value</returns>
        public static string GetHesProtocolCode(this Enum enumItem)
        {
            var attrHesProtocolCode = enumItem.GetType().GetField(enumItem.ToString()).GetCustomAttributes<HesProtocolCodeAttribute>(false).FirstOrDefault();
            return attrHesProtocolCode is not null ? attrHesProtocolCode.Value : enumItem.ToString();
        }
    }
}