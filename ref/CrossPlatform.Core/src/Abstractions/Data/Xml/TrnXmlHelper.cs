using System;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public static class TrnXmlHelper
    {
        public static void ValidateXml(string xml, Assembly xsdAssembly, string xsdResourceName)
        {
            XmlSchemaSet schemas = new XmlSchemaSet();

            using (Stream streamSchema = xsdAssembly.GetManifestResourceStream(xsdResourceName))
            {
                using (XmlReader schemaReader = XmlReader.Create(streamSchema))
                {
                    schemas.Add(null, schemaReader);
                }
            }

            ValidateXml(xml, schemas);
        }

        public static void ValidateXml(string xml, XmlSchemaSet schemas)
        {
            XDocument document = XDocument.Parse(xml);

            ValidationEventHandler eventHandler = new ValidationEventHandler(ValidationCallBack);
            document.Validate(schemas, eventHandler);
        }

        private static void ValidationCallBack(object sender, ValidationEventArgs e)
        {
            XmlSeverityType type = XmlSeverityType.Warning;
            if (Enum.TryParse("Error", out type))
            {
                if (type == XmlSeverityType.Error)
                    throw new XmlSchemaValidationException(e.Message);
            }
        }
    }
}