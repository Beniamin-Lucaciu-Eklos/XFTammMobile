//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
//  30-nov-09
//      implemented ProtocolVersion processing
//
// (C)Copyright 2004-2010
//
// 29/03/2018 Simone    Gestione Calling-AP-Title
//
//**********************************************************************

using System;
using System.Collections.Generic;
using System.Text;

namespace ICube.XmlPdu.Infra
{
    using ICube.XmlPdu.Auto;

#if(ALLPUBLIC)
    public
#else
    internal
#endif
    class _AssociationRequest : CosemPduBase
    {


        public StringBuilder ProtocolVersion, ApplicationContextName, SenderACSERequirements,
                MechanismName, CallingAuthenticationValue;
        _COSEMpdu UserInformation;
        
        //Francesco: aggiunti per HLS e cifratura
        public StringBuilder CallingApTitle;

        //Francesco: aggiunti per HLS e cifratura
        SecurityMaterial securityMaterial = null;

        //public _AssociationRequest(int xmlId, XMLParser parser)
        public _AssociationRequest(int xmlId, XMLParser parser, SecurityMaterial sm)
        {
            int k;
            this.xmlId = xmlId;
            this.securityMaterial = sm;
            parser.next(); // skip start tag
            while (parser.token == XMLParser.xtStartTag)
            {
                k = parser.tag();
                switch (k)
                {
                    case XMLParser.XMLProtocolVersion:
                        ProtocolVersion = new StringBuilder();
                        ProtocolVersion.Append(parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString());
                        parser.next();
                        break;

                    case XMLParser.XMLApplicationContextName:
                        ApplicationContextName = new StringBuilder();
                        ApplicationContextName.Append(parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString());
                        parser.next();
                        break;

                    case XMLParser.XMLMechanismName:
                        MechanismName = new StringBuilder();
                        MechanismName.Append(parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString());
                        parser.next();
                        break;

                    case XMLParser.XMLCallingAuthenticationValue:
                        CallingAuthenticationValue = new StringBuilder();
                        CallingAuthenticationValue.Append(Misc.hexStrToVisibleStr(parser.xmlGetAttributeValue(XMLParser.XMLValue)));
                        parser.next();
                        break;

                    case XMLParser.XMLSenderACSERequirements:
                        SenderACSERequirements = new StringBuilder();
                        SenderACSERequirements.Append(parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString());
                        parser.next();
                        break;

                    case XMLParser.XMLInitiateRequest:
                        UserInformation = new _COSEMpdu(XMLParser.XMLIgnore, parser);
                        break;

                    //Francesco: aggiunti per HLS e cifratura
                    case XMLParser.XMLCallingApTitle:
                        CallingApTitle = new StringBuilder();
                        CallingApTitle.Append(parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString());
                        parser.next();
                        sm.localSystemTitle = Misc.hexStrToByteArray(CallingApTitle);
                        break;

                    case XMLParser.XMLGloInitiateRequest:
                        UserInformation = new _COSEMpdu(XMLParser.XMLIgnore, parser, securityMaterial);  //Perfetto!!                        
                        break;
                    //Francesco: aggiunti per HLS e cifratura

                    default:
                        XMLParser.unexpectedKeyword(k);
                        break;
                }
            }
            parser.xmlAssertStopTagAndNext(XMLParser.XMLAssociationRequest);

        }

        public override void ToPdu(PduOutputStream pdu)
        {
            int LengthIndex, LengthIndex2, LengthIndex3;
            pdu.WriteByte((byte)0);// Dummy length MUST be <= 127
            LengthIndex = (int)pdu.Length - 1;

            if (ProtocolVersion != null)
            {
                pdu.WriteByte((byte)0x80);
                Misc.encodeBitStringByteStr(ProtocolVersion, pdu, false);
            }

            if (ApplicationContextName != null)
            {
                pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 1);
                pdu.WriteByte((byte)0);
                LengthIndex2 = (int)pdu.Length - 1;
                Misc.encodeObjectByteStr(ApplicationContextName, pdu, true);
                pdu.setValueAt(LengthIndex2, (int)(pdu.Length - LengthIndex2 - 1));
            }

            //Francesco: aggiunto per HLS e cifratura. La posizione è importante
            if (CallingApTitle != null)
            {
                pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 6);
                pdu.WriteByte((byte)0);
                LengthIndex2 = (int)pdu.Length - 1;
                pdu.WriteByte((byte)4); // Octet string

                //questo va bene se il callingAPTitle è memorizzato come stringa.
                //Ma EK280 lo memorizza come array di bytes non sempre codificabili in ASCII
                //pdu.WriteByte((byte)CallingApTitle.Length);
                //for (int i = 0; i < CallingApTitle.Length; i++)
                //{
                //    pdu.WriteByte((byte)CallingApTitle[i]);
                //}

                //Questo va bene se il callingAPtitle è memorizzato come array di bytes
                //non necessariamente codificabili in ASCII
                pdu.WriteByte((byte)(CallingApTitle.Length / 2));
                byte[] cat = SecurityMaterial.StringToByteArray(CallingApTitle.ToString());
                for (int i = 0; i < cat.Length; i++)
                {
                    pdu.WriteByte(cat[i]);
                }

                pdu.setValueAt(LengthIndex2, (int)(pdu.Length - LengthIndex2 - 1));

            }
            //Francesco: aggiunto per HLS e cifratura

