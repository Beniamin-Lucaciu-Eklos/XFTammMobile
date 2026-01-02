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
    class _Task : CosemPduBase
    {
        public const int Other = 0;
        public const int NoRemoteControl = 1;
        public const int TiStopped = 2;
        public const int TiRunning = 3;
        public const int TiUnusable = 4;

        public int value;

        public _Task(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            String s = parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString();
            if (false)
            {}
            else if (s.Equals("Other"))
                value = 0;
            else if (s.Equals("NoRemoteControl"))
                value = 1;
            else if (s.Equals("TiStopped"))
                value = 2;
            else if (s.Equals("TiRunning"))
                value = 3;
            else if (s.Equals("TiUnusable"))
                value = 4;
            else
                throw new XmlPduException("_Task: illegal element " + s);
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) value);
        }

        public _Task(int xmlId, PduInputStream pdu)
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
                    s.Append("NoRemoteControl");
                    break;
                case 2:
                    s.Append("TiStopped");
                    break;
                case 3:
                    s.Append("TiRunning");
                    break;
                case 4:
                    s.Append("TiUnusable");
                    break;
                default:
                    throw new XmlPduException("_Task: case range");
            }
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, s, 1);
        }


    }
}

