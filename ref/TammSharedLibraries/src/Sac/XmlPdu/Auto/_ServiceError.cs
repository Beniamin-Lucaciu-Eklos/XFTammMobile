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
    class _ServiceError : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        public _ServiceError(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLApplicationReference))
            {
                tag = 0;
                value = new _ApplicationReference(XMLParser.XMLApplicationReference, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLHardwareResource))
            {
                tag = 1;
                value = new _HardwareResource(XMLParser.XMLHardwareResource, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLVdeStateError))
            {
                tag = 2;
                value = new _VdeStateError(XMLParser.XMLVdeStateError, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLService))
            {
                tag = 3;
                value = new _Service(XMLParser.XMLService, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDefinition))
            {
                tag = 4;
                value = new _Definition(XMLParser.XMLDefinition, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLAccess))
            {
                tag = 5;
                value = new _Access(XMLParser.XMLAccess, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLInitiate))
            {
                tag = 6;
                value = new _Initiate(XMLParser.XMLInitiate, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLLoadDataSet))
            {
                tag = 7;
                value = new _LoadDataSet(XMLParser.XMLLoadDataSet, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLTask))
            {
                tag = 9;
                value = new _Task(XMLParser.XMLTask, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLOtherError))
            {
                tag = 10;
                value = new _OtherError(XMLParser.XMLOtherError, parser);
            }
            else
                throw (new XmlPduException("_ServiceError: illegal choice"));

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _ServiceError(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 0:
                    value = new _ApplicationReference(XMLParser.XMLApplicationReference, pdu);
                    break;
                case 1:
                    value = new _HardwareResource(XMLParser.XMLHardwareResource, pdu);
                    break;
                case 2:
                    value = new _VdeStateError(XMLParser.XMLVdeStateError, pdu);
                    break;
                case 3:
                    value = new _Service(XMLParser.XMLService, pdu);
                    break;
                case 4:
                    value = new _Definition(XMLParser.XMLDefinition, pdu);
                    break;
                case 5:
                    value = new _Access(XMLParser.XMLAccess, pdu);
                    break;
                case 6:
                    value = new _Initiate(XMLParser.XMLInitiate, pdu);
                    break;
                case 7:
                    value = new _LoadDataSet(XMLParser.XMLLoadDataSet, pdu);
                    break;
                case 9:
                    value = new _Task(XMLParser.XMLTask, pdu);
                    break;
                case 10:
                    value = new _OtherError(XMLParser.XMLOtherError, pdu);
                    break;
                default:
                    throw new XmlPduException("_ServiceError (from pdu) : illegal tag " + tag.ToString());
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
                    this.pdus_.Add("ApplicationReference", value);
                    break;
                case 1:
                    this.pdus_.Add("HardwareResource", value);
                    break;
                case 2:
                    this.pdus_.Add("VdeStateError", value);
                    break;
                case 3:
                    this.pdus_.Add("Service", value);
                    break;
                case 4:
                    this.pdus_.Add("Definition", value);
                    break;
                case 5:
                    this.pdus_.Add("Access", value);
                    break;
                case 6:
                    this.pdus_.Add("Initiate", value);
                    break;
                case 7:
                    this.pdus_.Add("LoadDataSet", value);
                    break;
                case 9:
                    this.pdus_.Add("Task", value);
                    break;
                case 10:
                    this.pdus_.Add("OtherError", value);
                    break;
                default:
                    throw new XmlPduException("_ServiceError (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}