            if (SenderACSERequirements != null)
            {
                pdu.WriteByte((byte)0x80 + 10);
                Misc.encodeBitStringByteStr(SenderACSERequirements, pdu, false);
            }

            if (MechanismName != null)
            {
                pdu.WriteByte((byte)0x80 + 11);
                Misc.encodeObjectByteStr(MechanismName, pdu, false);
            }

            if (CallingAuthenticationValue != null)
            {
                pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 12);
                pdu.WriteByte((byte)0);
                LengthIndex2 = (int)pdu.Length - 1;
                pdu.WriteByte((byte)0x80 /* Context */+ 0);
                Misc.encodeGraphicByteStr(CallingAuthenticationValue, pdu, false);
                pdu.setValueAt(LengthIndex2, (int)(pdu.Length - LengthIndex2 - 1));
            }

            // User information
            if (UserInformation != null)
            {
                pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 30);
                pdu.WriteByte((byte)0);
                LengthIndex2 = (int)pdu.Length - 1;
                pdu.WriteByte((byte)4);
                pdu.WriteByte((byte)0);
                LengthIndex3 = (int)pdu.Length - 1;
                UserInformation.ToPdu(pdu);
                pdu.setValueAt(LengthIndex2, (int)(pdu.Length - LengthIndex2 - 1));
                pdu.setValueAt(LengthIndex3, (int)(pdu.Length - LengthIndex3 - 1));                
            }
            else
                throw new XmlPduException("TAssociationRequest: missing user information");
            pdu.setValueAt(LengthIndex, (int)(pdu.Length - LengthIndex - 1));
        }

        public _AssociationRequest(int xmlId, PduInputStream pdu, SecurityMaterial sm)
        {
            byte b;
            this.xmlId = xmlId;
            //this.securityMaterial = sm;
            //pdu.Read(); // Ignore total length
            uint len = readLen(pdu, false); //dopo la lettura NON resetto la position dello stream
            while (pdu.RemainingBytes() > 0)
            {
                b = (byte)pdu.Read();
                b &= 0x1F; // Strip class and encoding rules
                switch (b)
                {
                    case 0:
                        // Protocol version
                        ProtocolVersion = Misc.decodeBERBitStringHexStr(pdu);
                        break;

                    case 1:
                        // Application context name
                        pdu.Read(); // Ignore length
                        ApplicationContextName = Misc.decodeObjectStr(pdu, true);
                        break;

                    //Francesco. Aggiunto per poter decifrare la association request
                    case 6:
                        // Calling AP title
                        pdu.Read(); // Ignore length
                        pdu.Expect(0x04); //Octet string
                        pdu.Expect(0x08); //uso expect solo perchè so che la lunghezza di un AP title è di 8 caratteri
                        sm.remoteSystemTitle = new byte[8];
                        for (int i = 0; i < 8; i++)
                        {
                            sm.remoteSystemTitle[i] = Convert.ToByte(pdu.ReadByte());
                        }
                        CallingApTitle = Misc.byteArraytoHexStr(sm.remoteSystemTitle);
                        break;

                    case 10:
                        // ACSE requirements
                        SenderACSERequirements = Misc.decodeBERBitStringHexStr(pdu);
                        break;

                    case 11:
                        // Mechanism name
                        MechanismName = Misc.decodeObjectStr(pdu, false);
                        break;

                    case 12:
                        // Authentication value
                        pdu.Read(); // Ignore length
                        pdu.Expect(0x80); // Graphic string
                        CallingAuthenticationValue = Misc.decodeGraphicByteStringStr(pdu);
                        break;

                    case 30:
                        pdu.Read(); // length
                        pdu.Expect(4); // octet string
                        pdu.Read(); // octet string length
                        UserInformation = new _COSEMpdu(XMLParser.XMLIgnore, pdu, sm);
                        break;
                    default:
                        throw new XmlPduException(string.Format("T_AssociationRequest: unknown tag 0x{0:X} at position {1}", b, pdu.Position));
                }
            }
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(XMLParser.XMLAssociationRequest);
            xml.incIndent();
            if (ProtocolVersion != null)
                xml.emitTagAttrLine(XMLParser.XMLProtocolVersion, XMLParser.XMLValue, ProtocolVersion, 1);
            if (ApplicationContextName != null)
                xml.emitTagAttrLine(XMLParser.XMLApplicationContextName, XMLParser.XMLValue, ApplicationContextName, 1);
            if (CallingApTitle != null)
                xml.emitTagAttrLine(XMLParser.XMLCallingApTitle, XMLParser.XMLValue, CallingApTitle, 1);
            if (SenderACSERequirements != null)
                xml.emitTagAttrLine(XMLParser.XMLSenderACSERequirements, XMLParser.XMLValue, SenderACSERequirements, 1);
            if (MechanismName != null)
                xml.emitTagAttrLine(XMLParser.XMLMechanismName, XMLParser.XMLValue, MechanismName, 1);
            if (CallingAuthenticationValue != null)
                xml.emitTagAttrLine(XMLParser.XMLCallingAuthenticationValue, XMLParser.XMLValue, Misc.visibleStrtoHexStr(CallingAuthenticationValue), 1);
            if (UserInformation != null)
                UserInformation.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(XMLParser.XMLAssociationRequest);
        }

    }
    
    
    enum ciphering
    {
        no_chiphering,
        global_ciphering,
        dedicated_ciphering
    }
}
