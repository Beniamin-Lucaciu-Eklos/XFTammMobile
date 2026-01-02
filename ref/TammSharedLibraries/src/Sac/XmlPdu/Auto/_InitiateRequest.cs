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
    class _InitiateRequest : CosemPduBase
    {


        public _OctetString DedicatedKey;

        public _Boolean ResponseAllowed;

        public _Integer8 ProposedQualityOfService;

        public _Unsigned8 ProposedDlmsVersionNumber;

        public _Conformance ProposedConformance;

        public _Unsigned16 ProposedMaxPduSize;


        public _InitiateRequest(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            // Optional
            if (parser.isStartTag(XMLParser.XMLDedicatedKey))
            {
                DedicatedKey = new _OctetString(XMLParser.XMLDedicatedKey, parser);
            }
            // Optional
            if (parser.isStartTag(XMLParser.XMLResponseAllowed))
            {
                ResponseAllowed = new _Boolean(XMLParser.XMLResponseAllowed, parser);
            }
            // Optional
            if (parser.isStartTag(XMLParser.XMLProposedQualityOfService))
            {
                ProposedQualityOfService = new _Integer8(XMLParser.XMLProposedQualityOfService, parser);
            }
            ProposedDlmsVersionNumber = new _Unsigned8(XMLParser.XMLProposedDlmsVersionNumber, parser);
            ProposedConformance = new _Conformance(XMLParser.XMLProposedConformance, parser);
            ProposedMaxPduSize = new _Unsigned16(XMLParser.XMLProposedMaxPduSize, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            // Optional
            if (DedicatedKey != null)
            {
                pdu.WriteByte((byte) 1);
                DedicatedKey.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
            // Optional
            if (ResponseAllowed != null)
            {
                pdu.WriteByte((byte) 1);
                ResponseAllowed.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
            // Optional
            if (ProposedQualityOfService != null)
            {
                pdu.WriteByte((byte) 1);
                ProposedQualityOfService.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
            ProposedDlmsVersionNumber.ToPdu(pdu);
            ProposedConformance.ToPdu(pdu);
            ProposedMaxPduSize.ToPdu(pdu);
        }

        public _InitiateRequest(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            // Optional
            if (pdu.Read() != 0)
                DedicatedKey = new _OctetString(XMLParser.XMLDedicatedKey, pdu);
            // Optional
            if (pdu.Read() != 0)
                ResponseAllowed = new _Boolean(XMLParser.XMLResponseAllowed, pdu);
            // Optional
            if (pdu.Read() != 0)
                ProposedQualityOfService = new _Integer8(XMLParser.XMLProposedQualityOfService, pdu);
            ProposedDlmsVersionNumber = new _Unsigned8(XMLParser.XMLProposedDlmsVersionNumber, pdu);
            ProposedConformance = new _Conformance(XMLParser.XMLProposedConformance, pdu);
            ProposedMaxPduSize = new _Unsigned16(XMLParser.XMLProposedMaxPduSize, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            // Optional
            if (DedicatedKey != null)
                DedicatedKey.ToXml(xml);
            // Optional
            if (ResponseAllowed != null)
                ResponseAllowed.ToXml(xml);
            // Optional
            if (ProposedQualityOfService != null)
                ProposedQualityOfService.ToXml(xml);
            ProposedDlmsVersionNumber.ToXml(xml);
            ProposedConformance.ToXml(xml);
            ProposedMaxPduSize.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("DedicatedKey", DedicatedKey);
            if (DedicatedKey != null)
                DedicatedKey.BuildPath();
            this.pdus_.Add("ResponseAllowed", ResponseAllowed);
            if (ResponseAllowed != null)
                ResponseAllowed.BuildPath();
            this.pdus_.Add("ProposedQualityOfService", ProposedQualityOfService);
            if (ProposedQualityOfService != null)
                ProposedQualityOfService.BuildPath();
            this.pdus_.Add("ProposedDlmsVersionNumber", ProposedDlmsVersionNumber);
            if (ProposedDlmsVersionNumber != null)
                ProposedDlmsVersionNumber.BuildPath();
            this.pdus_.Add("ProposedConformance", ProposedConformance);
            if (ProposedConformance != null)
                ProposedConformance.BuildPath();
            this.pdus_.Add("ProposedMaxPduSize", ProposedMaxPduSize);
            if (ProposedMaxPduSize != null)
                ProposedMaxPduSize.BuildPath();

        }
#endif

    }
}
