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
    class _DataBlockGResult : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _DataBlockGResult(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }


            if (parser.isStartTag(XMLParser.XMLRawData))
            {
                tag = 0;
                value = new _OctetString(XMLParser.XMLRawData, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDataAccessResult))
            {
                tag = 1;
                value = new _DataAccessResult(XMLParser.XMLDataAccessResult, parser);
            }
            else
                throw (new XmlPduException("_DataBlockGResult: illegal choice"));

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _DataBlockGResult(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 0:
                    value = new _OctetString(XMLParser.XMLRawData, pdu);
                    break;
                case 1:
                    value = new _DataAccessResult(XMLParser.XMLDataAccessResult, pdu);
                    break;
                default:
                    throw new XmlPduException("_DataBlockGResult (from pdu) : illegal tag " + tag.ToString());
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
                    this.pdus_.Add("RawData", value);
                    break;
                case 1:
                    this.pdus_.Add("DataAccessResult", value);
                    break;
                default:
                    throw new XmlPduException("_DataBlockGResult (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}