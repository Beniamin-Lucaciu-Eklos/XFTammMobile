using Newtonsoft.Json;
using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    /// <summary>
    /// Json serialization with <see cref="Newtonsoft.Json"/>
    /// </summary>
    public static class TrnNewtonsoftJsonSerializationExtensions
    {
        public static string SerializeAsJson(this object value, ITrnContext context)
        {
            return SerializeAsJson(value, context.Data.Options.Dto.Json);
        }

        public static string SerializeAsJson(this object value, TrnJsonSettings settings)
        {
            return value is not null ? JsonConvert.SerializeObject(value, settings) : null;
        }

        public static string TrySerializeAsJson(this object value, ITrnContext context)
        {
            return TrySerializeAsJson(value, context.Data.Options.Dto.Json, context.Logger);
        }

        public static string TrySerializeAsJson(this object value, TrnJsonSettings settings, ITrnLogger logger = null)
        {
            if (value is not null)
            {
                try
                {
                    return JsonConvert.SerializeObject(value, settings);
                }
                catch (Exception ex)
                {
                    logger?.WriteError(ex);
                    return null;
                }
            }
            else
                return null;
        }

        public static T DeserializeJson<T>(this string json, ITrnContext context)
        {
            return DeserializeJson<T>(json, context.Data.Options.Dto.Json);
        }

        public static T DeserializeJson<T>(this string json, TrnJsonSettings settings)
        {
            if (!json.IsNullOrWhiteSpace())
            {
                T value = JsonConvert.DeserializeObject<T>(json, settings);
                return value;
            }
            else
                return default;
        }

        public static T TryDeserializeJson<T>(this string json, ITrnContext context)
        {
            return TryDeserializeJson<T>(json, context.Data.Options.Dto.Json, context.Logger);
        }

        public static T TryDeserializeJson<T>(this string json, TrnJsonSettings settings, ITrnLogger logger = null)
        {
            if (!json.IsNullOrWhiteSpace())
            {
                try
                {
                    T value = JsonConvert.DeserializeObject<T>(json, settings);
                    return value;
                }
                catch (Exception ex)
                {
                    logger?.WriteError(ex);
                    return default;
                }
            }
            else
                return default;
        }

        public static T DeserializeJsonAnonymousType<T>(this string json, T anonymousTypeObject, ITrnContext context)
        {
            return DeserializeJsonAnonymousType(json, anonymousTypeObject, context.Data.Options.Dto.Json);
        }

        public static T DeserializeJsonAnonymousType<T>(this string json, T anonymousTypeObject, TrnJsonSettings settings)
        {
            if (!json.IsNullOrWhiteSpace())
            {
                T value = JsonConvert.DeserializeAnonymousType(json, anonymousTypeObject, settings);
                return value;
            }
            else
                return default;
        }

        public static T TryDeserializeJsonAnonymousType<T>(this string json, T anonymousTypeObject, ITrnContext context)
        {
            return TryDeserializeJsonAnonymousType(json, anonymousTypeObject, context.Data.Options.Dto.Json, context.Logger);
        }

        public static T TryDeserializeJsonAnonymousType<T>(this string json, T anonymousTypeObject, TrnJsonSettings settings, ITrnLogger logger = null)
        {
            if (!json.IsNullOrWhiteSpace())
            {
                try
                {
                    T value = JsonConvert.DeserializeAnonymousType(json, anonymousTypeObject, settings);
                    return value;
                }
                catch (Exception ex)
                {
                    logger?.WriteError(ex);
                    return default;
                }
            }
            else
                return default;
        }

        public static object TryDeserializeJson(this string json, Type type, TrnJsonSettings settings, ITrnLogger logger = null)
        {
            if (!json.IsNullOrWhiteSpace())
            {
                try
                {
                    object value = JsonConvert.DeserializeObject(json, type, settings);
                    return value;
                }
                catch (Exception ex)
                {
                    logger?.WriteError(ex);
                    return default;
                }
            }
            else
                return default;
        }


        public static object TryDeserializeJson(this string json, Type type, ITrnLogger logger)
        {
            if (!json.IsNullOrWhiteSpace())
            {
                try
                {
                    object value = JsonConvert.DeserializeObject(json, type);
                    return value;
                }
                catch (Exception ex)
                {
                    logger?.WriteError(ex);
                    return default;
                }
            }
            else
                return default;
        }
    }
}