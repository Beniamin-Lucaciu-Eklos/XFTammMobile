using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrV8TecnosystemEventDictionaries
    {
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrPitagCustomEventCodes;
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrPicoElcorCustomEventCodes;
        public static string[] VectErroriModemPitag;

        static CtrV8TecnosystemEventDictionaries()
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

            if (CtrPitagCustomEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrPitagCustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x80] = new EgId.EInfoBase("(Tecnosystem) Invio cartolina", EventStartEnd.NonDefinito),
                    [0x8B] = new EgId.EInfoBase("(Tecnosystem) Fallita autenticazione nuovo software", EventStartEnd.NonDefinito),
                    [0x8E] = new EgId.EInfoBase("(Tecnosystem) Modem bloccato", EventStartEnd.NonDefinito),
                    [0x8F] = new EgId.EInfoBase("(Tecnosystem) Errore modem", EventStartEnd.NonDefinito),
                    [0x90] = new EgId.EInfoBase("(Tecnosystem) Reset dispositivo", EventStartEnd.NonDefinito)
                };

                CtrPitagCustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrPitagCustomEventCodes);
            }

            if (CtrPicoElcorCustomEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrPicoElcorCustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0xFD] = new EgId.EInfoBase("Evento custom 0xFD Tecnosystem PicoElcor", EventStartEnd.NonDefinito),
                    [0xFE] = new EgId.EInfoBase("Evento custom 0xFE Tecnosystem PicoElcor", EventStartEnd.NonDefinito)
                };

                CtrPicoElcorCustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrPicoElcorCustomEventCodes);
            }
        }
    }


    public class CtrV8TecnosystemEventManager : CtrV8EventManager
    {
        public const string pitagoraCia = "PITAG";
        public const string picoElcorTecnosystemCia = "ECOR3";
        public const string picoElcorMetrixItaliaCia = "PICO";

        protected override EgId.EInfoBase GetCustomEventByCode(byte byCode)
        {
            ReadOnlyDictionary<int, EgId.EInfoBase> currDict;

            switch (CIA)
            {
                case pitagoraCia:
                    currDict = CtrV8TecnosystemEventDictionaries.CtrPitagCustomEventCodes;
                    break;

                case picoElcorTecnosystemCia:
                case picoElcorMetrixItaliaCia:
                    currDict = CtrV8TecnosystemEventDictionaries.CtrPicoElcorCustomEventCodes;
                    break;

                default:
                    currDict = CtrV8TecnosystemEventDictionaries.CtrPitagCustomEventCodes;
                    break;
            }
            EgId.EInfoBase result;
            if (currDict != null && currDict.TryGetValue(byCode, out result))
                return result;
            return base.GetCustomEventByCode(byCode);
        }

        public override string GetErroreModem(uint byCode, string CIA)
        {
            string[] currarray;
            switch (CIA)
            {
                case pitagoraCia:
                    currarray = CtrV8TecnosystemEventDictionaries.VectErroriModemPitag;
                    break;

                case picoElcorTecnosystemCia:
                case picoElcorMetrixItaliaCia:
                    currarray = null;
                    break;

                default:
                    currarray = CtrV8TecnosystemEventDictionaries.VectErroriModemPitag;
                    break;
            }
            return ((currarray != null) && (byCode < currarray.Count())) ? currarray[byCode] : $"Errore non riconosciuto: {byCode}";
        }
    }

    public class CtrV8TecnosystemDataManager : CtrV8DataManager
    {
        public CtrV8TecnosystemDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV8TecnosystemEventManager();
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
                    uint.TryParse(strVal3.Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint uiCodiceErrore);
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
                    InfoAggiuntive1 = ($"Causa: {totVbQlf} / Data: {dataEvento:D}");
                    InfoAggiuntive2 = ($"Ora: {dataEvento:T} GMT: {byGMT}");
                    break;
                default:
                    //Lo metto qui nel default e non in cima perchè InfoAggiuntive1 ed InvoAggiuntive2 
                    //sono assegnate in tutti i case. Se lo mettessi in cima sarebbe una ripetizione inutile.
                    InfoAggiuntive1 = string.Empty;
                    InfoAggiuntive2 = string.Empty;
                    break;
            }
            LoggerManager.Debug($"InfoAggiuntive1: '{InfoAggiuntive1}', InfoAggiuntive2: '{InfoAggiuntive2}'");
        }
    }
}
