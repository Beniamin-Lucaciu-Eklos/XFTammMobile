using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Protocols.Abstractions.Dlms.Electric;

namespace Terranova.Tamm.Protocols.Dlms.Electric.Billing
{
    public class DlmsXmlMonthlyBillingLandisWriter : DlmsXmlEnergyCounterWriter<DlmsEnergyCountersItemData>
    {
        public DlmsXmlMonthlyBillingLandisWriter(StringBuilder output, XmlWriterSettings settings, int elementsCount)
            : base(output, settings, elementsCount)
        {
        }

        protected override void WriteBuiltData(IReadOnlyList<DlmsEnergyCountersItemData> items)
        {
            Writer.WriteStartElement(ArrayNodeName);
            WriteQtyAttribute(1);

            items.Each(item =>
            {
                Writer.WriteStartElement(StructureNodeName);
                WriteQtyAttribute(ElementsCount);

                switch (ElementsCount)
                {
                    case 18:
                        WriteBuiltDataShortTemplate(item);
                        break;
                    case 48:
                        WriteBuiltDataDefaultTemplate(item);
                        break;
                    case 80:
                        WriteBuiltDataLongV1Template(item);
                        break;
                    case 72:
                        WriteBuiltDataLongV2Template(item);
                        break;
                    default:
                        throw new TrnNotSupportedException($"Unsupported profile with length {item}");
                }

                Writer.WriteEndElement();
            });

            Writer.WriteEndElement();
        }

        private void WriteBuiltDataDefaultTemplate(DlmsEnergyCountersItemData item)
        {
            WriteNode(OctetStringNodeName, DlmsHelper.DateTimeToCosemString(item.Timestamp));
            WriteNode(DoubleLongUnsignedNodeName, item.Validity.ToString(DoubleLongUnsignedHexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(Long64NodeName, item.ActiveEnergyImport.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQI.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQIV.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ActiveEnergyExport.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQII.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQIII.ToString(Long64HexFormat));
        }

        private void WriteBuiltDataLongV1Template(DlmsEnergyCountersItemData item)
        {
            WriteNode(OctetStringNodeName, DlmsHelper.DateTimeToCosemString(item.Timestamp));
            WriteNode(DoubleLongUnsignedNodeName, item.Validity.ToString(DoubleLongUnsignedHexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(Long64NodeName, item.ActiveEnergyImport.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQI.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQIV.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ActiveEnergyExport.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQII.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQIII.ToString(Long64HexFormat));
        }

        private void WriteBuiltDataLongV2Template(DlmsEnergyCountersItemData item)
        {
            WriteNode(OctetStringNodeName, DlmsHelper.DateTimeToCosemString(item.Timestamp));
            WriteNode(DoubleLongUnsignedNodeName, item.Validity.ToString(DoubleLongUnsignedHexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(Long64NodeName, item.ActiveEnergyImport.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQI.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQIV.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ActiveEnergyExport.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQII.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQIII.ToString(Long64HexFormat));
        }

        private void WriteBuiltDataShortTemplate(DlmsEnergyCountersItemData item)
        {
            WriteNode(OctetStringNodeName, DlmsHelper.DateTimeToCosemString(item.Timestamp));
            WriteNode(DoubleLongUnsignedNodeName, item.Validity.ToString(DoubleLongUnsignedHexFormat));

            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, Zero.ToString(Long64HexFormat));

            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);
            WriteNode(DoubleLongNodeName, Zero.ToString(DoubleLongHexFormat));
            WriteNode(OctetStringNodeName, string.Empty);

            WriteNode(Long64NodeName, item.ActiveEnergyImport.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQI.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQIV.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ActiveEnergyExport.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQII.ToString(Long64HexFormat));
            WriteNode(Long64NodeName, item.ReactiveEnergyQIII.ToString(Long64HexFormat));
        }
    }
}
