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
    class _ActionRequestWithList : CosemPduBase
    {


        public _InvokeIdAndPriority InvokeIdAndPriority;

        public _ListOfMethodDescriptor MethodDescriptorList;

        public _ListOfData MethodInvocationParameters;


        public _ActionRequestWithList(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, parser);
            MethodDescriptorList = new _ListOfMethodDescriptor(XMLParser.XMLMethodDescriptorList, parser);
            MethodInvocationParameters = new _ListOfData(XMLParser.XMLMethodInvocationParameters, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            InvokeIdAndPriority.ToPdu(pdu);
            MethodDescriptorList.ToPdu(pdu);
            MethodInvocationParameters.ToPdu(pdu);
        }

        public _ActionRequestWithList(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, pdu);
            MethodDescriptorList = new _ListOfMethodDescriptor(XMLParser.XMLMethodDescriptorList, pdu);
            MethodInvocationParameters = new _ListOfData(XMLParser.XMLMethodInvocationParameters, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            InvokeIdAndPriority.ToXml(xml);
            MethodDescriptorList.ToXml(xml);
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
            this.pdus_.Add("MethodDescriptorList", MethodDescriptorList);
            if (MethodDescriptorList != null)
                MethodDescriptorList.BuildPath();
            this.pdus_.Add("MethodInvocationParameters", MethodInvocationParameters);
            if (MethodInvocationParameters != null)
                MethodInvocationParameters.BuildPath();

        }
#endif

    }
}
