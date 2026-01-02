using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace PersistentStore.FileStore
{
    public class StreamSerializationXML : StreamSerialization
    {
        protected override bool SpecificDeSerialization<T>(Stream reader, out T obj)
        {
            //Nella catodica si possono avere dei log estesi continui che prendono un campione al secondo per 3 giorni.
            //Ogni campione è salvato su un minifloat su due bytes.
            //Qui dimensiono la massima lunghezza di un array di bytes per una campagna di cinque giorni.
            //3600 secondi * 24 ore * 5 giorni * 2 bytes = 864000 bytes.
            XmlDictionaryReaderQuotas xmlQuotas = new XmlDictionaryReaderQuotas();
            xmlQuotas.MaxArrayLength = 864000;
            XmlDictionaryReader Xread = XmlDictionaryReader.CreateTextReader(reader, xmlQuotas);
            DataContractSerializer DcSer = new DataContractSerializer(typeof(T));

            // Deserialize the data and read it from the instance.
            obj = (T)DcSer.ReadObject(Xread, true);
            return true;
        }

        protected override bool SpecificSerialization<T>(Stream writer, T obj)
        {
            DataContractSerializer ser = new DataContractSerializer(typeof(T));
            ser.WriteObject(writer, obj);
            return true;
        }
    }
}
