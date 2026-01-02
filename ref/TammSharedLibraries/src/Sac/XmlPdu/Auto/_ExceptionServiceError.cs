//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//
// 14/03/2018 - S.Renzetti - Updated to GreenBook 8.3
//
//**********************************************************************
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
    class _ExceptionServiceError : CosemPduBase
    {
        CosemPduBase value;

        public _ExceptionServiceError(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            //parser.XMLAssertStartTag(xmlId);
            parser.xmlAssertStartTagAndNext(xmlId);

            if (parser.isStartTag(XMLParser.XMLOperationNotPossible))
            {
                value = new _ExceptionServiceErrorChoice(XMLParser.XMLOperationNotPossible, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLServiceNotSupported))
            {
                value = new _ExceptionServiceErrorChoice(XMLParser.XMLServiceNotSupported, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLOtherReason))
            {
                value = new _ExceptionServiceErrorChoice(XMLParser.XMLOtherReason, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLPduTooLong))
            {
                value = new _ExceptionServiceErrorChoice(XMLParser.XMLPduTooLong, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDecipheringError))
            {
                value = new _ExceptionServiceErrorChoice(XMLParser.XMLDecipheringError, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLInvocationCounterError))
            {
                value = new _ExceptionServiceErrorChoice(XMLParser.XMLInvocationCounterError, parser);
            }
            else
                throw (new XmlPduException("_GetResponse: illegal choice"));
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            value.ToPdu(pdu);
        }

        public _ExceptionServiceError(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            int x = pdu.Read();
            switch(x)
            {
                case 1:
                    value = new _ExceptionServiceErrorChoice(XMLParser.XMLOperationNotPossible, pdu);
                    break;
                case 2:
                    value = new _ExceptionServiceErrorChoice(XMLParser.XMLServiceNotSupported, pdu);
                    break;
                case 3:
                    value = new _ExceptionServiceErrorChoice(XMLParser.XMLOtherReason, pdu);
                    break;
                case 4:
                    value = new _ExceptionServiceErrorChoice(XMLParser.XMLPduTooLong, pdu);
                    break;
                case 5:
                    value = new _ExceptionServiceErrorChoice(XMLParser.XMLDecipheringError, pdu);
                    break;
                case 6:
                    value = new _ExceptionServiceErrorChoice(XMLParser.XMLInvocationCounterError, pdu);
                    break;
            }
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            value.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }
    }

    class _ExceptionServiceErrorChoice : CosemPduBase
    {
        int value;
        public _ExceptionServiceErrorChoice(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            if (xmlId == XMLParser.XMLInvocationCounterError)
                value = parser.xmlGetAttributeIntValue(XMLParser.XMLValue);
            parser.next();
        }

        public _ExceptionServiceErrorChoice(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            if (xmlId == XMLParser.XMLInvocationCounterError)
            {
                value = 0;
                for (int i = 0; i < 4; i++)
                {
                    value = (value << 8) + pdu.ReadByte();
                }
            }
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            switch(xmlId)
            {
                case XMLParser.XMLOperationNotPossible:
                    pdu.WriteByte(1);
                    break;
                case XMLParser.XMLServiceNotSupported:
                    pdu.WriteByte(2);
                    break;
                case XMLParser.XMLOtherReason:
                    pdu.WriteByte(3);
                    break;
                case XMLParser.XMLPduTooLong:
                    pdu.WriteByte(4);
                    break;
                case XMLParser.XMLDecipheringError:
                    pdu.WriteByte(5);
                    break;
                case XMLParser.XMLInvocationCounterError:
                    pdu.WriteByte(6);
                    pdu.WriteByte((byte)(value >> 24));
                    pdu.WriteByte((byte)(value >> 16));
                    pdu.WriteByte((byte)(value >> 8));
                    pdu.WriteByte((byte)(value));
                    break;
            }
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            if (xmlId == XMLParser.XMLInvocationCounterError)
                xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, new System.Text.StringBuilder(value.ToString("X8")), 1);
            else
                xml.emitLn("<" + XMLParser.xmlIdToStr(xmlId) + " />");
        }

    }
}