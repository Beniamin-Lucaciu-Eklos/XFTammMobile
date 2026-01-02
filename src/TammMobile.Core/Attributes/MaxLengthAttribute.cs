using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Attributes
{
    public static class MaxLengthExtensions
    {
        public static int GetIValueInfoMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
           where TSource : class, new()
           where TProperty : IValueInfo<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            return propInfo.GetCustomAttributes(AbstractionsTypeCache.TrnMaxLengthAttribute, false).FirstOrDefault()
                        is TrnMaxLengthAttribute attrMaxLength ? attrMaxLength.Value : 0;
        }
    }
}
