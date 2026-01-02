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
    class _SingleReadResponse : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _SingleReadResponse(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLData))
            {
                tag = 0;
                value = new _Data(XMLParser.XMLData, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDataAccessError))
            {
                tag = 1;
                value = new _DataAccessResult(XMLParser.XMLDataAccessError, parser);
            }
            else
                throw (new XmlPduException("_SingleReadResponse: illegal choice"));

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _SingleReadResponse(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 0:
                    value = new _Data(XMLParser.XMLData, pdu);
                    break;
                case 1:
                    value = new _DataAccessResult(XMLParser.XMLDataAccessError, pdu);
                    break;
                default:
                    throw new XmlPduException("_SingleReadResponse (from pdu) : illegal tag " + tag.ToString());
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
                case 0:
                    this.pdus_.Add("Data", value);
                    break;
                case 1:
                    this.pdus_.Add("DataAccessError", value);
                    break;
                default:
                    throw new XmlPduException("_SingleReadResponse (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}