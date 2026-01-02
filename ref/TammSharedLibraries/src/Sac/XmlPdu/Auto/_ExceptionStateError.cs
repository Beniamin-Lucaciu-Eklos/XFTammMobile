//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_Enumerated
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
    class _ExceptionStateError : CosemPduBase
    {
        public const int ServiceNotAllowed = 1;
        public const int ServiceUnknown = 2;

        public int value;

        public _ExceptionStateError(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            String s = parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString();
            if (false)
            {}
            else if (s.Equals("ServiceNotAllowed"))
                value = 1;
            else if (s.Equals("ServiceUnknown"))
                value = 2;
            else
                throw new XmlPduException("_ExceptionStateError: illegal element " + s);
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) value);
        }

        public _ExceptionStateError(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            value = pdu.Read();
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            StringBuilder s = new StringBuilder();
            switch(value)
            {
                case 1:
                    s.Append("ServiceNotAllowed");
                    break;
                case 2:
                    s.Append("ServiceUnknown");
                    break;
                default:
                    throw new XmlPduException("_ExceptionStateError: case range");
            }
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, s, 1);
        }


    }
}

