using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.FastLoggerInfo;

namespace SACObjects.Communications.DataManagers
{
    public class FastLoggerDataManager : MeasureStorageDataManager
    {
        protected int ofg = 6;
        public bool SmartGridExtraction = false;
        public const double KELVIN_BASE = 273.15;
        private StrategyRegistryEnhanced anagrafica;
        public FastDeviceType deviceType = FastDeviceType.UNKNOWN;

        public FastLoggerDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            if ((ofgc < 0) || (ofgc > 23))
            {
                throw new ArgumentOutOfRangeException(($"OFG {ofgc} is out of range"));
            }
            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);
            this.ofg = ofgc;
        }

        public void SetAnagrafica(StrategyRegistryEnhanced sre)
        {
            anagrafica = sre;
        }

        public DateTime ConvertRemoteToDeviceTime(DateTime dt)
        {
            return BaseTime.ConvertRemoteToDeviceTime(dt);
        }

        private string Idtlt
        {
            get
            {
                if (anagrafica != null)
                    return anagrafica.IDTLT;
                return "Unknown";
            }
        }

        #region Codici eventi

        protected virtual EgId.EInfoBase GetEventDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (FastEventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        private readonly static Dictionary<int, EgId.EInfoBase> FastEventDescription = new Dictionary<int, EgId.EInfoBase>()
        {
            [0x01] = new EgId.EInfo("Batteria scarica", EventStartEnd.NonDefinito, EgId.BatteriaSottoLivelloCritico),
            [0x02] = new EgId.EInfoBase("Errore ADC", EventStartEnd.NonDefinito),
            [0x03] = new EgId.EInfo("Errore calibrazione", EventStartEnd.NonDefinito, EgId.DisallineamentoCalibrazione),
            [0x04] = new EgId.EInfoBase("Errore inizializzazione", EventStartEnd.NonDefinito),                                                                 //Inserito 8/1/2015
            [0x05] = new EgId.EInfoBase("Fuori limite frequenza contatori", EventStartEnd.NonDefinito),
            [0x0A] = new EgId.EInfo("Restart apparato", EventStartEnd.NonDefinito, EgId.ColdRestart),
            [0x0B] = new EgId.EInfo("Reset di fabbrica", EventStartEnd.NonDefinito, EgId.ResetApparato),
            [0x0C] = new EgId.EInfoBase("Watchdog", EventStartEnd.NonDefinito),

            [0x10] = new EgId.EInfoBase("Login", EventStartEnd.NonDefinito),
            [0x11] = new EgId.EInfo("Sincronizzazione clock", EventStartEnd.NonDefinito, EgId.SincroClockOK),
            [0x12] = new EgId.EInfo("Riconfigurazione", EventStartEnd.NonDefinito, EgId.ConfigurationChange),
            [0x13] = new EgId.EInfo("Chiusura link remoto", EventStartEnd.NonDefinito, EgId.ConnessioneRemota),
            [0x14] = new EgId.EInfo("Fine dello scaricamento firmware", EventStartEnd.NonDefinito, EgId.FirmwareScaricato),

            [0x20] = new EgId.EInfoBase("Errore di inizializzazione modem", EventStartEnd.NonDefinito),
            [0x21] = new EgId.EInfo("Errore di registrazione modem", EventStartEnd.NonDefinito, EgId.RegistrationFailed),
            [0x22] = new EgId.EInfo("Errore di pin", EventStartEnd.NonDefinito, EgId.PINWrong),
            [0x23] = new EgId.EInfoBase("Errore di context GPRS", EventStartEnd.NonDefinito),
            [0x24] = new EgId.EInfoBase("Errore di attach GPRS", EventStartEnd.NonDefinito),
            [0x29] = new EgId.EInfoBase("Modem wake up", EventStartEnd.NonDefinito),

            [0x30] = new EgId.EInfoBase("Chiamata uscente GSM", EventStartEnd.NonDefinito),
            [0x31] = new EgId.EInfoBase("GSM connect", EventStartEnd.NonDefinito),
            [0x32] = new EgId.EInfoBase("GPRS connect", EventStartEnd.NonDefinito),
            [0x33] = new EgId.EInfoBase("Invio SMS", EventStartEnd.NonDefinito),
            [0x34] = new EgId.EInfo("Errore invio SMS", EventStartEnd.NonDefinito, EgId.FallimentoInvioSMS),
            [0x35] = new EgId.EInfoBase("Errore ricezione SMS", EventStartEnd.NonDefinito),
            [0x36] = new EgId.EInfoBase("Ricevuto SMS", EventStartEnd.NonDefinito),
            [0x37] = new EgId.EInfoBase("SMS Push", EventStartEnd.NonDefinito),
            [0x38] = new EgId.EInfoBase("Accesso FTP", EventStartEnd.NonDefinito),
            [0x39] = new EgId.EInfoBase("Errore di cancellazione SMS", EventStartEnd.NonDefinito),

            [0x40] = new EgId.EInfoBase("Set Digital Output", EventStartEnd.NonDefinito),
            [0x41] = new EgId.EInfoBase("SMS Punto critico non valido", EventStartEnd.NonDefinito),
            [0x42] = new EgId.EInfoBase("Connessione a server FTP", EventStartEnd.NonDefinito),
            [0x43] = new EgId.EInfoBase("Caricamento sul modem del certificato TLS", EventStartEnd.NonDefinito),
            [0x44] = new EgId.EInfoBase("Comando FTPUT CONNECT OK", EventStartEnd.NonDefinito),
            [0x45] = new EgId.EInfoBase("Check su invio campioni in upload", EventStartEnd.NonDefinito),
            [0x46] = new EgId.EInfoBase("Risposta a comando gestione TLS", EventStartEnd.NonDefinito),
            [0x47] = new EgId.EInfoBase("Superamento soglia pressione a monte", EventStartEnd.NonDefinito),
            [0x48] = new EgId.EInfoBase("Pressione monte VS Pressione valle", EventStartEnd.NonDefinito),
            [0x49] = new EgId.EInfoBase("Pressione a valle entro le soglie", EventStartEnd.NonDefinito), //AMBIGUO

            [0x50] = new EgId.EInfoBase("Sensore BT attivato", EventStartEnd.NonDefinito),
            [0x51] = new EgId.EInfoBase("Sensore RS232 attivato", EventStartEnd.NonDefinito),
            [0x52] = new EgId.EInfoBase("Sensore USB attivato", EventStartEnd.NonDefinito),
            [0x53] = new EgId.EInfoBase("Radio gateway", EventStartEnd.NonDefinito),
            [0x54] = new EgId.EInfoBase("CM Mode", EventStartEnd.NonDefinito),
            [0x55] = new EgId.EInfoBase("Context Dyndns", EventStartEnd.NonDefinito),
        };

        #endregion Codici eventi

        #region Estrazione classica

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            if (dataPack == null)
            {
                LoggerManager.Warn($"ID {Idtlt} Missing packet to be extracted");
                return false;
            }
            FastLoggerAnswer receivedAnswer = (FastLoggerAnswer)dataPack;

            try
            {
                switch (receivedAnswer.objId)
                {
                    case FastLoggerObjectID.Identification:
                        return ExtractIdentificationInfo(receivedAnswer, sr);

                    case FastLoggerObjectID.DeviceType:
                        return ExtractDeviceType(receivedAnswer, sr);

                    case FastLoggerObjectID.EventBuffer:
                        return ExtractEvents(receivedAnswer, sr);

                    case FastLoggerObjectID.HrCommConfigArea:
                        return ExtractHrCommArea(receivedAnswer, sr);

                    case FastLoggerObjectID.HrCommRiftelTable:
                        return ExtractHrCommRiftelTable(receivedAnswer, sr);

                    case FastLoggerObjectID.HrCommWakeUpWindows:
                        return ExtractHrCommWakeUpWindows(receivedAnswer, sr);

                    case FastLoggerObjectID.HrHistConfigArea:
                        return ExtractHrHistConfigArea(receivedAnswer, sr);
                }
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {Idtlt} Error {e.Message} in extracting {receivedAnswer.objId}");
            }
            return false;
        }

        private bool ExtractIdentificationInfo(FastLoggerAnswer receivedAnswer, IStrategyResult sr)
        {
            return false;
        }

        private bool ExtractDeviceType(FastLoggerAnswer receivedAnswer, IStrategyResult sr)
        {
            return false;
        }

        #region Estrazione eventi

        private bool ExtractEvents(FastLoggerAnswer receivedAnswer, IStrategyResult sr)
        {
            foreach (byte[] kvp in receivedAnswer)
            {
                ExtractEventPacket(kvp, sr);
            }
            return true;
        }

        private bool ExtractEventPacket(byte[] buffer, IStrategyResult sr)
        {
            if (buffer == null)
                return false;

            int index = 0;
            while (index < buffer.Length)
            {
                ExtractEvent(buffer, index, sr);
                index = index + 8; //Ogni evento è lungo 8 bytes
            }
            return true;
        }

        //Estraggo gli eventi e li metto dentro senza verificare il LastCodeve.
        //Eventualmente toglierò gli eventi duplicati in postProcess.
        private bool ExtractEvent(byte[] buffer, int index, IStrategyResult sr)
        {
            //ogni evento è un record da 8 bytes:
            //B0 - 3: timestamp unix timestamp
            //B4: codice dell'evento
            //B5 - B7: attributi dell'evento

            uint unixTimeStamp;
            int eventCodeIndex = EstraiValore(buffer, index, out unixTimeStamp);
            if (eventCodeIndex == index)
                return false;

            byte eventCode = buffer[eventCodeIndex];

            //Attenzione!! negli eventi non si yusa l' uixtime ma il numero di secondi trascorso dal 01/01/2000
            DateTime eventTimeStamp = EpochLibrary.Millenniumm.ToDateTime(unixTimeStamp).AddYears(-1);

            MeterEvent me = new MeterEvent();

            //eventTimeStamp è la trasformazione in DateTime dello Unixtime che viene dall'apparato.
            //Pertanto è espresso in UTC. Devo convertirlo in Remote Time. Per farlo posso convertire da UTC a 
            //TimeZone remota, ma, visto che la TimeZone del device è assegnata ad UTC faccio la conversione da
            //TimeZone del device a TimeZone remota.
            me.DataEvento = BaseTime.ConvertDeviceToRemoteTime(eventTimeStamp);

            me.HexEvento = eventCode.ToString("X2", System.Globalization.CultureInfo.InvariantCulture);
            me.ProgressivoEvento = unixTimeStamp;
            me.SourceQueue = (int)LogSource.standard;

            EgId.EInfoBase einfo = GetEventDescription(eventCode);
            me.Descrizione = einfo.description;
            if (einfo is EgId.EInfo)
                me.GlobalID = (einfo as EgId.EInfo).globalID;

            GetAdditionalInfo(buffer, eventCodeIndex, me);

            //LoggerManager.Debug($"ID {idtlt} Extracted event. UnixTime: {unixTimeStamp} ({eventTimeStamp} UTC  {me.DataEvento} RemoteTime) HexEvento: 0x{me.HexEvento:X2} Progressivo: {me.ProgressivoEvento} SourceQueue: {(LogSource)me.SourceQueue} Descrizione: {me.Descrizione}");

            sr.Events.Add(me);
            return true;
        }

        private void GetAdditionalInfo(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            byte eventCode = buffer[eventCodeIndex];

            switch (eventCode)
            {
                case 0x02: //ADC Error
                    me.InfoAggiuntive1 = $"Errore n: {buffer[eventCodeIndex + 1]}";
                    break;

                case 0x0A: //Restart apparato
                    me.InfoAggiuntive1 = $"Stato: {buffer[eventCodeIndex + 1]}";
                    break;

                case 0x0B: //Restart apparato
                    GetAdditionalInfoForEvent_0x0B(buffer, eventCodeIndex, me);
                    break;

                case 0x0C: //Watchdog
                    GetAdditionalInfoForEvent_0x0C(buffer, eventCodeIndex, me);
                    break;

                case 0x10: //Login
                    me.InfoAggiuntive1 = $"Livello di autorizzazione: {buffer[eventCodeIndex + 1]}";
                    break;

                case 0x13: //Chiusura link remoto
                    GetAdditionalInfoForEvent_0x13(buffer, eventCodeIndex, me);
                    break;

                case 0x23: //Errore di context GPRS
                case 0x24: //Errore di attach GPRS
                    GetAdditionalInfoForEvent_0x23_0x24(buffer, eventCodeIndex, me);
                    break;

                case 0x31: //GSM connect
                case 0x32: //GPRS connect
                    GetAdditionalInfoForEvent_0x31_0x32(buffer, eventCodeIndex, me);
                    break;

                case 0x33: //Invio SMS
                    GetAdditionalInfoForEvent_0x33(buffer, eventCodeIndex, me);
                    break;

                case 0x34: //Errore invio SMS
                    GetAdditionalInfoForEvent_0x34(buffer, eventCodeIndex, me);
                    break;

                case 0x35: //Errore ricezione SMS
                    GetAdditionalInfoForEvent_0x35(buffer, eventCodeIndex, me);
                    break;

                case 0x36: //Ricevuto SMS
                    GetAdditionalInfoForEvent_0x36(buffer, eventCodeIndex, me);
                    break;

                case 0x37: //SMS Push
                    me.InfoAggiuntive1 = $"Numero di SMS: {buffer[eventCodeIndex + 1]}";
                    break;

                case 0x38: //Accesso FTP
                case 0x42: //Connessione a server FTP
                case 0x43: //Caricamento sul modem del certificato TLS
                case 0x44: //Comando FTPUT CONNECT OK
                case 0x45: //Check su invio campioni in upload
                case 0x46: //Risposta a comando gestione TLS
                    GetAdditionalInfoForEvent_0x38_to_0x46(buffer, eventCodeIndex, me);
                    break;

                case 0x39: //Errore di cancellazione SMS
                    GetAdditionalInfoForEvent_0x39(buffer, eventCodeIndex, me);
                    break;

                case 0x40: //Set Digital Output
                    me.InfoAggiuntive1 = $"Digital output: {buffer[eventCodeIndex + 1]}";
                    me.InfoAggiuntive2 = $"Valore: {buffer[eventCodeIndex + 2]}";
                    break;

                case 0x41: //SMS Punto critico non valido
                    GetAdditionalInfoForEvent_0x41(buffer, eventCodeIndex, me);
                    break;

                case 0x47: //Superamento soglia pressione a monte
                    GetAdditionalInfoForEvent_0x47(buffer, eventCodeIndex, me);
                    break;

                case 0x48: //Pressione monte VS Pressione valle
                    GetAdditionalInfoForEvent_0x48(buffer, eventCodeIndex, me);
                    break;

                case 0x49: //Pressione e valle entro le soglie
                    GetAdditionalInfoForEvent_0x49(buffer, eventCodeIndex, me);
                    break;

                case 0x53: //Radio gateway
                case 0x54: //CM Mode
                    GetAdditionalInfoForEvent_0x53_0x54(buffer, eventCodeIndex, me);
                    break;

                case 0x55: //Context Dyndns
                    GetAdditionalInfoForEvent_0x55(buffer, eventCodeIndex, me);
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x0B(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Factory reset";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Reboot";
                    break;

                case 2:
                    me.InfoAggiuntive1 = "Clear allarmi";
                    break;

                case 3:
                    me.InfoAggiuntive1 = "Clear SMS";
                    break;

                case 4:
                    me.InfoAggiuntive1 = "Clear TOT";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x0C(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Software";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Hardware";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x13(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Ok";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Timeout";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x23_0x24(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Outbound";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Inbound";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x31_0x32(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 2])
            {
                case 0:
                    me.InfoAggiuntive1 = "Outbound";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Inbound";
                    break;
            }

            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive2 = "Ok";
                    break;

                case 1:
                    me.InfoAggiuntive2 = "Error";
                    break;

                case 2:
                    me.InfoAggiuntive2 = "Timeout";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x33(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "PDU";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "TXT";
                    break;
            }

            me.InfoAggiuntive2 = $"Inviati: {buffer[eventCodeIndex + 2]} Da inviare: {buffer[eventCodeIndex + 3]}";
        }

        private void GetAdditionalInfoForEvent_0x34(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "PDU";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "TXT";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x35(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 1:
                    me.InfoAggiuntive1 = $"Errore lunghezza ({buffer[eventCodeIndex + 2]})";
                    break;

                case 2:
                    me.InfoAggiuntive1 = $"Errore lunghezza numero ({buffer[eventCodeIndex + 2]})";
                    break;

                case 3:
                    me.InfoAggiuntive1 = $"Errore numero ({buffer[eventCodeIndex + 2]})";
                    break;

                case 4:
                    me.InfoAggiuntive1 = $"Errore lunghezza dati ({buffer[eventCodeIndex + 2]})";
                    break;

                case 5:
                    me.InfoAggiuntive1 = $"Errore address ({buffer[eventCodeIndex + 2]})({buffer[eventCodeIndex + 3]})";
                    break;

                case 6:
                    me.InfoAggiuntive1 = $"Errore codice ({buffer[eventCodeIndex + 2]})({buffer[eventCodeIndex + 3]})";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x36(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            ushort code = 0;
            EstraiValore(buffer, eventCodeIndex + 1, out code);
            me.InfoAggiuntive1 = $"Codice {code}";
            switch (buffer[eventCodeIndex + 3])
            {
                case 0:
                    me.InfoAggiuntive2 = "PDU";
                    break;

                case 1:
                    me.InfoAggiuntive2 = "TXT";
                    break;
            }
        }


        private void GetAdditionalInfoForEvent_0x38_to_0x46(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Ok";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Error";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x39(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            ushort smsRef = 0;
            EstraiValore(buffer, eventCodeIndex + 1, out smsRef);
            me.InfoAggiuntive1 = $"SMS Ref: {smsRef}";
        }

        private void GetAdditionalInfoForEvent_0x41(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 1:
                    me.InfoAggiuntive1 = "Timestamp SMS dal punto critico fuori range";
                    break;

                case 2:
                    me.InfoAggiuntive1 = "Nome periferica pcr non riconosciuta";
                    break;

                case 3:
                    me.InfoAggiuntive1 = "Unità misura pressione pcr non coerente";
                    break;

                case 4:
                    me.InfoAggiuntive1 = "Indirizzo RTU in SMS diverso da quello della RTU";
                    break;

                default:
                    me.InfoAggiuntive1 = $"Causa sconosciuta {buffer[eventCodeIndex + 1]}";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x47(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Pressione a monte sotto soglia";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Pressione a monte sopra soglia + isteresi";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x48(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Pressione a monte maggiore di pressione a valle";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Pressione a monte minore o uguale di pressione a valle";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x49(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Pressione e valle entro le soglie";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Pressione e valle fuori dalle soglie";
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x53_0x54(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Gateway";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Mst";
                    break;
            }

            switch (buffer[eventCodeIndex + 2])
            {
                case 0:
                    me.InfoAggiuntive2 = "Hist";
                    break;

                case 1:
                    me.InfoAggiuntive2 = "Rt";
                    break;
            }

            switch (buffer[eventCodeIndex + 3])
            {
                case 0:
                    me.InizioFine = EventStartEnd.Inizio;
                    break;

                case 1:
                    me.InizioFine = EventStartEnd.Fine;
                    break;
            }
        }

        private void GetAdditionalInfoForEvent_0x55(byte[] buffer, int eventCodeIndex, MeterEvent me)
        {
            switch (buffer[eventCodeIndex + 1])
            {
                case 0:
                    me.InfoAggiuntive1 = "Context Dyndns OK";
                    break;

                case 1:
                    me.InfoAggiuntive1 = "Context Dyndns FAILED";
                    break;
            }

            switch (buffer[eventCodeIndex + 2])
            {
                case 0:
                    me.InfoAggiuntive1 = me.InfoAggiuntive1 + ";Connection to server Dyndns OK";
                    break;

                case 1:
                    me.InfoAggiuntive1 = me.InfoAggiuntive1 + ";Connection to server Dyndns FAILED";
                    break;
            }

            switch (buffer[eventCodeIndex + 3])
            {
                case 0:
                    me.InfoAggiuntive2 = "Authentication Dyndns OK";
                    break;

                case 1:
                    me.InfoAggiuntive2 = "Authentication Dyndns FAILED";
                    break;
            }

            switch (buffer[eventCodeIndex + 4])
            {
                case 0:
                    me.InfoAggiuntive2 = me.InfoAggiuntive2 + ";Close connection to server Dyndns OK";
                    break;

                case 1:
                    me.InfoAggiuntive2 = me.InfoAggiuntive2 + ";Close connection to server Dyndns FAILED";
                    break;
            }
        }

        #endregion Estrazione eventi

        #region Estrazione area HRCOMM

        private bool ExtractHrCommArea(FastLoggerAnswer receivedAnswer, IStrategyResult sr)
        {
            if (!(sr.InternalInfo is FastLoggerExtraInfo))
                return false;

            MemoryStream ms = new MemoryStream();
            foreach (byte[] kvp in receivedAnswer)
            {
                ms.Write(kvp, 0, kvp.Length);
            }
            ((FastLoggerExtraInfo)sr.InternalInfo).HrCommArea = ms.ToArray();
            return true;
        }


        private bool ExtractHrCommRiftelTable(FastLoggerAnswer receivedAnswer, IStrategyResult sr)
        {
            if (!(sr.InternalInfo is FastLoggerExtraInfo))
                return false;

            MemoryStream ms = new MemoryStream();
            foreach (byte[] kvp in receivedAnswer)
            {
                ms.Write(kvp, 0, kvp.Length);
            }
            ((FastLoggerExtraInfo)sr.InternalInfo).HrCommRiftelTable = ms.ToArray();
            return true;
        }

        private bool ExtractHrCommWakeUpWindows(FastLoggerAnswer receivedAnswer, IStrategyResult sr)
        {
            if (!(sr.InternalInfo is FastLoggerExtraInfo))
                return false;

            MemoryStream ms = new MemoryStream();
            foreach (byte[] kvp in receivedAnswer)
            {
                ms.Write(kvp, 0, kvp.Length);
            }
            ((FastLoggerExtraInfo)sr.InternalInfo).HrCommWakeUpWindows = ms.ToArray();
            return true;
        }

        #endregion Estrazione area HRCOMM

        #region Estrazione area HRHIST

        private bool ExtractHrHistConfigArea(FastLoggerAnswer receivedAnswer, IStrategyResult sr)
        {
            if (!(sr.InternalInfo is FastLoggerExtraInfo))
                return false;

            FastLoggerExtraInfo internalInfo = ((FastLoggerExtraInfo)sr.InternalInfo);

            MemoryStream ms = new MemoryStream();
            foreach (byte[] kvp in receivedAnswer)
            {
                ms.Write(kvp, 0, kvp.Length);
            }
            internalInfo.HrHistorical = ms.ToArray();

            int index = EstraiValore(internalInfo.HrHistorical, 0, out internalInfo.NumbOfHrHistoricalConfigVariables);
            if (index == 0)
            {
                return false;
            }

            internalInfo.HrHistVariableConfigurations = new HrHistVariableConfiguration[internalInfo.NumbOfHrHistoricalConfigVariables];
            for (int i = 0; i < internalInfo.NumbOfHrHistoricalConfigVariables; i++)
            {
                //Se la restante parte del buffer letto non è abbastanza grande da contenere la configurazione di una variabile
                //non tento la estrazione.
                if ((internalInfo.HrHistorical.Length - index) < (FastLoggerObjectInfo.HRHIST_SINGLE_VAR_MIN_CONF_LEN * 2))
                {
                    LoggerManager.Warn($"ID {Idtlt} Stop extracting HRHIST config variables. No space left in buffer.");
                    break;
                }

                //Se la estrazione della configurazione di una singola variabile fallisse potrei tentare di saltare
                //la zona contenente la configurazione della variabile di cui ho fallito la estrazione per passare
                //alla zona di configurazione della variabile successiva.
                //Purtroppo però non posso farlo perchè a priori non so quanto è lunga la zona di configurazione
                //finchè non arrivo ad estrarre il tipo di storicizzazione.
                //Quindi se fallisse la estrazione di uno dei campi che si trovano prima del tipo di storicizzazione
                //non sarei in grado di capire a quale indice si trova la configurazione della variabile successiva
                //e quindi non sarei in grado di saltare la configurazione che ha dato errore e passare alla successiva.
                //Perciò, al primo fallimento sono costretto a rinunciare e dichiarare fallita l'estrazione di tutta la HRHist
                if (!ExtractHrHistConfigVariable(internalInfo.HrHistorical, ref index, i, out internalInfo.HrHistVariableConfigurations[i]))
                    return false;
            }

            return true; //rivedere
        }

        //configVarIndex serve solo per i log
        private bool ExtractHrHistConfigVariable(byte[] buffer, ref int index, int configVarIndex, out HrHistVariableConfiguration hrHistVarConf)
        {
            int oldIndex = index;
            hrHistVarConf = new HrHistVariableConfiguration();

            //Estrazione dell'indice nella tabella di IO
            index = EstraiValore(buffer, index, out hrHistVarConf.IndexInIoTable);
            if (index == oldIndex)
            {
                LoggerManager.Warn($"ID {Idtlt} Error in extracting \"Index in IO table\" for HRHIST config variable in position {configVarIndex}");
                hrHistVarConf = null;
                return false;
            }
            oldIndex = index;


            //Estrazione del numero di campioni
            index = EstraiValore(buffer, index, out hrHistVarConf.NumbOfSamples);
            if (index == oldIndex)
            {
                LoggerManager.Warn($"ID {Idtlt} Error in extracting \"Number of samples\" for HRHIST config variable in position {configVarIndex}");
                hrHistVarConf = null;
                return false;
            }
            oldIndex = index;


            //Estrazione del periodo di campionamento
            index = EstraiValore(buffer, index, out hrHistVarConf.SamplingPeriod);
            if (index == oldIndex)
            {
                LoggerManager.Warn($"ID {Idtlt} Error in extracting \"Sampling period\" for HRHIST config variable in position {configVarIndex}");
                hrHistVarConf = null;
                return false;
            }
            oldIndex = index;


            //Estrazione del numero di file associato
            index = EstraiValore(buffer, index, out hrHistVarConf.FileNumber);
            if (index == oldIndex)
            {
                LoggerManager.Warn($"ID {Idtlt} Error in extracting \"File number\" for HRHIST config variable in position {configVarIndex}");
                hrHistVarConf = null;
                return false;
            }
            oldIndex = index;

            hrHistVarConf.SampleType = buffer[index++];
            hrHistVarConf.HistoryType = buffer[index++];

            byte[] extendedConfHistorytypes = { 1, 2, 3, 254 };
            if (extendedConfHistorytypes.Contains(hrHistVarConf.HistoryType))
            {
                //Estrazione del periodo di campionamento ad alta frequenza
                index = EstraiValore(buffer, index, out hrHistVarConf.HfSamplingPeriod);
                if (index == oldIndex)
                {
                    LoggerManager.Warn($"ID {Idtlt} Error in extracting \"HF Sampling period\" for HRHIST config variable in position {configVarIndex}");
                    hrHistVarConf = null;
                    return false;
                }
                oldIndex = index;


                //Estrazione dell'indirizzo della variabile
                index = EstraiValore(buffer, index, out hrHistVarConf.Address);
                if (index == oldIndex)
                {
                    LoggerManager.Warn($"ID {Idtlt} Error in extracting \"Variable address\" for HRHIST config variable in position {configVarIndex}");
                    hrHistVarConf = null;
                    return false;
                }
            }

            return true;
        }

        #endregion Estrazione area HRHIST

        #endregion Estrazione classica

        #region Metodi di estrazione statici che non salvano in IStrategyResult

        public static IdentificationAnswer GetIdentificationData(FastLoggerAnswer receivedAnswer)
        {
            IdentificationAnswer retVal = null;

            if (receivedAnswer == null)
                return retVal;

            if (receivedAnswer.objId != FastLoggerObjectID.Identification)
                return retVal;

            byte[] buffer = receivedAnswer.GetBuffer(0);
            if (buffer == null)
                return retVal;

            byte rtuModbusAddress = buffer[0];
            int index = EstraiValore(buffer, 0, out ushort rtuAddress);
            _ = EstraiValore(buffer, ref index, out string rtuToSacPwd, 16);

            retVal = new IdentificationAnswer(rtuAddress.ToString(), rtuToSacPwd, rtuModbusAddress);
            return retVal;
        }

        public static HistoricalFileHeader GetHistoricalFileHeader(FastLoggerAnswer headerAnswer)
        {
            HistoricalFileHeader fileHeader = null;
            if (headerAnswer == null)
                return fileHeader;

            if (headerAnswer.objId != FastLoggerObjectID.HistoricalFileHeader)
                return fileHeader;

            byte[] buffer = headerAnswer.GetBuffer(0);
            if (buffer == null)
                return fileHeader;

            int index = EstraiValore(buffer, 0, out uint olderSampleIndex);

            index = EstraiValore(buffer, index, out uint unixTimeStamp);

            _ = EstraiValore(buffer, index, out uint unusedIndex);

            //Secondo documentazione è in UnixTime. Il dateTime che ne deriva è in UTC.
            DateTime lastSampleTimeStamp = EpochLibrary.Unix.ToDateTime(unixTimeStamp);

            fileHeader = new HistoricalFileHeader(olderSampleIndex, unusedIndex, lastSampleTimeStamp);
            fileHeader.Dump();
            return fileHeader;
        }

        public static DateTime GetClock(FastLoggerAnswer clockAnswer)
        {
            DateTime retVal = DateTime.MinValue;

            try
            {
                byte[] buffer = clockAnswer.GetBuffer(0);
                if (buffer == null)
                    return retVal;

                int index = 0;
                _ = EstraiValore(buffer, index, out uint milleniumTime);
                retVal = EpochLibrary.ZigBee.ToDateTime(milleniumTime);
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error {e.Message} in getting clock");
            }
            return retVal;
        }

        public static FastDeviceType GetDeviceType(FastLoggerAnswer answer)
        {
            FastDeviceType retVal = FastDeviceType.UNKNOWN;
            try
            {
                //ushort usDevType;
                //int index = 0;
                //index = EstraiValore(answer.buffer, index, out usDevType);

                //if (Enum.IsDefined(typeof(FastDeviceType), usDevType))
                //    retVal = (FastDeviceType)usDevType;
                byte[] buffer = answer.GetBuffer(0);
                if (buffer == null)
                    return retVal;

                byte bDevType = buffer[0];
                if (Enum.IsDefined(typeof(FastDeviceType), bDevType))
                    retVal = (FastDeviceType)bDevType;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error {e.Message} in getting clock");
            }
            return retVal;
        }

        #endregion Metodi di estrazione statici che non salvano in IStrategyResult

        #region Estrazione valori

        //Questi metodi sono duplicati da FIO-ECUDataManager.
        //Ma sono stati modificati per invertire l'endianess

        public static int EstraiValore(byte[] buffer, int iOffset, out ushort usResult)
        {
            int upperLimit = iOffset + 1;
            if (buffer == null || buffer.Length < iOffset + 2)
            {
                usResult = 0;
                return iOffset;
            }
            int i = 0;
            usResult = buffer[upperLimit - i++];
            usResult = (ushort)((usResult << 8) + buffer[upperLimit - i++]);
            return iOffset + i;
        }
        public static int EstraiValore(byte[] buffer, int iOffset, out uint uiResult)
        {
            int upperLimit = iOffset + 3;
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                uiResult = 0;
                return iOffset;
            }
            int i = 0;
            uiResult = buffer[upperLimit - i++];
            uiResult = (uiResult << 8) + buffer[upperLimit - i++];
            uiResult = (uiResult << 8) + buffer[upperLimit - i++];
            uiResult = (uiResult << 8) + buffer[upperLimit - i++];
            return iOffset + i;
        }
        public static int EstraiValore(byte[] buffer, int iOffset, out float fResult)
        {
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                fResult = 0;
                return iOffset;
            }
            byte[] uiResult = new byte[4];
            uiResult[0] = buffer[iOffset++];
            uiResult[1] = buffer[iOffset++];
            uiResult[2] = buffer[iOffset++];
            uiResult[3] = buffer[iOffset++];
            fResult = BitConverter.ToSingle(uiResult, 0);
            return iOffset;
        }

        public static bool EstraiValore(byte[] buffer, ref int iOffset, out ushort usResult)
        {
            int offset = EstraiValore(buffer, iOffset, out usResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static bool EstraiValore(byte[] buffer, ref int iOffset, out uint uResult)
        {
            int offset = EstraiValore(buffer, iOffset, out uResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static bool EstraiValore(byte[] buffer, ref int iOffset, out float fResult)
        {
            int offset = EstraiValore(buffer, iOffset, out fResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        //Questo è preso dallo SmartlogDataManager
        public static int EstraiValore(byte[] buffer, ref int offset, out string stringValue, int len)
        {
            string sTmp = StringByteHelper.ExtendedAsciiGetString(buffer, offset, len);
            offset += len;
            stringValue = sTmp.TrimEnd('\x0');
            return offset;
        }

        public static bool EstraiValore(byte[] buffer, ref int iOffset, out double dResult, out ValidityCheck check, LogDataType logDataType)
        {
            bool extracted = false;
            dResult = Double.MaxValue;
            check = ValidityCheck.Invalid;
            switch (logDataType)
            {
                case LogDataType.W:
                    EstraiValoreLogTypeW(buffer, ref iOffset, out ushort _, out extracted, out dResult, out check);
                    break;

                case LogDataType.DW:
                    EstraiValoreLogTypeDW(buffer, ref iOffset, out uint _, out extracted, out dResult, out check);
                    break;

                case LogDataType.F:
                    EstraiValoreLogTypeF(buffer, ref iOffset, out float _, out extracted, out dResult, out check);
                    break;
            }
            return extracted;
        }

        protected static void EstraiValoreLogTypeW(byte[] buffer, ref int iOffset, out ushort usValue, out bool extracted, out double dResult, out ValidityCheck check)
        {
            check = ValidityCheck.Invalid;

            extracted = EstraiValore(buffer, ref iOffset, out usValue);
            if (extracted)
                dResult = usValue;
            else
                dResult = ushort.MaxValue;

            if (dResult != ushort.MaxValue)
                check = ValidityCheck.Ok;
        }

        protected static void EstraiValoreLogTypeDW(byte[] buffer, ref int iOffset, out uint uiValue, out bool extracted, out double dResult, out ValidityCheck check)
        {
            check = ValidityCheck.Invalid;

            extracted = EstraiValore(buffer, ref iOffset, out uiValue);
            if (extracted)
                dResult = uiValue;
            else
                dResult = uint.MaxValue;

            if (dResult != uint.MaxValue)
                check = ValidityCheck.Ok;
        }

        protected static void EstraiValoreLogTypeF(byte[] buffer, ref int iOffset, out float fValue, out bool extracted, out double dResult, out ValidityCheck check)
        {
            check = ValidityCheck.Invalid;

            extracted = EstraiValore(buffer, ref iOffset, out fValue);
            if (extracted)
                dResult = fValue;
            else
                dResult = uint.MaxValue; //Qui lascio uint.MaxValue

            //Ho verificato che se nel registro c'è il valore invalido 0xFFFFFFFF 
            //e provo ad estrarlo come un float ottengo un NaN
            if (double.IsNaN(dResult))
                dResult = uint.MaxValue; //Qui lascio uint.MaxValue

            if (dResult != uint.MaxValue)
                check = ValidityCheck.Ok;
        }

        /// <summary>
        /// Usato nell' EplogSimulator. Estrae un ushort senza swap coma negli AUSY.
        /// Diverso da quello usato normalmente nei FAST che fa lo swap dei bytes
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="iOffset"></param>
        /// <param name="usResult"></param>
        /// <returns></returns>
        public static int EstraiValoreNoSwap(byte[] buffer, int iOffset, out ushort usResult)
        {
            if (buffer == null || buffer.Length < iOffset + 2)
            {
                usResult = 0;
                return iOffset;
            }
            usResult = buffer[iOffset++];
            usResult = (ushort)((usResult << 8) + buffer[iOffset++]);
            return iOffset;
        }

        public static bool EstraiValoreNoSwap(byte[] buffer, ref int iOffset, out ushort usResult)
        {
            int offset = EstraiValoreNoSwap(buffer, iOffset, out usResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }


        #endregion Estrazione valori

        #region Estrazione dei dati letti dai files storici

        public bool ExtractFileWindow(IStrategyResult sr, byte[] receivedBuffer, ushort startWindow, ushort registries, HistoricalFileUtils historicalFileUtils, ref bool stopReading)
        {
            if (historicalFileUtils.fileParams.FileOutType == OutType.None)
            {
                return ExtractAlarmWindow(sr, receivedBuffer, registries, historicalFileUtils, ref stopReading);
            }
            else
            {
                //estraggo i log
                return ExtractLogWindow(receivedBuffer, startWindow, registries, historicalFileUtils);
            }
        }

        #region Estrazione dei log

        //In uno dei file excel rilasciati da FAST come documentazione si legge che le grandezze analogiche sono memorizzate i float su due registri
        private bool ExtractLogWindow(byte[] receivedBuffer, ushort startWindow, ushort registries, HistoricalFileUtils historicalFileUtils)
        {
            if (receivedBuffer.Length != (2 * registries))
            {
                LoggerManager.Warn($"ID {Idtlt} Length mismatch. Received: {receivedBuffer.Length} expected: {(2 * registries)}");
            }
            DateTime olderSampleTimestamp = historicalFileUtils.AddressToDateTime(startWindow);

            LoggerManager.Info($"ID {Idtlt} Window containing {registries} registers, that is {registries / historicalFileUtils.fileParams.RecordSize} records {historicalFileUtils.fileParams.RecordSize} registers long");

            int sampleIndex = 0;
            int bufferIndex = 0;
            double sampleValue;
            ValidityCheck sampleCheck;
            bool extracted = true;
            MeasureDescriptor measDesc;
            DateTime temp;

            while (bufferIndex < receivedBuffer.Length /*&& extracted*/)
            {
                measDesc = new MeasureDescriptor();
                measDesc.Grandezza = historicalFileUtils.fileParams.FileOutType;
                temp = olderSampleTimestamp.AddMinutes(sampleIndex * historicalFileUtils.fileParams.SampleInterval);

                //olderSampleTimestamp è la trasformazione in DateTime dello Unixtime che viene dall'apparato.
                //Pertanto è espresso in UTC. Devo convertirlo in Remote Time. Per farlo posso convertire da UTC a 
                //TimeZone remota, ma, visto che la TimeZone del device è assegnata ad UTC faccio la conversione da
                //TimeZone del device a TimeZone remota.
                measDesc.Timestamp_R = BaseTime.ConvertDeviceToRemoteTime(temp);

                extracted = EstraiValore(receivedBuffer, ref bufferIndex, out sampleValue, out sampleCheck, historicalFileUtils.fileParams.FileLogDataType);
                if (extracted)
                {
                    measDesc.Valore = sampleValue;
                    measDesc.Check = sampleCheck;
                }
                else
                {
                    measDesc.Valore = sampleValue; //Il valore invalido è calcolato nella estraivalore sulla base del tipo di dato
                    measDesc.Check = ValidityCheck.Invalid;
                    bufferIndex += (historicalFileUtils.fileParams.RecordSize * 2);
                    LoggerManager.Warn($"ID {Idtlt} Failure in extraction at index {bufferIndex}");
                }
                MeasuresContainer.Add(measDesc);
                //LoggerManager.Debug($"ID {idtlt} extracting record {sampleIndex} with timestamp { measDesc.Timestamp_R} and type {historicalFileUtils.fileParams.outType}");

                sampleIndex++;
            }
            return extracted;
        }

        #endregion Estrazione dei log

        #region Estrazione degli allarmi
        private bool ExtractAlarmWindow(IStrategyResult sr, byte[] receivedBuffer, ushort registries, HistoricalFileUtils historicalFileUtils, ref bool stopReading)
        {
            if (receivedBuffer.Length != (2 * registries))
            {
                LoggerManager.Warn($"ID {Idtlt} Length mismatch. Received: {receivedBuffer.Length} expected: {(2 * registries)}");
            }

            LoggerManager.Info($"ID {Idtlt} Window containing {registries} registers, that is {registries / historicalFileUtils.fileParams.RecordSize} records {historicalFileUtils.fileParams.RecordSize} registers long");

            int bufferIndex = 0;

            while (bufferIndex < receivedBuffer.Length && !stopReading)
            {
                ExtractAlarmRecord(sr, receivedBuffer, bufferIndex, ref stopReading);
                bufferIndex += (historicalFileUtils.fileParams.RecordSize * 2);
            }

            return true;
        }

        private void ExtractAlarmRecord(IStrategyResult sr, byte[] receivedBuffer, int bufferIndex, ref bool stopReading)
        {
            int index = bufferIndex;
            if (!EstraiValore(receivedBuffer, ref index, out uint varCode))
            {
                LoggerManager.Warn($"ID {Idtlt} Failure in extraction alarm variable code at index {index}");
                return;
            }

            if (!EstraiValore(receivedBuffer, ref index, out ushort status))
            {
                LoggerManager.Warn($"ID {Idtlt} Failure in extraction alarm status at index {index}");
                return;
            }

            if (!EstraiValore(receivedBuffer, ref index, out uint unixTimeStamp))
            {
                LoggerManager.Warn($"ID {Idtlt} Failure in extraction alarm timestamp at index {index}");
                return;
            }

            //Ho letto una parte di file dove non c'è niente. Tanto che il timestamp dell'evento è vuoto.
            //Smetto di estrarre e smetto di leggere
            if (unixTimeStamp == 0x00)
            {
                LoggerManager.Warn($"ID {Idtlt} Empty event found");
                stopReading = true;
                return;
            }


            if (!EstraiValore(receivedBuffer, ref index, out float param1))
            {
                LoggerManager.Warn($"ID {Idtlt} Failure in extraction alarm param1 at index {index}");
                return;
            }

            if (!EstraiValore(receivedBuffer, ref index, out uint param2))
            {
                LoggerManager.Warn($"ID {Idtlt} Failure in extraction alarm param2 at index {index}");
                return;
            }

            if (!EstraiValore(receivedBuffer, ref index, out ushort param3))
            {
                LoggerManager.Warn($"ID {Idtlt} Failure in extraction alarm param3 at index {index}");
                return;
            }

            DateTime alarmTimeStamp = EpochLibrary.Unix.ToDateTime(unixTimeStamp);
            LoggerManager.Debug($"ID {Idtlt} Extracted alarm. UnixTime: {unixTimeStamp} ({alarmTimeStamp} UTC) VarCode: 0x{varCode:X4} Status: {status} Param1: {param1} Param2: {param2} Param3: {param3}");
            ushort varType = (ushort)(varCode >> 16);

            FastLoggerVarType variableType = FastLoggerObjectInfo.GetVarType(varType);
            if (variableType == FastLoggerVarType.NONE)
            {
                LoggerManager.Warn($"ID {Idtlt} Extracted alarm. Can't identify variable type from 0x{varType:2}");
                return;
            }

            FastLoggerVariable variable = FastLoggerObjectInfo.GetVariable(deviceType, varCode);
            if (variable == FastLoggerVariable.NONE)
            {
                LoggerManager.Warn($"ID {Idtlt} Extracted alarm. Can't identify variable from 0x{varCode:X4}");
                return;
            }

            FastAlarmData fastAlarmData = new FastAlarmData(variableType, variable, varCode, status, unixTimeStamp, param1, param2, param3);
            ExtractFastAlarmData(sr, fastAlarmData);
        }

        private void ExtractFastAlarmData(IStrategyResult sr, FastAlarmData fastAlarmData)
        {
            //I possibili valori di STATUS per gli eventi digitali vanno da 0 a 3
            //Potrei discriminare anche sul valore di status

            //I possibili valori di STATUS per gli eventi analogici vanno da 5 a 19
            //Potrei discriminare anche sul valore di status

            //L'evento per cui STATUS == 4 è l'evento di rientro delle soglie 
            //L'evento per cui STATUS == 20 indica una variazione di una variabile intera
            //L'evento per cui STATUS == 21 indica una variazione di una variabile float

            if ((fastAlarmData.variableType == FastLoggerVarType.DI) || (fastAlarmData.variableType == FastLoggerVarType.DO))
            {
                //Estraggo i DIN e li metto dentro senza verificare il LastCodeve.
                //Eventialmente toglierò i DIN duplicati in postProcess.
                DinStatusInfo dinInfo = CreateDinInfoFromDigitalAlarm(fastAlarmData);
                if (dinInfo != null)
                    sr.DinStatusInfos.Add(dinInfo);
            }
            else
            {
                //Estraggo gli eventi e li metto dentro senza verificare il LastCodeve.
                //Eventialmente toglierò gli eventi duplicati in postProcess.
                //Forse è il caso di metterlo negli in sr.AlarmEvent ?
                MeterEvent me = CreateMeterEventFromAnalogAlarm(fastAlarmData);
                if (me != null)
                    sr.Events.Add(me);
            }
        }

        private DinStatusInfo CreateDinInfoFromDigitalAlarm(FastAlarmData fastAlarmData)
        {
            ////Per adesso gestisco le configurazioni presenti sul cliente, ossia:
            ////Nessun ingresso digitale negli EPLOG e due ingressi per i GLOG
            ////In realtàl'EPLOG supporta fino a due ingressi digitale ed il GLOG ne supporta fino a sei

            //Il VarCode è una doubleword composta da una parte alta in cui si identifica il tipo di variabile
            //ed una parte bassa in cui si identifica l'indirizzo fisico della variabile.
            //Negli ingressi digitali la parte alta vale 100 (0x64) mentre la parte bassa, ossia l'indirizzo
            //fisico, parte da 0. Pertanto l'ingresso digitale 1 avrà indirizzo 0
            int diNumber = (int)(fastAlarmData.varCode & 0x0000FFFF) + 1;

            //L'EPLOG gestisce al massimo due ingressi digitali mentre il GLOG ne gestisce 6
            if ((diNumber < 0) ||
                ((deviceType == FastDeviceType.EPLOG) && (diNumber > 2)) ||
                ((deviceType == FastDeviceType.GLOG) && (diNumber > 6)))
            {

                LoggerManager.Warn($"ID {Idtlt} digital input number {diNumber} is invalid for device {deviceType}");
                return null;
            }


            DinLogicalStatus dinLogilcalStatus;
            switch (fastAlarmData.status)
            {
                case 0x00:
                case 0x03:
                    dinLogilcalStatus = DinLogicalStatus.Normal;
                    break;

                case 0x01:
                case 0x02:
                    dinLogilcalStatus = DinLogicalStatus.Active;
                    break;

                default:
                    LoggerManager.Warn($"ID {Idtlt} Unexpected digital input status {fastAlarmData.status}");
                    return null;
            }

            //Nei FAST il meter indica se l'ingresso digitale è in stato normale o attivo.
            //Indica lo stato logico dell'ingresso digitale e non lo stato fisico del contatto
            DinStatusInfo dinStatusInfo = new DinStatusInfo()
            {
                DinNumber = diNumber,
                LogicalStatus = dinLogilcalStatus,
                Timestamp = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(fastAlarmData.unixTimeStamp)),
                //Nel progressivo metto lo UnixTime che ricevo dall'apparato
                ProgressivoDin = fastAlarmData.unixTimeStamp
            };
            return dinStatusInfo;
        }

        private MeterEvent CreateMeterEventFromAnalogAlarm(FastAlarmData fastAlarmData)
        {
            //Secondo email di Bresciani del 09/06/2021 12:25 lo status 4 non si può presentare
            if (fastAlarmData.status == 4)
            {
                return CreateMeterEventFromAlarm4(fastAlarmData);
            }
            else if ((fastAlarmData.status >= 5) && (fastAlarmData.status <= 19))
            {
                return CreateMeterEventFromAlarm5to19(fastAlarmData);
            }
            else if ((fastAlarmData.status == 20) || (fastAlarmData.status == 21))
            {
                return CreateMeterEventFromAlarm20e21(fastAlarmData);
            }
            else
            {
                //Per adesso non decodifico questi allarmi
            }
            return null;
        }

        private MeterEvent CreateMeterEvent(FastAlarmData fastAlarmData)
        {
            MeterEvent me = new MeterEvent();
            //fastAlarmData.eventTimeStamp è la trasformazione in DateTime dello Unixtime che viene dall'apparato.
            //Pertanto è espresso in UTC. Devo convertirlo in Remote Time. Per farlo posso convertire da UTC a 
            //TimeZone remota, ma, visto che la TimeZone del device è assegnata ad UTC faccio la conversione da
            //TimeZone del device a TimeZone remota.
            me.DataEvento = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(fastAlarmData.unixTimeStamp));
            me.HexEvento = fastAlarmData.status.ToString("X2", System.Globalization.CultureInfo.InvariantCulture);
            me.ProgressivoEvento = fastAlarmData.unixTimeStamp;
            me.SourceQueue = (int)LogSource.metrological_alarm;
            return me;
        }

        private MeterEvent CreateMeterEventFromAlarm4(FastAlarmData fastAlarmData)
        {
            MeterEvent me = CreateMeterEvent(fastAlarmData);

            EgId.EInfo einfo = GeAlarm4Description(fastAlarmData.variable);
            me.GlobalID = einfo.globalID;
            me.InizioFine = einfo.fase;
            me.Descrizione = einfo.description;

            me.InfoAggiuntive1 = GetAddInfo1ForAnalogAlarm(fastAlarmData);
            me.InfoAggiuntive2 = GetAddInfo2ForAnalogAlarm(fastAlarmData);

            return me;
        }

        private MeterEvent CreateMeterEventFromAlarm20e21(FastAlarmData fastAlarmData)
        {
            MeterEvent me = CreateMeterEvent(fastAlarmData);

            EgId.EInfo einfo = new EgId.EInfo("Modifica di un parametro", EventStartEnd.NonDefinito, EgId.ModificaParametro);
            me.GlobalID = einfo.globalID;
            me.InizioFine = einfo.fase;
            me.Descrizione = einfo.description;

            me.InfoAggiuntive1 = fastAlarmData.variableType.ToString();
            return me;
        }

        private MeterEvent CreateMeterEventFromAlarm5to19(FastAlarmData fastAlarmData)
        {
            ushort alarmPhaseUs = (ushort)(fastAlarmData.status / 5);
            ushort alarmThresUs = (ushort)(fastAlarmData.status % 5);
            EventStartEnd startEnd = EventStartEnd.NonDefinito;
            switch (alarmPhaseUs)
            {
                case 1:
                case 2:
                    startEnd = EventStartEnd.Inizio;
                    break;

                case 0:
                case 3:
                    startEnd = EventStartEnd.Fine;
                    break;

                default:
                    LoggerManager.Warn($"ID {Idtlt} Unexpected value {alarmPhaseUs} for phase event");
                    break;
            }

            MeterEvent me = CreateMeterEvent(fastAlarmData);

            EgId.EInfo einfo = GetAnalogAlarmDescription(new Tuple<ushort, FastLoggerVariable>(alarmThresUs, fastAlarmData.variable));
            me.GlobalID = einfo.globalID;
            me.InizioFine = startEnd;
            me.Descrizione = einfo.description;

            if (einfo.globalID != EgId.Unknown)
            {
                me.InfoAggiuntive1 = GetAddInfo1ForAnalogAlarm(fastAlarmData);
                me.InfoAggiuntive2 = GetAddInfo2ForAnalogAlarm(fastAlarmData);
            }
            else
            {
                LoggerManager.Warn($"ID {Idtlt} Missing event ID for status {fastAlarmData.status} (threshold {alarmThresUs}) for variable {fastAlarmData.variable}");
            }
            return me;
        }

        private string GetAddInfo1ForAnalogAlarm(FastAlarmData fastAlarmData)
        {
            //In questo switch, per prudenza, lascio anche le variabili di soglia, che sono di tipo 
            //FV (Float Value) ma, secondo quanto detto da Bresciani nella email del 09/06/2021 12:25 
            //non dovrebbero essere necessarie perchè le variabili associate agli eventi di superamento  
            //soglia sono solo le variabili di tipo AI (Analog input) ossia P, P_UP, P_DOWN e T.
            string info1 = string.Empty;
            switch (fastAlarmData.variable)
            {
                case FastLoggerVariable.P:    //Questa è una variabile AI
                    info1 = $"P: {fastAlarmData.param1}";
                    break;

                case FastLoggerVariable.P_UP:    //Questa è una variabile AI
                case FastLoggerVariable.P_UP_HH: //Questa è una variabile di tipo FV
                case FastLoggerVariable.P_UP_H:  //Questa è una variabile di tipo FV
                case FastLoggerVariable.P_UP_L:  //Questa è una variabile di tipo FV
                case FastLoggerVariable.P_UP_LL: //Questa è una variabile di tipo FV
                    info1 = $"P_UP: {fastAlarmData.param1}";
                    break;

                case FastLoggerVariable.P_DOWN:     //Questa è una variabile AI
                case FastLoggerVariable.P_DOWN_HH:  //Questa è una variabile di tipo FV
                case FastLoggerVariable.P_DOWN_H:   //Questa è una variabile di tipo FV
                case FastLoggerVariable.P_DOWN_L:   //Questa è una variabile di tipo FV
                case FastLoggerVariable.P_DOWN_LL:  //Questa è una variabile di tipo FV
                    info1 = $"P_DOWN: {fastAlarmData.param1}";
                    break;

                case FastLoggerVariable.T:     //Questa è una variabile AI
                case FastLoggerVariable.T_HH:  //Questa è una variabile di tipo FV
                case FastLoggerVariable.T_H:   //Questa è una variabile di tipo FV
                case FastLoggerVariable.T_L:   //Questa è una variabile di tipo FV
                case FastLoggerVariable.T_LL:  //Questa è una variabile di tipo FV
                    info1 = $"T: {fastAlarmData.param1 + KELVIN_BASE}";
                    break;

                default:
                    info1 = $"UNKNOWN: {fastAlarmData.param1}";
                    break;
            }

            return info1;
        }

        private string GetAddInfo2ForAnalogAlarm(FastAlarmData fastAlarmData)
        {
            return $"Alarm state: {(fastAlarmData.param2 & 0x00000001) > 0}";
        }

        #region Codici allarme 4
        protected virtual EgId.EInfo GeAlarm4Description(FastLoggerVariable var)
        {
            EgId.EInfo Result;
            if (deviceType == FastDeviceType.GLOG && glogAlarm4Desc.TryGetValue(var, out Result))
            {
                return Result;
            }
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        private readonly static Dictionary<FastLoggerVariable, EgId.EInfo> glogAlarm4Desc = new Dictionary<FastLoggerVariable, EgId.EInfo>()
        {
            [FastLoggerVariable.P_UP_HH] = new EgId.EInfo("Rientro dal superamento della soglia Alta Alta di Pressione a Monte", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaPressioneMonteAltaAlta),
            [FastLoggerVariable.P_UP_H] = new EgId.EInfo("Rientro dal superamento della soglia Alta di Pressione a Monte", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaPressioneMonteAlta),
            [FastLoggerVariable.P_UP_L] = new EgId.EInfo("Rientro dal superamento della soglia Bassa di Pressione a Monte", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaPressioneMonteBassa),
            [FastLoggerVariable.P_UP_LL] = new EgId.EInfo("Rientro dal superamento della soglia Bassa Bassa di Pressione a Monte", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaPressioneMonteBassaBassa),

            [FastLoggerVariable.P_DOWN_HH] = new EgId.EInfo("Rientro dal superamento della soglia Alta Alta di Pressione a Valle", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaPressioneValleAltaAlta),
            [FastLoggerVariable.P_DOWN_H] = new EgId.EInfo("Rientro dal superamento della soglia Alta di Pressione a Valle", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaPressioneValleAlta),
            [FastLoggerVariable.P_DOWN_L] = new EgId.EInfo("Rientro dal superamento della soglia Bassa di Pressione a Valle", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaPressioneValleBassa),
            [FastLoggerVariable.P_DOWN_LL] = new EgId.EInfo("Rientro dal superamento della soglia Bassa Bassa di Pressione a Valle", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaPressioneValleBassaBassa),

            [FastLoggerVariable.T_HH] = new EgId.EInfo("Rientro dal superamento della soglia Alta Alta di Temperatura", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaTemperaturaAltaAlta),
            [FastLoggerVariable.T_H] = new EgId.EInfo("Rientro dal superamento della soglia Alta di Temperatura", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaTemperaturaAlta),
            [FastLoggerVariable.T_L] = new EgId.EInfo("Rientro dal superamento della soglia Bassa di Temperatura", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaTemperaturaBassa),
            [FastLoggerVariable.T_LL] = new EgId.EInfo("Rientro dal superamento della soglia Bassa Bassa di Temperatura", EventStartEnd.NonDefinito, EgId.RientroSuperamentoSogliaTemperaturaBassaBassa),

            ////Codifica degli stessi allarmi come Fine del superamento 
            //[FastLoggerVariable.P_UP_HH] = new EgId.EInfo("Superamento della soglia Alta Alta di Pressione a Monte", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteAltaAlta),
            //[FastLoggerVariable.P_UP_H] = new EgId.EInfo("Superamento della soglia Alta di Pressione a Monte", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteAlta),
            //[FastLoggerVariable.P_UP_L] = new EgId.EInfo("Superamento della soglia Bassa di Pressione a Monte", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteBassa),
            //[FastLoggerVariable.P_UP_LL] = new EgId.EInfo("Superamento della soglia Bassa Bassa di Pressione a Monte", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteBassaBassa),

            //[FastLoggerVariable.P_DOWN_HH] = new EgId.EInfo("Superamento della soglia Alta Alta di Pressione a Valle", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleAltaAlta),
            //[FastLoggerVariable.P_DOWN_H] = new EgId.EInfo("Superamento della soglia Alta di Pressione a Valle", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleAlta),
            //[FastLoggerVariable.P_DOWN_L] = new EgId.EInfo("Superamento della soglia Bassa di Pressione a Valle", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleBassa),
            //[FastLoggerVariable.P_DOWN_LL] = new EgId.EInfo("Superamento della soglia Bassa Bassa di Pressione a Valle", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleBassaBassa),

            //[FastLoggerVariable.T_HH] = new EgId.EInfo("Superamento della soglia Alta Alta di Temperatura", EventStartEnd.Fine, EgId.SuperamentoSogliaTemperaturaAltaAlta),
            //[FastLoggerVariable.T_H] = new EgId.EInfo("Superamento della soglia Alta di Temperatura", EventStartEnd.Fine, EgId.SuperamentoSogliaTemperaturaAlta),
            //[FastLoggerVariable.T_L] = new EgId.EInfo("Superamento della soglia Bassa di Temperatura", EventStartEnd.Fine, EgId.SuperamentoSogliaTemperaturaBassa),
            //[FastLoggerVariable.T_LL] = new EgId.EInfo("Superamento della soglia Bassa Bassa di Temperatura", EventStartEnd.Fine, EgId.SuperamentoSogliaTemperaturaBassaBassa),
        };

        #endregion Codici allarme 4

        #region Codici allarmi analogici
        /// <summary>
        /// La Tupla di ingresso contiene un unsigned short che indica quale 
        /// soglia è stata superata e la variabile digitale coinvolta nell'evento
        /// </summary>
        /// <param name="keyTupla">
        /// La Tupla di ingresso contiene un unsigned short che indica quale 
        /// soglia è stata superata e la variabile digitale coinvolta nell'evento
        /// </param>
        /// <returns>Restituisce un EgId.EInfo contenente la descrizione ell'evento, 
        /// ma la fase non è significativa perchè deve essere calcolata a parte</returns>
        protected virtual EgId.EInfo GetAnalogAlarmDescription(Tuple<ushort, FastLoggerVariable> keyTupla)
        {
            EgId.EInfo Result;
            if (deviceType == FastDeviceType.GLOG && GlogAnalogAlarmDesc.TryGetValue(keyTupla, out Result))
            {
                return Result;
            }
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        //Secondo la email di Bresciani del 09/06/2021 12:25 gli allarmi di superamento soglia vengono codificati
        //utilizzanto il resto della divisione per indicare la soglia attraversata e le variabili di ingresso digitale per indicare 
        //il tipo di grandezza. Secondo Bresciani le variabili di tipo soglia non sono usate per la codifica degli allarmi analogici
        //e quindi qui non le metto.
        //Secondo me le variabili di tipo soglia potrebbero essere utilizzate nella codifica dell'evento 4, ma sempre nella stessa
        //email lui ha detto che nella realtà l'evento 4 non è usato. 
        //Io metto la decodifica dell'evento 4 a parte ed anche un dizionario delle einfo dedicato solo all'evento 4.
        private readonly static Dictionary<Tuple<ushort, FastLoggerVariable>, EgId.EInfo> GlogAnalogAlarmDesc = new Dictionary<Tuple<ushort, FastLoggerVariable>, EgId.EInfo>()
        {
            [new Tuple<ushort, FastLoggerVariable>(0x00, FastLoggerVariable.P_UP)] = new EgId.EInfo("Superamento della soglia Bassa Bassa di Pressione a Monte", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaPressioneMonteBassaBassa),
            [new Tuple<ushort, FastLoggerVariable>(0x01, FastLoggerVariable.P_UP)] = new EgId.EInfo("Superamento della soglia Bassa di Pressione a Monte", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaPressioneMonteBassa),
            [new Tuple<ushort, FastLoggerVariable>(0x02, FastLoggerVariable.P_UP)] = new EgId.EInfo("Superamento della soglia Alta di Pressione a Monte", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaPressioneMonteAlta),
            [new Tuple<ushort, FastLoggerVariable>(0x03, FastLoggerVariable.P_UP)] = new EgId.EInfo("Superamento della soglia Alta Alta di Pressione a Monte", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaPressioneMonteAltaAlta),

            [new Tuple<ushort, FastLoggerVariable>(0x00, FastLoggerVariable.P_DOWN)] = new EgId.EInfo("Superamento della soglia Bassa Bassa di Pressione a Valle", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaPressioneValleBassaBassa),
            [new Tuple<ushort, FastLoggerVariable>(0x01, FastLoggerVariable.P_DOWN)] = new EgId.EInfo("Superamento della soglia Bassa di Pressione a Valle", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaPressioneValleBassa),
            [new Tuple<ushort, FastLoggerVariable>(0x02, FastLoggerVariable.P_DOWN)] = new EgId.EInfo("Superamento della soglia Alta di Pressione a Valle", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaPressioneValleAlta),
            [new Tuple<ushort, FastLoggerVariable>(0x03, FastLoggerVariable.P_DOWN)] = new EgId.EInfo("Superamento della soglia Alta Alta di Pressione a Valle", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaPressioneValleAltaAlta),

            [new Tuple<ushort, FastLoggerVariable>(0x00, FastLoggerVariable.T)] = new EgId.EInfo("Superamento della soglia Bassa Bassa di Temperatura", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaTemperaturaBassaBassa),
            [new Tuple<ushort, FastLoggerVariable>(0x01, FastLoggerVariable.T)] = new EgId.EInfo("Superamento della soglia Bassa di Temperatura", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaTemperaturaBassa),
            [new Tuple<ushort, FastLoggerVariable>(0x02, FastLoggerVariable.T)] = new EgId.EInfo("Superamento della soglia Alta di Temperatura", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaTemperaturaAlta),
            [new Tuple<ushort, FastLoggerVariable>(0x03, FastLoggerVariable.T)] = new EgId.EInfo("Superamento della soglia Alta Alta di Temperatura", EventStartEnd.NonDefinito, EgId.SuperamentoSogliaTemperaturaAltaAlta),
        };

        #endregion Codici allarmi digitali

        #endregion Estrazione degli allarmi

        #endregion Estrazione dei dati letti dai files storici

        #region Post process

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            if (SmartGridExtraction)
            {
                GroupMeasuresInSingleSamples(sr);
            }
            else
            {
                GroupMeasuresInMeterTrace(sr, OutType.T_15, OutType.T_h);
                GroupMeasuresInMeterTrace(sr, OutType.P_15, OutType.P_h);
            }
        }

        #region  Raggruppamento in SingleSample per SmartGrid

        protected void GroupMeasuresInSingleSamples(IStrategyResult sr)
        {
            if (MeasuresContainer.Count == 0)
                return;

            DateTime maxDt = MeasuresContainer.Max(mc => mc.Timestamp_R);
            LoggerManager.Info($"Most recent timestamp: {maxDt}");

            //Con la rimozione della CTV non devo mandare ad MDM i campioni statistici.
            //I valori minimi e massimi non interessano.
            //Evito di leggere i valori minimi e massimi, ma voglio anche filtrare i measure descriptor
            //in modo da prendere solo i valori medi T_mean, P_mean, Pu_mean.
            List<MeasureDescriptor> InvalidForSS = new List<MeasureDescriptor>();
            InvalidForSS.AddRange(MeasuresContainer.Where(md => !DataHelper.IsAValidSingleSampleOutType(md.Grandezza)).ToList());

            //Rimuovo i campioni letti che non verrebbero mandati ad MDM perchè non interessanti (Valori minimi e massimi)
            if (InvalidForSS.Any())
            {
                OutType[] invalidOt = InvalidForSS.Select(md => md.Grandezza).Distinct().ToArray();
                string otString = string.Join(";", invalidOt);
                LoggerManager.Warn($"ID {Idtlt} {InvalidForSS.Count} Samples will not be sent to MDM because of an invalid OutType {otString} ");
                MeasuresContainer = MeasuresContainer.Except(InvalidForSS).ToList();
            }

            foreach (MeasureDescriptor md in MeasuresContainer)
            {
                try
                {
                    //Sostituisco l'OutType usato nella estrazione con quello da usare per l'invio ad MDM
                    md.Grandezza = GetOutTypeForSingleSample(deviceType, md.Grandezza);

                    //Correggo il valore sulla base dell'outType, e delle unità di misura.
                    //Il metodo di correzione del valore funziona bene sia
                    //che si passi l'OutType originale che quello corretto
                    md.Valore = GetCorrectedValueForForSingleSample(md.Grandezza, md.Valore, ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig);
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"ID {Idtlt} Exception in OutType and value correction for {md.Grandezza}:{md.Valore}{Environment.NewLine}{e}");
                    continue;
                }

                sr.SamplesList.Add(new SingleSample()
                {
                    TimeStamp = md.Timestamp_R,
                    PhysicalQuantity = md.Grandezza,
                    Value = md.Valore
                });
            }
        }

        #endregion  Raggruppamento in SingleSample per SmartGrid


        #region Mapping for MDM/TSG

        private static double GetCorrectedValueForForSingleSample(OutType origOutType, double origValue, FastConfig fastConfig)
        {
            if (origValue == 0xFFFFFFFF)
                return 0;

            double result = origValue;
            switch (origOutType)
            {
                case OutType.Pu:
                case OutType.Pu_min:
                case OutType.Pu_mean:
                case OutType.Pu_max:
                    result *= fastConfig.getPuKmolt();
                    break;

                case OutType.P:
                case OutType.P_15:
                case OutType.P_h:
                case OutType.P_min:
                case OutType.P_mean:
                case OutType.P_max:
                    result *= fastConfig.getPdKmolt();
                    break;

                case OutType.T:
                case OutType.T_15:
                case OutType.T_h:
                case OutType.T_min:
                case OutType.T_mean:
                case OutType.T_max:
                case OutType.Tenv:
                    result += fastConfig.getDeltaT();
                    break;

                case OutType.Qm:
                case OutType.Qm_15:
                case OutType.Qm_1h:
                    result *= fastConfig.getQKmolt();
                    break;

                case OutType.Qb:
                case OutType.Qb_15:
                case OutType.Qb_h:
                    result *= fastConfig.getQKmolt();
                    break;

                default:
                    break;

            }
            return result;
        }

        //SingleSample
        public static OutType GetOutTypeForSingleSample(FastDeviceType deviceType, OutType origOutType)
        {
            return (deviceType == FastDeviceType.EPLOG) ? GetOutTypeForSingleSampleForEPLOG(origOutType) : DataHelper.GetOutTypeForSingleSample(origOutType);
        }
        private static OutType GetOutTypeForSingleSampleForEPLOG(OutType origOutType)
        {
            switch (origOutType)
            {
                case OutType.T:
                case OutType.T_15:
                case OutType.T_mean:   //Ma nell'EPLOG possono essere solo T_15 e T. A cosa serve T_mean?
                    return OutType.Tenv;
            }
            return DataHelper.GetOutTypeForSingleSample(origOutType);
        }

        //// CTV
        //public static OutType GetOutTypeForCTV(FastDeviceType deviceType, OutType origOutType)
        //{
        //    return (deviceType == FastDeviceType.EPLOG) ? GetOutTypeForCTVForEPLOG(origOutType) : DataHelper.GetOutTypeForCTV(origOutType);
        //}
        //private static OutType GetOutTypeForCTVForEPLOG(OutType origOutType)
        //{
        //    switch (origOutType)
        //    {
        //        case OutType.T:
        //        case OutType.T_15:
        //        case OutType.T_h:
        //        case OutType.T_min:
        //        case OutType.T_mean:
        //        case OutType.T_max:
        //            return OutType.Tenv;
        //    }
        //    return DataHelper.GetOutTypeForCTV(origOutType);
        //}

        #endregion


        #region  Raggruppamento in MeterTraces per RetiAMM

        //Codice duplicato dal datamanager SNAM Vedere se è utile metterlo nel MeasureStorageDataManager
        private void GroupMeasuresInMeterTrace(IStrategyResult sr, OutType samplesOutType, OutType traceOutType)
        {
            DataHelper.Period period = DataHelper.GetPeriodFromOutType(traceOutType);
            int traceLen = 25;
            if (period == DataHelper.Period.QuarterHour)
                traceLen = 100;

            ////Nel caso di trace quartorarie devo produrre una metertrace per ogni giorno in cui ho dei campioni.
            //List<DateTime> dates = new List<DateTime>();
            //foreach (MeasureDescriptor smd in MeasuresContainer.Where(smd => (smd.Grandezza == samplesOutType) && (!dates.Contains(smd.Timestamp_R))))
            //{
            //    dates.Add(smd.Timestamp_R);
            //}

            //List<DateTime> dates = MeasuresContainer.Where(smd => (smd.Grandezza == samplesOutType)).Select(smd1 => smd1.Timestamp_R).Distinct().ToList();
            List<DateTime> dates = MeasuresContainer.Where(smd => (smd.Grandezza == samplesOutType)).Select(smd1 => smd1.Timestamp_R.AddHours(-ofg).AddMinutes(-15).Date).Distinct().ToList();

            List<MeasureDescriptor> samplesOfDay = new List<MeasureDescriptor>();
            DateTime earliestDay = dates.Min(date => date);
            foreach (DateTime d in dates)
            {
                LoggerManager.Debug(d.ToString());
                samplesOfDay = MeasuresContainer.OfType<MeasureDescriptor>().Where((smd) => (smd.Grandezza == samplesOutType) && (smd.Timestamp_R.AddHours(-ofg).AddMinutes(-15).Date == d)).OrderBy(smd1 => smd1.Timestamp_R).ToList();
                MeterTrace meterTrace = new MeterTrace();

                meterTrace.TraceReadingTime = DateTime.Now;
                meterTrace.SummerTime = false;
                meterTrace.Period = (byte)period;
                meterTrace.ReferenceDate = d;
                meterTrace.PhysicalQuantity = traceOutType;

                //meterTrace.Check = new ValidityCheck[traceLen];
                //Inizializza tutti i check a ValidityCheck.Null
                meterTrace.Check = Enumerable.Repeat(ValidityCheck.Null, traceLen).ToArray();
                meterTrace.TariffId = new byte[traceLen];
                meterTrace.Values = new double[traceLen];

                //Nel protocollo SNAM posso richiedere il giorno corrente o il giorno precedente,
                //quindi l'array dates sarà composto da due date: quelle del giorno corrente e
                //quella del giorno precedente. Se la data delle meterTrace su cui sto lavorando è
                //la data più vecchia allora significa che sto lavorando alla meterTrace del giorno 
                //precedente e devo mettere ForceWriting a true.
                if (d == earliestDay)
                    meterTrace.ForceWriting = true;

                if ((samplesOutType == OutType.Qb_15) && (traceOutType == OutType.Qb_h))
                {
                    //Dal momento che le portate quartorarie sono espresse in Smc/h per ottenere 
                    //il campione orario dai quattro campioni quartorari devo fare la media dei 4
                    //campioni, ossia sommarli e poi dividere per 4 il risultato della somma.
                    BuildHourlyTraceFromQuarters_AvarageMode(meterTrace, samplesOfDay);
                    LoggerManager.Debug(string.Format("ID {0}: result:{1}\n", sr.IDTLT, LogHelper.DumpObject(meterTrace)));
                    sr.Trace.Add(meterTrace);
                }
                else if (((samplesOutType == OutType.T_15) && (traceOutType == OutType.T_h)) ||
                          ((samplesOutType == OutType.P_15) && (traceOutType == OutType.P_h)) ||
                          ((samplesOutType == OutType.Pu_15) && (traceOutType == OutType.Pu_h)))
                {
                    //In questi casi come faccio ad estrarre il campione orario sulla base dei quatro campioni
                    //quartorari? 
                    //Se ogni campione quartorario fosse il risultato della media sul quarto d'ora allora,
                    //per ottenere il campione orario dovrei fare una media dei quattro campioni quartorari.
                    //Se invece il campione quartorario fosse solo il campionamento della grandezza istantanea
                    //presa allo scadere del quarto d'ora allora dovrei semplicemente prendere considerare solo
                    //i campioni presi allo scadere dell'ora.

                    ////Anche se forse non è il modo piu' giusto, per adesso provo a fare la media
                    //buildHourlyTraceFromQuarters_AvarageMode(meterTrace, samplesOfDay);
                    BuildHourlyTraceFromQuarters_SamplingMode(meterTrace, samplesOfDay);
                    LoggerManager.Debug(string.Format("ID {0}: result:{1}\n", sr.IDTLT, LogHelper.DumpObject(meterTrace)));
                    sr.Trace.Add(meterTrace);
                }

                MeasuresContainer.RemoveAll(md => samplesOfDay.Contains(md));
            }
        }


        //Codice duplicato dal datamanager SNAM Vedere se è utile metterlo nel MeasureStorageDataManager
        private void BuildHourlyTraceFromQuarters_AvarageMode(MeterTrace meterTrace, List<MeasureDescriptor> samplesOfDay)
        {
            List<MeasureDescriptor> samplesInHour;
            int hourlySampleIndex = 0;  //Hourly Sample Index: indice nell'array di campioni orari
            double hourlySampleValue = 0;
            ValidityCheck hourlySampleCheck = ValidityCheck.Null;
            MeasureDescriptor currentQuarterSample = null;

            uint valueForInvalidSample = uint.MaxValue;
            if (meterTrace.PhysicalQuantity == OutType.Qb_h)
                valueForInvalidSample = 0xFFFFFF;


            //Calcolo il timestamp del campione più vecchio. 
            //Auspicabilmente è quello di OFG + 15 minuti ma non è detto.
            //I primi campioni del giorno potrebbero mancare.
            DateTime firstSampleTime = samplesOfDay.Min(s => s.Timestamp_R);
            //Risalgo alla data di riferimento del primo campione che ho.
            firstSampleTime = firstSampleTime.AddHours(-ofg).AddMinutes(-15).Date;
            //Da questa ricavo il timestamp del primo campione del giorno.
            firstSampleTime = firstSampleTime.AddHours(ofg).AddMinutes(15);
            //Calcolo anche il timestamp dell'ultimo campione del giorno
            DateTime lastSampleTime = firstSampleTime.AddMinutes(-15).AddDays(1);

            DateTime firstSampleTimeInHour = firstSampleTime;

            while (firstSampleTimeInHour < lastSampleTime)
            {
                //Recupero i quattro campioni dell'ora
                samplesInHour = new List<MeasureDescriptor>();
                for (int i = 0; i <= 3; i++)
                {
                    //samplesInHour.Add(samplesOfDay.FirstOrDefault(smd => smd.Timestamp_R == firstSampleTimeInHour.AddMinutes(i * 15)));
                    currentQuarterSample = samplesOfDay.FirstOrDefault(smd => smd.Timestamp_R == firstSampleTimeInHour.AddMinutes(i * 15));
                    if (currentQuarterSample != null)
                        samplesInHour.Add(currentQuarterSample);
                }

                if (samplesInHour.Count == 4)
                {
                    CompleteSampleCalculate(samplesInHour, valueForInvalidSample, out hourlySampleValue, out hourlySampleCheck);
                }
                else if (samplesInHour.Count == 0)
                {
                    EmptySampleCalculate(out hourlySampleValue, out hourlySampleCheck);
                }
                else //if ((samplesInHour.Count > 0) && (samplesInHour.Count < 4))
                {
                    IncompleteSampleCalculate(samplesInHour, firstSampleTimeInHour, out hourlySampleValue, out hourlySampleCheck);
                }

                meterTrace.Values[hourlySampleIndex] = hourlySampleValue;
                meterTrace.Check[hourlySampleIndex] = hourlySampleCheck;
                hourlySampleIndex++;
                firstSampleTimeInHour = firstSampleTimeInHour.AddHours(1);
            }
        }

        private void CompleteSampleCalculate(List<MeasureDescriptor> samplesInHour, uint valueForInvalidSample, out double hourlySampleValue, out ValidityCheck hourlySampleCheck)
        {
            hourlySampleValue = valueForInvalidSample;
            hourlySampleCheck = ValidityCheck.Invalid;

            //Se ci sono tutti e quattro i campioni dell'ora allora estraggo valore e validità
            if (samplesInHour.All(sample => sample.Check == ValidityCheck.Ok))
            {
                hourlySampleValue = samplesInHour.Sum(sample => sample.Valore / 4);
                hourlySampleCheck = ValidityCheck.Ok;
            }
        }

        private void EmptySampleCalculate(out double hourlySampleValue, out ValidityCheck hourlySampleCheck)
        {
            //Se non c'è nessun campione, allora il pacchetto ricevuto è stato più corto. 
            //capita con le richieste del giorno corrente. 
            //Non ho nessun campione per questa ora indico che il campione orario non è stato ricevuto.
            //Lascio la trace con valore 0 e check a null.
            hourlySampleValue = 0;
            hourlySampleCheck = ValidityCheck.Null;
        }

        private void IncompleteSampleCalculate(List<MeasureDescriptor> samplesInHour, DateTime firstSampleTimeInHour, out double hourlySampleValue, out ValidityCheck hourlySampleCheck)
        {
            //Se ho solo alcuni dei quattro campioni quartorari non posso calcolare il campione
            //orario. Questo capita quando sto chiedendo i dati del giorno corrente e la richiesta 
            //è stata fatta un un momento in cui l'ultima ora non era ancora conclusa, quindi ho solo 
            //alcuni dei campioni dell'ultia ora. Indico che il campione orario non è stato ricevuto 
            //e lascio la trace con valore 0 e check a null. Non lo devo mettere invalido perchè nella
            //richiesta di domani il campione ci sarà.
            hourlySampleValue = 0;
            hourlySampleCheck = ValidityCheck.Null;

            //Per segnalare quale campione manca
            for (int i = 0; i <= 3; i++)
            {
                DateTime missingSampleDt = firstSampleTimeInHour.AddMinutes(i * 15);
                if (!samplesInHour.Any(sample => sample.Timestamp_R == missingSampleDt))
                {
                    LoggerManager.Warn($"Missing quarter sample for {missingSampleDt}");
                }
            }
        }


        //Codice duplicato dal datamanager SNAM Vedere se è utile metterlo nel MeasureStorageDataManager
        private void BuildHourlyTraceFromQuarters_SamplingMode(MeterTrace meterTrace, List<MeasureDescriptor> samplesOfDay)
        {
            List<MeasureDescriptor> samples;
            int hourlySampleIndex = 0;  //Hourly Sample Index: indice nell'array di campioni orari

            //Calcolo il timestamp del campione più vecchio. Auspicabilmente è queli di OFG + 15 minuti ma non è detto.
            //I primi campiomi del giorno potrebero mancare.
            DateTime firstSampleTime = samplesOfDay.Min(s => s.Timestamp_R);
            //Risalgo alla data di riferimento del primo campione che ho.
            firstSampleTime = firstSampleTime.AddHours(-ofg).AddMinutes(-15).Date;
            //Da questa ricavo il timestamp del primo campione del giorno 
            firstSampleTime = firstSampleTime.AddHours(ofg).AddMinutes(15);

            for (int i = 0; i < samplesOfDay.Count; i++)
            {
                //hourlySampleIndex = i / 4;
                samples = samplesOfDay.FindAll(smd => smd.Timestamp_R == firstSampleTime.AddMinutes(i * 15));

                if (i % 4 != 3)
                {
                    continue;
                }

                hourlySampleIndex = i / 4;

                //Aggiorno il valore del campione orario con il valore del campione quartorario
                if (samples.Count == 1)
                {
                    meterTrace.Values[hourlySampleIndex] = samples[0].Valore;
                    meterTrace.Check[hourlySampleIndex] = samples[0].Check;
                }
                else
                {
                    //Campione quartorario mancante o campione quartorario duplicato.
                    //dichiaro invalido il campione orario
                    meterTrace.Check[hourlySampleIndex] = ValidityCheck.Invalid;
                    if (meterTrace.PhysicalQuantity == OutType.Qb_h)
                        meterTrace.Values[hourlySampleIndex] = 0xFFFFFF;
                    else
                        meterTrace.Values[hourlySampleIndex] = uint.MaxValue;

                    if (samples.Count == 0)
                        LoggerManager.Warn($"Missing {i}-th quarter sample");
                    else
                        LoggerManager.Warn($"Double {i}-th quarter sample");
                }
            }
        }

        #endregion  Raggruppamento in MeterTraces per RetiAMM

        #endregion Post process
    }

    #region Classi di appoggio

    public class IdentificationAnswer
    {
        public readonly string rtuAddress;
        public readonly string rtuToSacPassword;
        public byte rtuModbudsAddress;

        public IdentificationAnswer(string rtuAddress, string rtuToSacPassword, byte rtuModbudsAddress)
        {
            this.rtuAddress = rtuAddress;
            this.rtuToSacPassword = rtuToSacPassword;
            this.rtuModbudsAddress = rtuModbudsAddress;
        }
    }

    public class HistoricalFileHeader
    {
        public readonly uint olderSampleIndex = 0;
        public readonly uint unusedIndex = 0;

        //Secondo documentazione è in UnixTime. Il dateTime che ne deriva è in UTC.
        public readonly DateTime lastSampleTimeStamp;

        public HistoricalFileHeader(uint olderSampleIndex, uint unusedIndex, DateTime lastSampleTimeStamp)
        {
            this.olderSampleIndex = olderSampleIndex;
            this.unusedIndex = unusedIndex;
            this.lastSampleTimeStamp = lastSampleTimeStamp;
        }

        public override string ToString()
        {
            return ($"File header: olderSampleIndex:{olderSampleIndex}  lastSampleTimeStamp:{lastSampleTimeStamp}  unusedIndex:{unusedIndex}");
        }

        public void Dump()
        {
            LoggerManager.Debug($"File header: {ToString()}");
        }
    }

    public class FastAlarmData
    {
        public readonly FastLoggerVarType variableType;
        public readonly FastLoggerVariable variable;
        public readonly uint varCode;
        public readonly ushort varType;
        public readonly ushort varAddress;
        public readonly ushort status;
        public readonly uint unixTimeStamp;
        public readonly DateTime eventTimeStamp;
        public readonly float param1;
        public readonly uint param2;
        public readonly ushort param3;

        public FastAlarmData(FastLoggerVarType variableType, FastLoggerVariable variable, uint varCode, ushort status, uint unixTimeStamp, float param1, uint param2, ushort param3)
        {
            this.variableType = variableType;
            this.variable = variable;
            this.varCode = varCode;
            this.varType = (ushort)(varCode >> 16);
            this.varAddress = (ushort)(varCode & 0x0000FFFF);
            this.status = status;
            this.unixTimeStamp = unixTimeStamp;
            eventTimeStamp = EpochLibrary.Unix.ToDateTime(unixTimeStamp);
            this.param1 = param1;
            this.param2 = param2;
            this.param3 = param3;
        }

        public override string ToString()
        {
            return $"TimeStamp: {eventTimeStamp} VarCode: 0x{varCode:X4} VariableType: {variableType} Variable: {variable} Status: {status} Param1: {param1} Param2: {param2} Param3: {param3}";
        }

        public void Dump()
        {
            LoggerManager.Debug(this.ToString());
        }
    }

    #endregion Classi di appoggio
}
