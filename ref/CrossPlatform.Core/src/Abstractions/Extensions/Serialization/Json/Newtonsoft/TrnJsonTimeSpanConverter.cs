using Newtonsoft.Json;
using System;
using System.Globalization;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public class TrnJsonTimeSpanConverter : JsonConverter
    {
        public const string DefaultNewtonsoftTimeSpanFormatString = @"hh\:mm\:ss\.FFFFFFF";

        public TrnJsonTimeSpanConverter()
        {
            TimeSpanFormatString = DefaultNewtonsoftTimeSpanFormatString;
        }

        public string TimeSpanFormatString { get; set; }

        public override bool CanConvert(Type objectType)
        {
            Type type = objectType.IsNullableType() ? Nullable.GetUnderlyingType(objectType) : objectType;
            return type == typeof(TimeSpan);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is not null)
            {
                if (value is not TimeSpan valueAsTimespan)
                {
                    throw new JsonSerializationException("TimeSpan expected");
                }

                var valueAsString = valueAsTimespan.ToString(TimeSpanFormatString, CultureInfo.InvariantCulture);

                writer.WriteValue(valueAsString);
            }
            else
            {
                writer.WriteNull();
            }
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            bool isNullable = objectType.IsNullableType();

            if (reader.TokenType == JsonToken.Null)
            {
                if (!isNullable)
                {
                    throw new JsonSerializationException($"Cannot convert null value to {objectType.Name}");
                }

                return null;
            }

            if (reader.TokenType == JsonToken.String)
            {
                var timeSpanAsString = reader.Value.ToString();

                TimeSpan timeSpan = TimeSpan.Parse(timeSpanAsString, CultureInfo.InvariantCulture);

                return timeSpan;
            }

            throw new JsonSerializationException($"Unexpected token {reader.TokenType} when parsing TimeSpan");
        }
    }
}