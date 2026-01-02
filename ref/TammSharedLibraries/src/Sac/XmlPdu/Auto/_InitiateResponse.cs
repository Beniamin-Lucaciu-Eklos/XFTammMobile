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
    class _InitiateResponse : CosemPduBase
    {


        public _Integer8 NegotiatedQualityOfService;

        public _Unsigned8 NegotiatedDlmsVersionNumber;

        public _Conformance NegotiatedConformance;

        public _Unsigned16 NegotiatedMaxPduSize;

        public _ObjectName VaaName;


        public _InitiateResponse(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            // Optional
            if (parser.isStartTag(XMLParser.XMLNegotiatedQualityOfService))
            {
                NegotiatedQualityOfService = new _Integer8(XMLParser.XMLNegotiatedQualityOfService, parser);
            }
            NegotiatedDlmsVersionNumber = new _Unsigned8(XMLParser.XMLNegotiatedDlmsVersionNumber, parser);
            NegotiatedConformance = new _Conformance(XMLParser.XMLNegotiatedConformance, parser);
            NegotiatedMaxPduSize = new _Unsigned16(XMLParser.XMLNegotiatedMaxPduSize, parser);
            VaaName = new _ObjectName(XMLParser.XMLVaaName, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            // Optional
            if (NegotiatedQualityOfService != null)
            {
                pdu.WriteByte((byte) 1);
                NegotiatedQualityOfService.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
            NegotiatedDlmsVersionNumber.ToPdu(pdu);
            NegotiatedConformance.ToPdu(pdu);
            NegotiatedMaxPduSize.ToPdu(pdu);
            VaaName.ToPdu(pdu);
        }

        public _InitiateResponse(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            // Optional
            if (pdu.Read() != 0)
                NegotiatedQualityOfService = new _Integer8(XMLParser.XMLNegotiatedQualityOfService, pdu);
            NegotiatedDlmsVersionNumber = new _Unsigned8(XMLParser.XMLNegotiatedDlmsVersionNumber, pdu);
            NegotiatedConformance = new _Conformance(XMLParser.XMLNegotiatedConformance, pdu);
            NegotiatedMaxPduSize = new _Unsigned16(XMLParser.XMLNegotiatedMaxPduSize, pdu);
            VaaName = new _ObjectName(XMLParser.XMLVaaName, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            // Optional
            if (NegotiatedQualityOfService != null)
                NegotiatedQualityOfService.ToXml(xml);
            NegotiatedDlmsVersionNumber.ToXml(xml);
            NegotiatedConformance.ToXml(xml);
            NegotiatedMaxPduSize.ToXml(xml);
            VaaName.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("NegotiatedQualityOfService", NegotiatedQualityOfService);
            if (NegotiatedQualityOfService != null)
                NegotiatedQualityOfService.BuildPath();
            this.pdus_.Add("NegotiatedDlmsVersionNumber", NegotiatedDlmsVersionNumber);
            if (NegotiatedDlmsVersionNumber != null)
                NegotiatedDlmsVersionNumber.BuildPath();
            this.pdus_.Add("NegotiatedConformance", NegotiatedConformance);
            if (NegotiatedConformance != null)
                NegotiatedConformance.BuildPath();
            this.pdus_.Add("NegotiatedMaxPduSize", NegotiatedMaxPduSize);
            if (NegotiatedMaxPduSize != null)
                NegotiatedMaxPduSize.BuildPath();
            this.pdus_.Add("VaaName", VaaName);
            if (VaaName != null)
                VaaName.BuildPath();

        }
#endif

    }
}
