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
    class _ActionResponse : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _ActionResponse(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLActionResponseNormal))
            {
                tag = 1;
                value = new _ActionResponseNormal(XMLParser.XMLActionResponseNormal, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionResponseWithPBlock))
            {
                tag = 2;
                value = new _ActionResponseWithPBlock(XMLParser.XMLActionResponseWithPBlock, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionResponseWithList))
            {
                tag = 3;
                value = new _ActionResponseWithList(XMLParser.XMLActionResponseWithList, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionResponseForNextPBlock))
            {
                tag = 4;
                value = new _ActionResponseForNextPBlock(XMLParser.XMLActionResponseForNextPBlock, parser);
            }
            else
                throw (new XmlPduException("_ActionResponse: illegal choice"));

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _ActionResponse(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 1:
                    value = new _ActionResponseNormal(XMLParser.XMLActionResponseNormal, pdu);
                    break;
                case 2:
                    value = new _ActionResponseWithPBlock(XMLParser.XMLActionResponseWithPBlock, pdu);
                    break;
                case 3:
                    value = new _ActionResponseWithList(XMLParser.XMLActionResponseWithList, pdu);
                    break;
                case 4:
                    value = new _ActionResponseForNextPBlock(XMLParser.XMLActionResponseForNextPBlock, pdu);
                    break;
                default:
                    throw new XmlPduException("_ActionResponse (from pdu) : illegal tag " + tag.ToString());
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
                case 1:
                    this.pdus_.Add("ActionResponseNormal", value);
                    break;
                case 2:
                    this.pdus_.Add("ActionResponseWithPBlock", value);
                    break;
                case 3:
                    this.pdus_.Add("ActionResponseWithList", value);
                    break;
                case 4:
                    this.pdus_.Add("ActionResponseForNextPBlock", value);
                    break;
                default:
                    throw new XmlPduException("_ActionResponse (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}