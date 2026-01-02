using System;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Terranova.CrossPlatform.Core.Abstractions;

/// <summary>
/// Json serialization with <see cref="System.Text.Json"/>
/// </summary>
public static class TrnJsonSerializationExtensions
{
    private static readonly JsonSerializerOptions DefaultDeserializerOptions = new JsonSerializerOptions().Default();
    private static readonly JsonSerializerOptions DefaultIndentedOptions = new JsonSerializerOptions().Default(true);
    private static readonly JsonSerializerOptions DefaultUnindentedOptions = new JsonSerializerOptions().Default(false);

    private static JsonSerializerOptions GetOptions(bool indented = false) => indented ? DefaultIndentedOptions : DefaultUnindentedOptions;

    private static JsonSerializerOptions GetOptions(JsonSerializerOptions options, bool indented)
    {
        return options ?? GetOptions(indented);
    }

    public static JsonSerializerOptions ForLog(this JsonSerializerOptions options)
    {
        return options.Default(true);
    }

    public static JsonSerializerOptions Default(this JsonSerializerOptions options, bool indented = false)
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        if (indented)
        {
            options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            options.WriteIndented = true;
        }

        options.Converters.Add(new JsonStringEnumConverter());
        options.Converters.Add(new TrnJsonExceptionConverter());
        return options;
    }

    public static JsonSerializerOptions WithPrivateFields(this JsonSerializerOptions options)
    {
        options.TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { AddPrivateFieldsModifier }
        };

        return options;
    }

    public static string SerializeAsJson(this object value, JsonSerializerOptions options = null, bool indented = false)
    {
        return value is not null ? JsonSerializer.Serialize(value, GetOptions(options, indented)) : null;
    }

    public static string TrySerializeAsJsonForLog(this object value)
    {
        return value.TrySerializeAsJson(GetOptions(true));
    }

    public static string TrySerializeAsJson(this object value, JsonSerializerOptions options = null, bool indented = false)
    {
        if (value is not null)
        {
            try
            {
                return JsonSerializer.Serialize(value, GetOptions(options, indented));
            }
            catch (Exception ex)
            {
                _ = ex;
                return null;
            }
        }
        else
            return null;
    }

    /// <summary>
    /// Deserializes a JSON to the specified type
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="options"></param>
    /// <returns></returns>
    public static T Deserialize<T>(this JsonNode node, JsonSerializerOptions options = null)
    {
        return JsonSerializer.Deserialize<T>(node, options ?? DefaultDeserializerOptions);
    }

    public static T DeserializeJson<T>(this string json, JsonSerializerOptions options = null)
    {
        if (!json.IsNullOrWhiteSpace())
        {
            T value = JsonSerializer.Deserialize<T>(json, options ?? DefaultDeserializerOptions);
            return value;
        }
        else
            return default;
    }

    public static T TryDeserializeJson<T>(this string json, JsonSerializerOptions options = null)
    {
        if (!json.IsNullOrWhiteSpace())
        {
            try
            {
                T value = JsonSerializer.Deserialize<T>(json, options ?? DefaultDeserializerOptions);
                return value;
            }
            catch (Exception ex)
            {
                _ = ex;
                return default;
            }
        }
        else
            return default;
    }

    private static void AddPrivateFieldsModifier(JsonTypeInfo jsonTypeInfo)
    {
        if (jsonTypeInfo.Kind != JsonTypeInfoKind.Object)
            return;

        if (!jsonTypeInfo.Type.IsDefined(typeof(TrnJsonIncludePrivateFieldsAttribute), inherit: false))
            return;

        foreach (FieldInfo field in jsonTypeInfo.Type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
        {
            JsonPropertyInfo jsonPropertyInfo = jsonTypeInfo.CreateJsonPropertyInfo(field.FieldType, field.Name);
            jsonPropertyInfo.Get = field.GetValue;
            jsonPropertyInfo.Set = field.SetValue;

            jsonTypeInfo.Properties.Add(jsonPropertyInfo);
        }
    }
}