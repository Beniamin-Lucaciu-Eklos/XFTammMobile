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
    class _Initiate : CosemPduBase
    {
        public const int Other = 0;
        public const int DlmsVersionTooLow = 1;
        public const int IncompatibleConformance = 2;
        public const int PduSizeTooShort = 3;
        public const int RefusedByTheVDEHandler = 4;

        public int value;

        public _Initiate(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            String s = parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString();
            if (false)
            {}
            else if (s.Equals("Other"))
                value = 0;
            else if (s.Equals("DlmsVersionTooLow"))
                value = 1;
            else if (s.Equals("IncompatibleConformance"))
                value = 2;
            else if (s.Equals("PduSizeTooShort"))
                value = 3;
            else if (s.Equals("RefusedByTheVDEHandler"))
                value = 4;
            else
                throw new XmlPduException("_Initiate: illegal element " + s);
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) value);
        }

        public _Initiate(int xmlId, PduInputStream pdu)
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
                    s.Append("DlmsVersionTooLow");
                    break;
                case 2:
                    s.Append("IncompatibleConformance");
                    break;
                case 3:
                    s.Append("PduSizeTooShort");
                    break;
                case 4:
                    s.Append("RefusedByTheVDEHandler");
                    break;
                default:
                    throw new XmlPduException("_Initiate: case range");
            }
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, s, 1);
        }


    }
}

