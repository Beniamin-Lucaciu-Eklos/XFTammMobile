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
    class _SetRequestNormalWithList : CosemPduBase
    {


        public _InvokeIdAndPriority InvokeIdAndPriority;

        public _ListOfAttributeDescriptorWithSelection AttributeDescriptorList;

        public _ListOfData ValueList;


        public _SetRequestNormalWithList(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, parser);
            AttributeDescriptorList = new _ListOfAttributeDescriptorWithSelection(XMLParser.XMLAttributeDescriptorList, parser);
            ValueList = new _ListOfData(XMLParser.XMLValueList, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            InvokeIdAndPriority.ToPdu(pdu);
            AttributeDescriptorList.ToPdu(pdu);
            ValueList.ToPdu(pdu);
        }

        public _SetRequestNormalWithList(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, pdu);
            AttributeDescriptorList = new _ListOfAttributeDescriptorWithSelection(XMLParser.XMLAttributeDescriptorList, pdu);
            ValueList = new _ListOfData(XMLParser.XMLValueList, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            InvokeIdAndPriority.ToXml(xml);
            AttributeDescriptorList.ToXml(xml);
            ValueList.ToXml(xml);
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
            this.pdus_.Add("ValueList", ValueList);
            if (ValueList != null)
                ValueList.BuildPath();

        }
#endif

    }
}
