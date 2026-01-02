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
    class _GetResponse : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _GetResponse(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

             while (true)
            {

                if (parser.isStartTag(XMLParser.XMLGetResponsenormal))
                {
                    tag = 1;
                    value = new _GetResponseNormal(XMLParser.XMLGetResponsenormal, parser);
                    break;
                };

                if (parser.isStartTag(XMLParser.XMLGetResponsewithDataBlock))
                {
                    tag = 2;
                    value = new _GetResponseWithDataBlock(XMLParser.XMLGetResponsewithDataBlock, parser);
                    break;
                };

                if (parser.isStartTag(XMLParser.XMLGetResponseWithList))
                {
                    tag = 3;
                    value = new _GetResponseWithList(XMLParser.XMLGetResponseWithList, parser);
                    break;
                };
                throw(new XmlPduException("_GetResponse: illegal choice"));
            }

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _GetResponse(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 1:
                    value = new _GetResponseNormal(XMLParser.XMLGetResponsenormal, pdu);
                    break;
                case 2:
                    value = new _GetResponseWithDataBlock(XMLParser.XMLGetResponsewithDataBlock, pdu);
                    break;
                case 3:
                    value = new _GetResponseWithList(XMLParser.XMLGetResponseWithList, pdu);
                    break;
                default:
                    throw new XmlPduException("_GetResponse (from pdu) : illegal tag " + tag.ToString());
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
                    this.pdus_.Add("GetResponsenormal", value);
                    break;
                case 2:
                    this.pdus_.Add("GetResponsewithDataBlock", value);
                    break;
                case 3:
                    this.pdus_.Add("GetResponseWithList", value);
                    break;
                default:
                    throw new XmlPduException("_GetResponse (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}