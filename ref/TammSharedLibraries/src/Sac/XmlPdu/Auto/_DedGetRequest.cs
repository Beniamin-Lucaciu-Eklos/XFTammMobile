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
 class _DedGetRequest : CosemPduBase
    {
        public _GetRequest _getRequest;
        private SecurityMaterial securityMaterial;

        public _DedGetRequest(int xmlId, XMLParser parser, SecurityMaterial sm)
        {
            securityMaterial = sm;
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            _getRequest = new _GetRequest(XMLParser.XMLGetRequest, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        ///////DEBUG
        //Il security material 
        //public SecurityMaterial secMaterial
        //{
        //    get { return securityMaterial; }
        //}

        ///////DEBUG
        public _DedGetRequest(int xmlId, PduInputStream pdu, SecurityMaterial sm)
        {
            this.xmlId = xmlId;
            //il securityMaterial arriva dal protocollo. Dentro ci sono la encryption key, la authentication key, ed il
            //system title remoto. Il frame counter remoto invece devo aggiornarlo adesso prima di chiamare la decrypt.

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

            //So che qui dentro c'è una _GetRequest. Quello che non mi è chiaro è se c'è anche il tag della _GetRequest. Per adesso suppongo di si
            //perchè nel green book pag 197 si dice che dentro la ded-APDU c'è la corrispondente APDU comprensiva del suo tag. 
            //E lo devo togliere! Perchè la _GetRequest non lo include.
            int tag = uncryptedPdu.Read();

            //value = new _GetRequest(XMLParser.XMLGetRequest, uncryptedPdu);
            _getRequest = new _GetRequest(XMLParser.XMLGetRequest, uncryptedPdu);
        }
        ///////DEBUG


        //public override void ToPdu(PduOutputStream pdu)
        //{
        //    if (securityMaterial != null)
        //    {
        //        //Ho già aggiunto il tag 0xD0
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
        //        userInfoPdu.WriteByte((byte)0xC0); //Inserisco il tag della GetRequest
        //        _getRequest.ToPdu(userInfoPdu);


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

        //Modificata per codificare la lunghezza delle richieste su più di un byte
        public override void ToPdu(PduOutputStream pdu)
        {
            if (securityMaterial != null)
            {

                //Ho già aggiunto il tag 0xD0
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
                userInfoPdu.WriteByte((byte)0xC0); //Inserisco il tag della GetRequest
                _getRequest.ToPdu(userInfoPdu);


                //byte[] pduBuffer = userInfoPdu.GetBuffer();
                //byte[] userInfoByteArray = new byte[userInfoPdu.Length];
                //Array.Copy(pduBuffer, userInfoByteArray, userInfoPdu.Length);

                byte[] userInfoByteArray = userInfoPdu.ToArray();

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

        //public _DedGetRequest(int xmlId, PduInputStream pdu)
        //{
        //    this.xmlId = xmlId;
        //    _getRequest = new _GetRequest(XMLParser.XMLGetRequest, pdu);
        //}

        //Vedi green book pag 197. dice che dentro la ded-getRequest c'è una getRequest
        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            _getRequest.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

    }
}
