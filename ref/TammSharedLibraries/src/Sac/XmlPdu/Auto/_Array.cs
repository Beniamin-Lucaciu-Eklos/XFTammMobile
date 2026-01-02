//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_SequenceOf
using System;
using System.Collections.Generic;
using System.Text;

namespace ICube.XmlPdu.Auto
{
    using ICube.XmlPdu.Infra;

#if(ALLPUBLIC)
    public
#else
    internal
#endif
    class _Array : SequenceOf
    {

        public _Array(int xmlId, XMLParser parser)
        {
            int expectedQty, actualQty;
            int elemXmlId;
            this.xmlId = xmlId;

            //if (1 == 1)
            //{
                elemXmlId = XMLParser.XMLIgnore;
            //}
            //else
            //{
            //    elemXmlId = XMLParser.XML_Data;
            //}

            parser.XMLAssertStartTag(xmlId);
            expectedQty = parser.xmlGetAttributeIntValue(XMLParser.XMLQty);
            elements = new CosemPduBase[expectedQty];
            actualQty = 0;
            parser.next(); // Skip start tag

            while ((parser.token == XMLParser.xtStartTag) && (actualQty < elements.Length))
            {
                elements[actualQty++] = new _Data(elemXmlId, parser);
            }
            parser.xmlAssertStopTagAndNext(xmlId);
            this.SetTrialLimits();
        }

        public _Array(int xmlId, PduInputStream pdu)
        {
            FromPdu(xmlId, pdu, pdu);
        }

        public _Array(int xmlId, PduInputStream pduType, PduInputStream pduValue)
        {
            FromPdu(xmlId, pduType, pduValue);
        }

        protected void FromPdu(int xmlId, PduInputStream pduType, PduInputStream pduValue)
        {
            int elemQty;
            this.xmlId = xmlId;
            elemQty = Misc.decodeVarLength(pduType);
            elements = new CosemPduBase[elemQty];

            for (int i = 0; i < elemQty; i++)
                elements[i] = new _Data(XMLParser.XML_Data, pduType, pduValue);

            this.SetTrialLimits();
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            SaveToXml(xml, 1);
        }

        public override void ToPdu(PduOutputStream pduTag, PduOutputStream pduValue)
        {
            if (pduValue == null)   //Compact array tag description
            {
                //Misc.encodeFixLengthUnsignedInteger(pduTag, 2, elements.Length);
                pduTag.WriteByte((byte)(elements.Length >> 8));
                pduTag.WriteByte((byte)(elements.Length));
                elements[0].ToPdu(pduTag, pduValue);
            }
            else
                base.ToPdu(pduTag, pduValue);
        }


    }

}