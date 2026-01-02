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
 class _GloInitiateRequest : CosemPduBase
    {
        public _InitiateRequest _initiateRequest;
        private SecurityMaterial securityMaterial;

        public _GloInitiateRequest(int xmlId, XMLParser parser, SecurityMaterial sm)
        {
            securityMaterial = sm;
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            _initiateRequest = new _InitiateRequest(XMLParser.XMLInitiateRequest, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }

        public override void ToPdu(PduOutputStream pdu)
        {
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
                userInfoPdu.WriteByte((byte)0x01); //Inserisco il tag della InitiateRequest
                _initiateRequest.ToPdu(userInfoPdu);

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

        //Originale
        //public _GloInitiateRequest(int xmlId, PduInputStream pdu)
        //{
        //    this.xmlId = xmlId;
        //    _initiateRequest = new _InitiateRequest(XMLParser.XMLInitiateRequest, pdu);
        //}

        //Modificato per poter decifrare anche la associationRequest
        public _GloInitiateRequest(int xmlId, PduInputStream pdu, SecurityMaterial sm)
        {
            this.xmlId = xmlId;

            //Lettura lunghezza
            byte len = (byte)pdu.Read();
            pdu.Position--;

            byte[] gloRequest = new _OctetString(XMLParser.XMLRawData, pdu).Value;
            sm.remoteSecurityControl = gloRequest[0];
            sm.remoteFrameCounter = SecurityMaterial.ByteArrayToUint(gloRequest, 1, 4);

            //Lunghezza della parte cifrata ed authentication tag: lunghezza totale -1 (security control)  -4 (frameCounter). L'authenticatin tag deve restare;
            int cipherLen = len - 1 - 4;
            if (cipherLen < 0)
            {
                throw new IndexOutOfRangeException("Errore nella lunghezza della parte cifrata");
            }

            byte[] cipherByteArray = new byte[cipherLen];
            Array.Copy(gloRequest, 5, cipherByteArray, 0, cipherLen);
            string cipherText = SecurityMaterial.ByteArrayToString(cipherByteArray);

            byte[] uncrypted = sm.smDecrypt(cipherByteArray, KeyType.Global);
            string uncryptedString = SecurityMaterial.ByteArrayToString(uncrypted); //per debug
            PduInputStream uncryptedPdu = new PduInputStream(uncrypted);

            //So che qui dentro c'è una _InitiateRequest. Quello che non mi è chiaro è se c'è anche il tag della _InitiateRequest. Per adesso suppongo di si
            //perchè nel green book pag 197 si dice che dentro la ded-APDU c'è la corrispondente APDU comprensiva del suo tag. 
            //E lo devo togliere! Perchè la _InitiateRequest non lo include.
            int tag = uncryptedPdu.Read();
            _initiateRequest = new _InitiateRequest(XMLParser.XMLInitiateRequest, uncryptedPdu);
        }

        //Vedi green book pag 197. dice che dentro la glo-initiateRequest c'è una initiateRequest
        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            _initiateRequest.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

    }
}
