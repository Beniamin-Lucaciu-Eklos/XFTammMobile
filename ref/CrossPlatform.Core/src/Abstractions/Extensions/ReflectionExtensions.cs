using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class ReflectionExtensions
{
    public static T GetCustomAttributeOrDefault<T>(this Type type)
        where T : Attribute
    {
        var ignoreAttribute = type.GetCustomAttributes(typeof(T), true).FirstOrDefault() as T;
        return ignoreAttribute;
    }

    public static IEnumerable<Type> GetDirectImplementedInterfaces(this Type type)
    {
        var implementedInterfaces = type.GetTypeInfo().ImplementedInterfaces;

        var ancestorInterfaces = implementedInterfaces.SelectMany(t => t.GetInterfaces());

        var directInterfaces = implementedInterfaces.Except(ancestorInterfaces);

        return directInterfaces;
    }

    public static bool IsNullableType(this Type type)
    {
        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
    }

    public static Expression<Action<TEntity, TValue>> CreateAssignPropertyExpression<TEntity, TValue>(this Expression<Func<TEntity, TValue>> expGetProperty)
    {
        var expParameter = (ParameterExpression)(((MemberExpression)(expGetProperty.Body)).Expression);
        var expParameterValue = Expression.Parameter(typeof(TValue));

        return Expression.Lambda<Action<TEntity, TValue>>(
            Expression.Assign(expGetProperty.Body, expParameterValue),
            expParameter,
            expParameterValue);
    }

    public static TrnKVPair<string, object> GetPropertyNameAndValue<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
        where TSource : class, new()
        where TProperty : IComparable, ICloneable, IConvertible, IEnumerable, IComparable<string>, IEnumerable<char>, IEquatable<string>
    {
        PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
        return new TrnKVPair<string, object>(propInfo.Name, propInfo.GetValue(source));
    }

    public static PropertyInfo GetPropertyInfo<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
                where TSource : class, new()
    {
        MemberExpression memberExpression = propertyLambda.Body as MemberExpression;
        if (memberExpression is null)
            throw new ArgumentException($"Expression '{propertyLambda}' refers to a method, not to a property.");

        PropertyInfo propInfo = memberExpression.Member as PropertyInfo;
        if (propInfo is null)
            throw new ArgumentException($"Expression '{propertyLambda}' refers to a field, not to a property.");

        Type sourceType = typeof(TSource);

        if (sourceType != propInfo.ReflectedType && !sourceType.IsSubclassOf(propInfo.ReflectedType))
            throw new ArgumentException($"Expression '{propertyLambda}' refers to a property that is not from type {sourceType.FullName}.");

        return propInfo;
    }
}
