//**********************************************************************
//  DLMS/COSEM components
//
//  Terranova Software
//          Simone Renzetti
//
// 10/11/2014
//**********************************************************************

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
    class _LongInvokeIdAndPriority : CosemPduBase
    {
        public int Value { get; set; }

        public _LongInvokeIdAndPriority(int xmlId, XMLParser parser)
        {
            byte[] s;
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            s = Misc.hexStrToByteArray(parser.xmlGetAttributeValue(XMLParser.XMLValue));
            if (s.Length != 4)
                throw new XmlPduException("Illegal data size, expected 4,found " + s.Length.ToString());
            ValueBox valueBox = new ValueBox(4, 2);
            valueBox.setValue(s);
            Value = valueBox.asint();
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            ValueBox valueBox = new ValueBox(4, 2);
            valueBox.setValue(Value);
            valueBox.toPdu(pdu);
        }

        public _LongInvokeIdAndPriority(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            ValueBox valueBox = new ValueBox(4, 2);
            valueBox.fromPdu(pdu);
            Value = valueBox.asint();
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            ValueBox valueBox = new ValueBox(4, 2);
            valueBox.setValue(Value);
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, valueBox.toHexStr(), 1);
        }
    }
}