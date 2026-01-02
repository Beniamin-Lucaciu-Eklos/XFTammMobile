using System;
using System.Reflection;
using System.Linq.Expressions;
using System.Diagnostics;

namespace TammMobile.Common.Extensions
{
    public static class ReflectionExtensions
    {
        [DebuggerStepThrough]
        public static PropertyInfo GetPropertyInfo<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class, new()
            //where TProperty : IComparable, IConvertible
        {
            MemberExpression memberExpression = propertyLambda.Body as MemberExpression;
            if (memberExpression == null)
                throw new ArgumentException(string.Format("Expression '{0}' refers to a method, not a property.", propertyLambda.ToString()));

            PropertyInfo propInfo = memberExpression.Member as PropertyInfo;
            if (propInfo == null)
                throw new ArgumentException(string.Format("Expression '{0}' refers to a field, not a property.", propertyLambda.ToString()));

            Type sourceType = typeof(TSource);

            if (sourceType != propInfo.ReflectedType && !sourceType.IsSubclassOf(propInfo.ReflectedType))
                throw new ArgumentException(string.Format("Expression '{0}' refers to a property that is not from type {1}.", propertyLambda.ToString(), sourceType));

            return propInfo;
        }

        [DebuggerStepThrough]
        public static string GetPropertyName<T>(this Expression<Func<T>> propertyLambda)
        {
            return GetPropertyNameCore(propertyLambda);
        }

        [DebuggerStepThrough]
        public static string GetPropertyName<T, Object>(this Expression<Func<T, Object>> propertyLambda)
        {
            return GetPropertyNameCore(propertyLambda);
        }

        [DebuggerStepThrough]
        private static string GetPropertyNameCore(LambdaExpression propertyLambda)
        {
            if (propertyLambda == null)
                throw new ArgumentNullException("propertyLambda");

            MemberExpression memberExpression;

            if (propertyLambda.Body is UnaryExpression)
                memberExpression = ((UnaryExpression)propertyLambda.Body).Operand as MemberExpression;
            else
                memberExpression = propertyLambda.Body as MemberExpression;

            if (memberExpression == null)
                throw new ArgumentException("The expression is not a member access expression", "expression");

            var property = memberExpression.Member as PropertyInfo;
            if (property == null)
                throw new ArgumentException("The member access expression does not access a property", "expression");

            var getMethod = property.GetGetMethod(true);
            if (getMethod.IsStatic)
                throw new ArgumentException("The referenced property is a static property", "expression");

            return memberExpression.Member.Name;
        }
    }
}
