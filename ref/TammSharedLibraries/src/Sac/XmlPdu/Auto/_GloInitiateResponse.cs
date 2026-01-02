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
 
    class _GloInitiateResponse : CosemPduBase
    {
        public _InitiateResponse _initiateResponse;
        private SecurityMaterial securityMaterial;
        //CosemPduBase value;

        public _GloInitiateResponse(int xmlId, XMLParser parser, SecurityMaterial sm)
        {
            securityMaterial = sm;
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            _initiateResponse = new _InitiateResponse(XMLParser.XMLInitiateResponse, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }

        public _GloInitiateResponse(int xmlId, PduInputStream pdu, SecurityMaterial sm)
        {
            this.xmlId = xmlId; 
            //il securityMaterial arriva dal protocollo. Dentro ci sono la encryption key e la authentication key, ma mancano
            //il system title remoto ed il frame counter remoto. questi posso ricavarli da qui, dalla _GloInitiateResponse, 
            //ma poi devo fare in modo che queste informazioni ritornino fino al protocollo, altrimenti non potrè decifrare altri pacchetti.
            
            //Lettura lunghezza
            byte len = (byte)pdu.Read();
            pdu.Position--;

            //securityMaterial = sm;
            byte[] gloResponse = new _OctetString(XMLParser.XMLRawData, pdu).Value;
            sm.remoteSecurityControl = gloResponse[0];
            sm.remoteFrameCounter = SecurityMaterial.ByteArrayToUint(gloResponse, 1, 4);

            //Lunghezza della parte cifrata ed authentication tag: lunghezza totale -1 (security control)  -4 (frameCounter). L'authenticatin tag deve restare;
            int cipherLen = len - 1 - 4;
            if (cipherLen < 0)
            {
                throw new IndexOutOfRangeException("Errore nella lunghezza della parte cifrata");
            }

            byte[] cipherByteArray = new byte[cipherLen];
            Array.Copy(gloResponse, 5, cipherByteArray, 0, cipherLen);
            string cipherText = SecurityMaterial.ByteArrayToString(cipherByteArray);

            byte[] uncrypted = sm.smDecrypt(cipherByteArray, KeyType.Global);

            PduInputStream uncryptedPdu = new PduInputStream(uncrypted);

            //So che qui dentro c'è una _InitiateResponse. Quello che non mi è chiaro è se c'è anche il tag della _InitiateResponse. Per adesso suppongo di si
            //perchè nel green book pag 197 si dice che dentro la ded-APDU c'è la corrispondente APDU comprensiva del suo tag. 
            //E lo devo togliere! Perchè la _InitiateResponse non lo include.
            int tag = uncryptedPdu.Read();

            _initiateResponse = new _InitiateResponse(XMLParser.XMLInitiateResponse, uncryptedPdu);
            //value = new _InitiateResponse(XMLParser.XMLInitiateResponse, uncryptedPdu);
        }

        //Questo metodo non mi servirà perchè difficilmente il SAC dovrà rispondere con una _GloInitiateResponse. 
        //Il SAC riceverà le _GloInitiateResponse dagli apparati e le dovrà capire.
        public override void ToPdu(PduOutputStream pdu)
        {
            //if (securityMaterial != null)
            //{
            //    //Francesco TODO
            //}
            //else
            //{
            //    throw new ArgumentException(String.Format("Missing security material"));
            //}
            if (securityMaterial != null)
            {
                //Ho già aggiunto il tag 0x21
                pdu.WriteByte((byte)0); //placeHolder per la lunghezza
                int LengthIndex = (int)pdu.Length - 1;

                //aggiungo il security control 
                pdu.WriteByte(securityMaterial.localSecurityControl);

                //Aggiungo il Frame Counter
                for (int i = 0; i < 4; i++)
                {
                    pdu.WriteByte((byte)((securityMaterial.localFrameCounter & (0x000000FF << 8 * (3 - i))) >> 8 * (3 - i)));
                }

                //Devo prendere l'array di bytes che costituisce la pdu da cifrare
                PduOutputStream userInfoPdu = new PduOutputStream();
                userInfoPdu.WriteByte((byte)0x08); //Inserisco il tag della InitiateResponse
                _initiateResponse.ToPdu(userInfoPdu);

                byte[] pduBuffer = userInfoPdu.GetBuffer();
                byte[] userInfoByteArray = new byte[userInfoPdu.Length];
                Array.Copy(pduBuffer, userInfoByteArray, userInfoPdu.Length);

                byte[] encryptedUserInfo = securityMaterial.smEncrypt(userInfoByteArray, KeyType.Global);

                for (int i = 0; i < encryptedUserInfo.Length; i++)
                {
                    pdu.WriteByte(encryptedUserInfo[i]);
                }
                pdu.setValueAt(LengthIndex, (int)(pdu.Length - LengthIndex - 1));
            }
            else
            {
                throw new ArgumentException(String.Format("Missing security material"));
            }
        }


        //Vedi green book pag 197. dice che dentro la glo-initiateResponse c'è una initiateResponse
        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            //Qui devo decifrare prima di estrarre la _initiateResponse
            //string receivedText = xml.buffer.ToString();
            _initiateResponse.ToXml(xml);
            //value.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }
    }
}
