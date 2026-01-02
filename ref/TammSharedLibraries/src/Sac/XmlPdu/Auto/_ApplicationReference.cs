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
    class _ApplicationReference : CosemPduBase
    {
        public const int Other = 0;
        public const int TimeElapsed = 1;
        public const int ApplicationUnreachable = 2;
        public const int ApplicationReferenceInvalid = 3;
        public const int ApplicationContextUnsupported = 4;
        public const int ProviderCommunicationError = 5;
        public const int DecipheringError = 6;

        public int value;

        public _ApplicationReference(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            String s = parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString();
            if (false)
            {}
            else if (s.Equals("Other"))
                value = 0;
            else if (s.Equals("TimeElapsed"))
                value = 1;
            else if (s.Equals("ApplicationUnreachable"))
                value = 2;
            else if (s.Equals("ApplicationReferenceInvalid"))
                value = 3;
            else if (s.Equals("ApplicationContextUnsupported"))
                value = 4;
            else if (s.Equals("ProviderCommunicationError"))
                value = 5;
            else if (s.Equals("DecipheringError"))
                value = 6;
            else
                throw new XmlPduException("_ApplicationReference: illegal element " + s);
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) value);
        }

        public _ApplicationReference(int xmlId, PduInputStream pdu)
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
                    s.Append("TimeElapsed");
                    break;
                case 2:
                    s.Append("ApplicationUnreachable");
                    break;
                case 3:
                    s.Append("ApplicationReferenceInvalid");
                    break;
                case 4:
                    s.Append("ApplicationContextUnsupported");
                    break;
                case 5:
                    s.Append("ProviderCommunicationError");
                    break;
                case 6:
                    s.Append("DecipheringError");
                    break;
                default:
                    throw new XmlPduException("_ApplicationReference: case range");
            }
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, s, 1);
        }


    }
}

