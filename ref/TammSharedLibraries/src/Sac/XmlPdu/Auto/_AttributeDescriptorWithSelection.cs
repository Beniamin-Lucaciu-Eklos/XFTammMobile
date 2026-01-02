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
    class _AttributeDescriptorWithSelection : CosemPduBase
    {


        public _AttributeDescriptor AttributeDescriptor;

        public _SelectiveAccessDescriptor AccessSelection;


        public _AttributeDescriptorWithSelection(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            AttributeDescriptor = new _AttributeDescriptor(XMLParser.XMLAttributeDescriptor, parser);
            // Optional
            if (parser.isStartTag(XMLParser.XMLAccessSelection))
            {
                AccessSelection = new _SelectiveAccessDescriptor(XMLParser.XMLAccessSelection, parser);
            }
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            AttributeDescriptor.ToPdu(pdu);
            // Optional
            if (AccessSelection != null)
            {
                pdu.WriteByte((byte) 1);
                AccessSelection.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
        }

        public _AttributeDescriptorWithSelection(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            AttributeDescriptor = new _AttributeDescriptor(XMLParser.XMLAttributeDescriptor, pdu);
            // Optional
            if (pdu.Read() != 0)
                AccessSelection = new _SelectiveAccessDescriptor(XMLParser.XMLAccessSelection, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            AttributeDescriptor.ToXml(xml);
            // Optional
            if (AccessSelection != null)
                AccessSelection.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("AttributeDescriptor", AttributeDescriptor);
            if (AttributeDescriptor != null)
                AttributeDescriptor.BuildPath();
            this.pdus_.Add("AccessSelection", AccessSelection);
            if (AccessSelection != null)
                AccessSelection.BuildPath();

        }
#endif

    }
}
