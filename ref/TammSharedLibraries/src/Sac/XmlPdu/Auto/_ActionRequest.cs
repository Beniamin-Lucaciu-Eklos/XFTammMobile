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
    class _ActionRequest : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _ActionRequest(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }


            if (parser.isStartTag(XMLParser.XMLActionRequestNormal))
            {
                tag = 1;
                value = new _ActionRequestNormal(XMLParser.XMLActionRequestNormal, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionRequestForNextPBlock))
            {
                tag = 2;
                value = new _ActionRequestForNextPBlock(XMLParser.XMLActionRequestForNextPBlock, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionRequestWithList))
            {
                tag = 3;
                value = new _ActionRequestWithList(XMLParser.XMLActionRequestWithList, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionRequestWithFirstPBlock))
            {
                tag = 4;
                value = new _ActionRequestWithFirstPBlock(XMLParser.XMLActionRequestWithFirstPBlock, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionRequestWithListAndFirstPBlock))
            {
                tag = 5;
                value = new _ActionRequestWithListAndWithFirstPBlock(XMLParser.XMLActionRequestWithListAndFirstPBlock, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionRequestWithPBlock))
            {
                tag = 6;
                value = new _ActionRequestWithPBlock(XMLParser.XMLActionRequestWithPBlock, parser);
            }
            else
                throw new XmlPduException("_ActionRequest: illegal choice");


            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _ActionRequest(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 1:
                    value = new _ActionRequestNormal(XMLParser.XMLActionRequestNormal, pdu);
                    break;
                case 2:
                    value = new _ActionRequestForNextPBlock(XMLParser.XMLActionRequestForNextPBlock, pdu);
                    break;
                case 3:
                    value = new _ActionRequestWithList(XMLParser.XMLActionRequestWithList, pdu);
                    break;
                case 4:
                    value = new _ActionRequestWithFirstPBlock(XMLParser.XMLActionRequestWithFirstPBlock, pdu);
                    break;
                case 5:
                    value = new _ActionRequestWithListAndWithFirstPBlock(XMLParser.XMLActionRequestWithListAndFirstPBlock, pdu);
                    break;
                case 6:
                    value = new _ActionRequestWithPBlock(XMLParser.XMLActionRequestWithPBlock, pdu);
                    break;
                default:
                    throw new XmlPduException("_ActionRequest (from pdu) : illegal tag " + tag.ToString());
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
                    this.pdus_.Add("ActionRequestNormal", value);
                    break;
                case 2:
                    this.pdus_.Add("ActionRequestForNextPBlock", value);
                    break;
                case 3:
                    this.pdus_.Add("ActionRequestWithList", value);
                    break;
                case 4:
                    this.pdus_.Add("ActionRequestWithFirstPBlock", value);
                    break;
                case 5:
                    this.pdus_.Add("ActionRequestWithListAndFirstPBlock", value);
                    break;
                case 6:
                    this.pdus_.Add("ActionRequestWithPBlock", value);
                    break;
                default:
                    throw new XmlPduException("_ActionRequest (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}