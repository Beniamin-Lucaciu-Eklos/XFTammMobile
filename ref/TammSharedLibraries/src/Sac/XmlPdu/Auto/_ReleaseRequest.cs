//**********************************************************************
//  DLMS/COSEM components
//
//  Simone RENZETTI
//  Maggio 2013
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
    class _ReleaseRequest : CosemPduBase
    {
        //int tag;
        byte? ReleaseRequestReason;
        _COSEMpdu UserInformation;

        public _ReleaseRequest(int xmlId, XMLParser parser)
        {
            int k;
            this.xmlId = xmlId;
            parser.next(); // skip start tag
            while (parser.token == XMLParser.xtStartTag)
            {
                k = parser.tag();
                switch (k)
                {
                    case XMLParser.XMLReleaseRequestReason:
                        ReleaseRequestReason = byte.Parse(parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString(), System.Globalization.NumberStyles.HexNumber);
                        parser.next();
                        break;
                    case XMLParser.XMLInitiateRequest:
                        UserInformation = new _COSEMpdu(XMLParser.XMLIgnore, parser);
                        break;

                    default:
                        XMLParser.unexpectedKeyword(k);
                        break;
                }
            }
            parser.xmlAssertStopTagAndNext(XMLParser.XMLReleaseRequest);
        }

        public _ReleaseRequest(int xmlId, PduInputStream pdu)
        {
            byte b;
            this.xmlId = xmlId;
            pdu.Read(); // Ignore total length
            while (pdu.RemainingBytes() > 0)
            {
                b = (byte)pdu.Read();
                b &= 0x1F; // Strip class and encoding rules
                switch (b)
                {
                    case 0:
                        // Reason
                        //pdu.Read(); // length
                        //pdu.Expect(2); //INTEGER
                        pdu.Read(); // INTEGER length
                        ReleaseRequestReason = (byte)pdu.Read();
                        break;
                    case 30:
                        pdu.Read(); // length
                        pdu.Expect(4); // octet string
                        pdu.Read(); // octet string length
                        UserInformation = new _COSEMpdu(XMLParser.XMLIgnore, pdu);
                        break;
                    default:
                        throw new XmlPduException("ReleaseRequest: unknown tag");
                }
            }
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            const int CONTEXT_SPECIFIC = 0x80;
            const int CONSTRUCTED_TYPE = 0x20;

            int LengthIndex, LengthIndex2, LengthIndex3;
            pdu.WriteByte((byte)0);// Dummy length MUST be <= 127
            LengthIndex = (int)pdu.Length - 1;

            if (ReleaseRequestReason.HasValue)
            {
                pdu.WriteByte((byte)(0 + CONTEXT_SPECIFIC));
                //pdu.WriteByte((byte)(3));   //Total lenght    #definito IMPLICITO quindi il tipo non deve essere spedito
                //pdu.WriteByte((byte)(2));   //Integer type
                pdu.WriteByte((byte)(1));   //Data lenght
                pdu.WriteByte(ReleaseRequestReason.Value);   //Data
            }

            // User information
            if (UserInformation != null)
            {
                pdu.WriteByte((byte) (CONTEXT_SPECIFIC + CONSTRUCTED_TYPE + 30));
                pdu.WriteByte((byte)0);
                LengthIndex2 = (int)pdu.Length - 1;
                pdu.WriteByte((byte)4);
                pdu.WriteByte((byte)0);
                LengthIndex3 = (int)pdu.Length - 1;
                UserInformation.ToPdu(pdu);
                pdu.setValueAt(LengthIndex2, (int)(pdu.Length - LengthIndex2 - 1));
                pdu.setValueAt(LengthIndex3, (int)(pdu.Length - LengthIndex3 - 1));
            }

            pdu.setValueAt(LengthIndex, (int)(pdu.Length - LengthIndex - 1));
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(XMLParser.XMLReleaseRequest);
            xml.incIndent();
            if (ReleaseRequestReason.HasValue)
                xml.emitTagAttrLine(XMLParser.XMLReleaseRequestReason, XMLParser.XMLValue, new StringBuilder(ReleaseRequestReason.Value.ToString("X2")), 1);
            if (UserInformation != null)
                UserInformation.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(XMLParser.XMLReleaseRequest);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            throw new Exception("Non ancora implementato!");
        }
#endif

    }
}
