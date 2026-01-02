using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using System.Globalization;

namespace TammMobile.Comm.Ctr.HAL.DataManager
{
    public static class CTRV8_Tecnosystem_EventDictionaries
    {
        public  static Dictionary<byte, string> DictCodiciEventiPitag;
        public static Dictionary<byte, string> DictCodiciEventiPicoElcor;
        public static string[] VectErroriModemPitag;

        static CTRV8_Tecnosystem_EventDictionaries()
        {
            if (VectErroriModemPitag == null)
            {
                VectErroriModemPitag = new string[]  {
                            "ERRORE_GENERICO", 
                            "NON_SI_ACCENDE",
                            "INSERIMENTO_PIN",
                            "REGISTRAZIONE_ALLA_RETE",
                            "GPRS_FAIL",
                            "GPRS_TIMEOUT",
                            "GSM_DATI_FAIL",
                            "GSM_DATI_TIMEOUT",
                            "SMS_INVIO",
                            "SMS_CANCELLAZIONE",
                            "CLIENT_CARTOLINA_INESISTENTE",
                            "SIM_BLOCCATA",
                            "ACCESSO_SIM",
                            "NUMERO_SMS_NON_VALIDO" };
            }

            if (DictCodiciEventiPitag == null)
            {
                DictCodiciEventiPitag = new Dictionary<byte, string>();

                DictCodiciEventiPitag.Add(0x80, "(Tecnosystem) Invio cartolina");
                DictCodiciEventiPitag.Add(0x8B, "(Tecnosystem) Fallita autenticazione nuovo software");
                DictCodiciEventiPitag.Add(0x8E, "(Tecnosystem) Modem bloccato");
                DictCodiciEventiPitag.Add(0x8F, "(Tecnosystem) Errore modem");
                DictCodiciEventiPitag.Add(0x90, "(Tecnosystem) Reset dispositivo");
            }

            if (DictCodiciEventiPicoElcor == null)
            {
                DictCodiciEventiPicoElcor = new Dictionary<byte, string>();
             
                DictCodiciEventiPitag.Add(0xFD, "Evento custom 0xFD Tecnosystem PicoElcor");
                DictCodiciEventiPitag.Add(0xFE, "Evento custom 0xFE Tecnosystem PicoElcor");
            }
        }
    }


    public class CTRV8_Tecnosystem_EventManager : CTRV8_EventManager
    {
        //public override string GetEvDesc(byte byCode, string CIA)
        //{
        //    Dictionary<byte, string> currDict;

        //    switch (CIA)
        //    {
        //        case SACObjects.Communications.Strategies.CTRV8_Socket_Tecnosystem_Rx_Strategy.pitagoraCia:
        //            currDict = CTRV8_Tecnosystem_EventDictionaries.DictCodiciEventiPitag;
        //            break;

        //        case SACObjects.Communications.Strategies.CTRV8_Socket_Tecnosystem_Rx_Strategy.picoElcorTecnosystemCia:
        //        case SACObjects.Communications.Strategies.CTRV8_Socket_Tecnosystem_Rx_Strategy.picoElcorMetrixItaliaCia:
        //            currDict = CTRV8_Tecnosystem_EventDictionaries.DictCodiciEventiPicoElcor;
        //            break;

        //        default:
        //            currDict = CTRV8_Tecnosystem_EventDictionaries.DictCodiciEventiPitag;
        //            break;
        //    }

        //    if ((currDict != null) && (currDict.ContainsKey(byCode)))
        //    //if (currDict.ContainsKey(byCode))
        //        return currDict[byCode];
        //    return base.GetEvDesc(byCode);
        //}

        //public override string GetErroreModem(uint byCode, string CIA)
        //{
        //    string[] currarray;
        //    switch (CIA)
        //    {
        //        case SACObjects.Communications.Strategies.CTRV8_Socket_Tecnosystem_Rx_Strategy.pitagoraCia:
        //            currarray = CTRV8_Tecnosystem_EventDictionaries.VectErroriModemPitag;
        //            break;

        //        case SACObjects.Communications.Strategies.CTRV8_Socket_Tecnosystem_Rx_Strategy.picoElcorTecnosystemCia:
        //        case CTRV8_Socket_Tecnosystem_Rx_Strategy.picoElcorMetrixItaliaCia:
        //            currarray = null;
        //            break;

