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
    class _MethodDescriptor : CosemPduBase
    {


        public _ClassId ClassId;

        public _ObjectInstanceId InstanceId;

        public _ObjectMethodId MethodId;


        public _MethodDescriptor(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            ClassId = new _ClassId(XMLParser.XMLClassId, parser);
            InstanceId = new _ObjectInstanceId(XMLParser.XMLInstanceId, parser);
            MethodId = new _ObjectMethodId(XMLParser.XMLMethodId, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            ClassId.ToPdu(pdu);
            InstanceId.ToPdu(pdu);
            MethodId.ToPdu(pdu);
        }

        public _MethodDescriptor(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            ClassId = new _ClassId(XMLParser.XMLClassId, pdu);
            InstanceId = new _ObjectInstanceId(XMLParser.XMLInstanceId, pdu);
            MethodId = new _ObjectMethodId(XMLParser.XMLMethodId, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            ClassId.ToXml(xml);
            InstanceId.ToXml(xml);
            MethodId.ToXml(xml);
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
            this.pdus_.Add("MethodId", MethodId);
            if (MethodId != null)
                MethodId.BuildPath();

        }
#endif

    }
}
