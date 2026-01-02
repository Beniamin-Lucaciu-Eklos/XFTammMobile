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
    class _SetRequestWithFirstDataBlock : CosemPduBase
    {


        public _InvokeIdAndPriority InvokeIdAndPriority;

        public _AttributeDescriptor AttributeDescriptor;

        public _SelectiveAccessDescriptor AccessSelection;

        public _DataBlock_SA DataBlock;


        public _SetRequestWithFirstDataBlock(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, parser);
            AttributeDescriptor = new _AttributeDescriptor(XMLParser.XMLAttributeDescriptor, parser);
            // Optional
            if (parser.isStartTag(XMLParser.XMLAccessSelection))
            {
                AccessSelection = new _SelectiveAccessDescriptor(XMLParser.XMLAccessSelection, parser);
            }
            DataBlock = new _DataBlock_SA(XMLParser.XMLDataBlock, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            InvokeIdAndPriority.ToPdu(pdu);
            AttributeDescriptor.ToPdu(pdu);
            // Optional
            if (AccessSelection != null)
            {
                pdu.WriteByte((byte) 1);
                AccessSelection.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
            DataBlock.ToPdu(pdu);
        }

        public _SetRequestWithFirstDataBlock(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, pdu);
            AttributeDescriptor = new _AttributeDescriptor(XMLParser.XMLAttributeDescriptor, pdu);
            // Optional
            if (pdu.Read() != 0)
                AccessSelection = new _SelectiveAccessDescriptor(XMLParser.XMLAccessSelection, pdu);
            DataBlock = new _DataBlock_SA(XMLParser.XMLDataBlock, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            InvokeIdAndPriority.ToXml(xml);
            AttributeDescriptor.ToXml(xml);
            // Optional
            if (AccessSelection != null)
                AccessSelection.ToXml(xml);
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
            this.pdus_.Add("AttributeDescriptor", AttributeDescriptor);
            if (AttributeDescriptor != null)
                AttributeDescriptor.BuildPath();
            this.pdus_.Add("AccessSelection", AccessSelection);
            if (AccessSelection != null)
                AccessSelection.BuildPath();
            this.pdus_.Add("DataBlock", DataBlock);
            if (DataBlock != null)
                DataBlock.BuildPath();

        }
#endif

    }
}
