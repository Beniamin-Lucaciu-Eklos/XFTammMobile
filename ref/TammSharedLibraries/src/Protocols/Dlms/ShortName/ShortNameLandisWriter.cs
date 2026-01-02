using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Protocols.Abstractions.Dlms.ShortName;

namespace Terranova.Tamm.Protocols.Dlms.ShortName
{
    public class ShortNameLandisWriter : DlmsXmlWriter
    {
        private readonly DlmsShortNameBuilder<DlmsShortNameItemData> _builder;

        public ShortNameLandisWriter(StringBuilder output, XmlWriterSettings settings, int elementsCount)
            : base(output, settings, elementsCount)
        {
            _builder = new DlmsShortNameBuilder<DlmsShortNameItemData>();
        }

        public ShortNameLandisWriter Write(Action<DlmsShortNameItemData> item)
        {
            _builder.Add(item);
            return this;
        }

        protected void WriteBuiltData(IReadOnlyList<DlmsShortNameItemData> items)
        {
            Writer.WriteStartElement(ArrayNodeName);
            WriteQtyAttribute(items.Count);

            items.Each(x =>
            {
                Writer.WriteStartElement(StructureNodeName);
                WriteQtyAttribute(4);

                WriteNode(LongNodeName, x.First.ToString(LongHexFormat));
                WriteNode(LongUnsignedNodeName, x.Second.ToString(LongUnsignedHexFormat));
                WriteNode(UnsignedNodeName, x.Third.ToString(UnsignedHexFormat));
                WriteNode(OctetStringNodeName, x.Fourth.ToHexString());

                Writer.WriteEndElement();
            });

            Writer.WriteEndElement();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    if (Writer is not null)
                    {
                        WriteBuiltData(_builder.Build());
                        Writer.WriteEndElement();
                        Writer.WriteEndElement();
                    }

                    base.Dispose(disposing);
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}
