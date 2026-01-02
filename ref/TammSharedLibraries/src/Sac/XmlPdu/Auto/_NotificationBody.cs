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
    class _NotificationBody : CosemPduBase
    {

        //int tag;
        CosemPduBase value;

        public _NotificationBody(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            //tag = 0;
            value = new _Data(XMLParser.XMLData, parser);
            
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _NotificationBody(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            //tag = pdu.Read();
            value = new _Data(XMLParser.XMLData, pdu);
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            //pdu.WriteByte((byte) tag);
            value.ToPdu(pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            if (xmlId != XMLParser.XMLIgnore)
            {
                xml.xmlOpenTagLn(xmlId);
                    xml.incIndent();
                    value.ToXml(xml);
                    xml.decIndent();
                    xml.xmlCloseTagLn(xmlId);
            }
            else
                value.ToXml(xml);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>(1);
            this.pdus_.Add("Data", value);
            value.BuildPath();
        }
#endif

    }
}