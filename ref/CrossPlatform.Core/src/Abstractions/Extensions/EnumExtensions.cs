using DBEnum;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class EnumExtensions
{
    public static bool HasDefinedValue<T>(this T? enumValue) where T : struct, IConvertible
    {
        bool hasDefined = enumValue is not null && Enum.IsDefined(typeof(T), enumValue);
        return hasDefined;
    }

    public static bool HasDefinedValue<T>(this T enumValue) where T : struct, IConvertible
    {
        bool hasDefined = Enum.IsDefined(typeof(T), enumValue);
        return hasDefined;
    }

    public static bool HasDefinedValue<T>(this TrnEnum<T> item) where T : struct, IConvertible
    {
        bool hasDefined = item is not null && item.Value is not null && Enum.IsDefined(typeof(T), item.Value);
        return hasDefined;
    }

    public static TrnEnum<T> Wrap<T>(this T value) where T : struct, IConvertible
    {
        return Wrap((T?)value, value.ToString());
    }

    public static TrnEnum<T> Wrap<T>(this T? value) where T : struct, IConvertible
    {
        return Wrap(value, value?.ToString());
    }

    public static TrnEnum<T> Wrap<T>(this T value, string description) where T : struct, IConvertible
    {
        return Wrap((T?)value, description);
    }

    public static TrnEnum<T> Wrap<T>(this T? value, string description) where T : struct, IConvertible
    {
        TrnEnum<T> te = new TrnEnum<T>(value, description);
        return te;
    }

    public static TrnEnum<T> Wrap<T>(this T value, ITrnContext context) where T : struct, IConvertible
    {
        return Wrap((T?)value, null, context);
    }

    public static TrnEnum<T> Wrap<T>(this T? value, ITrnContext context) where T : struct, IConvertible
    {
        return Wrap(value, null, context);
    }

    public static TrnEnum<T> Wrap<T>(this T value, string tag, ITrnContext context) where T : struct, IConvertible
    {
        return Wrap((T?)value, tag, context);
    }

    public static TrnEnum<T> Wrap<T>(this T? value, string tag, ITrnContext context) where T : struct, IConvertible
    {
        string description = value is not null
                            ? context?.Resources?.GetConstantResource(value.Value, tag, context?.User?.GetCultureInfo()) ?? (context?.Resources?.GetConstantResource(value.Value, context?.User?.GetCultureInfo()) ?? value.ToString())
                            : null;

        TrnEnum<T> te = new TrnEnum<T>(value, description);
        return te;
    }

    public static string Description<T>(this TrnEnum<T> item) where T : struct, IConvertible
    {
        return item?.Description;
    }

    public static T? Value<T>(this TrnEnum<T> item) where T : struct, IConvertible
    {
        return item?.Value;
    }

    public static bool HasValue<T>(this TrnEnum<T> item) where T : struct, IConvertible
    {
        return item?.Value.HasValue ?? false;
    }

    /// <summary>
    /// Converts the string representation of the name or numeric value of one or more
    /// enumerated constants to an equivalent enumerated object
    /// </summary>
    public static T ParseAsEnum<T>(this string name, bool ignoreCase = false) where T : struct, IConvertible
    {
        T parsedValue = DBEnum<T>.Parse(name, ignoreCase);
        return parsedValue;
    }

    /// <summary>
    /// Converts the string representation of the name or numeric value of one or more
    /// enumerated constants to an equivalent enumerated object
    /// </summary>
    public static TrnEnum<T> ParseAsEnum<T>(this string name, string description, bool ignoreCase = false) where T : struct, IConvertible
    {
        T parsedValue = DBEnum<T>.Parse(name, ignoreCase);
        return parsedValue.Wrap(description);
    }

    /// <summary>
    /// Converts the string representation of the name or numeric value of one or more
    /// enumerated constants to an equivalent enumerated object
    /// </summary>
    public static TrnEnum<T> ParseAsEnum<T>(this string name, ITrnContext context, bool ignoreCase = false) where T : struct, IConvertible
    {
        T parsedValue = DBEnum<T>.Parse(name, ignoreCase);
        return parsedValue.Wrap(context);
    }

    /// <summary>
    /// Converts the string representation of the name or numeric value of one or more
    /// enumerated constants to an equivalent enumerated object
    /// </summary>
    public static T? TryParseAsEnum<T>(this string value, bool ignoreCase = false, T? defaultValue = null) where T : struct, IConvertible
    {
        T parsed;
        return (!value.IsNullOrEmpty() && Enum.TryParse(value, ignoreCase, out parsed) && Enum.IsDefined(typeof(T), parsed)) ? parsed : defaultValue;
    }

    /// <summary>
    /// Converts the string representation of the name or numeric value of one or more
    /// enumerated constants to an equivalent enumerated object
    /// </summary>
    public static TrnEnum<T> TryParseAsEnum<T>(this string name, string description, bool ignoreCase = false) where T : struct, IConvertible
    {
        T? parsedValue = DBEnum<T>.TryParse(name, out T result, ignoreCase) ? result : (T?)null;
        return parsedValue is not null ? parsedValue.Wrap(description) : null;
    }

    /// <summary>
    /// Converts the string representation of the name or numeric value of one or more
    /// enumerated constants to an equivalent enumerated object
    /// </summary>
    public static TrnEnum<T> TryParseAsEnum<T>(this string name, ITrnContext context, bool ignoreCase = false) where T : struct, IConvertible
    {
        T? parsedValue = DBEnum<T>.TryParse(name, out T result, ignoreCase) ? result : (T?)null;
        return parsedValue is not null ? parsedValue.Wrap(context) : null;
    }

    /// <summary>
    /// Retrieves the value of the DBValue attribute in enumerations
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="enumEntry"></param>
    /// <returns></returns>
    public static string GetDbValue<T>(this TrnEnum<T> enumEntry) where T : struct, IConvertible
    {
        return GetDbValue(enumEntry?.Value);
    }

    /// <summary>
    /// Retrieves the value of the DBValue attribute in enumerations
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="enumEntry"></param>
    /// <returns></returns>
    public static string GetDbValue<T>(this T? enumEntry) where T : struct, IConvertible
    {
        return enumEntry is not null ? GetDbValue(enumEntry.Value) : null;
    }

    /// <summary>
    /// Retrieves the value of the DBValue attribute in enumerations
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="enumEntry"></param>
    /// <returns></returns>
    public static string GetDbValue<T>(this T enumEntry) where T : struct, IConvertible
    {
        string dbValue = DBEnumExtensions.GetDBValue(enumEntry);
        return dbValue;
    }

    /// <summary>
    /// Finds the constant in the enumeration that have a DB value
    /// matching <paramref name="dbValue"/>.
    /// </summary>
    /// <param name="dbValue"></param>
    public static T ParseDbValue<T>(this string dbValue, bool ignoreCase = false) where T : struct, IConvertible
    {
        return DBEnum<T>.ParseDBValue(dbValue, ignoreCase);
    }

    /// <summary>
    /// Finds the constant in the enumeration that have a DB value
    /// matching <paramref name="dbValue"/>.
    /// </summary>
    /// <param name="dbValue"></param>
    public static TrnEnum<T> ParseDbValue<T>(this string dbValue, ITrnContext context, bool ignoreCase = false) where T : struct, IConvertible
    {
        T? parsedValue = !dbValue.IsNullOrEmpty() ? DBEnum<T>.ParseDBValue(dbValue, ignoreCase) : (T?)null;
        return parsedValue.Wrap(context);
    }

    /// <summary>
    /// Finds the constant in the enumeration that have a DB value
    /// matching <paramref name="dbValue"/>.
    /// </summary>
    /// <param name="dbValue"></param>
    public static TrnEnum<T> TryParseDbValue<T>(this string dbValue, bool ignoreCase = false) where T : struct, IConvertible
    {
        return dbValue.TryParseDbValue<T>(null, ignoreCase);
    }

    /// <summary>
    /// Finds the constant in the enumeration that have a DB value
    /// matching <paramref name="dbValue"/>.
    /// </summary>
    /// <param name="dbValue"></param>
    public static TrnEnum<T> TryParseDbValue<T>(this string dbValue, ITrnContext context, bool ignoreCase = false) where T : struct, IConvertible
    {
        if (DBEnum<T>.TryParseDBValue(dbValue, out T parsedValue, ignoreCase))
            return parsedValue.Wrap(context);
        else
            return null;
    }

    public static List<T> GetTaggedEntries<T>(this string tag) where T : struct, IConvertible
    {
        var constants = DBEnum<T>.GetDBValues(tag).Select(x => DBEnum<T>.ParseDBValue(x)).ToList();
        return constants;
    }

    public static string GetDbDescription<T>(this TrnEnum<T> enumEntry) where T : struct, IConvertible
    {
        return GetDbDescription(enumEntry?.Value);
    }

    public static string GetDbDescription<T>(this T? enumEntry) where T : struct, IConvertible
    {
        return enumEntry is not null ? GetDbDescription(enumEntry.Value) : null;
    }

    public static string GetDbDescription<T>(this T enumEntry) where T : struct, IConvertible
    {
        string dbValue = DBEnumExtensions.GetDBDescription(enumEntry);
        return dbValue;
    }

    public static T ParseDbDescription<T>(this string dbDescription) where T : struct, IConvertible
    {
        return DBEnum<T>.ParseDBDescription(dbDescription);
    }

    public static T ParseDbDescription<T>(this string dbDescription, bool ignoreCase) where T : struct, IConvertible
    {
        return DBEnum<T>.ParseDBDescription(dbDescription, ignoreCase);
    }

    public static T ParseDbDescription<T>(this string dbDescription, string tag) where T : struct, IConvertible
    {
        return DBEnum<T>.ParseDBDescription(dbDescription, tag);
    }

    public static T ParseDbDescription<T>(this string dbDescription, string tag, bool ignoreCase) where T : struct, IConvertible
    {
        return DBEnum<T>.ParseDBDescription(dbDescription, tag, ignoreCase);
    }

    public static T? TryParseDbDescription<T>(this string dbDescription) where T : struct, IConvertible
    {
        return DBEnum<T>.TryParseDBDescription(dbDescription, out T parsedValue) ? parsedValue : (T?)null;
    }

    public static T? TryParseDbDescription<T>(this string dbDescription, bool ignoreCase) where T : struct, IConvertible
    {
        return DBEnum<T>.TryParseDBDescription(dbDescription, out T parsedValue, ignoreCase) ? parsedValue : (T?)null;
    }

    public static T? TryParseDbDescription<T>(this string dbDescription, string tag) where T : struct, IConvertible
    {
        return DBEnum<T>.TryParseDBDescription(dbDescription, tag, out T parsedValue) ? parsedValue : (T?)null;
    }

    public static T? TryParseDbDescription<T>(this string dbDescription, string tag, bool ignoreCase) where T : struct, IConvertible
    {
        return DBEnum<T>.TryParseDBDescription(dbDescription, tag, out T parsedValue, ignoreCase) ? parsedValue : (T?)null;
    }

    /// <summary>
    /// Retrieves a custom attribute in enumerations
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="enumEntry"></param>
    /// <returns></returns>
    public static TAttribute GetEnumCustomAttribute<TEnum, TAttribute>(this TEnum value)
        where TEnum : struct, IConvertible
        where TAttribute : Attribute
    {
        Type enumType = typeof(TEnum);
        string constantName = Enum.GetName(enumType, value);

        TAttribute attribute = enumType.GetField(constantName).GetCustomAttribute<TAttribute>(false);
        return attribute;
    }
}