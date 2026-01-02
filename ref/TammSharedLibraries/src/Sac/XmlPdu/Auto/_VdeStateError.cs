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
    class _VdeStateError : CosemPduBase
    {
        public const int Other = 0;
        public const int NoDlmsContext = 1;
        public const int LoadingDataSet = 2;
        public const int StatusNochange = 3;
        public const int StatusInoperable = 4;

        public int value;

        public _VdeStateError(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            String s = parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString();
            if (false)
            {}
            else if (s.Equals("Other"))
                value = 0;
            else if (s.Equals("NoDlmsContext"))
                value = 1;
            else if (s.Equals("LoadingDataSet"))
                value = 2;
            else if (s.Equals("StatusNochange"))
                value = 3;
            else if (s.Equals("StatusInoperable"))
                value = 4;
            else
                throw new XmlPduException("_VdeStateError: illegal element " + s);
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) value);
        }

        public _VdeStateError(int xmlId, PduInputStream pdu)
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
                    s.Append("NoDlmsContext");
                    break;
                case 2:
                    s.Append("LoadingDataSet");
                    break;
                case 3:
                    s.Append("StatusNochange");
                    break;
                case 4:
                    s.Append("StatusInoperable");
                    break;
                default:
                    throw new XmlPduException("_VdeStateError: case range");
            }
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, s, 1);
        }


    }
}

