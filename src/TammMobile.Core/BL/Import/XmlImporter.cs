using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.BL.Import
{
    public abstract class XmlImporter
    {
        public const string NamespaceConfiguration = "urn:terranovasoftware.eu:retiammm:configuration";
        public const string NamespaceBusinessTypes = "urn:terranovasoftware.eu:retiammm:businessTypes";
        public const string NamespaceOdl = "urn:terranovasoftware.eu:retiammm:odl";

        public XmlImporter(string xmlPathFileName, string xsdsPath, bool withVersion)
        {
            XmlPathFileName = xmlPathFileName;
            XsdsPath = xsdsPath;

            Document = new XmlDocument();
            Document.Load(xmlPathFileName);

            SetupNamespacesStuff();

            if (withVersion)
                Version = GetRETIAMMVersion(xmlPathFileName);

            _errors = new List<string>();
        }

        protected string XsdsPath { get; private set; }

        protected string XmlPathFileName { get; private set; }

        protected XmlDocument Document { get; private set; }

        public XmlNamespaceManager NamespaceManager { get; private set; }

        protected string DefaultNamespacePrefix { get; private set; }

        protected abstract string NamespaceUri { get; }

        public abstract void DoIt();

        public string Version { get; private set; }

        private List<string> _errors;
        public IEnumerable<string> Errors { get { return _errors; } }

        private void SetupNamespacesStuff()
        {
            NamespaceManager = new XmlNamespaceManager(Document.NameTable);

            if (!NamespaceUri.IsNullOrWhiteSpace())
            {
                DefaultNamespacePrefix = "retiammns";
                NamespaceManager.AddNamespace(DefaultNamespacePrefix, NamespaceUri);
            }
            else
                DefaultNamespacePrefix = string.Empty;
        }

        protected string AddDefaultNamespacePrefixIfNeeded(string xpath)
        {
            return xpath.AddNamespacePrefixIfNeeded(DefaultNamespacePrefix);
        }

        protected bool ExistsNode(XmlNode nodeParent, string xpath)
        {
            return nodeParent.Exists(AddDefaultNamespacePrefixIfNeeded(xpath), NamespaceManager);
        }

        protected XmlNode SelectSingleNode(string xpath)
        {
            return Document.SelectSingleNode(AddDefaultNamespacePrefixIfNeeded(xpath), NamespaceManager);
        }

        protected XmlNode SelectSingleNode(XmlNode nodeParent, string xpath)
        {
            return nodeParent.SelectSingleNode(AddDefaultNamespacePrefixIfNeeded(xpath), NamespaceManager);
        }

        protected XmlNodeList SelectNodes(XmlNode nodeParent, string xpath)
        {
            return nodeParent.SelectNodes(AddDefaultNamespacePrefixIfNeeded(xpath), NamespaceManager);
        }

        protected string GetChildNodeTextOrNull(XmlNode nodeParent, string xpath)
        {
            return nodeParent.GetChildNodeTextOrNull(AddDefaultNamespacePrefixIfNeeded(xpath), NamespaceManager);
        }

        protected string GetNodeAttributeTextOrNull(XmlNode xmlNode, string attributeName)
        {
            return xmlNode.GetNodeAttributeTextOrNull(attributeName);
        }

        protected bool? IsChildNodeValueAnActiveFlag(XmlNode nodeParent, string xpath)
        {
            return nodeParent.IsChildNodeValueAnActiveFlag(AddDefaultNamespacePrefixIfNeeded(xpath), NamespaceManager);
        }

        protected bool? IsValueAnActiveFlag(string nodeText)
        {
            return nodeText.IsActiveFlag();
        }

        protected void TouchValueInfoItemAsActiveFlag(XmlNode nodeParent, string xPath, IValueInfo vi, Func<string, object> parseXmlValue)
        {
            string textValue = GetChildNodeTextOrNull(nodeParent, xPath);

            if (!textValue.IsNullOrWhiteSpace())
                vi.Value = parseXmlValue(textValue);
            else
                vi.Invalidate();
        }

        protected void TouchValueInfoItem(XmlNode nodeParent, string xPath, IValueInfo vi, Func<string, object> parseXmlValue)
        {
            string textValue = GetChildNodeTextOrNull(nodeParent, xPath);

            if (textValue == string.Empty)
            {
                vi.Value = null;
            }
            else if (textValue is not null)
            {
                vi.Value = parseXmlValue(textValue);
            }
            else
                vi.Invalidate();
        }

        public static string GetRETIAMMVersion(string xmlPathFileName)
        {
            string xmlContent = File.ReadAllText(xmlPathFileName, Encoding.UTF8);
            string filter = @"xmlns(=\w+)?=""([^""]+)""";

            xmlContent = Regex.Replace(xmlContent, filter, string.Empty);

            XmlDocument document = new XmlDocument();
            document.LoadXml(xmlContent);

            string xPath = "retiamm/version";
            string version = document.SelectSingleNode(xPath).InnerText;

            return version;
        }

        protected virtual void AddError(string errorMessage)
        {
            _errors.Add(errorMessage);
        }
    }
}
