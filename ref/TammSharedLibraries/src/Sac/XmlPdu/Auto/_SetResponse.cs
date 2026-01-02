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
    class _SetResponse : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _SetResponse(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLSetResponseNormal))
            {
                tag = 1;
                value = new _SetResponseNormal(XMLParser.XMLSetResponseNormal, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetResponseForDataBlock))
            {
                tag = 2;
                value = new _SetResponseForDataBlock(XMLParser.XMLSetResponseForDataBlock, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetResponseForLastDataBlock))
            {
                tag = 3;
                value = new _SetResponseForLastDataBlock(XMLParser.XMLSetResponseForLastDataBlock, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetResponseForLastDataBlockWithList))
            {
                tag = 4;
                value = new _SetResponseForLastDataBlockWithList(XMLParser.XMLSetResponseForLastDataBlockWithList, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetResponseWithList))
            {
                tag = 5;
                value = new _SetResponseWithList(XMLParser.XMLSetResponseWithList, parser);
            }
            else
                throw (new XmlPduException("_SetResponse: illegal choice"));

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _SetResponse(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 1:
                    value = new _SetResponseNormal(XMLParser.XMLSetResponseNormal, pdu);
                    break;
                case 2:
                    value = new _SetResponseForDataBlock(XMLParser.XMLSetResponseForDataBlock, pdu);
                    break;
                case 3:
                    value = new _SetResponseForLastDataBlock(XMLParser.XMLSetResponseForLastDataBlock, pdu);
                    break;
                case 4:
                    value = new _SetResponseForLastDataBlockWithList(XMLParser.XMLSetResponseForLastDataBlockWithList, pdu);
                    break;
                case 5:
                    value = new _SetResponseWithList(XMLParser.XMLSetResponseWithList, pdu);
                    break;
                default:
                    throw new XmlPduException("_SetResponse (from pdu) : illegal tag " + tag.ToString());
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
                    this.pdus_.Add("SetResponseNormal", value);
                    break;
                case 2:
                    this.pdus_.Add("SetResponseForDataBlock", value);
                    break;
                case 3:
                    this.pdus_.Add("SetResponseForLastDataBlock", value);
                    break;
                case 4:
                    this.pdus_.Add("SetResponseForLastDataBlockWithList", value);
                    break;
                case 5:
                    this.pdus_.Add("SetResponseWithList", value);
                    break;
                default:
                    throw new XmlPduException("_SetResponse (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}