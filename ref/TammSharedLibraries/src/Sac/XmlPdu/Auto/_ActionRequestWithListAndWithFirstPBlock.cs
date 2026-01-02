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
    class _ActionRequestWithListAndWithFirstPBlock : CosemPduBase
    {


        public _InvokeIdAndPriority InvokeIdAndPriority;

        public _ListOfMethodDescriptor MethodDescriptorList;

        public _DataBlock_SA PBlock;


        public _ActionRequestWithListAndWithFirstPBlock(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, parser);
            MethodDescriptorList = new _ListOfMethodDescriptor(XMLParser.XMLMethodDescriptorList, parser);
            PBlock = new _DataBlock_SA(XMLParser.XMLPBlock, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            InvokeIdAndPriority.ToPdu(pdu);
            MethodDescriptorList.ToPdu(pdu);
            PBlock.ToPdu(pdu);
        }

        public _ActionRequestWithListAndWithFirstPBlock(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, pdu);
            MethodDescriptorList = new _ListOfMethodDescriptor(XMLParser.XMLMethodDescriptorList, pdu);
            PBlock = new _DataBlock_SA(XMLParser.XMLPBlock, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            InvokeIdAndPriority.ToXml(xml);
            MethodDescriptorList.ToXml(xml);
            PBlock.ToXml(xml);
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
            this.pdus_.Add("PBlock", PBlock);
            if (PBlock != null)
                PBlock.BuildPath();

        }
#endif

    }
}
