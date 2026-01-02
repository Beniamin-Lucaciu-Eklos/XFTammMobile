using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public static class TrnXmlSerializationExtensions
    {
        public static string SerializeAsXml(this object obj, Encoding encoding)
        {
            string xml;

            try
            {
                var xmlWriter = new TrnStringWriter(encoding);
                var xmlSerializer = new XmlSerializer(obj.GetType());
                xmlSerializer.Serialize(xmlWriter, obj);
                xml = xmlWriter.ToString();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                xml = string.Empty;
            }

            return xml;
        }

        public static T DeserializeXml<T>(this string xml)
        {
            using (TextReader reader = new StringReader(xml))
            {
                var serializer = new XmlSerializer(typeof(T));
                T value = (T)serializer.Deserialize(reader);
                return value;
            }
        }
    }
}