        //        default:
        //            currarray = CTRV8_Tecnosystem_EventDictionaries.VectErroriModemPitag;
        //            break;
        //    }
        //    return ((currarray != null) && (byCode < currarray.Count())) ? currarray[byCode] : "Errore non riconosciuto: " + byCode.ToString();
        //}
    }

    public class CTRV8_Tecnosystem_DataManager : CTRV8_DataManager
    {
        public CTRV8_Tecnosystem_DataManager()
        {
            ctrEventManager = new CTRV8_Tecnosystem_EventManager();
        }

        public CTRV8_Tecnosystem_DataManager(MeterInfo mi)
        {
            meterInfo = mi;
        }

        public override void DescrizioneGet(byte eventCode, out string Descrizione)
        {
            Descrizione = ctrEventManager.GetEvDesc(eventCode, meterInfo.CIA);
        }

        public override void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            //Il totVbQlf viene usato solo per la causa del reset del dispositivo
            aggiornaInfo1DaEventoCustom = false;

            string strVal1;
            string strVal3;
            strVal1 = totVbQlf.ToString("X2") + addField1.ToString("X8");
            strVal3 = addField3.ToString("X8");
            switch (eventCode)
            {
                case 0x80:  //INVIO_CARTOLINA
                    InfoAggiuntive1 = "Causale: " + strVal1.Substring(2, 2);
                    InfoAggiuntive2 = string.Empty;
                    break;
                case 0x8B:  //FALLITA_AUTENTICAZIONE_NUOVO_SOFTWARE
                    InfoAggiuntive1 = "ID_sftw_f: " + strVal1.Substring(2, 8);
                    InfoAggiuntive2 = "ID_sftw_c: " + strVal3.Substring(0, 8);
                    break;
                case 0x8E:  //MODEM_BLOCCATO
                    InfoAggiuntive1 = "Blocco: numero_accensioni 0x" + strVal1.Substring(2, 2) + ", accensioni_max 0x" + strVal1.Substring(4, 2) + ", Timeout 0x" + strVal1.Substring(6, 4);
                    InfoAggiuntive2 = string.Empty;
                    break;
                case 0x8F:  //MODEM_ERRORE
                    InfoAggiuntive1 = "Blocco: numero_accensioni 0x" + strVal1.Substring(2, 2) + ", accensioni_max 0x" + strVal1.Substring(4, 2) + ", Timeout 0x" + strVal1.Substring(6, 4);
                    uint uiCodiceErrore;
                    ParseHelper.TryParse(strVal3.Substring(0,2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uiCodiceErrore);
                    InfoAggiuntive2 = ctrEventManager.GetErroreModem(uiCodiceErrore, meterInfo.CIA);
                    break;
                case 0x90:  //RESET_DISPOSITIVO
                    byte byAnno = (byte)((addField1 & 0xFF000000) >> 24);
                    byte byMese = (byte)((addField1 & 0x00FF0000) >> 16);
                    byte byGiorno = (byte)((addField1 & 0x0000FF00) >> 8);
                    byte byGiornoSett = (byte)(addField1 & 0x000000FF);
                    byte byOra = (byte)((addField3 & 0xFF000000) >> 24);
                    byte byMinuto = (byte)((addField3 & 0x00FF0000) >> 16);
                    byte bySecondo = (byte)((addField3 & 0x0000FF00) >> 8);
                    byte byGMT = (byte)(addField3 & 0x000000FF);
                    DateTime dataEvento = new DateTime((int)byAnno, (int)byMese, (int)byGiorno, (int)byOra, (int)byMinuto, (int)bySecondo);
                    InfoAggiuntive1 = string.Format("Causa: {0} / Data: {1:D}", totVbQlf, dataEvento);
                    InfoAggiuntive2 = string.Format("Ora: {0:T} GMT = {1}", dataEvento, byGMT);
                    break;
                default:
                    //Lo metto qui nel default e non in cima perchè InfoAggiuntive1 ed InvoAggiuntive2 
                    //sono assegnate in tutti i case. Se lo mettessi in cima sarebbe una ripetizione inutile.
                    InfoAggiuntive1 = string.Empty;
                    InfoAggiuntive2 = string.Empty;
                    break;
            }
            LoggerManager.GetInstance().Write(string.Format("Fine metodo con InfoAggiuntive1='{0}', InfoAggiuntive2='{1}'", InfoAggiuntive1, InfoAggiuntive2), LoggerLevel.Debug, LoggerTypes.TextFile);
        }
    }
}
