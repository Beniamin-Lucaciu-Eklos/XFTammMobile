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
using System.IO;

namespace ICube.XmlPdu.Auto
{
    using ICube.XmlPdu.Infra;

#if(ALLPUBLIC)
    public
#else
    internal
#endif
    class _GeneralCipheredPDU : CosemPduBase
    {
        int tag;
        CosemPduBase value;
        _OctetString systemTitle;
        private SecurityMaterial securityMaterial;
        private KeyType keyType = KeyType.Dedicated;

        public _GeneralCipheredPDU(int xmlId, XMLParser parser, SecurityMaterial sm)
        {
            securityMaterial = sm;
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                if (xmlId == XMLParser.XMLGloGeneral)
                {
                    keyType = KeyType.Global;
                }
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLOctetString))
            {
                systemTitle = new _OctetString(XMLParser.XMLOctetString, parser);
            }

            while (true)
            {
                if (parser.isStartTag(XMLParser.XMLGetRequest))
                {
                    tag = 192;
                    value = new _GetRequest(XMLParser.XMLGetRequest, parser);
                    break;
                }

                if (parser.isStartTag(XMLParser.XMLGetResponse))
                {
                    tag = 196;
                    value = new _GetResponse(XMLParser.XMLGetResponse, parser);
                    break;
                }

                if (parser.isStartTag(XMLParser.XMLSetRequest))
                {
                    tag = 193;
                    value = new _SetRequest(XMLParser.XMLSetRequest, parser);
                    break;
                }
                                 
                if (parser.isStartTag(XMLParser.XMLSetResponse))
                {
                    tag = 197;
                    value = new _SetResponse(XMLParser.XMLSetResponse, parser);
                    break;
                }
                                 
                if (parser.isStartTag(XMLParser.XMLActionRequest))
                {
                    tag = 195;
                    value = new _ActionRequest(XMLParser.XMLActionRequest, parser);
                    break;
                }
                                 
                if (parser.isStartTag(XMLParser.XMLActionResponse))
                {
                    tag = 199;
                    value = new _ActionResponse(XMLParser.XMLActionResponse, parser);
                    break;
                }

                if (parser.isStartTag(XMLParser.XMLDataNotification))
                {
                    tag = 15;
                    value = new _DataNotification(XMLParser.XMLDataNotification, parser);
                    break;
                }

                if (parser.isStartTag(XMLParser.XMLEventNotificationRequest))
                {
                    tag = 194;
                    value = new _EventNotificationRequest(XMLParser.XMLEventNotificationRequest, parser);
                    break;
                }
                throw (new XmlPduException("_GloGeneral: illegal choice"));
            }

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }

        public _GeneralCipheredPDU(int xmlId, PduInputStream pdu, SecurityMaterial sm)
        {
            this.xmlId = xmlId;
            if (xmlId == XMLParser.XMLGloGeneral)
            {
                keyType = KeyType.Global;
            }

            //Devo considerare uno 0 ad indicare la stringa di lunghezza 0 che dovrebbe 
            //contenere il system-title che i realtà non viene trasmesso. 
            //Vedi UNI/TS 11291-11-2 e Green Book Edition 7.0, Amendment 3
            systemTitle = new _OctetString(XMLParser.XMLOctetString, pdu);

            //Lettura lunghezza
            //byte len = (byte)pdu.Read();
            //pdu.Position--;
            uint len = readLen(pdu, true); //dopo la lettura resetto la position dello stream

            securityMaterial = sm;
            if (systemTitle.Value.Length > 0)
                securityMaterial.remoteSystemTitle = systemTitle.Value;

            byte[] dedRequest = new _OctetString(XMLParser.XMLRawData, pdu).Value;
            securityMaterial.remoteSecurityControl = dedRequest[0];
            securityMaterial.remoteFrameCounter = SecurityMaterial.ByteArrayToUint(dedRequest, 1, 4);

            //Lunghezza della parte cifrata ed authentication tag: lunghezza totale -1 (security control)  -4 (frameCounter). L'authenticatin tag deve restare;
            int cipherLen = (int)(len - 1 - 4);
            if (cipherLen < 0)
            {
                throw new IndexOutOfRangeException("Errore nella lunghezza della parte cifrata");
            }

            byte[] cipherByteArray = new byte[cipherLen];
            Array.Copy(dedRequest, 5, cipherByteArray, 0, cipherLen);
            string cipherText = SecurityMaterial.ByteArrayToString(cipherByteArray);

            byte[] uncrypted = securityMaterial.smDecrypt(cipherByteArray, keyType);

            PduInputStream uncryptedPdu = new PduInputStream(uncrypted);


            int tag = uncryptedPdu.Read();

            switch (tag)
            {
                case 192:
                    value = new _GetRequest(XMLParser.XMLGetRequest, uncryptedPdu);
                    break;

                case 196:
                    value = new _GetResponse(XMLParser.XMLGetResponse, uncryptedPdu);
                    break;

                case 193:
                    value = new _SetRequest(XMLParser.XMLSetRequest, uncryptedPdu);
                    break;
                    
                case 197:
                    value = new _SetResponse(XMLParser.XMLSetResponse, uncryptedPdu);
                    break;

                case 195:
                    value = new _ActionRequest(XMLParser.XMLActionRequest, uncryptedPdu);
                    break;

                case 199:
                    value = new _ActionResponse(XMLParser.XMLActionResponse, uncryptedPdu);
                    break;

                case 15:
                    value = new _DataNotification(XMLParser.XMLDataNotification, uncryptedPdu);
                    break;

                case 194:
                    value = new _EventNotificationRequest(XMLParser.XMLEventNotificationRequest, uncryptedPdu);
                    break;

                default:
                    throw new XmlPduException("_GloGeneral (from pdu) : illegal tag " + tag.ToString());
            }
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            if (securityMaterial != null)
            {
                tmpPdu = new MemoryStream();
                //aggiungo il security control 
                tmpPdu.WriteByte(securityMaterial.localSecurityControl);

                //Aggiungo il Frame Counter
                for (int i = 0; i < 4; i++)
                {
                    tmpPdu.WriteByte((byte)((securityMaterial.localFrameCounter & (0x000000FF << 8 * (3 - i))) >> 8 * (3 - i)));
                }

                //Devo prendere l'array di bytes che costituisce la pdu da cifrare
                PduOutputStream userInfoPdu = new PduOutputStream();
                userInfoPdu.WriteByte((byte)tag); 
                value.ToPdu(userInfoPdu);

                byte[] userInfoByteArray = userInfoPdu.ToArray();

                byte[] encryptedUserInfo = securityMaterial.smEncrypt(userInfoByteArray, keyType);

                for (int i = 0; i < encryptedUserInfo.Length; i++)
                {
                    tmpPdu.WriteByte(encryptedUserInfo[i]);
                }
                //Aggiungoe uno 0 ad indicare la stringa di lunghezza 0 che dovrebbe 
                //contenere il system-title che i realtà non viene trasmesso.
                //Aggiungo lo 0 a pdw e non a TmpPdu perchè lo 0 deve andare prima della lunghezza.
                //Vedi UNI/TS 11291-11-2 e Green Book Edition 7.0, Amendment 3
                systemTitle.ToPdu(pdu);
                writePdu(pdu);
            }
            else
            {
                throw new ArgumentException(String.Format("Missing security material"));
            }
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            if (xmlId != XMLParser.XMLIgnore)
            {
                xml.xmlOpenTagLn(xmlId);
                    xml.incIndent();
                    systemTitle.ToXml(xml);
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
                    this.pdus_.Add("GetRequestNormal", value);
                    break;
                case 2:
                    this.pdus_.Add("GetRequestForNextDataBlock", value);
                    break;
                case 3:
                    this.pdus_.Add("GetRequestWithList", value);
                    break;
                default:
                    throw new XmlPduException("_GetRequest (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}