using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public class TrnNullOrEmptyExcludedResolver : DefaultContractResolver
    {
        private static readonly Lazy<TrnNullOrEmptyExcludedResolver> _instance = new Lazy<TrnNullOrEmptyExcludedResolver>(() => new TrnNullOrEmptyExcludedResolver());

        public static TrnNullOrEmptyExcludedResolver Instance => _instance.Value;

        protected TrnNullOrEmptyExcludedResolver()
        {
        }

        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            JsonProperty property = base.CreateProperty(member, memberSerialization);

            if (property.PropertyType == typeof(string))
            {
                property.ShouldSerialize = instance =>
                {
                    string rawValue = property.ValueProvider.GetValue(instance) as string;
                    return !rawValue.IsNullOrWhiteSpace();
                };
            }
            else if (typeof(System.Collections.IEnumerable).IsAssignableFrom(property.PropertyType))
            {
                property.ShouldSerialize = instance =>
                {
                    var rawValue = property.ValueProvider.GetValue(instance) as System.Collections.IEnumerable;
                    return rawValue?.Count() > 0;
                };
            }
            else if (property.PropertyType.IsGenericType && property.PropertyType.GetGenericTypeDefinition() == typeof(TrnEnum<>))
            {
                property.ShouldSerialize = instance =>
                {
                    var rawValue = property.ValueProvider.GetValue(instance);

                    if (rawValue is not null)
                    {
                        var enumValue = property.PropertyType.GetProperty(nameof(TrnEnum<int>.Value)).GetValue(rawValue);

                        if (!enumValue.IsNullOrWhiteSpace())
                            return true;

                        var enumDescription = property.PropertyType.GetProperty(nameof(TrnEnum<int>.Description)).GetValue(rawValue);

                        return !enumDescription.IsNullOrWhiteSpace();
                    }
                    else
                        return false;
                };
            }

            return property;
        }
    }
}