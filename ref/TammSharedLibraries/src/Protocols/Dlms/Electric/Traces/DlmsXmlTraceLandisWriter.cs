using System.Collections.Generic;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Protocols.Abstractions.Dlms.Electric;

namespace Terranova.Tamm.Protocols.Dlms.Electric.Traces
{
    public class DlmsXmlTraceLandisWriter : DlmsXmlEnergyCounterWriter<DlmsEnergyCountersItemData>
    {
        public DlmsXmlTraceLandisWriter(StringBuilder output, XmlWriterSettings settings, int elementsCount)
            : base(output, settings, elementsCount)
        {
        }

        protected override void WriteBuiltData(IReadOnlyList<DlmsEnergyCountersItemData> items)
        {
            Writer.WriteStartElement(ArrayNodeName);
            WriteQtyAttribute(items.Count);

            items.Each(x =>
            {
                Writer.WriteStartElement(StructureNodeName);
                WriteQtyAttribute(8);

                WriteNode(OctetStringNodeName, DlmsHelper.DateTimeToCosemString(x.Timestamp));
                WriteNode(DoubleLongUnsignedNodeName, x.Validity.ToString(DoubleLongUnsignedHexFormat));
                WriteNode(DoubleLongNodeName, x.ActiveEnergyImport.ToString(DoubleLongHexFormat));
                WriteNode(DoubleLongNodeName, x.ReactiveEnergyQI.ToString(DoubleLongHexFormat));
                WriteNode(DoubleLongNodeName, x.ReactiveEnergyQIV.ToString(DoubleLongHexFormat));
                WriteNode(DoubleLongNodeName, x.ActiveEnergyExport.ToString(DoubleLongHexFormat));
                WriteNode(DoubleLongNodeName, x.ReactiveEnergyQII.ToString(DoubleLongHexFormat));
                WriteNode(DoubleLongNodeName, x.ReactiveEnergyQIII.ToString(DoubleLongHexFormat));

                Writer.WriteEndElement();
            });

            Writer.WriteEndElement();
        }
    }
}
