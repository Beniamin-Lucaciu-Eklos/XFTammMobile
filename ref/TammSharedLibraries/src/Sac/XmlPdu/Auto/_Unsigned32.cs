//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_Simple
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
    class _Unsigned32 : CosemPduBase
    {

        public uint Value { get; set; }

        public _Unsigned32(int xmlId, XMLParser parser)
        {
            byte[] s;
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            s = Misc.hexStrToByteArray(parser.xmlGetAttributeValue(XMLParser.XMLValue));
            if (s.Length != 4)
                throw new XmlPduException("Illegal data size, expected " +
                    4.ToString() + " ,found " + s.Length.ToString());
            ValueBox valueBox = new ValueBox(4, 2);
            valueBox.setValue(s);
            Value = valueBox.asuint();
            parser.next();
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            ValueBox valueBox = new ValueBox(4, 2);
            valueBox.setValue(Value);
            valueBox.toPdu(pdu);
        }

        public _Unsigned32(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            ValueBox valueBox = new ValueBox(4, 2);
            valueBox.fromPdu(pdu);
            Value = valueBox.asuint();
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            ValueBox valueBox = new ValueBox(4, 2);
            valueBox.setValue(Value);
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, valueBox.toHexStr(), 1);
        }

    }
}