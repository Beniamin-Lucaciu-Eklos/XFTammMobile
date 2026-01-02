//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_Choice
// + 04/2014 Simone    Modifiche per Compact Array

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
    class _Data : CosemPduBase
    {

        protected int tag; //protetto per consentire l'accesso alla deric
        protected CosemPduBase value;

        protected _Data() { }

        public _Data(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLNullData))
            {
                tag = 0;
                value = new NULL(XMLParser.XMLNullData, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLArray))
            {
                tag = 1;
                value = new _Array(XMLParser.XMLArray, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLStructure))
            {
                tag = 2;
                value = new _Structure(XMLParser.XMLStructure, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLBool))
            {
                tag = 3;
                value = new _Boolean(XMLParser.XMLBool, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLBitString))
            {
                tag = 4;
                value = new BITSTRING(XMLParser.XMLBitString, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDoubleLong))
            {
                tag = 5;
                value = new _Integer32(XMLParser.XMLDoubleLong, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDoubleLongUnsigned))
            {
                tag = 6;
                value = new _Unsigned32(XMLParser.XMLDoubleLongUnsigned, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLFloatingPoint))
            {
                tag = 7;
                value = new _FloatingPoint(XMLParser.XMLFloatingPoint, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLOctetString))
            {
                tag = 9;
                value = new _OctetString(XMLParser.XMLOctetString, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLVisibleString))
            {
                tag = 10;
                value = new _VisibleString(XMLParser.XMLVisibleString, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLBcd))
            {
                tag = 13;
                value = new _Bcd(XMLParser.XMLBcd, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLInteger))
            {
                tag = 15;
                value = new _Integer8(XMLParser.XMLInteger, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLLong))
            {
                tag = 16;
                value = new _Integer16(XMLParser.XMLLong, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLUnsigned))
            {
                tag = 17;
                value = new _Unsigned8(XMLParser.XMLUnsigned, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLLongUnsigned))
            {
                tag = 18;
                value = new _Unsigned16(XMLParser.XMLLongUnsigned, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLCompactArray))
            {
                tag = 19;
                value = new _CompactArray(XMLParser.XMLCompactArray, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLLong64))
            {
                tag = 20;
                value = new _Integer64(XMLParser.XMLLong64, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLLong64Unsigned))
            {
                tag = 21;
                value = new _Unsigned64(XMLParser.XMLLong64Unsigned, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLEnum))
            {
                tag = 22;
                value = new _Enum(XMLParser.XMLEnum, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLFloat32))
            {
                tag = 23;
                value = new _Float32(XMLParser.XMLFloat32, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLFloat64))
            {
                tag = 24;
                value = new _Float64(XMLParser.XMLFloat64, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDateTime))
            {
                tag = 25;
                value = new _DateTime(XMLParser.XMLDateTime, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDate))
            {
                tag = 26;
                value = new _Date(XMLParser.XMLDate, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLTime))
            {
                tag = 27;
                value = new _Time(XMLParser.XMLTime, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDontCare))
            {
                tag = 255;
                value = new NULL(XMLParser.XMLDontCare, parser);
            }
            else
                throw (new XmlPduException("_Data: illegal choice"));

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _Data(int xmlId, PduInputStream pdu)
        {
            FromPdu(xmlId, pdu, pdu);
        }

        public _Data(int xmlId, PduInputStream pduType, PduInputStream pduValue)
        {
            FromPdu(xmlId, pduType, pduValue);
        }

        protected void FromPdu(int xmlId, PduInputStream pduType, PduInputStream pduValue)
        {
            this.xmlId = xmlId;
            tag = pduType.Read();
            switch (tag)
            {
                case 0:
                    value = new NULL(XMLParser.XMLNullData, pduValue);
                    break;
                case 1:
                    value = new _Array(XMLParser.XMLArray, pduType, pduValue);
                    break;
                case 2:
                    value = new _Structure(XMLParser.XMLStructure, pduType, pduValue);
                    break;
                case 3:
                    value = new _Boolean(XMLParser.XMLBool, pduValue);
                    break;
                case 4:
                    value = new BITSTRING(XMLParser.XMLBitString, pduValue);
                    break;
                case 5:
                    value = new _Integer32(XMLParser.XMLDoubleLong, pduValue);
                    break;
                case 6:
                    value = new _Unsigned32(XMLParser.XMLDoubleLongUnsigned, pduValue);
                    break;
                case 7:
                    value = new _FloatingPoint(XMLParser.XMLFloatingPoint, pduValue);
                    break;
                case 9:
                    value = new _OctetString(XMLParser.XMLOctetString, pduValue);
                    break;
                case 10:
                    value = new _VisibleString(XMLParser.XMLVisibleString, pduValue);
                    break;
                case 13:
                    value = new _Bcd(XMLParser.XMLBcd, pduValue);
                    break;
                case 15:
                    value = new _Integer8(XMLParser.XMLInteger, pduValue);
                    break;
                case 16:
                    value = new _Integer16(XMLParser.XMLLong, pduValue);
                    break;
                case 17:
                    value = new _Unsigned8(XMLParser.XMLUnsigned, pduValue);
                    break;
                case 18:
                    value = new _Unsigned16(XMLParser.XMLLongUnsigned, pduValue);
                    break;
                case 19:
                    if (pduValue != pduType)
                        throw new Exception("Compact Array are not allowed inside an other Compact Array");
                    value = new _CompactArray(XMLParser.XMLCompactArray, pduValue);
                    break;
                case 20:
                    value = new _Integer64(XMLParser.XMLLong64, pduValue);
                    break;
                case 21:
                    value = new _Unsigned64(XMLParser.XMLLong64Unsigned, pduValue);
                    break;
                case 22:
                    value = new _Enum(XMLParser.XMLEnum, pduValue);
                    break;
                case 23:
                    value = new _Float32(XMLParser.XMLFloat32, pduValue);
                    break;
                case 24:
                    value = new _Float64(XMLParser.XMLFloat64, pduValue);
                    break;
                case 25:
                    value = new _DateTime(XMLParser.XMLDateTime, pduValue);
                    break;
                case 26:
                    value = new _Date(XMLParser.XMLDate, pduValue);
                    break;
                case 27:
                    value = new _Time(XMLParser.XMLTime, pduValue);
                    break;
                case 255:
                    value = new NULL(XMLParser.XMLDontCare, pduValue);
                    break;
                default:
                    throw new XmlPduException("_Data (from pdu) : illegal tag " + tag.ToString());
            }
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            ToPdu(pdu, pdu);
        }
        public override void ToPdu(PduOutputStream pduTag, PduOutputStream pduValue)
        {
            pduTag.WriteByte((byte) tag);
            value.ToPdu(pduTag, pduValue);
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
                    this.pdus_.Add("NullData", value);
                    break;
                case 1:
                    this.pdus_.Add("Array", value);
                    break;
                case 2:
                    this.pdus_.Add("Structure", value);
                    break;
                case 3:
                    this.pdus_.Add("Bool", value);
                    break;
                case 4:
                    this.pdus_.Add("BitString", value);
                    break;
                case 5:
                    this.pdus_.Add("DoubleLong", value);
                    break;
                case 6:
                    this.pdus_.Add("DoubleLongUnsigned", value);
                    break;
                case 7:
                    this.pdus_.Add("FloatingPoint", value);
                    break;
                case 9:
                    this.pdus_.Add("OctetString", value);
                    break;
                case 10:
                    this.pdus_.Add("VisibleString", value);
                    break;
                case 13:
                    this.pdus_.Add("Bcd", value);
                    break;
                case 15:
                    this.pdus_.Add("Integer", value);
                    break;
                case 16:
                    this.pdus_.Add("Long", value);
                    break;
                case 17:
                    this.pdus_.Add("Unsigned", value);
                    break;
                case 18:
                    this.pdus_.Add("LongUnsigned", value);
                    break;
                case 20:
                    this.pdus_.Add("Long64", value);
                    break;
                case 21:
                    this.pdus_.Add("Long64Unsigned", value);
                    break;
                case 22:
                    this.pdus_.Add("Enum", value);
                    break;
                case 23:
                    this.pdus_.Add("Float32", value);
                    break;
                case 24:
                    this.pdus_.Add("Float64", value);
                    break;
                case 25:
                    this.pdus_.Add("DateTime", value);
                    break;
                case 26:
                    this.pdus_.Add("Date", value);
                    break;
                case 27:
                    this.pdus_.Add("Time", value);
                    break;
                case 255:
                    this.pdus_.Add("DontCare", value);
                    break;
                default:
                    throw new XmlPduException("_Data (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}