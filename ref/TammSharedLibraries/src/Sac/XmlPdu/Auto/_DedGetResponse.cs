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
 
    class _DedGetResponse : CosemPduBase
    {
        //public _GetResponse _getResponse;
        CosemPduBase value;

        //Il security material 
        private SecurityMaterial securityMaterial = null;
        public SecurityMaterial secMaterial
        {
            get { return securityMaterial; }
        }

        public _DedGetResponse(int xmlId, PduInputStream pdu, ref SecurityMaterial sm)
        {
            this.xmlId = xmlId;
            //il securityMaterial arriva dal protocollo. Dentro ci sono la encryption key, la authentication key, ed il
            //system title remoto. Il frame counter remoto invece devo aggiornarlo adesso prima di chiamare la decrypt.
            
            //Lettura lunghezza
            //byte len = (byte)pdu.Read();
            //pdu.Position--;
            uint len = readLen(pdu, true); //dopo la lettura resetto la position dello stream

            securityMaterial = sm;
            byte[] dedResponse = new _OctetString(XMLParser.XMLRawData, pdu).Value;
            securityMaterial.remoteSecurityControl = dedResponse[0];
            securityMaterial.remoteFrameCounter = SecurityMaterial.ByteArrayToUint(dedResponse, 1, 4);

            //Lunghezza della parte cifrata ed authentication tag: lunghezza totale -1 (security control)  -4 (frameCounter). L'authenticatin tag deve restare;
            int cipherLen = (int)(len - 1 - 4);
            if (cipherLen < 0)
            {
                throw new IndexOutOfRangeException("Errore nella lunghezza della parte cifrata");
            }

            byte[] cipherByteArray = new byte[cipherLen];
            Array.Copy(dedResponse, 5, cipherByteArray, 0, cipherLen);
            string cipherText = SecurityMaterial.ByteArrayToString(cipherByteArray);

            byte[] uncrypted = securityMaterial.smDecrypt(cipherByteArray, KeyType.Dedicated);
            //Console.WriteLine(string.Format("_DedGetResponse: uncrypted = {0}", SecurityMaterial.ByteArrayToString(uncrypted)));

            PduInputStream uncryptedPdu = new PduInputStream(uncrypted);

            //So che qui dentro c'è una _GetResponse. Quello che non mi è chiaro è se c'è anche il tag della _GetResponse. Per adesso suppongo di si
            //perchè nel green book pag 197 si dice che dentro la ded-APDU c'è la corrispondente APDU comprensiva del suo tag. 
            //E lo devo togliere! Perchè la _GetResponse non lo include.
            int tag = uncryptedPdu.Read();

            //_getResponse = new _GetResponse(XMLParser.XMLGetResponse, uncryptedPdu);
            value = new _GetResponse(XMLParser.XMLGetResponse, uncryptedPdu);
        }

        //Questo metodo non mi servirà perchè difficilmente il SAC dovrà rispondere con una _DedGetResponse. 
        //Il SAC riceverà le _DedGetResponse dagli apparati e le dovrà capire.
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
        }


        //Vedi green book pag 197. dice che dentro la ded-GetResponse c'è una GetResponse
        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            //Qui devo decifrare prima di estrarre la _initiateResponse
            string receivedText = xml.buffer.ToString();
            //_getResponse.ToXml(xml);
            value.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }
    }
}
