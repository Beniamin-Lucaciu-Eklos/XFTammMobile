using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace TammMobile.Common.Extensions
{
    public static class XmlExtensions
    {
        public static string AddNamespacePrefixIfNeeded(this string xPath, string namespacePrefix)
        {
            string namespaced;

            if (!namespacePrefix.IsNullOrWhiteSpace())
            {
                string[] nodes = xPath.Split(new string[] { "/" }, StringSplitOptions.RemoveEmptyEntries);

                if (nodes[0].IndexOf(":") == -1)
                    namespaced = "//" + namespacePrefix + ":" + nodes[0];
                else
                    namespaced = nodes[0];

                for (int i = 1; i < nodes.Length; i++)
                {
                    if (nodes[i].IndexOf(":") == -1)
                        namespaced += "/" + namespacePrefix + ":" + nodes[i];
                    else
                        namespaced += "/" + nodes[i];
                }
            }
            else
                namespaced = xPath;

            return namespaced;
        }

        public static bool Exists(this XmlNode nodeParent, string xpath, XmlNamespaceManager nsmgr)
        {
            XmlNode node = nodeParent.With(x => x.SelectSingleNode(xpath, nsmgr));
            return node != null;
        }

        public static string GetChildNodeTextOrNull(this XmlNode nodeParent, string xpath, XmlNamespaceManager nsmgr)
        {
            XmlNode node = nodeParent.With(x => x.SelectSingleNode(xpath, nsmgr));
            return node != null ? node.InnerText : null;
        }

        public static string GetNodeAttributeTextOrNull(this XmlNode xmlNode, string attributeName)
        {
            bool hasAttributeValue = xmlNode.With(x => x.Attributes).With(x => x[attributeName]) != null;
            return hasAttributeValue ? xmlNode.Attributes[attributeName].InnerText : null;
        }

        public static bool? IsChildNodeValueAnActiveFlag(this XmlNode nodeParent, string xpath, XmlNamespaceManager nsmgr)
        {
            string nodeText = nodeParent.GetChildNodeTextOrNull(xpath, nsmgr);
            return IsActiveFlag(nodeText);
        }

        public static bool? IsActiveFlag(this string nodeText)
        {
            return !nodeText.IsNullOrEmpty() ? nodeText == "1" : (bool?)null;
        }

        public static Exception ValidateXml(this string xmlFilePath, params string[] xsdFilePath)
        {
            Exception exValidation = null;

            var xmlSettings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema
            };

            try
            {
                xmlSettings.ValidationEventHandler += (s, e) =>
                {
                    switch (e.Severity)
                    {
                        case XmlSeverityType.Error:
                            throw e.Exception;
                    }
                };

                XmlSchema xmlSchema;

                foreach (var xsd in xsdFilePath)
                {
                    xmlSchema = LoadXmlSchema(xsd);
                    xmlSettings.Schemas.Add(xmlSchema);
                }

                var xmlFile = XmlReader.Create(xmlFilePath, xmlSettings);

                while (xmlFile.Read()) { }
            }
            catch (Exception ex)
            {
                exValidation = ex;
            }

            return exValidation;
        }

        private static XmlSchema LoadXmlSchema(this string xsdFilePath)
        {
            XmlSchema xmlSchema = null;
            using (var fs = File.OpenRead(xsdFilePath))
            {
                xmlSchema = XmlSchema.Read(fs, (s, e) =>
                {
                    switch (e.Severity)
                    {
                        case XmlSeverityType.Error:
                            xmlSchema = null;
                            break;

                        default:
                            break;
                    }
                });
            };

            return xmlSchema;
        }
    }
}
