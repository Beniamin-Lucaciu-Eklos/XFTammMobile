using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public class TrnJsonExceptionConverter : JsonConverter<Exception>
    {
        public override Exception Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }

        public override void Write(Utf8JsonWriter writer, Exception value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("Message", value.Message);
            writer.WriteString("Stacktrace", value.StackTrace);
            writer.WriteEndObject();
        }
    }
}
