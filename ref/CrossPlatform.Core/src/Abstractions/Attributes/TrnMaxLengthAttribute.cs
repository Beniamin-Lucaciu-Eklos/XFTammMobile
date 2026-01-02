using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class TrnMaxLengthAttribute : Attribute
    {
        /// <summary>
        /// TrnMaxLengthAttribute
        /// </summary>
        /// <param name="value">int value</param>
        public TrnMaxLengthAttribute(int value)
        {
            Value = value;
        }

        /// <summary>
        /// Value
        /// </summary>
        public int Value { get; private set; }
    }

    public static class TrnMaxLengthAttributeExtensions
    {
        /// <summary>
        /// GetMaxLength
        /// </summary>
        /// <typeparam name="TSource">instance class TSource</typeparam>
        /// <typeparam name="TProperty">TProperty</typeparam>
        /// <param name="source">TSource source</param>
        /// <param name="propertyLambda">Expression<Func<TSource, TProperty>> propertyLambda</param>
        /// <returns>TrnMaxLengthAttribute value</returns>
        public static int GetMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class, new()
            where TProperty : IComparable, ICloneable, IConvertible, IEnumerable, IComparable<string>, IEnumerable<char>, IEquatable<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            return propInfo.GetCustomAttributes(AbstractionsTypeCache.TrnMaxLengthAttribute, false).FirstOrDefault()
                        is TrnMaxLengthAttribute attrMaxLength ? attrMaxLength.Value : 0;
        }
    }
}
