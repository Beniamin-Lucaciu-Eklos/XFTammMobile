using SACObjects.Abstractions;
using System;
using System.Globalization;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    /// <summary>
    /// Classe di utilita' con le informazioni estratte dal PDU
    /// del messaggio SMS 
    /// </summary>
    public class SMSPduInfo
    {
        public int pduIndex;
        public string strSenderNum;     // telefono da cui e' stato inviato il messaggio SMS
        public byte[] bySMSData;        // dati utente contenuti nel PDU
        public string Pdu;
        public string TextMessage;      //Riservato agli SMS di testo;
        public DateTime MsgReceivedDateTime;
    }

    public class ExtendedSmsPduInfo
    {
        public int extractionResultCode;
        public SMSPduInfo pduInfo;

        public ExtendedSmsPduInfo(int code, SMSPduInfo info)
        {
            extractionResultCode = code;
            pduInfo = info;
        }
    }

    public delegate void Feedback(bool sent, byte[] smsData);

    //Non usata
    ////Introduco una nuova classe per gestire gli SMS senza la callback di feedback ma con una WaitHandle (più comoda per non spezzare in due un metodo e renderlo talvolta più leggibile)
    //public class WaitingSmsToSendData : SmsToSendData
    //{
    //    public System.Threading.EventWaitHandle sentWaitHandle { get; protected set; }
    //    public bool bResult { get; protected set; }
    //    public WaitingSmsToSendData(string PhoneNumber, string sText)
    //    {
    //        base.PhoneNumber = PhoneNumber;
    //        base.byteArraySmsData = Encoding.ASCII.GetBytes(sText);
    //        base.gsm7Encoding = false;
    //        base.feedbackMethod = this.WaitedResult;
    //        sentWaitHandle = new System.Threading.EventWaitHandle(false, System.Threading.EventResetMode.ManualReset);
    //    }

    //    public void WaitedResult(bool sent, byte[] unused)
    //    {
    //        bResult = sent;
    //        sentWaitHandle.Set();
    //    }
    //}

    //public class SmsReceived 
    //{
    //    public string PhoneNumber { get; set; }
    //    public byte[] byteArraySmsData { get; set; }
    //    public bool gsm7Encoding { get; set; }
    //    public string DISCO { get; set; }

    //    public SmsReceived()
    //    {
    //        this.gsm7Encoding = false;
    //        this.PhoneNumber = "+39";
    //    }

    //    public SmsReceived(string PhoneNumber, string sText)
    //    {
    //        this.gsm7Encoding = false;
    //        this.PhoneNumber = PhoneNumber;
    //        this.byteArraySmsData = Encoding.ASCII.GetBytes(sText);
    //    }

    //    public SmsReceived(string PhoneNumber, byte[] smsContent)
    //    {
    //        this.gsm7Encoding = false;
    //        this.PhoneNumber = PhoneNumber;
    //        this.byteArraySmsData = smsContent;
    //    }
    //}

    public class SmsToSendData
    {
        public string PhoneNumber { get; set; }
        public byte[] byteArraySmsData { get; set; }
        public Feedback feedbackMethod;
        public bool gsm7Encoding { get; set; }
        public string DISCO { get; set; }

        public SmsToSendData()
        {
            gsm7Encoding = false;
        }

        public SmsToSendData(string PhoneNumber, string sText)
        {
            this.PhoneNumber = PhoneNumber;
            this.byteArraySmsData = Encoding.ASCII.GetBytes(sText);
            this.gsm7Encoding = false;
            this.feedbackMethod = null;
        }
    }

    public static class SMSHelper
    {
        //private const byte SMS_DELIVERY_STANDARD = 4;//caso standard
        //private const byte SMS_DELIVERY_QUEUED = 0;//caso in cui il CS ha trovato il modem occupato e mi ha accodato vari SMS per quando mi ricollegherò

        /// <summary>
        /// Funzione per l'estrazione delle informazioni dall'header dell'SMS
        /// </summary>
        /// <param name="strPdu">stringa contenente l'header dell SMS e i dati</param>
        /// <param name="Header">classe con le informazioni estratte dall'header</param>
        /// <returns>Codice di esecuzione dell'operazione:
        ///          0 estrazione completata
        ///          1 SMS con SMS-DELIVER non corretto
        ///          2 Formato del numero del sender non supportato
        ///          3 Protocol ID non corretto
        ///          4 DCS non supportato
        ///          5 formato dati diverso da 8 bit/car
        ///          6 lunghezza dati utente errata 
        ///          7 SMS di tipo testo
        ///          </returns>
        public static int DecodePdu(string strPdu, SMSPduInfo pduInfo)
        {
            byte[] byPdu = StringByteHelper.StringToByteArray(strPdu);
            byte nSMSCLen;
            byte nSMSDeliver;
            byte nSMSSenderNumLen, nSMSSenderNumFormat;
            int i, j;
            string strPduSenderNum;
            byte nPID;
            byte nDCS;
            byte nBitData;

            nSMSCLen = byPdu[0];

            nSMSDeliver = byPdu[nSMSCLen + 1];

            //Secondo il documento "SMS in PDU mode" della Wavecomm il primo byte dopo l'SMSC Address è il primo bye della SMS-SUBMIT TPDU.
            //Questo primo byte è una maschera di byit ed è formato come segue:
            // _______________________________________________________________________
            //|        |        |        |        |        |        |        |        |
            //| TP-RP  | TP-UDHI| TP-SRR |     TP-VPF      | TP-RD  |      TP-MTI     |
            //|________|________|________|________|________|________|________|________|
            //
            //Sono tutti bit di informazioni di servizio: indicano se l'SMSC deve rifuitare messaggi duplicati, se è richiesto uno status report
            // e cose simili. Al SAC non interessano. Pertanto tolgo il controllo fatto su questo byte.
            //if (!(nSMSDeliver == SMS_DELIVERY_STANDARD || nSMSDeliver == SMS_DELIVERY_QUEUED))
            //{
            //    return 1;
            //}

            nSMSSenderNumLen = byPdu[nSMSCLen + 2];
            nSMSSenderNumFormat = byPdu[nSMSCLen + 3];

            switch (nSMSSenderNumFormat)
            {
                case 0x91:
                    strPduSenderNum = strPdu.Substring((nSMSCLen + 4) * 2, nSMSSenderNumLen + nSMSSenderNumLen % 2);
                    pduInfo.strSenderNum = "+";
                    for (i = 0; i < nSMSSenderNumLen; i++)
                    {
                        j = (i % 2 == 0) ? 1 : -1;
                        pduInfo.strSenderNum += strPduSenderNum.Substring(i + j, 1);
                    }
                    break;

                default:
                    return 2;
            }

            i = nSMSCLen + 4 + nSMSSenderNumLen / 2 + nSMSSenderNumLen % 2;

            // protocol identifier
            nPID = byPdu[i];
            if (nPID != 0)
            {
                return 3;
            }

            // coding scheme
            nDCS = byPdu[i + 1];
            if (nDCS == 0)
            {
                //SMS di tipo testo
                byte[] textMessage = new byte[byPdu.Length - i - 10];
                Array.Copy(byPdu, i + 10, textMessage, 0, textMessage.Length);
                byte[] decodedTextMessage = Gsm7Encoding.gsm7Unpack(textMessage);
                LoggerManager.Debug($"textMessage: {StringByteHelper.ByteArrayToString(decodedTextMessage)}");

                pduInfo.TextMessage = Encoding.ASCII.GetString(decodedTextMessage);
                return 7;
            }

            if ((nDCS & 0xC0) == 0x0)
            {
                nBitData = (byte)(nDCS & 0x0C);
            }
            else if ((byte)(nDCS & 0xF8) == 0xF0)
            {
                nBitData = (byte)(nDCS & 0x04);
            }
            else
            {
                return 4;
            }
            nBitData >>= 2;
            if (nBitData != 1)
            {
                return 5;
            }

            pduInfo.bySMSData = StringByteHelper.StringToByteArray(strPdu.Substring((i + 10) * 2));
            if ((int)byPdu[i + 9] != pduInfo.bySMSData.Length)
            {
                return 6;
            }

            pduInfo.MsgReceivedDateTime = GetRealRXDateTimeFromPDU(strPdu);

            return 0;
        }

        public static string EncodePdu(string phoneNumber, byte[] smsData)
        {
            int i, j;
            string strTelNum;

            // 00   senza SMSC information
            // 11   specifiche di SMS-SUBMIT
            // 00   reference number impostato dal modem
            string strPdu = "001100";

            // numero telefono (lunghezza , formato internazionale, numero)
            if (phoneNumber[0] == '+')
            {
                strTelNum = phoneNumber.Substring(1);
            }
            else
            {
                strTelNum = phoneNumber;

            }

            int lenNumTel = strTelNum.Length;
            strPdu += lenNumTel.ToString("X2", CultureInfo.InvariantCulture);
            if ((lenNumTel % 2) != 0)
            {
                strTelNum += "F";
                lenNumTel++;
            }
            //strPdu += lenNumTel.ToString("X2", CultureInfo.InvariantCulture);
            strPdu += "91";
            for (i = 0; i < lenNumTel; i++)
            {
                j = (i % 2 == 0) ? 1 : -1;
                strPdu += strTelNum.Substring(i + j, 1);
            }
            // 00   protocol identifier
            // 04   data coding 8 bit
            // AA   validity period 4 giorni
            strPdu += "0004AA";

            byte lenDati = (byte)smsData.Length;
            strPdu += lenDati.ToString("X2", CultureInfo.InvariantCulture);
            strPdu += StringByteHelper.ByteArrayToString(smsData);

            return strPdu;
        }

        public static DateTime GetRealRXDateTimeFromPDU(string sPDUMessage)
        {
            DateTime objDate = DateTime.MinValue;
            try
            {
                //Metto un try, almeno se si dovesse schiantare per qualche motivo questa routine il resto dovrebbe continuare
                //a funzionare ugualmente

                string sTmpSwapString = "";
                //il 28 deriva dall'header del messaggio in PDU, inutile fare il reverse dei 
                //caratteri successivi, l'info che mi serve sta nei primi 26 char
                for (int i = 0; i < 56; i += 2)
                {
                    sTmpSwapString += sPDUMessage.Substring(i + 1, 1);
                    sTmpSwapString += sPDUMessage.Substring(i, 1);
                }

                objDate = DateTime.Parse(string.Format("{0}/{1}/20{2} {3}:{4}:{5}", sTmpSwapString.Substring(42, 2), sTmpSwapString.Substring(40, 2), sTmpSwapString.Substring(38, 2).PadLeft(2, '0'), sTmpSwapString.Substring(44, 2).PadLeft(2, '0'), sTmpSwapString.Substring(46, 2).PadLeft(2, '0'), sTmpSwapString.Substring(48, 2).PadLeft(2, '0')));
            }
            catch
            {
                objDate = DateTime.MinValue;
            }
            return objDate;
        }

        public static string Gsm7EncodePdu(string phoneNumber, byte[] smsData)
        {
            int i, j;
            string strTelNum;

            // 00   senza SMSC information
            // 11   specifiche di SMS-SUBMIT
            // 00   reference number impostato dal modem
            string strPdu = "001100";

            // numero telefono (lunghezza , formato internazionale, numero)
            if (phoneNumber[0] == '+')
            {
                strTelNum = phoneNumber.Substring(1);
            }
            else
            {
                strTelNum = phoneNumber;

            }

            int lenNumTel = strTelNum.Length;
            strPdu += lenNumTel.ToString("X2", CultureInfo.InvariantCulture);
            if ((lenNumTel % 2) != 0)
            {
                strTelNum += "F";
                lenNumTel++;
            }
            //int totalLenNumTel = strTelNum.Length;
            strPdu += "91";
            for (i = 0; i < lenNumTel; i++)
            {
                j = (i % 2 == 0) ? 1 : -1;
                strPdu += strTelNum.Substring(i + j, 1);
            }
            // 00   protocol identifier
            // 00   data coding 7 bit GSM
            // AA   validity period 4 giorni
            strPdu += "0000AA";

            //Calcolo la lunghezza dei dati prima della compressione su 7 bit.
            //Mi servirà più avanti.
            byte lenDati = (byte)smsData.Length;

            //Trasformo i bytes in stringa:
            string stringSMSData = Encoding.ASCII.GetString(smsData);

            //Codifico la stringa
            string encodedString = Gsm7Encoding.gsm7Encode(stringSMSData);

            //Creo i bytes dalla stringa
            byte[] encodedSmsData = Gsm7Encoding.gsm7PackInBytes(encodedString);

            //Bisogna mettere la lunghezza prima dell'impacchettamento a 7 bit!!!
            strPdu += lenDati.ToString("X2", CultureInfo.InvariantCulture);
            strPdu += StringByteHelper.ByteArrayToString(encodedSmsData);

            return strPdu;
        }

    }
}

