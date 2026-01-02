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
    class _ActionRequestNormal : CosemPduBase
    {


        public _InvokeIdAndPriority InvokeIdAndPriority;

        public _MethodDescriptor MethodDescriptor;

        public _Data MethodInvocationParameters;


        public _ActionRequestNormal(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, parser);
            MethodDescriptor = new _MethodDescriptor(XMLParser.XMLMethodDescriptor, parser);
            // Optional
            if (parser.isStartTag(XMLParser.XMLMethodInvocationParameters))
            {
                MethodInvocationParameters = new _Data(XMLParser.XMLMethodInvocationParameters, parser);
            }
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            InvokeIdAndPriority.ToPdu(pdu);
            MethodDescriptor.ToPdu(pdu);
            // Optional
            if (MethodInvocationParameters != null)
            {
                pdu.WriteByte((byte) 1);
                MethodInvocationParameters.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
        }

        public _ActionRequestNormal(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, pdu);
            MethodDescriptor = new _MethodDescriptor(XMLParser.XMLMethodDescriptor, pdu);
            // Optional
            if (pdu.Read() != 0)
                MethodInvocationParameters = new _Data(XMLParser.XMLMethodInvocationParameters, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            InvokeIdAndPriority.ToXml(xml);
            MethodDescriptor.ToXml(xml);
            // Optional
            if (MethodInvocationParameters != null)
                MethodInvocationParameters.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("InvokeIdAndPriority", InvokeIdAndPriority);
            if (InvokeIdAndPriority != null)
                InvokeIdAndPriority.BuildPath();
            this.pdus_.Add("MethodDescriptor", MethodDescriptor);
            if (MethodDescriptor != null)
                MethodDescriptor.BuildPath();
            this.pdus_.Add("MethodInvocationParameters", MethodInvocationParameters);
            if (MethodInvocationParameters != null)
                MethodInvocationParameters.BuildPath();

        }
#endif

    }
}
