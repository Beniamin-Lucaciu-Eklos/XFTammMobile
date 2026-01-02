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
 class _DedSetRequest : CosemPduBase
    {
        public _SetRequest _setRequest;
        private SecurityMaterial securityMaterial;

        public _DedSetRequest(int xmlId, XMLParser parser, SecurityMaterial sm)
        {
            securityMaterial = sm;
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            _setRequest = new _SetRequest(XMLParser.XMLSetRequest, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }

        ///////DEBUG
        public _DedSetRequest(int xmlId, PduInputStream pdu, SecurityMaterial sm)
        {
            this.xmlId = xmlId;
            //il securityMaterial arriva dal protocollo. Dentro ci sono la encryption key, la authentication key, ed il
            //system title remoto. Il frame counter remoto invece devo agiornarlo adesso prima di chiamare la decrypt.

            //Lettura lunghezza
            //byte len = (byte)pdu.Read();
            //pdu.Position--;
            uint len = readLen(pdu, true); //dopo la lettura resetto la position dello stream

            securityMaterial = sm;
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

            byte[] uncrypted = securityMaterial.smDecrypt(cipherByteArray, KeyType.Dedicated);

            PduInputStream uncryptedPdu = new PduInputStream(uncrypted);

            //So che qui dentro c'è una _SetRequest. Quello che non mi è chiaro è se c'è anche il tag della _SetRequest. Per adesso suppongo di si
            //perchè nel green book pag 197 si dice che dentro la ded-APDU c'è la corrispondente APDU comprensiva del suo tag. 
            //E lo devo togliere! Perchè la _SetRequest non lo include.
            int tag = uncryptedPdu.Read();

            //value = new _SetRequest(XMLParser.XMLGetRequest, uncryptedPdu);
            _setRequest = new _SetRequest(XMLParser.XMLSetRequest, uncryptedPdu);
        }
        ///////DEBUG


        //public override void ToPdu(PduOutputStream pdu)
        //{
        //    if (securityMaterial != null)
        //    {
        //        //Ho già aggiunto il tag 0xD1
        //        pdu.WriteByte((byte)0); //placeHolder per la lunghezza
        //        int LengthIndex = (int)pdu.Length - 1;

        //        //aggiungo il security control 
        //        pdu.WriteByte(securityMaterial.localSecurityControl);

        //        //Aggiungo il Frame Counter
        //        for (int i = 0; i < 4; i++)
        //        {
        //            pdu.WriteByte((byte)((securityMaterial.localFrameCounter & (0x000000FF << 8 * (3 - i))) >> 8 * (3 - i)));
        //        }

        //        //Devo prendere l'array di bytes che costituisce la pdu da cifrare
        //        PduOutputStream userInfoPdu = new PduOutputStream();
        //        userInfoPdu.WriteByte((byte)0xC1); //Inserisco il tag della SetRequest
        //        _setRequest.ToPdu(userInfoPdu);

        //        byte[] pduBuffer = userInfoPdu.GetBuffer();
        //        byte[] userInfoByteArray = new byte[userInfoPdu.Length];
        //        Array.Copy(pduBuffer, userInfoByteArray, userInfoPdu.Length);

        //        byte[] encryptedUserInfo = securityMaterial.smEncrypt(userInfoByteArray, KeyType.Dedicated);

        //        for (int i = 0; i < encryptedUserInfo.Length; i++)
        //        {
        //            pdu.WriteByte(encryptedUserInfo[i]);
        //        }
        //        pdu.setValueAt(LengthIndex, (int)(pdu.Length - LengthIndex - 1));
        //    }
        //    else
        //    {
        //        throw new ArgumentException(String.Format("Missing security material"));
        //    }
        //}

        public override void ToPdu(PduOutputStream pdu)
        {
            if (securityMaterial != null)
            {
                //Ho già aggiunto il tag 0xD1
                //pdu.WriteByte((byte)0); //placeHolder per la lunghezza
                //int LengthIndex = (int)pdu.Length - 1;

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
                userInfoPdu.WriteByte((byte)0xC1); //Inserisco il tag della SetRequest
                _setRequest.ToPdu(userInfoPdu);

                byte[] pduBuffer = userInfoPdu.GetBuffer();
                byte[] userInfoByteArray = new byte[userInfoPdu.Length];
                Array.Copy(pduBuffer, userInfoByteArray, userInfoPdu.Length);

                byte[] encryptedUserInfo = securityMaterial.smEncrypt(userInfoByteArray, KeyType.Dedicated);

                for (int i = 0; i < encryptedUserInfo.Length; i++)
                {
                    tmpPdu.WriteByte(encryptedUserInfo[i]);
                }
                //pdu.setValueAt(LengthIndex, (int)(pdu.Length - LengthIndex - 1));
                writePdu(pdu);
            }
            else
            {
                throw new ArgumentException(String.Format("Missing security material"));
            }
        }

        //public _DedSetRequest(int xmlId, PduInputStream pdu)
        //{
        //    this.xmlId = xmlId;
        //    _setRequest = new _SetRequest(XMLParser.XMLSetRequest, pdu);
        //}

        //Vedi green book pag 197. dice che dentro la ded-setRequest c'è una setRequest
        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            _setRequest.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

    }
}
