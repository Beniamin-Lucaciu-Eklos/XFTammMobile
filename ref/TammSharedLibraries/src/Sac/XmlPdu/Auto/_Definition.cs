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
    class _Definition : CosemPduBase
    {
        public const int Other = 0;
        public const int ObjectUndefined = 1;
        public const int ObjectClassInconsistent = 2;
        public const int ObjectAttributeInconsistent = 3;

        public int value;

        public _Definition(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            String s = parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString();
            if (false)
            {}
            else if (s.Equals("Other"))
                value = 0;
            else if (s.Equals("ObjectUndefined"))
                value = 1;
            else if (s.Equals("ObjectClassInconsistent"))
                value = 2;
            else if (s.Equals("ObjectAttributeInconsistent"))
                value = 3;
            else
                throw new XmlPduException("_Definition: illegal element " + s);
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) value);
        }

        public _Definition(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            value = pdu.Read();
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            StringBuilder s = new StringBuilder();
            switch(value)
            {
                case 0:
                    s.Append("Other");
                    break;
                case 1:
                    s.Append("ObjectUndefined");
                    break;
                case 2:
                    s.Append("ObjectClassInconsistent");
                    break;
                case 3:
                    s.Append("ObjectAttributeInconsistent");
                    break;
                default:
                    throw new XmlPduException("_Definition: case range");
            }
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, s, 1);
        }


    }
}

