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
    class _SetRequest : CosemPduBase
    {
        int tag;
        CosemPduBase value;

        public _SetRequest(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLSetRequestNormal))
            {
                tag = 1;
                value = new _SetRequestNormal(XMLParser.XMLSetRequestNormal, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetRequestWithFirstDataBlock))
            {
                tag = 2;
                value = new _SetRequestWithFirstDataBlock(XMLParser.XMLSetRequestWithFirstDataBlock, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetRequestWithDataBlock))
            {
                tag = 3;
                value = new _SetRequestWithDataBlock(XMLParser.XMLSetRequestWithDataBlock, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetRequestNormalWithList))
            {
                tag = 4;
                value = new _SetRequestNormalWithList(XMLParser.XMLSetRequestNormalWithList, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetRequestWithListAndWithFirstDatablock))
            {
                tag = 5;
                value = new _SetRequestWithListAndWithFirstDatablock(XMLParser.XMLSetRequestWithListAndWithFirstDatablock, parser);
            }
            else
                throw new XmlPduException("_SetRequest: illegal choice");

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _SetRequest(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 1:
                    value = new _SetRequestNormal(XMLParser.XMLSetRequestNormal, pdu);
                    break;
                case 2:
                    value = new _SetRequestWithFirstDataBlock(XMLParser.XMLSetRequestWithFirstDataBlock, pdu);
                    break;
                case 3:
                    value = new _SetRequestWithDataBlock(XMLParser.XMLSetRequestWithDataBlock, pdu);
                    break;
                case 4:
                    value = new _SetRequestNormalWithList(XMLParser.XMLSetRequestNormalWithList, pdu);
                    break;
                case 5:
                    value = new _SetRequestWithListAndWithFirstDatablock(XMLParser.XMLSetRequestWithListAndWithFirstDatablock, pdu);
                    break;
                default:
                    throw new XmlPduException("_SetRequest (from pdu) : illegal tag " + tag.ToString());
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
                    this.pdus_.Add("SetRequestNormal", value);
                    break;
                case 2:
                    this.pdus_.Add("SetRequestWithFirstDataBlock", value);
                    break;
                case 3:
                    this.pdus_.Add("SetRequestWithDataBlock", value);
                    break;
                case 4:
                    this.pdus_.Add("SetRequestNormalWithList", value);
                    break;
                case 5:
                    this.pdus_.Add("SetRequestWithListAndWithFirstDatablock", value);
                    break;
                default:
                    throw new XmlPduException("_SetRequest (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}