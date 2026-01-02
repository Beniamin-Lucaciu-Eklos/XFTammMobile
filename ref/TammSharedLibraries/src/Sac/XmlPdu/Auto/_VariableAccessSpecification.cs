//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_Choice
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
    class _VariableAccessSpecification : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _VariableAccessSpecification(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLVariableName))
            {
                tag = 2;
                value = new _ObjectName(XMLParser.XMLVariableName, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLParameterisedAccess))
            {
                tag = 4;
                value = new _ParametrisedAccess(XMLParser.XMLParameterisedAccess, parser);
            }
            else
                throw (new XmlPduException("_VariableAccessSpecification: illegal choice"));

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _VariableAccessSpecification(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 2:
                    value = new _ObjectName(XMLParser.XMLVariableName, pdu);
                    break;
                case 4:
                    value = new _ParametrisedAccess(XMLParser.XMLParameterisedAccess, pdu);
                    break;
                default:
                    throw new XmlPduException("_VariableAccessSpecification (from pdu) : illegal tag " + tag.ToString());
            }
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) tag);
            value.ToPdu(pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            if (xmlId != XMLParser.XMLIgnore)
            {
                xml.xmlOpenTagLn(xmlId);
                    xml.incIndent();
                    value.ToXml(xml);
                    xml.decIndent();
                    xml.xmlCloseTagLn(xmlId);
            }
            else
                value.ToXml(xml);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>(1);
            switch (tag)
            {
                case 2:
                    this.pdus_.Add("VariableName", value);
                    break;
                case 4:
                    this.pdus_.Add("ParameterisedAccess", value);
                    break;
                default:
                    throw new XmlPduException("_VariableAccessSpecification (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}