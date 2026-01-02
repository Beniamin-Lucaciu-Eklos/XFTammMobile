using System.IO;
using System.Runtime.Serialization.Json;

namespace PersistentStore.FileStore
{
    public class StreamSerializationJSon : StreamSerialization
    {
        protected override bool SpecificDeSerialization<T>(Stream reader, out T obj)
        {
            DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(T));
            obj = (T)ser.ReadObject(reader);
            return true;
        }

        protected override bool SpecificSerialization<T>(Stream writer, T obj)
        {
            DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(T));
            ser.WriteObject(writer, obj);
            return true;
        }
    }
}