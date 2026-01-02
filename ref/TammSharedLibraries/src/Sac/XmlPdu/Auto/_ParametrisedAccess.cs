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
    class _ParametrisedAccess : CosemPduBase
    {


        public _ObjectName VariableName;

        public _Unsigned8 Selector;

        public _Data Parameter;


        public _ParametrisedAccess(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            VariableName = new _ObjectName(XMLParser.XMLVariableName, parser);
            Selector = new _Unsigned8(XMLParser.XMLSelector, parser);
            Parameter = new _Data(XMLParser.XMLParameter, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            VariableName.ToPdu(pdu);
            Selector.ToPdu(pdu);
            Parameter.ToPdu(pdu);
        }

        public _ParametrisedAccess(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            VariableName = new _ObjectName(XMLParser.XMLVariableName, pdu);
            Selector = new _Unsigned8(XMLParser.XMLSelector, pdu);
            Parameter = new _Data(XMLParser.XMLParameter, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            VariableName.ToXml(xml);
            Selector.ToXml(xml);
            Parameter.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("VariableName", VariableName);
            if (VariableName != null)
                VariableName.BuildPath();
            this.pdus_.Add("Selector", Selector);
            if (Selector != null)
                Selector.BuildPath();
            this.pdus_.Add("Parameter", Parameter);
            if (Parameter != null)
                Parameter.BuildPath();

        }
#endif

    }
}
