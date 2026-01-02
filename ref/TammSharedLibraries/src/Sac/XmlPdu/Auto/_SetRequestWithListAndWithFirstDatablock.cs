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
    class _SetRequestWithListAndWithFirstDatablock : CosemPduBase
    {


        public _InvokeIdAndPriority InvokeIdAndPriority;

        public _ListOfAttributeDescriptorWithSelection AttributeDescriptorList;

        public _DataBlock_SA DataBlock;


        public _SetRequestWithListAndWithFirstDatablock(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, parser);
            AttributeDescriptorList = new _ListOfAttributeDescriptorWithSelection(XMLParser.XMLAttributeDescriptorList, parser);
            DataBlock = new _DataBlock_SA(XMLParser.XMLDataBlock, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            InvokeIdAndPriority.ToPdu(pdu);
            AttributeDescriptorList.ToPdu(pdu);
            DataBlock.ToPdu(pdu);
        }

        public _SetRequestWithListAndWithFirstDatablock(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, pdu);
            AttributeDescriptorList = new _ListOfAttributeDescriptorWithSelection(XMLParser.XMLAttributeDescriptorList, pdu);
            DataBlock = new _DataBlock_SA(XMLParser.XMLDataBlock, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            InvokeIdAndPriority.ToXml(xml);
            AttributeDescriptorList.ToXml(xml);
            DataBlock.ToXml(xml);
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
            this.pdus_.Add("AttributeDescriptorList", AttributeDescriptorList);
            if (AttributeDescriptorList != null)
                AttributeDescriptorList.BuildPath();
            this.pdus_.Add("DataBlock", DataBlock);
            if (DataBlock != null)
                DataBlock.BuildPath();

        }
#endif

    }
}
