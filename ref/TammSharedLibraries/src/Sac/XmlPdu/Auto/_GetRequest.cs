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
    class _GetRequest : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _GetRequest(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLGetRequestNormal))
            {
                tag = 1;
                value = new _GetRequestNormal(XMLParser.XMLGetRequestNormal, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLGetRequestForNextDataBlock))
            {
                tag = 2;
                value = new _GetRequestForNextDatablock(XMLParser.XMLGetRequestForNextDataBlock, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLGetRequestWithList))
            {
                tag = 3;
                value = new _GetRequestWithList(XMLParser.XMLGetRequestWithList, parser);
            }
            else
                throw (new XmlPduException("_GetRequest: illegal choice"));

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _GetRequest(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 1:
                    value = new _GetRequestNormal(XMLParser.XMLGetRequestNormal, pdu);
                    break;
                case 2:
                    value = new _GetRequestForNextDatablock(XMLParser.XMLGetRequestForNextDataBlock, pdu);
                    break;
                case 3:
                    value = new _GetRequestWithList(XMLParser.XMLGetRequestWithList, pdu);
                    break;
                default:
                    throw new XmlPduException("_GetRequest (from pdu) : illegal tag " + tag.ToString());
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
                    this.pdus_.Add("GetRequestNormal", value);
                    break;
                case 2:
                    this.pdus_.Add("GetRequestForNextDataBlock", value);
                    break;
                case 3:
                    this.pdus_.Add("GetRequestWithList", value);
                    break;
                default:
                    throw new XmlPduException("_GetRequest (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}