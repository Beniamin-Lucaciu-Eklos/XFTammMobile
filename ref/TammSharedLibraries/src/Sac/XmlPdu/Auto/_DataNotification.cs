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
    class _DataNotification : CosemPduBase
    {
        public _LongInvokeIdAndPriority LongInvokeIdAndPriority;
        public _TimeStamp TimeStamp;
        public _NotificationBody NotificationBody;


        public _DataNotification(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            LongInvokeIdAndPriority = new _LongInvokeIdAndPriority(XMLParser.XMLLongInvokeIdAndPriority, parser);
            TimeStamp = new _TimeStamp(XMLParser.XMLTimeStamp, parser);
            NotificationBody = new _NotificationBody(XMLParser.XMLNotificationBody, parser);
            
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            LongInvokeIdAndPriority.ToPdu(pdu);
            TimeStamp.ToPdu(pdu);
            NotificationBody.ToPdu(pdu);
        }

        public _DataNotification(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            LongInvokeIdAndPriority = new _LongInvokeIdAndPriority(XMLParser.XMLLongInvokeIdAndPriority, pdu);
            TimeStamp = new _TimeStamp(XMLParser.XMLTimeStamp, pdu);
            NotificationBody = new _NotificationBody(XMLParser.XMLNotificationBody, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            LongInvokeIdAndPriority.ToXml(xml);
            TimeStamp.ToXml(xml);
            NotificationBody.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("LongInvokeIdAndPriority", LongInvokeIdAndPriority);
            if (LongInvokeIdAndPriority != null)
                LongInvokeIdAndPriority.BuildPath();
            this.pdus_.Add("TimeStamp", TimeStamp);
            if (TimeStamp != null)
                TimeStamp.BuildPath();
            this.pdus_.Add("NotificationBody", NotificationBody);
            if (NotificationBody != null)
                NotificationBody.BuildPath();
        }
#endif
    }
}
