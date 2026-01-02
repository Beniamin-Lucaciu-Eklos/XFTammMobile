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
    class _AttributeDescriptor : CosemPduBase
    {


        public _ClassId ClassId;

        public _ObjectInstanceId InstanceId;

        public _ObjectAttributeId AttributeId;


        public _AttributeDescriptor(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            ClassId = new _ClassId(XMLParser.XMLClassId, parser);
            InstanceId = new _ObjectInstanceId(XMLParser.XMLInstanceId, parser);
            AttributeId = new _ObjectAttributeId(XMLParser.XMLAttributeId, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            ClassId.ToPdu(pdu);
            InstanceId.ToPdu(pdu);
            AttributeId.ToPdu(pdu);
        }

        public _AttributeDescriptor(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            ClassId = new _ClassId(XMLParser.XMLClassId, pdu);
            InstanceId = new _ObjectInstanceId(XMLParser.XMLInstanceId, pdu);
            AttributeId = new _ObjectAttributeId(XMLParser.XMLAttributeId, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            ClassId.ToXml(xml);
            InstanceId.ToXml(xml);
            AttributeId.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("ClassId", ClassId);
            if (ClassId != null)
                ClassId.BuildPath();
            this.pdus_.Add("InstanceId", InstanceId);
            if (InstanceId != null)
                InstanceId.BuildPath();
            this.pdus_.Add("AttributeId", AttributeId);
            if (AttributeId != null)
                AttributeId.BuildPath();

        }
#endif

    }
}
