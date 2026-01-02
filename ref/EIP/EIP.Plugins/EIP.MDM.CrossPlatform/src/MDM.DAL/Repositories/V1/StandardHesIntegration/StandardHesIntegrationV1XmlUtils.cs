using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static class StandardHesIntegrationV1XmlUtils
    {
        public static StandardHesIntegrationQueueXmlInfo ValidateReceivedXml(string xmlMessage)
        {
            try
            {
                var queue = new StandardHesIntegrationQueueRecognizer(xmlMessage).ReceivingQueue;

                if (queue.Kind == StandardHesIntegrationQueueKind.Unknown)
                    throw new Exception($"Cannot validate XML message: no queue found{Environment.NewLine}{xmlMessage}");

                ValidateXml(queue.XsdFile, xmlMessage);

                return queue;
            }
            catch (XmlSchemaValidationException ex)
            {
                _ = ex;
                throw;
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public static StandardHesIntegrationQueueXmlInfo ValidateXmlToBeSent(string xmlMessage)
        {
            try
            {
                var queue = new StandardHesIntegrationQueueRecognizer(xmlMessage).SendingQueue;

                if (queue.Kind == StandardHesIntegrationQueueKind.Unknown)
                    throw new Exception($"Cannot validate XML message: no queue found{Environment.NewLine}{xmlMessage}");

                ValidateXml(queue.XsdFile, xmlMessage);

                return queue;
            }
            catch (XmlSchemaValidationException ex)
            {
                _ = ex;
                throw;
            }
            catch (Exception ex)
            {
                _ = ex;

                throw;
            }
        }

        public static void ValidateXml(string xsdFile, string xmlMessage)
        {
            var assembly = Assembly.GetExecutingAssembly();
            string resourceName = assembly.GetManifestResourceNames().Single(str => str.EndsWith(xsdFile));

            XmlReaderSettings settings = new XmlReaderSettings();
            using (Stream schemaStream = assembly.GetManifestResourceStream(resourceName))
            {
                using (XmlReader schemaReader = XmlReader.Create(schemaStream))
                {
                    settings.Schemas.Add(null, schemaReader);
                }
            }

            var opts = LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo;
            XDocument document = XDocument.Parse(xmlMessage, opts);

            ValidationEventHandler eventHandler = new ValidationEventHandler(ValidationCallBack);
            document.Validate(settings.Schemas, eventHandler);
        }

        public static void ValidationCallBack(object sender, ValidationEventArgs e)
        {
            XmlSeverityType type = XmlSeverityType.Warning;
            if (Enum.TryParse<XmlSeverityType>("Error", out type))
            {
                if (type == XmlSeverityType.Error)
                    throw new XmlSchemaValidationException(e.Message);
            }
        }
    }
}

