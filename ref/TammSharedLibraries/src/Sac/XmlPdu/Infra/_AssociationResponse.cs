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
// 29/03/2018 Simone    Gestione Responding-AP-Title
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
    class _AssociationResponse : CosemPduBase
    {

        public StringBuilder ProtocolVersion, ApplicationContextName, ResponderACSERequirement,
                MechanismName, RespondingAuthenticationValue; 
        
        public StringBuilder RespondingApTitle;
        //public byte[] respondingApTitle;
        public int ResultSourceDiagnosticService, ResultSourceDiagnosticValue,
                AssociationResult;

        public const int AcseServiceUser = 0;
        public const int AcseServiceProvider = 1;

        _COSEMpdu UserInformation;

        public _AssociationResponse(int xmlId, XMLParser parser, SecurityMaterial sm)
        {
            int k, k2;
            this.xmlId = xmlId;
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

                    case XMLParser.XMLAssociationResult:
                        AssociationResult = parser
                                .xmlGetAttributeIntValue(XMLParser.XMLValue);
                        parser.next();
                        break;

                    case XMLParser.XMLRespondingAuthenticationValue:
                        RespondingAuthenticationValue = new StringBuilder();
                        RespondingAuthenticationValue.Append(Misc.hexStrToVisibleStr(parser.xmlGetAttributeValue(XMLParser.XMLValue)));
                        parser.next();
                        break;

                    case XMLParser.XMLResponderACSERequirement:
                        ResponderACSERequirement = new StringBuilder();
                        ResponderACSERequirement.Append(parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString());
                        parser.next();
                        break;

                    case XMLParser.XMLResultSourceDiagnostic:
                        parser.next(); // skip start tag
                        if (parser.token == XMLParser.xtStartTag)
                        {
                            k2 = parser.tag();
                            switch (k2)
                            {
                                case XMLParser.XMLAcseServiceUser:
                                    ResultSourceDiagnosticService = AcseServiceUser;
                                    break;

                                case XMLParser.XMLAcseServiceProvider:
                                    ResultSourceDiagnosticService = AcseServiceProvider;
                                    break;

                                default:
                                    XMLParser.unexpectedKeyword(k2);
                                    break;
                            }
                            ResultSourceDiagnosticValue = parser.xmlGetAttributeIntValue(XMLParser.XMLValue);
                            parser.next();
                            parser.xmlAssertStopTagAndNext(XMLParser.XMLResultSourceDiagnostic);
                        }
                        break;

                    case XMLParser.XMLInitiateResponse:
                        UserInformation = new _COSEMpdu(XMLParser.XMLIgnore, parser);
                        break;

                    case XMLParser.XMLGloInitiateResponse:
                        UserInformation = new _COSEMpdu(XMLParser.XMLIgnore, parser, sm);  //Perfetto!!                        
                        break;

                    case XMLParser.XMLRespondingApTitle:
                        RespondingApTitle = new StringBuilder();
                        RespondingApTitle.Append(parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString());
                        parser.next();
                        sm.localSystemTitle = Misc.hexStrToByteArray(RespondingApTitle);
                        break;

                    default:
                        XMLParser.unexpectedKeyword(k);
                        break;
                }
            }
            parser.xmlAssertStopTagAndNext(XMLParser.XMLAssociationResponse);

        }

        public override void ToPdu(PduOutputStream pdu)
        {
            int LengthIndex, LengthIndex2, LengthIndex3;
            pdu.WriteByte((byte)0); // Length
            LengthIndex = (int)pdu.Length - 1;

            if (ProtocolVersion != null)
            {
                pdu.WriteByte((byte)0x80);
                Misc.encodeBitStringByteStr(ProtocolVersion, pdu, false);
            }

            // Application context name
            pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 1);
            pdu.WriteByte((byte)0);
            LengthIndex2 = (int)pdu.Length - 1;
            Misc.encodeObjectByteStr(ApplicationContextName, pdu, true);
            pdu.setValueAt(LengthIndex2, (int)(pdu.Length - LengthIndex2 - 1));

            // Result
            pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 2);
            pdu.WriteByte((byte)3); // Length of tagged component
            pdu.WriteByte((byte)2); // Integer
            pdu.WriteByte((byte)1); // Length of result field
            pdu.WriteByte((byte)AssociationResult);

            // Result source diagnostic
            pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 3);
            pdu.WriteByte((byte)5); // Length of tagged component
            switch (ResultSourceDiagnosticService)
            {
                case AcseServiceUser:
                    pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 1);
                    break;

                case AcseServiceProvider:
                    pdu.WriteByte((byte)0x80 /* Constructed */+ 0x20 /* Constructed */+ 2);
                    break;

                default:
                    throw new XmlPduException("AssociationResponse::ToPdu");
            }
            pdu.WriteByte((byte)3); // Length of tagged component
            pdu.WriteByte((byte)2); // integer
            pdu.WriteByte((byte)1); // Length of field
            pdu.WriteByte((byte)ResultSourceDiagnosticValue);

            if (ResponderACSERequirement != null)
            {
                pdu.WriteByte((byte)0x80 + 8);
                Misc.encodeBitStringByteStr(ResponderACSERequirement, pdu, false);
            }

            if (MechanismName != null)
            {
                pdu.WriteByte((byte)0x80 + 9);
                Misc.encodeObjectByteStr(MechanismName, pdu, false);
            }

            if (RespondingApTitle != null)
            {
                pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 4);
                pdu.WriteByte((byte)10); // Length of tagged component
                pdu.WriteByte((byte)4); // string
                pdu.WriteByte((byte)8); // Length of field
                foreach (var item in Misc.hexStrToByteArray(RespondingApTitle))
                {
                    pdu.WriteByte((byte)item);
                }
            }

            if (RespondingAuthenticationValue != null)
            {
                pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 10);
                pdu.WriteByte((byte)0);
                LengthIndex2 = (int)pdu.Length - 1;
                pdu.WriteByte((byte)0x80 /* Context */+ 0);
                Misc.encodeGraphicByteStr(RespondingAuthenticationValue, pdu, false);
                pdu.setValueAt(LengthIndex2, (int)(pdu.Length - LengthIndex2 - 1));
            }

            pdu.WriteByte((byte)0x80 /* Context */+ 0x20 /* Constructed */+ 30);
            pdu.WriteByte((byte)0);
            LengthIndex2 = (int)pdu.Length - 1;
            pdu.WriteByte((byte)4); // Octet string
            pdu.WriteByte((byte)0);
            LengthIndex3 = (int)pdu.Length - 1;
            UserInformation.ToPdu(pdu);
            pdu.setValueAt(LengthIndex2, (int)(pdu.Length - LengthIndex2 - 1));
            pdu.setValueAt(LengthIndex3, (int)(pdu.Length - LengthIndex3 - 1));
            pdu.setValueAt(LengthIndex, (int)(pdu.Length - LengthIndex - 1));
        }

        public _AssociationResponse(int xmlId, PduInputStream pdu, SecurityMaterial sm)
        {
            int b;
            this.xmlId = xmlId;
            //pdu.Read(); // Ignore total length
            int len = Misc.decodeVarLength(pdu);
            while (pdu.RemainingBytes() > 0)
            {
                b = pdu.Read();
                b &= 0x1F; // Strip class bits and encoding rules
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

                    case 2:
                        // Association result
                        pdu.Expect(3); // Ignore length (3)
                        pdu.Expect(2); // Ignore integer tag (2)
                        pdu.Expect(1); // Ignore length (1)
                        AssociationResult = pdu.Read();
                        break;

                    case 3:
                        // AssociationSourceDiagnostic
                        pdu.Expect(5); // Ignore length (5)
                        b = pdu.Read();
                        pdu.Expect(3); // Length
                        pdu.Expect(2); // Integer
                        pdu.Expect(1); // Length
                        if ((b & 3) == 1)
                            ResultSourceDiagnosticService = AcseServiceUser;
                        else
                            ResultSourceDiagnosticService = AcseServiceProvider;
                        ResultSourceDiagnosticValue = pdu.Read();
                        break;

                    //Francesco: aggiunto per HLS e cifratura
                    case 4:
                        //Responding AP title
                        //la lunghezza del System title è di 8 bytes. È fissa, qindi posso saltare la lettura dei bytes che indicano le lunghezze.
                        pdu.Expect(10);
                        //di sicuro è una octet string...
                        pdu.Expect(4);
                        //la lunghezza del system title è 8
                        pdu.Expect(8);
                        byte[] respApTitle = new byte[8];
                        for (int i = 0; i < 8; i++)
                        {
                            respApTitle[i] = Convert.ToByte(pdu.ReadByte());
                        }
                        RespondingApTitle = Misc.byteArraytoHexStr(respApTitle);

                        //Forse anche questo è inutile, perchè posso leggerlo anche fuori dalla libreria
                        if (sm != null)
                            sm.remoteSystemTitle = respApTitle;
                        break;

                    case 8:
                        // ACSERequirement
                        ResponderACSERequirement = Misc.decodeBERBitStringHexStr(pdu);
                        break;

                    case 9:
                        // MechanismName
                        MechanismName = Misc.decodeObjectStr(pdu, false);
                        break;

                    case 10:
                        // AuthenticationValue
                        pdu.Read(); // Ignore length
                        pdu.Expect(0x80); // Graphic string
                        RespondingAuthenticationValue = Misc.decodeGraphicByteStringStr(pdu);
                        //Questo di fatto è inutile, perchè posso leggerlo anche fuori dalla libreria
                        if (sm != null) //Genera eccezione in una LLS con EDMI
                            sm.stoc = Misc.hexStrToByteArray(Misc.visibleStrtoHexStr(RespondingAuthenticationValue));
                        break;

                    case 30:
                        pdu.Read(); // length
                        pdu.Expect(4); // octet string
                        pdu.Read(); // octet string length
                        UserInformation = new _COSEMpdu(XMLParser.XMLIgnore, pdu, sm);
                        break;

                    default:
                        throw new XmlPduException("AssociationResponse: unknown tag " + b);
                }
            }
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(XMLParser.XMLAssociationResponse);
            xml.incIndent();
            if (ProtocolVersion != null)
                xml.emitTagAttrLine(XMLParser.XMLProtocolVersion, XMLParser.XMLValue, ProtocolVersion, 1);
            if (ApplicationContextName != null)
                xml.emitTagAttrLine(XMLParser.XMLApplicationContextName, XMLParser.XMLValue, ApplicationContextName, 1);

            //Francesco: aggiunto per HLS e cifratura
            if (RespondingApTitle != null)
            {
                xml.emitTagAttrLine(XMLParser.XMLRespondingApTitle, XMLParser.XMLValue, RespondingApTitle, 1);
            }
            //Francesco: aggiunto per HLS e cifratura

            if (ResponderACSERequirement != null)
                xml.emitTagAttrLine(XMLParser.XMLResponderACSERequirement, XMLParser.XMLValue, ResponderACSERequirement, 1);
            if (MechanismName != null)
                xml.emitTagAttrLine(XMLParser.XMLMechanismName, XMLParser.XMLValue, MechanismName, 1);
            if (RespondingAuthenticationValue != null)
                xml.emitTagAttrLine(XMLParser.XMLRespondingAuthenticationValue, XMLParser.XMLValue, Misc.visibleStrtoHexStr(RespondingAuthenticationValue), 1);

            xml.emitTagAttrLine(XMLParser.XMLAssociationResult, XMLParser.XMLValue, new StringBuilder(Misc.byteToHex((byte)AssociationResult)), 1);

            xml.xmlOpenTagLn(XMLParser.XMLResultSourceDiagnostic);
            xml.incIndent();
            switch (ResultSourceDiagnosticService)
            {
                case AcseServiceUser:
                    xml.emitTagAttrLine(XMLParser.XMLAcseServiceUser, XMLParser.XMLValue, new StringBuilder(Misc.byteToHex((byte)ResultSourceDiagnosticValue)), 1);
                    break;
                case AcseServiceProvider:
                    xml.emitTagAttrLine(XMLParser.XMLAcseServiceProvider, XMLParser.XMLValue, new StringBuilder(Misc.byteToHex((byte)ResultSourceDiagnosticValue)), 1);
                    break;
            }
            xml.decIndent();
            xml.xmlCloseTagLn(XMLParser.XMLResultSourceDiagnostic);

            ////Francesco: aggiunto per HLS e cifratura
            //if (RespondingApTitle != null)
            //{
            //    //xml.emitTagAttrLine(XMLParser.XMLRespondingApTitle,
            //    //        XMLParser.XMLValue, Misc.visibleStrtoHexStr(RespondingApTitle),
            //    //        1);
            //    xml.emitTagAttrLine(XMLParser.XMLRespondingApTitle, XMLParser.XMLValue, RespondingApTitle, 1);
            //}
            //else
            //{
            //    Console.WriteLine(string.Format("RespondingApTitle == null!!!!"));
            //}
            ////Francesco: aggiunto per HLS e cifratura
            
            if (UserInformation != null)
                UserInformation.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(XMLParser.XMLAssociationResponse);
        }
    }
}
