using System;
using System.Text;
using System.Xml;

namespace Terranova.Tamm.Protocols.Dlms
{
    public abstract class DlmsXmlWriter : IDisposable
    {
        protected const string RootNodeName = "ReadResponse";
        protected const string DataNodeName = "Data";
        protected const string ArrayNodeName = "Array";
        protected const string StructureNodeName = "Structure";

        protected const string QtyAttributeName = "Qty";
        protected const string QtyAttributeFormat = "X4";

        protected const long Zero = 0;

        protected const string OctetStringNodeName = "OctetString";

        protected const string DoubleLongNodeName = "DoubleLong";
        protected const string DoubleLongHexFormat = "X8";
        protected const string DoubleLongUnsignedNodeName = "DoubleLongUnsigned";
        protected const string DoubleLongUnsignedHexFormat = "X8";

        protected const string LongNodeName = "Long";
        protected const string LongHexFormat = "X4";

        protected const string LongUnsignedNodeName = "LongUnsigned";
        protected const string LongUnsignedHexFormat = "X4";

        protected const string Long64NodeName = "Long64";
        protected const string Long64HexFormat = "X16";

        protected const string UnsignedNodeName = "Unsigned";
        protected const string UnsignedHexFormat = "X2";

        private readonly StringBuilder _output;

        protected DlmsXmlWriter(StringBuilder output, XmlWriterSettings settings, int elementsCount)
        {
            _output = output;
            ElementsCount = elementsCount;
            Initialize(settings);
        }

        protected void Initialize(XmlWriterSettings settings)
        {
            Settings = settings;

            Writer = XmlWriter.Create(_output, settings);

            Writer.WriteStartDocument();

            WriteStartRootElement(ElementsCount);
        }

        protected void WriteStartRootElement(int elementsCount)
        {
            Writer.WriteStartElement(RootNodeName);
            WriteQtyAttribute(elementsCount);
            Writer.WriteStartElement(DataNodeName);
        }

        protected void WriteQtyAttribute(int qty) => Writer.WriteAttributeString(QtyAttributeName, FormatQty(qty));

        protected void WriteNode(string name, string value)
        {
            Writer.WriteStartElement(name);
            Writer.WriteAttributeString("Value", value);
            Writer.WriteEndElement();
        }

        private static string FormatQty(int qty) => qty.ToString(QtyAttributeFormat);

        protected int ElementsCount { get; }

        protected XmlWriter Writer { get; private set; }

        public XmlWriterSettings Settings { get; private set; }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    if (Writer is not null)
                    {
                        Writer.WriteEndDocument();
                        Writer.Dispose();
                        Writer = null;
                    }
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}