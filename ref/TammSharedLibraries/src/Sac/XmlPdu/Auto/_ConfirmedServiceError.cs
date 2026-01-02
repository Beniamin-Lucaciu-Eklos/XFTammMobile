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
    class _ConfirmedServiceError : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _ConfirmedServiceError(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }


            if (parser.isStartTag(XMLParser.XMLInitiateError))
            {
                tag = 1;
                value = new _ServiceError(XMLParser.XMLInitiateError, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLRead))
            {
                tag = 5;
                value = new _ServiceError(XMLParser.XMLRead, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLWrite))
            {
                tag = 6;
                value = new _ServiceError(XMLParser.XMLWrite, parser);
            }
            else
                throw new XmlPduException("_ConfirmedServiceError: illegal choice");

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _ConfirmedServiceError(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 1:
                    value = new _ServiceError(XMLParser.XMLInitiateError, pdu);
                    break;
                case 5:
                    value = new _ServiceError(XMLParser.XMLRead, pdu);
                    break;
                case 6:
                    value = new _ServiceError(XMLParser.XMLWrite, pdu);
                    break;
                default:
                    throw new XmlPduException("_ConfirmedServiceError (from pdu) : illegal tag " + tag.ToString());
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
                    this.pdus_.Add("InitiateError", value);
                    break;
                case 5:
                    this.pdus_.Add("Read", value);
                    break;
                case 6:
                    this.pdus_.Add("Write", value);
                    break;
                default:
                    throw new XmlPduException("_ConfirmedServiceError (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}