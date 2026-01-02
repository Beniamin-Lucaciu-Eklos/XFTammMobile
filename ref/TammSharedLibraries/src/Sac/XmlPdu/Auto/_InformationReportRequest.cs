//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_Sequence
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
    class _InformationReportRequest : CosemPduBase
    {


        public _OctetString CurrentTime;

        public _ListOfVariableAccessSpecifications ListOfVariableAccessSpecification;

        public _ListOfData ListOfData;


        public _InformationReportRequest(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            // Optional
            if (parser.isStartTag(XMLParser.XMLCurrentTime))
            {
                CurrentTime = new _OctetString(XMLParser.XMLCurrentTime, parser);
            }
            ListOfVariableAccessSpecification = new _ListOfVariableAccessSpecifications(XMLParser.XMLListOfVariableAccessSpecification, parser);
            ListOfData = new _ListOfData(XMLParser.XMLListOfData, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            // Optional
            if (CurrentTime != null)
            {
                pdu.WriteByte((byte) 1);
                CurrentTime.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
            ListOfVariableAccessSpecification.ToPdu(pdu);
            ListOfData.ToPdu(pdu);
        }

        public _InformationReportRequest(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            // Optional
            if (pdu.Read() != 0)
                CurrentTime = new _OctetString(XMLParser.XMLCurrentTime, pdu);
            ListOfVariableAccessSpecification = new _ListOfVariableAccessSpecifications(XMLParser.XMLListOfVariableAccessSpecification, pdu);
            ListOfData = new _ListOfData(XMLParser.XMLListOfData, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            // Optional
            if (CurrentTime != null)
                CurrentTime.ToXml(xml);
            ListOfVariableAccessSpecification.ToXml(xml);
            ListOfData.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("CurrentTime", CurrentTime);
            if (CurrentTime != null)
                CurrentTime.BuildPath();
            this.pdus_.Add("ListOfVariableAccessSpecification", ListOfVariableAccessSpecification);
            if (ListOfVariableAccessSpecification != null)
                ListOfVariableAccessSpecification.BuildPath();
            this.pdus_.Add("ListOfData", ListOfData);
            if (ListOfData != null)
                ListOfData.BuildPath();

        }
#endif

    }
}
