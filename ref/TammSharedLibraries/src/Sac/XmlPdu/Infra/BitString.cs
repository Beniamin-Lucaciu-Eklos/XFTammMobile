//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

using System;
using System.Collections.Generic;
using System.Text;

namespace ICube.XmlPdu.Infra
{
#if(ALLPUBLIC)
    public
#else
    internal
#endif
    class BITSTRING : CosemPduBase
    {

        public int bitQty;
        public byte[] xValue;

        public BITSTRING(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            StringBuilder s = parser.xmlGetAttributeValue(XMLParser.XMLValue);
            bitQty = s.Length;
            xValue = Misc.binHexStrToAXDRBitString(s);
            parser.next();

        }

        public override void ToPdu(PduOutputStream pdu)
        {
            Misc.encodeVarLengthUnsignedInteger(pdu, bitQty);
            for (int i = 0; i < xValue.Length; i++)
                pdu.WriteByte(xValue[i]);
        }

        public BITSTRING(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            bitQty = Misc.decodeVarLength(pdu);
            int n = (bitQty + 7) / 8;
            xValue = new byte[n];
            for (int i = 0; i < n; i++)
                xValue[i] = (byte)pdu.Read();
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, Misc
                    .AXDRBitStringToBinHexStr(xValue, bitQty), 1);
        }


    }
}
