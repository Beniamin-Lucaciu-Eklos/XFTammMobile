//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_Sequence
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
    class _EventNotificationRequest : CosemPduBase
    {


        public _DateTime Time;

        public _AttributeDescriptor AttributeDescriptor;

        public _Data AttributeValue;


        public _EventNotificationRequest(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            // Optional
            if (parser.isStartTag(XMLParser.XMLTime))
            {
                Time = new _DateTime(XMLParser.XMLTime, parser);
            }
            AttributeDescriptor = new _AttributeDescriptor(XMLParser.XMLAttributeDescriptor, parser);
            //AttributeValue = new _Data(XMLParser.XMLAttributeValue, parser);
            AttributeValue = new _Data(XMLParser.XMLData, parser);    //Modificato per semplificare la vita del Parser
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            // Optional
            if (Time != null)
            {
                pdu.WriteByte((byte) 1);
                Time.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
            AttributeDescriptor.ToPdu(pdu);
            AttributeValue.ToPdu(pdu);
        }

        public _EventNotificationRequest(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            // Optional
            if (pdu.Read() != 0)
                Time = new _DateTime(XMLParser.XMLTime, pdu);
            AttributeDescriptor = new _AttributeDescriptor(XMLParser.XMLAttributeDescriptor, pdu);
            //AttributeValue = new _Data(XMLParser.XMLAttributeValue, pdu);
            AttributeValue = new _Data(XMLParser.XMLData, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            // Optional
            if (Time != null)
                Time.ToXml(xml);
            AttributeDescriptor.ToXml(xml);
            AttributeValue.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("Time", Time);
            if (Time != null)
                Time.BuildPath();
            this.pdus_.Add("AttributeDescriptor", AttributeDescriptor);
            if (AttributeDescriptor != null)
                AttributeDescriptor.BuildPath();
            this.pdus_.Add("AttributeValue", AttributeValue);
            if (AttributeValue != null)
                AttributeValue.BuildPath();

        }
#endif

    }
}
