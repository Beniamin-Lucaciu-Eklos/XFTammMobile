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
    class _Access : CosemPduBase
    {
        public const int Other = 0;
        public const int ScopeOfAccessViolated = 1;
        public const int ObjectAccessInvalid = 2;
        public const int HardwareFault = 3;
        public const int ObjectUnavailable = 4;

        public int value;

        public _Access(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            String s = parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString();
            if (false)
            {}
            else if (s.Equals("Other"))
                value = 0;
            else if (s.Equals("ScopeOfAccessViolated"))
                value = 1;
            else if (s.Equals("ObjectAccessInvalid"))
                value = 2;
            else if (s.Equals("HardwareFault"))
                value = 3;
            else if (s.Equals("ObjectUnavailable"))
                value = 4;
            else
                throw new XmlPduException("_Access: illegal element " + s);
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) value);
        }

        public _Access(int xmlId, PduInputStream pdu)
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
                    s.Append("ScopeOfAccessViolated");
                    break;
                case 2:
                    s.Append("ObjectAccessInvalid");
                    break;
                case 3:
                    s.Append("HardwareFault");
                    break;
                case 4:
                    s.Append("ObjectUnavailable");
                    break;
                default:
                    throw new XmlPduException("_Access: case range");
            }
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, s, 1);
        }


    }
}

