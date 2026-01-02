using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrEventDictionaries
    {
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrEventCodes;

        public static ReadOnlyDictionary<byte, string> DictST;
        public static ReadOnlyDictionary<byte, string> DictError;
        public static ReadOnlyDictionary<byte, string> DictGuasto;
        public static ReadOnlyDictionary<byte, string> DictSigillo;
        public static ReadOnlyDictionary<byte, string> DictTentativoDiFrode;
        public static ReadOnlyDictionary<byte, string> DictProfilo;
        public static ReadOnlyDictionary<byte, string> DictParametroDiSicurezza;
        public static ReadOnlyDictionary<byte, string> DictGiornoSettimana;

        static CtrEventDictionaries()
        {
            if (CtrEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x30] = new EgId.EInfo("Generico", EventStartEnd.NonDefinito, EgId.ErroreGenerico),
                    [0x31] = new EgId.EInfo("Fuori limite (rispetto alle soglie impostate)", EventStartEnd.NonDefinito, EgId.FuoriSoglie),
                    [0x32] = new EgId.EInfo("Fuori range metrologico", EventStartEnd.NonDefinito, EgId.FuoriRangeMetrologico),
                    [0x33] = new EgId.EInfo("Programmazione", EventStartEnd.NonDefinito, EgId.Programmazione),
                    [0x34] = new EgId.EInfo("Modifica di un parametro rilevante", EventStartEnd.NonDefinito, EgId.ModificaParametro),
                    [0x35] = new EgId.EInfo("Guasto generico", EventStartEnd.NonDefinito, EgId.GuastoInterno),
                    [0x36] = new EgId.EInfo("Alim primaria OFF", EventStartEnd.NonDefinito, EgId.MancanzaAlimentazionePrimaria),
                    [0x37] = new EgId.EInfo("Battery low", EventStartEnd.NonDefinito, EgId.BatteriaSottoLivelloCritico),
                    [0x38] = new EgId.EInfo("Modifica data e ora", EventStartEnd.NonDefinito, EgId.SincroClockOK),
                    [0x3A] = new EgId.EInfo("Errore nel calcolo", EventStartEnd.NonDefinito, EgId.AlgoritmoMisurainErrore),
                    [0x3B] = new EgId.EInfo("Memorie resettate", EventStartEnd.NonDefinito, EgId.DBReset),
                    [0x3C] = new EgId.EInfo("Sigillo disattivato", EventStartEnd.NonDefinito, EgId.SigilloDisattivato),
                    [0x3D] = new EgId.EInfo("Impostazione data e ora errata (superiore alle 2 ore)", EventStartEnd.NonDefinito, EgId.SyncroClockTroppoGrande),
                    [0x3E] = new EgId.EInfo("Cancellazione del registro eventi", EventStartEnd.NonDefinito, EgId.EventLogbookErase),
                    [0x3F] = new EgId.EInfo("Programmazione ora legale", EventStartEnd.NonDefinito, EgId.ConfigurationChanged),
                    [0x40] = new EgId.EInfo("Buffer eventi pieno", EventStartEnd.NonDefinito, EgId.RegistroEventiPieno),
                    [0x41] = new EgId.EInfo("Configurazione programma tariffario", EventStartEnd.NonDefinito, EgId.ProgPianoTariffario),
                    [0x42] = new EgId.EInfo("Entrata in vigore di nuovo programma tariffario", EventStartEnd.NonDefinito, EgId.AttivazPianoTariffario),
                    [0x43] = new EgId.EInfo("Download di una nuova versione del firmware", EventStartEnd.NonDefinito, EgId.FirmwareScaricato),
                    [0x44] = new EgId.EInfo("Entrata in vigore di un nuovo software", EventStartEnd.NonDefinito, EgId.FirmwareAttivazioneOK),
                    [0x45] = new EgId.EInfo("Chiusura periodo per switch (del venditore)", EventStartEnd.NonDefinito, EgId.ChiusuraPeriodoPerSwitch),
                    [0x46] = new EgId.EInfo("Tentativo di frode", EventStartEnd.NonDefinito, EgId.TentativodiFrode),
                    [0x47] = new EgId.EInfo("Cambio di stato", EventStartEnd.NonDefinito, EgId.CambioDiStato),
                    [0x48] = new EgId.EInfo("Programmazione fallita", EventStartEnd.NonDefinito, EgId.ProgrammazioneFallita)
                };

                CtrEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrEventCodes);
            }


            if (DictST == null)
            {
                Dictionary<byte, string> tmpDictST = new Dictionary<byte, string>()
                {
                    [0x00] = "non definito",
                    [0x01] = "SAC",
                    [0x02] = "Terminale"
                };

                DictST = new ReadOnlyDictionary<byte, string>(tmpDictST);
            }

            if (DictError == null)
            {
                Dictionary<byte, string> tmpDictError = new Dictionary<byte, string>()
                {
                    [0x30] = "Generico",
                    [0x31] = "Elevata frequenza impulsi in ingresso",
                    [0x32] = "Emettitore impulsi non collegato"
                };

                DictError = new ReadOnlyDictionary<byte, string>(tmpDictError);
            }

            if (DictGuasto == null)
            {
                Dictionary<byte, string> tmpDictGuasto = new Dictionary<byte, string>()
                {
                    [0x30] = "Generico",
                    [0x31] = "Modulo di comunicazione",
                    [0x32] = "Memoria",
                    [0x33] = "Modulo primario di misura (contatore)",
                    [0x34] = "Batterie",
                    [0x35] = "Stampante",
                    [0x36] = "Modulo Convertitore"
                };

                DictGuasto = new ReadOnlyDictionary<byte, string>(tmpDictGuasto);
            }

            if (DictSigillo == null)
            {
                Dictionary<byte, string> tmpDictSigillo = new Dictionary<byte, string>()
                {
                    [0x00] = "nessuno",
                    [0x01] = "Sigillo per il reset del registo eventi",
                    [0x02] = "Sigillo per il base ripristino delle condizioni di fabbrica",
                    [0x03] = "Sigillo per il ripristino password dei valori di default",
                    [0x04] = "Sigillo per il cambiamento di stato",
                    [0x09] = "Sigillo tele config.Parametri.Correzione",
                    [0x0A] = "Sigillo tele config. Parametri. Analisi",
                    [0x0B] = "Sigillo per il downloading del programma",
                    [0x0C] = "Sigillo per il ripristino delle password di default"
                };

                DictSigillo = new ReadOnlyDictionary<byte, string>(tmpDictSigillo);
            }

            if (DictTentativoDiFrode == null)
            {
                Dictionary<byte, string> tmpDictTentativoDiFrode = new Dictionary<byte, string>()
                {
                    [0x00] = "generico",
                    [0x01] = "rimozione alimentazione",
                    [0x02] = "disconnessione di uno o più moduli fisici",
                    [0x03] = "rilevazione di campi interferenti",
                    [0x04] = "accesso alle parti elettroniche di misura e/o calcolo e/o registrazione"
                };

                DictTentativoDiFrode = new ReadOnlyDictionary<byte, string>(tmpDictTentativoDiFrode);
            }

            if (DictProfilo == null)
            {
                Dictionary<byte, string> tmpDictProfilo = new Dictionary<byte, string>()
                {
                    [0x00] = "amministratore",
                    [0x01] = "1",
                    [0x02] = "2",
                    [0x03] = "3",
                    [0x04] = "4",
                    [0x05] = "locale"
                };

                DictProfilo = new ReadOnlyDictionary<byte, string>(tmpDictProfilo);
            }

            if (DictParametroDiSicurezza == null)
            {
                Dictionary<byte, string> tmpDictParametroDiSicurezza = new Dictionary<byte, string>()
                {
                    [0x00] = "Riservato",
                    [0x01] = "Ricevuto un comando S (secret) per la modifica delle chiavi",
                    [0x02] = "Modificata la chiave di cifratura di esercizio del profilo",
                    [0x03] = "Modificata la chiave di cifratura temporanea",
                    [0x04] = "Modificata la chiave di cifratura di fabbrica",
                    [0x05] = "Modificata la password"
                };

                DictParametroDiSicurezza = new ReadOnlyDictionary<byte, string>(tmpDictParametroDiSicurezza);
            }

            if (DictGiornoSettimana == null)
            {
                Dictionary<byte, string> tmpDictGiornoSettimana = new Dictionary<byte, string>()
                {
                    [0x01] = "Lunedi",
                    [0x02] = "Martedi",
                    [0x03] = "Mercoledi",
                    [0x04] = "Giovedi",
                    [0x05] = "Venerdi",
                    [0x06] = "Sabato",
                    [0x07] = "Domenica"
                };

                DictGiornoSettimana = new ReadOnlyDictionary<byte, string>(tmpDictGiornoSettimana);
            }
        }
    }

    public class CtrEventManager
    {
        public string CIA = string.Empty;

        public virtual EgId.EInfoBase GetCtrEventInfo(byte byCode)
        {
            if (IsReservedBelow(byCode))
                return GetReservedBelowEventByCode(byCode);

            if (IsStandardEvent(byCode))
                return GetStandardEventByCode(byCode);

            if (IsReservedAbove(byCode))
                return GetReservedAboveEventByCode(byCode);

            if (IsCustomEvent(byCode))
                return GetCustomEventByCode(byCode);

            return null;
        }

        #region eventi: suddivisione in gruppi
        public virtual bool IsReservedBelow(byte byCode)
        {
            return (byCode >= 0x00) && (byCode <= 0x2F);
        }

        public virtual bool IsStandardEvent(byte byCode)
        {
            return (byCode >= 0x30) && (byCode <= 0x48);
        }

        public virtual bool IsReservedAbove(byte byCode)
        {
            return (byCode >= 0x49) && (byCode <= 0x7F);
        }
        public virtual bool IsCustomEvent(byte byCode)
        {
            return (byCode >= 0x80) && (byCode <= 0xFE);
        }

        public virtual bool IsNullEvent(byte byCode)
        {
            return (byCode == 0xFF);
        }
        #endregion


        #region eventi: estrazione dei codici
        protected virtual EgId.EInfoBase GetReservedBelowEventByCode(byte byCode)
        {
            LoggerManager.Warn($"No mapped event for code 0x{byCode:X2}");
            return null;
        }

        protected virtual EgId.EInfoBase GetStandardEventByCode(byte byCode)
        {
            EgId.EInfoBase result;
            if (CtrEventDictionaries.CtrEventCodes.TryGetValue(byCode, out result))
                return result;
            LoggerManager.Warn($"No mapped event for code 0x{byCode:X2}");
            return null;
        }

        protected virtual EgId.EInfoBase GetReservedAboveEventByCode(byte byCode)
        {
            LoggerManager.Warn($"No mapped event for code 0x{byCode:X2}");
            return null;
        }

        protected virtual EgId.EInfoBase GetCustomEventByCode(byte byCode)
        {
            LoggerManager.Warn($"No mapped event for code 0x{byCode:X2}");
            return null;
        }

        #endregion

        public virtual string GetST(byte byCode)
        {
            string result;
            if (CtrEventDictionaries.DictST.TryGetValue(byCode, out result))
                return result;
            return "(non valido)";
        }

        public virtual string GetError(byte byCode)
        {
            string result;
            if (CtrEventDictionaries.DictError.TryGetValue(byCode, out result))
                return result;
            if (byCode >= 0x80 && byCode <= 0xFE)
                return string.Format("Codice disponibile 0x{0:X2}", byCode);
            return string.Format("Codice riservato 0x{0:X2}", byCode);
        }

        public virtual string GetGuasto(byte byCode)
        {
            string result;
            if (CtrEventDictionaries.DictGuasto.TryGetValue(byCode, out result))
                return result;
            else if ((byCode >= 0x80) && (byCode <= 0xFE))
                return string.Format("Codice disponibile 0x{0:X2}", byCode);
            else
                return string.Format("Codice riservato 0x{0:X2}", byCode);
        }

        public virtual string GetSigillo(byte byNumeroSigillo)
        {
            string result;
            if (CtrEventDictionaries.DictSigillo.TryGetValue(byNumeroSigillo, out result))
                return result;
            else if (byNumeroSigillo == 0x0D || byNumeroSigillo == 0x0E || byNumeroSigillo == 0x0F)
                return string.Format("disponibile 0x{0:X2}", byNumeroSigillo);
            else
                return string.Format("riservato 0x{0:X2}", byNumeroSigillo);
        }

        public virtual string GetTentativoDiFrode(byte byCode)
        {
            string result;
            if (CtrEventDictionaries.DictTentativoDiFrode.TryGetValue(byCode, out result))
                return result;
            else if (byCode <= 127)
                return string.Format("Codice riservato 0x{0:X2}", byCode);
            else
                return string.Format("Codice disponibile 0x{0:X2}", byCode);
        }

        public virtual string GetProfilo(byte byProfilo)
        {
            string result;
            if (CtrEventDictionaries.DictProfilo.TryGetValue(byProfilo, out result))
                return result;
            return string.Format("riservato 0x{0:X2}", byProfilo);
        }

        public virtual string GetParametroDiSicurezza(byte byCode)
        {
            string result;
            if (CtrEventDictionaries.DictParametroDiSicurezza.TryGetValue(byCode, out result))
                return result;
            return string.Empty;
        }

        public virtual string GetGiornoSettimana(byte byCode)
        {
            string result;
            if (CtrEventDictionaries.DictGiornoSettimana.TryGetValue(byCode, out result))
                return result;
            return string.Empty;
        }

        //Questo metodo è vuoto. lo inserisco solo per CTRV8_EventManager
        //In realtà il metodo base non deve essere mai chiamato.
        public virtual string GetModulo(byte byModulo)
        {
            LoggerManager.Warn("Base method was called");
            return string.Empty;
        }

        //Questo metodo è vuoto. lo inserisco solo per CTRV8_Tecnosystem_EventManager
        //In realtà il metodo base non deve essere mai chiamato.
        public virtual string GetErroreModem(uint byCode, string CIA)
        {
            LoggerManager.Warn("Base method was called");
            return string.Empty;
        }

        //Questo metodo è vuoto. lo inserisco solo per CTRV8_IGS_EventManager
        //In realtà il metodo base non deve essere mai chiamato.
        public virtual string GetBoot(uint byCode)
        {
            LoggerManager.Warn("Base method was called");
            return string.Empty;
        }
    }

    public enum TableDecIDs
    {
        TotVm,
        TotVb,
        TotVme,
        Qm,
        Qb,
        SInput,
        SAInput,
        P,
        T,
        C,
        Z,
        Shift,
        NEM,
        SD,
        S_stat,
        GSM_1,
        DIAGN,
    };

    public class TableDecIDSizeTuple
    {
        public TableDecIDs Position { get; private set; }
        public byte Size { get; private set; }
        public bool WithQualifier { get; private set; }

        public TableDecIDSizeTuple(TableDecIDs p, byte s, bool wq)
        {
            Position = p;
            Size = s;
            WithQualifier = wq;
        }
    }

    public enum TableDe0IDs
    {
        Shift,
        DIAGN,
        NEM,
        SD,
        S_stat,
    };

    public class TableDe0IDSizeTuple
    {
        public TableDe0IDs Position { get; private set; }
        public byte Size { get; private set; }
        public bool WithQualifier { get; private set; }

        public TableDe0IDSizeTuple(TableDe0IDs p, byte s, bool wq)
        {
            Position = p;
            Size = s;
            WithQualifier = wq;
        }
    }

    public class PADL
    {
        public byte status;
        public byte[] ident; // 4 bytes identificativo del software
        public byte trama; // possibilita' di supportare trama lunga (0)
        public byte gruppo; //numero max di segmenti trasmissibili in un gruppo
        public byte to_pck; //ritardo minimo tra i segmenti di gruppo (in multipli di 50 ms)
        public byte to_ack; //ritardo max prima dell'ack (in secondi)
        public ushort segm; // ultimo segmento ricevuto correttamente

        public PADL()
        {
            ident = new byte[4];
        }

        public override string ToString()
        {
            return $"status {Enum.GetName(typeof(padlStatus), status)}; " +
                   $"ident {LogHelper.HexFormat(ident)}; " +
                   $"trama {trama}; " +
                   $"gruppo {gruppo}; " +
                   $"to_pck {to_pck}; " +
                   $"to_ack {to_ack}; " +
                   $"segm: {segm}";
        }
    }

    public enum padlStatus : byte
    {
        NotDownloading = 0,
        Downloading = 1,
        Checking = 2,
        CheckOk = 3,
        CheckNoOk = 4,
    }

    public class TraceInfo
    {
        public bool SummerTime { get; set; }
        public DateTime ReadingTime { get; set; }
        public ushort Diag { get; set; }
        public byte Period { get; set; }
        public ushort ObjId { get; set; }
        public DateTime ReferenceDate { get; set; }
        public CtrObjProps ObjProps { get; set; }
        public OutType PhysicalQuantity { get; set; }

        public byte[] byObjsInfo;
        public byte numbOfElements;

        //Per il bug della 25ma ora. Valido solo per le traces.
        public byte byDataStartHQ;
    }

    public interface ICtrDataManager
    {
        ReadOnlyCollection<uint> EventsInFirstPacket { get; }
        bool IsFirstPacketEvent { get; set; }

        void CtrProcessaDatiEvento(MeterEvent meterEv);

        bool DatiAlarmEventGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr);

        bool DatiRegisterGet(byte byChan, byte byNumObj, byte byTypeAtt, byte[] byObjsInfo, IStrategyResult sr);

        bool EstraiDataLongTabella(byte[] tableData, ref byte index, out bool oraEstiva, out bool shift, out DateTime date);

        bool EstraiDataShortTabella(byte[] tableData, ref byte index, out bool oraEstiva, out bool shift, out DateTime date);

        byte[] FormatValue(CtrObj id, string value);

        EgId.EInfoBase GetCtrEventInfo(byte eventCode);

        OutType GetTraceOutType(CtrPacket receivedPacket, CtrStructs traceType, CtrFunctions function);

        void InfoAggiuntive1Get(byte totVbQlf, uint addField1, out string InfoAggiuntive1);

        void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom);

        void InfoAggiuntiveGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2);

        void InfoAggiuntiveStandardGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2);

        void ProcessDati(IStrategyResult sr, DeviceParameters Dtm);

        void ProcessDiag(IStrategyResult sr);

        List<MeterDiag> ProcessDiag(ushort DiagMask);

        MeterInfo MeterInfo { get; set; }

        string CCODE { get; set; }
    }

    public abstract class CtrDataManager : BaseDataManager, ICtrDataManager
    {
        public int apnLength;
        public bool torrBytePresent;
        public byte torrByteValue;
        protected int ctrEventLen;
        protected int ofgc;
        protected byte RiftelServertelNumFieldLength;
        protected byte RiftelSacNumFieldLength;
        private readonly List<uint> firstPacketEvents;
        public ReadOnlyCollection<uint> EventsInFirstPacket => firstPacketEvents.AsReadOnly();
        public bool IsFirstPacketEvent { get; set; } = false;

        protected int DinOffset = 1;
        protected int GprsDcePacketLength = 112; //Valore buono per il CTRV8. Nel CTRV2 è 117
        protected byte PinLength = 4; //Valore buono per il CTRV8. Nel CTRV2 è 6
        protected byte SerialNumberLength;

        public string CCODE { get; set; } = string.Empty;
        public MeterInfo meterInfo; //Messo public per un metodo di test
        public MeterInfo MeterInfo { get => meterInfo; set => meterInfo = value; }

        public CtrDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            if ((ofgc < 0) || (ofgc > 23))
            {
                LoggerManager.Error($"OFG {ofgc} is out of range");
                throw new ArgumentOutOfRangeException($"OFG {ofgc} is out of range");
            }
            this.ofgc = ofgc;
            CreateBaseTimeZoneHelper(ofgc, remoteZoneCode, deviceZoneCode);
            CreateEventManager();
            apnLength = 118;
            //Per il CTRV2 il parametro TORR del comando APN non è presente, quindi
            //indico che il parametro non è presente e ne inizializzo il valore a 0
            torrBytePresent = false;
            torrByteValue = 0;
            ctrEventLen = 17;
            RiftelServertelNumFieldLength = 20;
            RiftelSacNumFieldLength = 20;
            SerialNumberLength = 16; //Valido per il V2
            firstPacketEvents = new List<uint>();
        }

        protected void CreateBaseTimeZoneHelper(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);
        }


        protected virtual void CreateEventManager()
        {
            ctrEventManager = new CtrEventManager();
        }

        public TimeZoneHelper BaseTime;
        protected CtrEventManager ctrEventManager;

        #region estrazione trace

        public abstract OutType GetTraceOutType(CtrPacket receivedPacket, CtrStructs traceType, CtrFunctions function);

        protected virtual DateTime GetMeterReadingTimestamp(TraceInfo tInfo, uint sampleIndex)
        {
            return tInfo.ReferenceDate.Date.AddDays(sampleIndex - (tInfo.numbOfElements - 1) + 1).AddHours(ofgc);
        }

        protected virtual bool ExtractTraceToMeterReadings(TraceInfo tInfo, IStrategyResult sr)
        {
            TimeSpan period = DataHelper.GetSamplePeriod(tInfo.PhysicalQuantity);
            double totaldays = period.TotalDays;
            if (totaldays != 1)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Physical quantity {tInfo.PhysicalQuantity} is not daily");
                return false;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: DataRif: {tInfo.ReferenceDate} tInfo.byObjsInfo: {StringByteHelper.ByteArrayToString(tInfo.byObjsInfo)}");


            byte j = 0;
            for (uint i = 0; i < tInfo.numbOfElements; i++)
            {
                //Questa è una trace di totalizzatori giornalieri, i campioni sono posizionati dal più vecchio
                //al più recente.
                //Il timestamp di ogni totalizzatore è determinato dalla data di riferimento della trace e dalla
                //posizione del campione. 
                //L'ora deve essere OFGC.

                //Come timestamp del campione uso il giorno relativo al campione calcolato sulla base della 
                //data di riferimento della Trace e sulla posizione del campione. Come orario OFG.
                //DateTime timestamp = tInfo.referenceDate.Date.AddDays(i - (tInfo.numbOfElements - 1)).AddHours(ofgc);
                //No, così non va. Devo aggiungere un giorno. Se come timestamp uso il giorno relativo al campione
                //calcolato sulla base della data di riferimento della Trace e sulla posizione, allora vuol dire che
                //il campione del giorno X viene chiuso il giorno X+1 alle ore 6 quindi nella meterReading devo
                //mettere X+1 alle ore 6. Per questo devo aggiungere un giorno 
                //DateTime timestamp = tInfo.referenceDate.Date.AddDays(i - (tInfo.numbOfElements - 1) + 1).AddHours(ofgc);
                DateTime timestamp = GetMeterReadingTimestamp(tInfo, i);

                byte qlf = tInfo.byObjsInfo[j++];

                //Per estrarre i valori ed il check su usa l'estrazione della MeterReading.
                //Questo uso è stato introdotto per estrarre la Qbc_max_g, comunque è più generica
                //e dovrebbe andare bene sempre.
                MeterReading mr = ExtractBinaryReading(tInfo.ObjProps, qlf, 3, tInfo.byObjsInfo, ref j);
                mr.Timestamp = timestamp;
                mr.Value = mr.Value.HasValue ? mr.Value : 0;  //TODO Serve?
                mr.Check = mr.Value.HasValue ? mr.Check : ValidityCheck.Null;   //TODO Serve?
                mr.TariffId = CtrQlf.GetFascia(qlf);

                //Attenzione!! Potrebbe sembrare inutile estrarre tutta la MeterReading, e, solo dopo averla estratta e
                //popolata, andare a verificare la data per vedere se la MeterReading deve essere inserita nella lista
                //o se è già presente. Prima mi calcolavo subito il timestamp e facevo subito la verifica della data, nel 
                //caso in cui una meterReading con la stessa data era già presente in IStrategyResult non estraevo la 
                //MeterReading, eseguivo il continue e passavo al campione successivo. Questo però nascondeva una grossa
                //insidia: ogni volta che si saltava a meterReding l'offset del buffer (j) non veniva aggiornato, quindi
                //nel caso tipico in cui si legge un pacchetto con 15 MeterReading e si deve inserire solo l'ultima, si
                //inseriva una MeterReading con il giusto Timestamp (il più recente), ma con il valore del primo campione
                //contenuto nel buffer (il più vecchio).
                if (sr.Readings.Any(mr2 => (mr2.Timestamp == timestamp) && (mr2.PhysicalQuantity == tInfo.PhysicalQuantity)))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Meter reading for {tInfo.PhysicalQuantity} with timestamp {timestamp} is already present");
                    continue;
                }

                LoggerManager.Debug($"ID {sr.IDTLT}: Adding MeterReading: Object: {mr.PhysicalQuantity} Timestamp: {mr.Timestamp} Check:{mr.Check} TariffId:{mr.TariffId} Value:{mr.Value}");
                sr.Readings.Add(mr);
            }
            return true;
        }

        protected virtual bool ExtractTraceToMeterTrace(TraceInfo tInfo, IStrategyResult sr)
        {
            TimeSpan period = DataHelper.GetSamplePeriod(tInfo.PhysicalQuantity);
            double totalMinutes = period.TotalMinutes;
            if ((totalMinutes != 15) && (totalMinutes != 60))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Can't create trace of physical quantity {tInfo.PhysicalQuantity}");
                return false;
            }

            MeterTrace mt = new MeterTrace();
            mt.ReferenceDate = tInfo.ReferenceDate;
            mt.TraceReadingTime = tInfo.ReadingTime;
            mt.SummerTime = tInfo.SummerTime;
            mt.Diag = tInfo.Diag;
            mt.Period = tInfo.Period;
            mt.PhysicalQuantity = tInfo.PhysicalQuantity;
            mt.Values = new double[tInfo.numbOfElements];
            mt.Check = new ValidityCheck[tInfo.numbOfElements];
            mt.TariffId = new byte[tInfo.numbOfElements];

            LoggerManager.Debug($"ID {sr.IDTLT}: Found {tInfo.numbOfElements} elements in trace {mt.PhysicalQuantity}");

            //<<<<<<<< HEAD:SACObjects.Communications.DataManagers/CTR/CTR_DataManager.cs
            //byte j = 0;
            //for (uint i = 0; i < tInfo.numbOfElements; i++)
            //{
            //    byte qlf = tInfo.byObjsInfo[j++];
            //    //Per estrarre i valori ed il check su usa l'estrazione della MeterReading.
            //    //Questo uso è stato introdotto per estrarre la Qbc_max_g, comunque è più generica
            //    //e dovrebbe andare bene sempre.
            //    MeterReading mr = ExtractBinaryReading(tInfo.ObjProps, qlf, 3, tInfo.byObjsInfo, ref j);
            //    tempVal = mr.Value;

            //    mt.Values[i] = tempVal.HasValue ? tempVal.Value : 0;
            //    mt.Check[i] = !tempVal.HasValue ? ValidityCheck.Null : CtrQlf.QLFGetValidatore(qlf) == 0 ? ValidityCheck.Ok : ValidityCheck.Invalid;
            //    mt.TariffId[i] = CtrQlf.QLFGetFascia(qlf);
            //========
            byte index = 0;
            uint nValLen = (uint)tInfo.ObjProps.valLength;
            (double Value, ValidityCheck Check) ValueAndCheck;
            for (uint i = 0; i < tInfo.numbOfElements; i++)
            {
                byte qlf = tInfo.byObjsInfo[index++];
                uint nVal = UintHelper.ByteArrToUInt(tInfo.byObjsInfo, (uint)index, nValLen);
                index += (byte)nValLen;
                ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
                mt.Values[i] = ValueAndCheck.Value;
                mt.Check[i] = ValueAndCheck.Check;
                mt.TariffId[i] = CtrQlf.GetFascia(qlf);
                //>>>>>>>> develop:SACObjects.Communications.DataManagers/DLMS/CtrDataManager.cs

                LoggerManager.Debug($"ID {sr.IDTLT}: Sample {i}: Check:{mt.Check[i]} TariffId:{mt.TariffId[i]} Value:{mt.Values[i]}");
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: Result:{LogHelper.DumpObject(mt)}\n");
            sr.Trace.Add(mt);
            return true;
        }

        #endregion estrazione trace


        #region estrazione dati tabelle

        protected abstract bool DatiTableIdentification(byte[] tableData, IStrategyResult sr);

        protected OutType TableDE0IDToOutType(TableDe0IDs id)
        {
            switch (id)
            {
                case TableDe0IDs.Shift:
                    return OutType.ShiftClock;
                case TableDe0IDs.DIAGN:
                    return OutType.Diagnostica;
                case TableDe0IDs.NEM:
                    return OutType.None; //CHECK
                case TableDe0IDs.SD:
                    return OutType.StatoDispositivo;
                case TableDe0IDs.S_stat:
                    return OutType.StatoSigilli;
                default: return OutType.None;
            }
        }

        protected virtual MeterReading GetReadingOfTableDE0(byte[] tableData, ref byte ix, TableDe0IDSizeTuple spc)
        {
            OutType outType = TableDE0IDToOutType(spc.Position);
            if (outType == OutType.None)
                return null;

            MeterReading mr = new MeterReading();

            byte qlf = spc.WithQualifier ? tableData[ix++] : (byte)0;
            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
            ix += spc.Size;
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, uiVal, spc.Size);

            mr.Value = ValueAndCheck.Value;
            mr.Check = ValueAndCheck.Check;
            mr.PhysicalQuantity = outType;

            LoggerManager.Debug($"Valori attuali: Dest:{spc.Position} Check:{ValueAndCheck.Check} Valore:{ValueAndCheck.Value}");
            return mr;
        }

        protected virtual bool ReadingTableDE0(byte byChan, byte byStruct, byte[] tableData, TableDe0IDSizeTuple[] valueDefs, IStrategyResult sr)
        {
            byte ix;

            ix = 0;

            // PDR non utilizzato
            ix += 7;

            bool oraEstiva;
            bool shift;
            DateTime date;
            if (!EstraiDataLongTabella(tableData, ref ix, out oraEstiva, out shift, out date))
            {
                return false;
            }

            foreach (TableDe0IDSizeTuple spc in valueDefs)
            {
                MeterReading mr = GetReadingOfTableDE0(tableData, ref ix, spc);
                if (mr != null)
                {
                    mr.Timestamp = date;
                    sr.Readings.Add(mr);
                }
            }
            return true;
        }

        protected OutType TableDecIDToOutType(TableDecIDs id)
        {
            switch (id)
            {
                case TableDecIDs.TotVm:
                    return OutType.Tot_Vm;
                case TableDecIDs.TotVb:
                    return OutType.Tot_Vb;
                case TableDecIDs.TotVme:
                    return OutType.Tot_Vme;

                case TableDecIDs.Qm:
                    return OutType.Qm;

                case TableDecIDs.Qb:
                    return OutType.Qb;

                case TableDecIDs.SInput:
                    return OutType.None;

                case TableDecIDs.SAInput:
                    return OutType.None;

                case TableDecIDs.P:
                    return OutType.P;

                case TableDecIDs.T:
                    return OutType.T;

                case TableDecIDs.C:
                    return OutType.None; //CHECK

                case TableDecIDs.Z:
                    return OutType.None; //CHECK    

                case TableDecIDs.Shift:
                    return OutType.ShiftClock;

                case TableDecIDs.NEM:
                    return OutType.None;

                case TableDecIDs.SD:
                    return OutType.StatoDispositivo;

                case TableDecIDs.S_stat:
                    return OutType.StatoSigilli;

                case TableDecIDs.GSM_1:
                    return OutType.GSM1;
                default: return OutType.None;
            }
        }

        protected virtual MeterReading GetReadingOfTableDEC(byte[] tableData, ref byte ix, TableDecIDSizeTuple spc, IStrategyResult sr)
        {
            OutType outType = TableDecIDToOutType(spc.Position);
            if (outType == OutType.None)
                return null;

            MeterReading mr = new MeterReading();

            byte qlf = spc.WithQualifier ? tableData[ix++] : (byte)0;
            uint uiVal = UintHelper.ByteArrToUInt(tableData, ix, spc.Size);
            ix += spc.Size;

            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, uiVal, spc.Size);

            mr.Value = ValueAndCheck.Value;
            mr.Check = ValueAndCheck.Check;
            mr.PhysicalQuantity = outType;

            LoggerManager.Debug($"Valori attuali: Dest:{spc.Position} Check:{ValueAndCheck.Check} Valore:{ValueAndCheck.Value}");

            if (mr.PhysicalQuantity == OutType.GSM1)
            {
                if ((ValueAndCheck.Check == ValidityCheck.Ok))
                {
                    sr.MeterInfo.RadioSignal1 = GetValoreCampoGsm(ValueAndCheck.Value, sr.MeterInfo.VF);
                    return null;
                }

                if (ValueAndCheck.Check == ValidityCheck.Invalid)
                    LoggerManager.Warn($"ID {sr.IDTLT}: RadioSignal1: invalid! qlf: {qlf} nVal: {uiVal} nValLen: {spc.Size}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");
            }

            return mr;
        }

        protected virtual bool ReadingTableDEC(byte byChan, byte byStruct, byte[] tableData, TableDecIDSizeTuple[] valueDefs, IStrategyResult sr)
        {
            byte ix;
            ix = 0;

            // PDR non utilizzato
            ix += 7;

            bool oraEstiva;
            bool shift;
            DateTime date;
            if (!EstraiDataShortTabella(tableData, ref ix, out oraEstiva, out shift, out date))
            {
                return false;
            }

            ushort wDiag = (ushort)UintHelper.ByteArrToUInt(tableData, ix, 2);
            ix += 2;

            //Riporto la diagnostica nella MeterInfo
            //sr.InternalInfo.DiagnosticaRidotta = (ushort)((int)sr.InternalInfo.DiagnosticaRidotta | (int)wDiag);
            sr.InternalInfo.DiagnosticaRidotta = wDiag; //Si tratta della diagnostica corrente, pertanto la sovrascrivo.

            foreach (TableDecIDSizeTuple spc in valueDefs)
            {
                MeterReading mr = GetReadingOfTableDEC(tableData, ref ix, spc, sr);
                if (mr != null)
                {
                    mr.Timestamp = date;
                    sr.Readings.Add(mr);
                }
            }
            return true;
        }

        protected virtual bool DatiTableDECF(byte byChan, byte byStruct, byte[] TableData, IStrategyResult sr)
        {
            byte ix;
            byte qlf;
            uint uiVal;

            MeterReading mr = new MeterReading();

            ix = 7;

            if (!EstraiDataShortTabella(TableData, ref ix, out bool oraEstiva, out bool shift, out DateTime date))
            {
                return false;
            }

            mr.Timestamp = date;

            ix += 8; //SKIP DiagnosticaRidotta, NEventi, PT, PTpre

            qlf = TableData[ix++];
            uiVal = UintHelper.ByteArrToUInt(TableData, ix, 4);
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, uiVal, 4);

            mr.Value = ValueAndCheck.Value;
            mr.Check = ValueAndCheck.Check;
            mr.PhysicalQuantity = OutType.Tot_Vb_pf;
            sr.Readings.Add(mr);

            return true;
        }

        protected virtual void DiagnRSTabellaDECF(ref byte index)
        {
            //In realtà questi due bytes non ci sono in V2
            // DiagnRS: Diagnostica Storica Ridotta alla fine del periodo
            //ix += 2;
        }


        public virtual bool EstraiDataShortTabella(byte[] tableData, ref byte index, out bool oraEstiva, out bool shift, out DateTime date)
        {
            byte anno;
            byte mese;
            byte giorno;
            byte ora;
            byte minuti;

            bool retVal = false;

            date = DateTime.MinValue;
            oraEstiva = false;
            shift = false;

            anno = tableData[index++];
            mese = tableData[index++];
            giorno = tableData[index++];
            ora = tableData[index++];
            minuti = tableData[index++];
            // ora + 30 se ora estiva
            if (ora >= 30)
            {
                ora -= 30;
                oraEstiva = true;
            }
            // minuto + 60 se shift orario in corso
            if (minuti >= 60)
            {
                minuti -= 60;
                shift = true;
            }

            if (CalendarHelper.IsAValidDate(anno + 2000, mese, giorno, ora, minuti, 0))
            {
                date = new DateTime(anno + 2000, mese, giorno, ora, minuti, 0);
                retVal = true;
            }
            return retVal;
        }


        public virtual bool EstraiDataLongTabella(byte[] tableData, ref byte index, out bool oraEstiva, out bool shift, out DateTime date)
        {
            byte anno;
            byte mese;
            byte giorno;
            byte giornoSett;
            byte ora;
            byte minuti;
            byte secondi;
            byte gmt;

            bool retVal = false;

            date = DateTime.MinValue;
            oraEstiva = false;
            shift = false;

            anno = tableData[index++];
            mese = tableData[index++];
            giorno = tableData[index++];
            giornoSett = tableData[index++];
            ora = tableData[index++];
            minuti = tableData[index++];
            secondi = tableData[index++];
            gmt = tableData[index++];
            // ora + 30 se ora estiva
            if (ora >= 30)
            {
                ora -= 30;
                oraEstiva = true;
            }
            // minuto + 60 se shift orario in corso
            if (minuti >= 60)
            {
                minuti -= 60;
                shift = true;
            }

            if (CalendarHelper.IsAValidDate(anno + 2000, mese, giorno, ora, minuti, secondi))
            {
                date = new DateTime(anno + 2000, mese, giorno, ora, minuti, secondi);
                retVal = true;
            }
            return retVal;
        }

        #endregion estrazione dati tabelle

        #region estrazione eventi

        public virtual EgId.EInfoBase GetCtrEventInfo(byte eventCode)
        {
            return ctrEventManager.GetCtrEventInfo(eventCode);
        }

        protected virtual bool ExtractArrayOfEvents(CtrPacket receivedPack, IStrategyResult sr)
        {
            CtrArrayEventAnsw packData = new CtrArrayEventAnsw(receivedPack.PacketData);

            ushort indexA = UintHelper.SwapUshort(packData.wIndexA);
            //ushort codaLen = UintHelper.SwapUshort(packData.wNEM);
            byte[] byEvtsInfo = packData.GetByEvtsInfoCopy();
            LoggerManager.Debug($"ID {sr.IDTLT}: packData: {LogHelper.HexFormat(byEvtsInfo)}, IndexA: {indexA}, NEM: {UintHelper.SwapUshort(packData.wNEM)}");

            ExtractEventsArray(byEvtsInfo, sr);
            return true;
        }

        protected virtual bool ExtractEventsArray(byte[] byEvtsInfo, IStrategyResult sr, byte numbOfEvents = 6)
        {
            for (byte i = 0; i < numbOfEvents; i++)
            {
                byte[] eventData = new byte[ctrEventLen];
                Array.Copy(byEvtsInfo, i * ctrEventLen, eventData, 0, ctrEventLen);
                CtrArrayEventAnswElement packEvent = new CtrArrayEventAnswElement(eventData);
                MeterEvent meterEv = CreateMeterEventFromCtrEvent(packEvent, sr.IDTLT);
                if (meterEv != null)
                {
                    //Se sono gli eventi del primo pacchetto 
                    //Mi tornerà comodo nel post process quando dovrò decidere se includere o meno gli eventi letti nel primo pacchetto
                    if ((IsFirstPacketEvent) && (!firstPacketEvents.Contains(meterEv.ProgressivoEvento)))
                    {
                        firstPacketEvents.Add(meterEv.ProgressivoEvento);
                        LoggerManager.Debug($"FirstPacketevent: ProgressivoEvento: {meterEv.ProgressivoEvento}, DataEvento: {meterEv.DataEvento}");
                    }

                    //Aggiungo l'evento solo se non è già presente.
                    //In CTR è possibile leggere due volte lo stesso evento.
                    if (!(sr.Events.Any(me => me.ProgressivoEvento == meterEv.ProgressivoEvento)))
                    {
                        sr.Events.Add(meterEv);
                        LoggerManager.Debug($"ID {sr.IDTLT}: {sr.Events.Count} events extracted");
                    }
                }
                else
                    LoggerManager.Warn($"ID {sr.IDTLT}: can't extract event");
            }
            return true;
        }

        protected MeterEvent CreateMeterEventFromCtrEvent(CtrArrayEventAnswElement packEvent, string idtlt)
        {
            if (packEvent.byCodice == 0xFF)
            {
                LoggerManager.Warn($"ID {idtlt}: Invalid event code 0x{packEvent.byCodice:X2}. Event can't be extracted");
                return null;
            }

            DeviceEventInfoV1 deviceEventInfo = EventsInfoMapper?.FindInfo(packEvent.byCodice);
            if (deviceEventInfo != null)
                return CreateMeterEventFromCtrEvent(packEvent, idtlt, deviceEventInfo);

            LoggerManager.Warn($"ID {idtlt}:Can't find DeviceEventInfo for event 0x{packEvent.byCodice:X2}. Trying with AMR egid");
            EgId.EInfoBase einfo = GetCtrEventInfo(packEvent.byCodice);
            if (einfo == null)
            {
                LoggerManager.Warn($"ID {idtlt}: Missing einfo for event 0x{packEvent.byCodice:X2}. Event can't be extracted");
                return null;
            }

            return CreateMeterEventFromCtrEvent(packEvent, idtlt, einfo);
        }

        protected MeterEvent CreateMeterEventFromCtrEvent<T>(CtrArrayEventAnswElement packEvent, string idtlt, T eventSource)
        {
            if (eventSource == null)
            {
                LoggerManager.Warn($"ID {idtlt}: Missing einfo for event 0x{packEvent.byCodice:X2}. Event can't be extracted");
                return null;
            }

            MeterEvent meterEv = new MeterEvent()
            {
                HexEvento = packEvent.byCodice.ToString("X2", CultureInfo.InvariantCulture)
            };
            if (eventSource is EgId.EInfoBase einfo)
            {
                meterEv.Descrizione = einfo.description;
                meterEv.InizioFine = einfo.fase;
                meterEv.GlobalID = einfo.globalID;
            }
            else if (eventSource is DeviceEventInfoV1 deviceEventInfo)
            {
                meterEv.Descrizione = deviceEventInfo.RawDescription;
                meterEv.InizioFine = EventMapHelper.MapTimingEnums(deviceEventInfo.Timing);
                meterEv.GlobalID = deviceEventInfo.GetEgId();
            }
            else
            {
                LoggerManager.Warn($"ID {idtlt}: Invalid event source type {eventSource.GetType()}. Event can't be extracted");
                return null;
            }

            // ora + 30 se ora estiva
            if (packEvent.byDataEvH >= 30)
            {
                packEvent.byDataEvH -= 30;
            }
            // minuto + 60 se shift orario in corso
            if (packEvent.byDataEvm >= 60)
            {
                packEvent.byDataEvm -= 60;
            }

            if (packEvent.byDataEvM == 0)
            {
                LoggerManager.Warn($"ID {idtlt}: Value for month is 0. Event can't be extracted");
                return null;
            }
            else
            {
                PopulateEventOperator(packEvent, meterEv);
            }
            if (packEvent.byDataEvG == 0)
            {
                LoggerManager.Warn($"ID {idtlt}: Value for day is 0. Event can't be extracted");
                return null;
            }
            else
            {
                PopulateEventProfile(packEvent, meterEv);
            }

            if (CalendarHelper.IsAValidDate(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                  packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0))
            {
                meterEv.DataEvento = new DateTime(packEvent.byDataEvA + 2000, packEvent.byDataEvM,
                                              packEvent.byDataEvG, packEvent.byDataEvH, packEvent.byDataEvm, 0);
            }
            else
            {
                LoggerManager.Warn($"ID {idtlt}: Error in parsing date and time. Event can't be extracted");
                return null;
            }

            meterEv.ProgressivoEvento = UintHelper.SwapUshort(packEvent.wProgressivo);
            byte type = packEvent.byType;
            LoggerManager.Debug($"ID {idtlt}: byte type: {type}");
            switch (type & 0x03)
            {
                case 0:
                    meterEv.InizioFine = EventStartEnd.NonDefinito;
                    break;

                case 1:
                    meterEv.InizioFine = EventStartEnd.Inizio;
                    break;

                case 2:
                    meterEv.InizioFine = EventStartEnd.Fine;
                    break;

                default:
                    LoggerManager.Warn($"ID {idtlt}: Invalid value {meterEv.ProgressivoEvento} for start/end. Event can't be extracted");
                    meterEv.InizioFine = EventStartEnd.Errore;
                    break;
            }

            PopulateEventAdditionalInfo(packEvent, meterEv);
            meterEv.SourceQueue = (int)LogSource.standard;

            LoggerManager.Debug($"ID {idtlt}: dump:\r\n{LogHelper.DumpObject(meterEv)}");
            return meterEv;
        }

        protected virtual void PopulateEventOperator(CtrArrayEventAnswElement packEvent, MeterEvent meterEv)
        {
        }

        protected virtual void PopulateEventProfile(CtrArrayEventAnswElement packEvent, MeterEvent meterEv)
        {
        }

        protected virtual void PopulateEventAdditionalInfo(CtrArrayEventAnswElement packEvent, MeterEvent meterEv)
        {
            uint dwVal1 = UintHelper.SwapUint(packEvent.dwField1);
            uint dwVal3 = UintHelper.SwapUint(packEvent.dwField3);
            meterEv.InfoAggiuntive1 = dwVal1.ToString("X4", CultureInfo.InvariantCulture);
            meterEv.InfoAggiuntive2 = dwVal3.ToString("X4", CultureInfo.InvariantCulture);
        }

        #endregion estrazione eventi

        #region estrazioni generiche

        public bool DatiRegisterGet(byte byChan, byte byNumObj, byte byTypeAtt, byte[] byObjsInfo, IStrategyResult sr)
        {
            byte i, ix;
            ushort wObjId = 0;
            byte qlf;

            if ((byTypeAtt & 0x01) != 1)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} invalid TypeAtt {byTypeAtt}");
                return false;
            }

            LoggerManager.Debug($"ID {sr.IDTLT} Extracting {byNumObj} objects");
            for (i = 0, ix = 0; i < byNumObj; i++)
            {
                wObjId = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                LoggerManager.Debug($"ID {sr.IDTLT} Extracting object {DescrizioneCTR(wObjId)}");
                ix += 2;

                CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);
                if (objProps == null)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Object 0x{wObjId:x2} not found");
                    // impossibile leggere il numero di byte per il valore dell'oggetto e quindi
                    // impossibile allinearsi all'oggetto successivo
                    return false;
                }
                LoggerManager.Debug($"ID {sr.IDTLT} Object properties: Code:{objProps.destNameCode} Type:{objProps.valType} Length:{objProps.valLength}");

                qlf = byObjsInfo[ix++];
                if (qlf == 0xFF)    //Oggetto non implementato
                    LoggerManager.Debug($"ID {sr.IDTLT} Qualifier:0xFF, skip reading");
                else
                {
                    CtrObj objectId = (CtrObj)wObjId;
                    DatiGetFromBuffer(objectId, byChan, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                }
            }
            return true;
        }

        protected virtual void DatiGetFromBuffer(CtrObj objectId, byte byChannel, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            switch (objectId)
            {
                case CtrObj.ALL_PA:
                    DatiMeterInfoGetAllPA(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CtrObj.BatterieAutonomiaResidua:
                    DatiMeterInfoGetBatterieAutonomiaResidua(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
                case CtrObj.BatterieOreUtilizzo:
                    DatiMeterInfoGetBatterieOreUtilizzo(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
                case CtrObj.IdentifSW:
                    DatiMeterInfoGetIdentifSW(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CtrObj.Indirizzo:
                    DatiConfigurazioneGetIndirizzo(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;
                case CtrObj.StatoDispositivo:
                    DatiConfigurazioneGetStatoDispositivo(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CtrObj.StatoSigilli:
                    DatiConfigurazioneGetStatoSigilli(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CtrObj.WakeUp:
                    DatiConfigurazioneGetWakeUp(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;
                case CtrObj.RifTelServer1:
                case CtrObj.RifTelServer2:
                case CtrObj.RifTelServer3:
                case CtrObj.RifTelServer4:
                    DatiConfigurazioneGetServerReference(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.RifTelSAC1:
                case CtrObj.RifTelSAC2:
                case CtrObj.RifTelSAC3:
                case CtrObj.RifTelSAC4:
                    DatiConfigurazioneGetSacReference(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.GSM1:
                case CtrObj.GSM2:
                    DatiGetGSM(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.CfgSpontanee0:
                case CtrObj.CfgSpontanee1:
                case CtrObj.CfgSpontanee2:
                    DatiConfigurazioneGetVoluntary(objectId, byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.Conf_DO_1:
                case CtrObj.Conf_DO_2:
                case CtrObj.Conf_DO_3:
                case CtrObj.Conf_DO_4:
                case CtrObj.Conf_DO_5:
                case CtrObj.Conf_DO_6:
                case CtrObj.Conf_DO_7:
                case CtrObj.Conf_DO_8:
                    DatiDigitalOuput(objectId, byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.Imp_Vm:
                case CtrObj.Imp_Vbs:
                case CtrObj.Pb:
                case CtrObj.Ppcs:
                case CtrObj.Pro:
                case CtrObj.Pris:
                case CtrObj.Ppre:
                case CtrObj.Tb:
                case CtrObj.Tpcs:
                case CtrObj.Tcb:
                case CtrObj.Tro:
                case CtrObj.Tris:
                case CtrObj.Tpre:
                    DatiConfParametersGet(objectId, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.Tref_all:
                    DatiTempRefAllGet(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.Pref_all:
                    DatiPressRefAllGet(byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.Z_i:
                case CtrObj.RELDENSITY:
                case CtrObj.AIRDENSITY:
                case CtrObj.GASDENSITY:
                case CtrObj.H2C:
                case CtrObj.COC:
                case CtrObj.CH4C:
                case CtrObj.N2C:
                case CtrObj.CO2C:
                case CtrObj.Zb_i:
                //case CTRObj.PCS_i:
                case CtrObj.PCS_i_V2:
                case CtrObj.PCS_i_V8:
                    DatiConfigurazioneGetGasComp_I(objectId, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.ClockLongFormat:
                    DatiClockValueGet(byTypeAtt, byObjsInfo, ref ix, sr);//  ExtractClockValue(out myData, buffer, offset + 1);
                    break;

                case CtrObj.OFG:
                    DatiOFGGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.DayLightSaving:
                    DatiOraLegaleValueGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.StatoValvola:
                    StatoValvolaGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.VFM:
                    AsciiOnly(ref byObjsInfo, ix, 10);
                    sr.InternalInfo.internalSoftware.VFM = Encoding.ASCII.GetString(byObjsInfo, ix, 10).Trim();
                    LoggerManager.Debug("ID {0}: {1} = {2}", sr.IDTLT, objectId, sr.InternalInfo.internalSoftware.VFM);
                    ix = (byte)(ix + 10);
                    break;

                case CtrObj.VFA:
                    AsciiOnly(ref byObjsInfo, ix, 10);
                    sr.InternalInfo.internalSoftware.VFA = Encoding.ASCII.GetString(byObjsInfo, ix, 10).Trim();
                    LoggerManager.Debug("ID {0}: {1} = {2}", sr.IDTLT, objectId, sr.InternalInfo.internalSoftware.VFA);
                    ix = (byte)(ix + 10);
                    break;

                case CtrObj.Tot_Vb_pf:
                case CtrObj.Tot_Vme_pf:
                case CtrObj.Tot_Vb:
                case CtrObj.Tot_Vbe:
                case CtrObj.Tot_Vm:
                case CtrObj.Tot_Vme:
                    DatiConfigurazioneGetTotPf(objectId, byTypeAtt, qlf, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.InboundDataCommunicationParameters:
                    InboundDataCPGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.DiagCorrente:
                    DiagCorrenteGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.NSA:
                    NSAGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.ShiftClock:
                    ShiftClockGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.GRPS_DCE1:
                case CtrObj.GRPS_DCE2:
                    GPRSDceGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.Pdr:
                    PDRGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.An_CONT:
                    AnContGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.An_CORR:
                    AnCorrGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.Pin_DCE1:
                case CtrObj.Pin_DCE2:
                case CtrObj.Pin_DCE3:
                case CtrObj.Pin_DCE4:
                    PINGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.NEM:
                    NEMGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.Stat_DI:
                    ExtractDinPhisicalStatus(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.SA_DI:
                    ExtractDinLogicalStatus(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                case CtrObj.EmSize:
                    EmSizeGet(byTypeAtt, byObjsInfo, ref ix, sr);
                    break;

                default:
                    MeterReading meterRd = ExtractBinaryReading(CtrObjsInfo.GetObjProps(objectId), qlf, byTypeAtt, byObjsInfo, ref ix);
                    sr.Readings.Add(meterRd);
                    LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(meterRd)}");
                    break;

            }
        }

        protected MeterReading ExtractBinaryReading(CtrObjProps objProps, byte qlf, byte byTypeAtt, byte[] buffer, ref byte offset)
        {
            MeterReading meterRd = new MeterReading();
            meterRd.Value = null;
            meterRd.PhysicalQuantity = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;
            meterRd.TariffId = CtrQlf.GetFascia(qlf);
            if ((byTypeAtt & 0x02) != 0)
            {
                uint nVal = UintHelper.ByteArrToUInt(buffer, offset, nValLen);
                offset += (byte)nValLen;
                (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
                meterRd.Value = ValueAndCheck.Value;
                meterRd.Check = ValueAndCheck.Check;

                switch (objProps.valType)
                {
                    case CtrObjType.SingleVal:
                        break;

                    case CtrObjType.SingleVal_HM:
                        //meterRd.Ora = buffer[offset++];
                        //meterRd.Minuti = buffer[offset++];
                        try
                        {
                            meterRd.Timestamp = new DateTime(1, 1, 1, buffer[offset++], buffer[offset++], 0, DateTimeKind.Unspecified); //Sotto ipotesi che l'orario del meter coincida con il TimeZoneInfo del luogo
                        }
                        catch (Exception)
                        {
                            meterRd.Timestamp = DateTime.MinValue;
                            meterRd.Check = ValidityCheck.Invalid;
                        }
                        break;

                    case CtrObjType.SingleVal_DHM:
                        //meterRd.Giorno = buffer[offset++];
                        //meterRd.Ora = buffer[offset++];
                        //meterRd.Minuti = buffer[offset++];
                        try
                        {
                            meterRd.Timestamp = new DateTime(1, 1, buffer[offset++], buffer[offset++], buffer[offset++], 0, DateTimeKind.Unspecified); //Sotto ipotesi che l'orario del meter coincida con il TimeZoneInfo del luogo
                        }
                        catch (Exception)
                        {
                            meterRd.Timestamp = DateTime.MinValue;
                            meterRd.Check = ValidityCheck.Invalid;
                        }
                        break;

                    case CtrObjType.SingleVal_mDHM:
                        //meterRd.Mese = buffer[offset++];
                        //meterRd.Giorno = buffer[offset++];
                        //meterRd.Ora = buffer[offset++];
                        //meterRd.Minuti = buffer[offset++];
                        try
                        {
                            meterRd.Timestamp = new DateTime(1, buffer[offset++], buffer[offset++], buffer[offset++], buffer[offset++], 0, DateTimeKind.Unspecified); //Sotto ipotesi che l'orario del meter coincida con il TimeZoneInfo del luogo
                        }
                        catch (Exception)
                        {
                            meterRd.Timestamp = DateTime.MinValue;
                            meterRd.Check = ValidityCheck.Invalid;
                        }
                        break;

                    case CtrObjType.SingleVal_MDMD:
                        offset += 4;
                        break;

                    case CtrObjType.Time_MdsWithoutQlf:
                        offset += 5;
                        break;

                    case CtrObjType.ByteCoupleWithQlf:
                        offset++;
                        offset++;
                        break;
                }
            }
            if ((byTypeAtt & 0x04) != 0)
            {
                offset++;
            }
            if ((byTypeAtt & 0x08) != 0)
            {
                _ = UintHelper.ByteArrToUInt(buffer, offset, nValLen);
                offset += (byte)nValLen;        //!! Non è assolutamente vero! Ad es. per SingleVal_MDMD è nValLen + 4 !!!                
            }
            return meterRd;
        }

        //Estrazione CTRObj.ClockLongFormat 8.0.0
        protected bool DatiClockValueGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            uint nValLen = (uint)CtrObjsInfo.GetObjProps(CtrObj.ClockLongFormat).valLength;
            byte startIx = ix;

            if ((byTypeAtt & 0x02) == 0)
            {
                ix += (byte)nValLen;
                return false;
            }

            try
            {
                sr.InternalInfo.clockValue = new ClockValue();
                sr.InternalInfo.clockValue.When = new DateTime(2000 + byObjsInfo[ix + 0],
                                                byObjsInfo[ix + 1],
                                                byObjsInfo[ix + 2],
                                                byObjsInfo[ix + 4],
                                                byObjsInfo[ix + 5],
                                                byObjsInfo[ix + 6],
                                                DateTimeKind.Local);
                sr.InternalInfo.clockValue.Gmt = (sbyte)byObjsInfo[ix + 7];
                sr.InternalInfo.clockValue.IsLegal = (byObjsInfo[ix + 8] != 0);
                ix += (byte)nValLen;
            }
            catch
            {
                LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica della data");
                sr.InternalInfo.clockValue = null;
                ix = (byte)(startIx + nValLen);
                return false;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: clockValue: {sr.InternalInfo.clockValue}");
            return true;
        }

        protected bool DatiOFGGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                try
                {
                    sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = byObjsInfo[ix++];
                }
                catch
                {
                    LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica del OFG (Ora del giorno GAS)");
                    sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = null;
                    return false;
                }
            }
            //if ((byTypeAtt & 0x04) != 0)        //access
            //    ix++;
            //if ((byTypeAtt & 0x08) != 0)        //def
            //    ix++;
            LoggerManager.Debug($"ID {sr.IDTLT}: OFG = {sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour}");

            return true;
        }

        /// <summary>
        /// Metodo di estrazione dell'oggetto E.0.1 Valido per il CTRV8
        /// </summary>
        /// <param name="byTypeAtt"></param>
        /// <param name="byObjsInfo"></param>
        /// <param name="ix"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        protected virtual bool InboundDataCPGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;


            //note: funzione predisposta per implementazione su terminale
            ((TerminaleExtraInfo)sr.InternalInfo).inboundData = new InboundData();

            try
            {
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData.mese = byObjsInfo[ix++];
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData.delay = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData.metodo = byObjsInfo[ix++];
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData.retry = byObjsInfo[ix++];
            }
            catch
            {
                LoggerManager.Error($"ID {sr.IDTLT}: Error in decoding InboundData");
                ((TerminaleExtraInfo)sr.InternalInfo).inboundData = null;
                return false;
            }

            return true;
        }

        protected bool NSAGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).NSA = Encoding.ASCII.GetString(byObjsInfo, ix, 16).Trim();
                    ix += 16;
                }
                catch
                {
                    LoggerManager.Error("ID {0}: Errore nella decodifica del NSA (Serial number Apparato)", sr.IDTLT);
                    ((TerminaleExtraInfo)sr.InternalInfo).NSA = null;
                    return false;
                }
            }
            return true;
        }

        protected virtual bool DiagCorrenteGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //Fino ad ora estraevo la diagnostica corrente e la mettevo nella TerminaleExtraInfo perchè supponevo che
                //la diagnostica corrente venisse estratta soltanto per il palmare. 
                //Non è più così: adesso posso chiedere ed estrarre la diagnostica corrente anche durante una normale 
                //comunicazione, in tal caso non devo metterla nella TerminaleExtraInfo ma nella ExtraInfo.
                //Quindi estraggo sempre la diagnostica ridotta nel campo della ExtraInfo

                //Si tratta della diagnostica corrente, pertanto la sovrascrivo.
                sr.InternalInfo.DiagnosticaRidotta = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;

                //Se poi sto usando il terminale allora la ExtraInfo è di tipo Terminale ExtraInfo e faccio
                //anche la parte di estrazione necessaria per riempire i campi della TerminaleExtraInfo.
                TerminaleExtraInfo TInfo = sr.InternalInfo as TerminaleExtraInfo;
                if (TInfo != null)
                {
                    TInfo.listDiagCorrente = new List<MeterDiag>();
                    try
                    {
                        TInfo.DiagCorrente = sr.InternalInfo.DiagnosticaRidotta;
                        TInfo.listDiagCorrente.AddRange(ProcessDiag(TInfo.DiagCorrente));
                    }
                    catch
                    {
                        LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica della Diagnostica Corrente (formato ridotto)");
                        sr = null;//Impossibile convertire il valore Null in 'ushort' perché è un tipo di valore non nullable
                        return false;
                    }
                }
            }
            LoggerManager.Debug($"ID {sr.IDTLT}: DiagCorrente (formato ridotto) = 0x{sr.InternalInfo.DiagnosticaRidotta:x}");

            return true;
        }

        protected bool ShiftClockGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                try
                {
                    ((TerminaleExtraInfo)sr.InternalInfo).shiftClock = (short)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                    ix += 2;
                }
                catch
                {
                    LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica del ShiftClock");
                    ((TerminaleExtraInfo)sr.InternalInfo).shiftClock = null;
                    return false;
                }
            }
            return true;
        }

        protected virtual bool GPRSDceGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;


            if (sr.CurrentDeviceConfiguration.SimData == null)
                sr.CurrentDeviceConfiguration.SimData = new SIMDataGroup();

            try
            {
                byte search = 0;
                byte begin = ix;
                int indexEndAPN = Array.IndexOf(byObjsInfo, search, ix);

                //Estraggo il Tor
                TorrGet(ref ix);

                sr.CurrentDeviceConfiguration.SimData.APN = Encoding.ASCII.GetString(byObjsInfo, ix, indexEndAPN - ix).Trim();
                ix = (byte)(indexEndAPN + 1);

                int indexEndUser = Array.IndexOf(byObjsInfo, search, ix);
                sr.CurrentDeviceConfiguration.SimData.Username = Encoding.ASCII.GetString(byObjsInfo, ix, indexEndUser - ix).Trim();
                ix = (byte)(indexEndUser + 1);

                int indexEndPass = Array.IndexOf(byObjsInfo, search, ix);
                sr.CurrentDeviceConfiguration.SimData.Password = Encoding.ASCII.GetString(byObjsInfo, ix, indexEndPass - ix).Trim();
                ix = (byte)(begin + GprsDcePacketLength);
            }
            catch
            {
                LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica del oggetto GPRSDCE");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Chiamato nel metodo GPRSDceGet per l'estrazione del Torr.
        /// Si è reso necessario per differenziare il comportamento tra CTRV2 e CTRV8.
        /// Nel CTRV8 si salta il campo TORR che non esiste ne CTRV2.
        /// Per saltare il campo TORR incremento l'indice ix.
        /// </summary>
        /// <param name="ix">L'indice da incrementare</param>
        protected virtual void TorrGet(ref byte ix)
        {
            ix++;
        }


        protected virtual bool PDRGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                try
                {
                    byte[] val = new byte[7];
                    Array.Copy(byObjsInfo, ix, val, 0, 7);
                    sr.CurrentDeviceConfiguration.PDR = StringByteHelper.ByteArrayToString(val);
                    LoggerManager.Info($"ID {sr.IDTLT} - PDR letto:{sr.CurrentDeviceConfiguration.PDR}");
                    ix += 7;
                }
                catch
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - Errore nella decodifica del oggetto PDR");
                    return false;
                }
            }
            return true;
        }

        protected virtual bool AnCorrGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) != 0)
            {
                //note: funzione predisposta per implementazione su terminale
                //note2: ricaviamoci solo la matricola
                try
                {
                    ix += 4; // come da note2: il tipo non lo consideriamo

                    //In alcuni device la matricola non è espressa con caratteri ASCII perciò uso BytearrayTostring
                    //sr.MeterInfo.matricola = Encoding.ASCII.GetString(byObjsInfo, ix, 16).Trim();
                    byte[] val = new byte[16];
                    Array.Copy(byObjsInfo, ix, val, 0, 16);
                    sr.CurrentDeviceConfiguration.SerialNumber = StringByteHelper.ByteArrayToString(val);
                    LoggerManager.Info($"Matricola letta:{sr.CurrentDeviceConfiguration.SerialNumber}");
                    ix += 16;
                }
                catch
                {
                    LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica del oggetto An_CORR");
                    sr.CurrentDeviceConfiguration.SerialNumber = null;
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Estrazione del PIN secondo CTRV8
        /// </summary>
        /// <param name="byTypeAtt"></param>
        /// <param name="byObjsInfo"></param>
        /// <param name="ix"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        protected virtual bool PINGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;


            if (sr.CurrentDeviceConfiguration.SimData == null)
                sr.CurrentDeviceConfiguration.SimData = new SIMDataGroup();

            //Estraggo il DCE se presente nel pacchetto
            PinDceGet(ref ix);

            try
            {
                sr.CurrentDeviceConfiguration.SimData.PIN = Encoding.ASCII.GetString(byObjsInfo, ix, PinLength).Trim();
                ix += PinLength;
            }
            catch
            {
                LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica del PIN");
                sr.CurrentDeviceConfiguration.SimData.PIN = null;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Chiamato dento PINGet per estrarre il DCE.
        /// Nel CTRV8 il campo non è presente quindi non fa niente
        /// Si è reso necessario per differenziare il comportamento tra CTRV2 e CTRV8.
        /// Nel CTRV8 il campo non è presente quindi non fa niente
        /// </summary>
        protected virtual void PinDceGet(ref byte ix)
        {
        }

        protected virtual bool NEMGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            try
            {
                if (sr.InternalInfo is TerminaleExtraInfo einfo)
                    einfo.NEM = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;
            }
            catch
            {
                LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica del oggetto NEM");
                if (sr.InternalInfo is TerminaleExtraInfo einfo)
                    einfo.NEM = null;
                return false;
            }
            return true;
        }


        protected virtual bool EmSizeGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            try
            {
                if (sr.InternalInfo is TerminaleExtraInfo einfo)
                    einfo.EmSize = UintHelper.ByteArrToUInt(byObjsInfo, ix, 3);
                ix += 3;
            }
            catch
            {
                LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica del oggetto EmSize");
                if (sr.InternalInfo is TerminaleExtraInfo einfo)
                    einfo.EmSize = null;
                return false;
            }
            return true;
        }

        protected virtual bool DatiOraLegaleValueGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            bool result = false;

            if ((byTypeAtt & 0x02) != 0)    //val
            {
                //Verifica presenze strutture di ricezione
                //if (sr.InternalInfo == null)  <-- Già inizializzata nel costruttore della IStrategyResult
                //    sr.InternalInfo = new ExtraInfo();
                //Estrazone array di bytes da trama ricevuta e
                //Decodifica dati da array ad apposita struttura
                sr.InternalInfo.gestioneAutomaticaOraLegale = (byObjsInfo[ix++] == 1);
                //start
                byte start_mese = byObjsInfo[ix++];
                byte start_giorno = byObjsInfo[ix++];
                //stop
                byte stop_mese = byObjsInfo[ix++];
                byte stop_giorno = byObjsInfo[ix++];

                result = true;

                //LOG
                string start_date;
                if (start_mese == 0 && start_giorno == 0)
                    start_date = "ultima domenica di marzo";
                else
                    start_date = string.Format("{0}/{1}", start_giorno, start_mese);
                string stop_date;
                if (stop_mese == 0 && stop_giorno == 0)
                    stop_date = "ultima domenica di ottobre";
                else
                    stop_date = string.Format("{0}/{1}", stop_giorno, stop_mese);

                if (sr.InternalInfo.gestioneAutomaticaOraLegale)
                    LoggerManager.Debug("ID {0}: Oggetto OL(8.2.0):  gestione automatica ora legale attiva, dal {1} al {2}", sr.IDTLT, start_date, stop_date);
                else
                    LoggerManager.Debug("ID {0}: Oggetto OL(8.2.0):  gestione automatica ora legale NON attiva", sr.IDTLT);

            }

            if ((byTypeAtt & 0x04) != 0)    //access
            {
                ix++;
            }

            if ((byTypeAtt & 0x08) != 0)    //def
            {
                ix += 5;
            }
            return result;
        }

        protected virtual bool StatoValvolaGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            bool result = true;

            if ((byTypeAtt & 0x02) != 0)    //val
            {
                if (sr.CurrentDeviceConfiguration == null)
                    sr.CurrentDeviceConfiguration = new DeviceConfiguration();
                if (sr.CurrentDeviceConfiguration.ValveStatus == null)
                    sr.CurrentDeviceConfiguration.ValveStatus = new ValveStatusGroup();

                byte valveStatus = byObjsInfo[ix++];
                LoggerManager.Debug($"ID {sr.IDTLT}: Valve Status: {valveStatus}");
                sr.CurrentDeviceConfiguration.ValveStatus.valveStatusValue = valveStatus;
                UpdateValveStatus(sr, valveStatus);
                UpdateStatusReason(sr, valveStatus);
            }
            return result;
        }

        protected virtual void UpdateValveStatus(IStrategyResult sr, byte valveStatus)
        {
            if ((valveStatus >= 0) && (valveStatus <= 19))
            {
                //Valvola aperta: utenza connessa
                sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.CONNECTED;
                sr.CurrentDeviceConfiguration.ValveStatus.controlState = ControlState.Connected;
            }
            else if ((valveStatus >= 20) && (valveStatus <= 39))
            {
                //Valvola chiusa: utenza disconnessa
                sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.DISCONNECTED;
                sr.CurrentDeviceConfiguration.ValveStatus.controlState = ControlState.Disconnected;
            }
            else if ((valveStatus >= 40) && (valveStatus <= 59))
            {
                //Valvola chiusa ed abilitata alla riapertura: utenza disconnessa
                sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.DISCONNECTED;
                sr.CurrentDeviceConfiguration.ValveStatus.controlState = ControlState.ReadyForReconnection;
            }
            else if ((valveStatus >= 80) && (valveStatus <= 89))
            {
                //Valvola di intercettazione chiusa e abilitata all’apertura mediante password
                sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.DISCONNECTED;
                sr.CurrentDeviceConfiguration.ValveStatus.controlState = ControlState.ReadyForReconnection;
            }
            else if ((valveStatus >= 90) && (valveStatus <= 95))
            {
                //Valvola di intercettazione chiusa, e si specifica la ragione della chiusura
                sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = ValveStatus.DISCONNECTED;
                sr.CurrentDeviceConfiguration.ValveStatus.controlState = ControlState.Disconnected;
            }
        }

        protected virtual void UpdateStatusReason(IStrategyResult sr, byte valveStatus)
        {
            //Escludo gli estremi sinistri degli intervalli perchè non sono custom.
            if ((valveStatus > 0) && (valveStatus <= 19))
            {
                //Valvola aperta: utenza connessa
                sr.CurrentDeviceConfiguration.ValveStatus.statusReason = StatusReason.CustomReason;
            }
            else if ((valveStatus > 20) && (valveStatus <= 39))
            {
                //Valvola chiusa: utenza disconnessa
                sr.CurrentDeviceConfiguration.ValveStatus.statusReason = GetCustomClosureReason(valveStatus);
            }
            else if ((valveStatus > 40) && (valveStatus <= 59))
            {
                //Valvola chiusa ed abilitata alla riapertura: utenza disconnessa
                sr.CurrentDeviceConfiguration.ValveStatus.statusReason = StatusReason.CustomReason;
            }
            else if ((valveStatus > 80) && (valveStatus <= 89))
            {
                //Valvola di intercettazione chiusa e abilitata all’apertura mediante password
                sr.CurrentDeviceConfiguration.ValveStatus.statusReason = StatusReason.CustomReason;
            }
            else if ((valveStatus > 90) && (valveStatus <= 95))
            {
                //Valvola di intercettazione chiusa, e si specifica la ragione della chiusura
                sr.CurrentDeviceConfiguration.ValveStatus.statusReason = GetClosureReason(valveStatus);
            }
        }

        //Tutto questo perchè i significati dei valori tra 90 e 95 sono definiti dal protocollo e sono fissi, 
        //ma i valori custom possono assumere significati diversi in base al costruttore
        protected virtual StatusReason? GetClosureReason(byte valveStatus)
        {
            switch (valveStatus)
            {
                case 90:
                    return StatusReason.NoMorePasswordRetries;
                case 91:
                    return StatusReason.Manumission;
                case 92:
                    return StatusReason.Battery;
                case 93:
                    return StatusReason.NoCommunication;
                case 94:
                    return StatusReason.LossOnReopening;
                case 95:
                    return StatusReason.NoMoreLossOnReopeningRetries;
            }
            throw new Exception("Invalid value for Valve status");
        }

        protected virtual StatusReason? GetCustomClosureReason(byte valveStatus)
        {
            return StatusReason.CustomReason;
        }

        protected virtual bool DatiMeterInfoGetAllPA(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.ALL_PA);
            uint nValLen = (uint)objProps.valLength;
            MeterInfo meterInfo = sr.MeterInfo != null ? sr.MeterInfo : new MeterInfo();

            if ((byTypeAtt & 0x02) == 0)
            {
                ix += (byte)nValLen;
                return false;
            }

            //Trasformo tutti i caratteri non ASCII dei primi 34 bytes in spazi.
            //Il campo ALL_Pa è lungo 35 bytes ma i primi 34 codificano delle
            //stringhe mentre l'ultimo, il SYNCT è un byte. Perciò chiamo
            //AsciiOnly su 34 bytes
            AsciiOnly(ref byObjsInfo, ix, 34);

            //Il CCODE è utilizzato solo nel datamanager CPL, ma lo dichiaro qui, nel
            //CtrDataManager e lo estraggo con il metodo base in modo da evitare 
            //un override, nel datamanger CPL, di un metodo che sia identico a quello
            //base a parte l'estrazione del CCODE.
            CCODE = Encoding.ASCII.GetString(byObjsInfo, ix, 12).Trim();
            if (sr.InternalInfo is TerminaleExtraInfo)
                ((TerminaleExtraInfo)sr.InternalInfo).CCODE = CCODE;
            ix += 12;
            meterInfo.CIA = Encoding.ASCII.GetString(byObjsInfo, ix, 5).Trim();
            ctrEventManager.CIA = meterInfo.CIA;
            ix += 5;
            meterInfo.CCA = Encoding.ASCII.GetString(byObjsInfo, ix, 4).Trim();
            ix += 4;
            meterInfo.VF = Encoding.ASCII.GetString(byObjsInfo, ix, 6).Trim();
            ix += 6;
            meterInfo.CAP = Encoding.ASCII.GetString(byObjsInfo, ix, 3).Trim();
            ix += 3;
            //string VS_PRO = Encoding.ASCII.GetString(byObjsInfo, ix, 4).Trim();
            ix += 4;
            //byte SYNCT = byObjsInfo[ix++];
            ix++;

            sr.MeterInfo = meterInfo;
            this.meterInfo = meterInfo;
            LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(sr.MeterInfo)}");

            return true;
        }

        protected virtual bool DatiGetAnagraficaContatore(byte[] ctrPacketData, ref byte ix, IStrategyResult sr)
        {
            int startIx = ix;
            try
            {
                string meterType = Encoding.ASCII.GetString(ctrPacketData, ix, 4).Trim();
                ix += 4;
                LoggerManager.Debug($"ID {sr.IDTLT} Meter type: {meterType}");

                uint caliber = UintHelper.ByteArrToUInt(ctrPacketData, ix, 3);
                LoggerManager.Debug($"ID {sr.IDTLT} Caliber: {caliber}");
                ix += 3;

                sr.InternalInfo.SerialNumber = Encoding.ASCII.GetString(ctrPacketData, ix, SerialNumberLength).TrimEnd('\0');
                LoggerManager.Debug($"ID {sr.IDTLT} Serial Number: {sr.InternalInfo.SerialNumber}");
                ix += SerialNumberLength;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT}: Errore nella decodifica dell'anagrafica del contatore: {ex.Message}");
                ix = (byte)(startIx + 4 + 3 + SerialNumberLength);
                return false;
            }
            return true;
        }

        protected void AsciiOnly(ref byte[] array, int startIndex, int len)
        {
            if ((array == null) || (array.Length == 0))
                return;

            if ((array.Length <= startIndex) || (array.Length <= startIndex + len))
                return;

            for (int i = startIndex; i < startIndex + len; i++)
            {
                if ((array[i] < 32) || (array[i] > 126))
                    array[i] = 32;
            }
        }



        protected virtual bool DatiMeterInfoGetBatterieAutonomiaResidua(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            //Meglio non usare le funzioni generiche perchè i valori cambiano da versione a versione
            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.BatterieAutonomiaResidua);
            //uint nValLen = (uint)objProps.valLength;
            uint nValLen = 3;
            uint nVal;

            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;

            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Ok)
            {
                sr.MeterInfo.BatteryDataLogger = ValueAndCheck.Value;
            }

            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryDataLogger: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");


            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;

            ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Ok)
            {
                sr.MeterInfo.BatteryModem = ValueAndCheck.Value;
            }

            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: BatteryModem: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

            LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(sr.MeterInfo)}");

            //Nel pacchetto ci sono 12 bytes che contengono il valori di 4 batterie. Anche se ne etraggo 2 sole devo 
            //aggiornare ix altrimenti, se nella trama ci sono altri oggetti, ho un disallineamento ed un errore di lettura.
            ix += (byte)nValLen;
            ix += (byte)nValLen;

            return true;
        }

        protected virtual bool DatiMeterInfoGetBatterieOreUtilizzo(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT}: Metodo base");
            return true;
        }

        protected virtual bool DatiMeterInfoGetIdentifSW(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
            {
                ix += 11;
                return false;
            }

            //Verifica presenze strutture di ricezione
            if (sr.InternalInfo.internalSoftware == null)
                sr.InternalInfo.internalSoftware = new InternalSoftware();
            //Estrazione array di bytes da trama ricevuta e
            //Decodifica dati da array ad apposita struttura
            sr.InternalInfo.internalSoftware.RunningID = UintHelper.ByteArrToUInt(byObjsInfo, ix, 4);
            ix += 4;
            sr.InternalInfo.internalSoftware.ReadyID = UintHelper.ByteArrToUInt(byObjsInfo, ix, 4);
            ix += 4;
            //Non esiste una funzione CTR per estrarre la data?
            try
            {
                int anno, mese, giorno;
                anno = byObjsInfo[ix++] + 2000;
                mese = byObjsInfo[ix++];
                giorno = byObjsInfo[ix++];
                sr.InternalInfo.internalSoftware.ActivationDate = new DateTime(anno, mese, giorno);
            }
            catch (Exception)
            {
                sr.InternalInfo.internalSoftware.ActivationDate = DateTime.MinValue;
            }

            LoggerManager.Debug("ID {0}: Oggetto ID_SFTW(9.2.5): ID_sftw_c {1} (0x{1:X8}), ID_sftw_f {2} (0x{2:X8}), data attivazione {3:d}",
                                                             sr.IDTLT,
                                                             sr.InternalInfo.internalSoftware.RunningID,
                                                             sr.InternalInfo.internalSoftware.ReadyID,
                                                             sr.InternalInfo.internalSoftware.ActivationDate);
            return true;
        }

        protected virtual bool DatiConfigurazioneGetIndirizzo(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.Indirizzo);
            //uint nValLen = (uint)objProps.valLength;
            //In CTRV2 la lunghezza dell'indirizzo è di 4 bytes. In CTRV8 è di 2.
            return DatiConfGetSacIndirizzo(4, qlf, byObjsInfo, ref ix, sr);
        }

        protected bool DatiConfGetSacIndirizzo(uint nValLen, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Ok)
            {
                sr.CurrentDeviceConfiguration.Address = ValueAndCheck.Value.ToString();
            }

            if (ValueAndCheck.Check == ValidityCheck.Invalid)
                LoggerManager.Warn($"ID {sr.IDTLT}: Indirizzo: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");

            LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(sr.CurrentDeviceConfiguration)}");
            return true;
        }

        private bool DatiConfigurazioneGetStatoDispositivo(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.StatoDispositivo);
            uint nValLen = (uint)objProps.valLength;
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            sr.CurrentDeviceConfiguration.DeviceStatus = (byte)nVal;
            LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(sr.CurrentDeviceConfiguration)}");
            return true;
        }

        private bool DatiConfigurazioneGetStatoSigilli(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.StatoSigilli);
            uint nValLen = (uint)objProps.valLength;
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            ix += (byte)nValLen;
            ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).StatoSigilli = (ushort)nVal;
            LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(sr.CurrentDeviceConfiguration)}");
            return true;
        }

        protected virtual bool DatiConfigurazioneGetWakeUp(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.CurrentDeviceConfiguration.WakeUpConfiguration == null)
                sr.CurrentDeviceConfiguration.WakeUpConfiguration = new StrategyWindow();

            StrategyWindow strategyWindow = sr.CurrentDeviceConfiguration.WakeUpConfiguration;

            //CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)CTRObj.WakeUp);
            //uint nValLen = (uint)objProps.valLength;

            strategyWindow.DON = TimeSpan.FromSeconds((byObjsInfo[ix] << 8) + byObjsInfo[ix + 1]).Hours;
            ix += 2;
            strategyWindow.DOFF = TimeSpan.FromSeconds((byObjsInfo[ix] << 8) + byObjsInfo[ix + 1]).Hours;
            ix += 2;
            byte[] bytesPeriod = new byte[4];
            Array.Copy(byObjsInfo, ix, bytesPeriod, 0, bytesPeriod.Length);
            StringBuilder sbPeriod = new StringBuilder();

            for (byte i = 0; i < 32; i++)
            {
                int x = (i % 8);
                bool b = (bytesPeriod[i / 8] & (1 << x)) != 0;
                sbPeriod.Append(b ? "1" : "0");
            }

            strategyWindow.ODAY = sbPeriod.ToString();
            ix += 13;
            LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(strategyWindow)}");

            return true;
        }


        protected virtual bool DatiConfigurazioneGetSacReference(byte byTypeAtt, byte[] byObjsInfo, ref byte index, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.CurrentDeviceConfiguration.SacReferences == null)
                sr.CurrentDeviceConfiguration.SacReferences = new SACReferenceGroup();

            SACReferenceGroupEntry sacReference = new SACReferenceGroupEntry();

            switch (byObjsInfo[index++])
            {
                case 0: //empty object
                    index += RiftelSacNumFieldLength;
                    return true;

                case 4:
                    ExtractRiftelSacGprs(byObjsInfo, ref index, sacReference);
                    break;

                case 3:
                    ExtractRiftelSacGsm(byObjsInfo, ref index, sacReference);
                    break;

                case 2:
                    ExtractRiftelSacSms(byObjsInfo, ref index, sacReference);
                    break;

                default:
                    LoggerManager.Debug($"ID {sr.IDTLT}: Tipo Sac Reference {byObjsInfo[index - 1]} non gestito");
                    index += RiftelSacNumFieldLength;
                    return false;
            }

            sr.CurrentDeviceConfiguration.SacReferences.Entries.Add(sacReference);
            LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(sacReference)}");

            return true;
        }

        protected virtual bool DatiConfigurazioneGetServerReference(byte byTypeAtt, byte[] byObjsInfo, ref byte index, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            if (sr.CurrentDeviceConfiguration.SimData == null)
                sr.CurrentDeviceConfiguration.SimData = new SIMDataGroup();

            ServRefType servRefType = (ServRefType)byObjsInfo[index++];
            switch (servRefType)
            {
                case ServRefType.Nessuno: //empty object
                    index += RiftelServertelNumFieldLength;
                    break;

                case ServRefType.PSTN:
                case ServRefType.GSM_SMS:
                case ServRefType.GSM_Dati:
                case ServRefType.SMS:
                    ExtractRiftelServerTelNum(servRefType, byObjsInfo, ref index, sr);
                    break;

                case ServRefType.SMS_GSM_GPRS:
                    ExtractRiftelServerTelNum_SMS_GSM_GPRS(servRefType, byObjsInfo, ref index, sr);
                    break;

                case ServRefType.ADSL:
                case ServRefType.ISDN:
                case ServRefType.Ethernet:
                case ServRefType.RouterWireless:
                case ServRefType.RouterPLC:
                case ServRefType.Dedicata:
                case ServRefType.GPRS_TCPIP:
                //case ServRefType.GSM_Dati:
                //case ServRefType.SMS:
                case ServRefType.GPRS_TCPIPV6:
                case ServRefType.SMS_GSM_GPRSIPV6:
                    index += RiftelServertelNumFieldLength;
                    break;


                default:
                    LoggerManager.Warn($"ID {sr.IDTLT}: Tipo Server Reference {byObjsInfo[index - 1]} non gestito");
                    index += RiftelServertelNumFieldLength;
                    return false;
            }

            return true;
        }

        protected void ExtractRiftelServerTelNum(ServRefType servRefType, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            string sTelNum = DecodeRiftelTelNum(byObjsInfo, ref ix, RiftelServertelNumFieldLength);
            sr.CurrentDeviceConfiguration.SimData.TelephoneNumber = sTelNum;
            LoggerManager.Debug($"ID {sr.IDTLT}: Tipo {servRefType}: NumTel: {sr.CurrentDeviceConfiguration.SimData.TelephoneNumber}");
        }

        protected virtual void ExtractRiftelSacGprs(byte[] byObjsInfo, ref byte index, SACReferenceGroupEntry sacReference)
        {
            sacReference.Tipo = Tipo.Gprs;
            sacReference.IP = DecodeRiftelIPAdd(byObjsInfo, ref index);
            sacReference.Porta = DecodeRiftelPort(byObjsInfo, ref index);
        }

        protected virtual void ExtractRiftelSacGsm(byte[] byObjsInfo, ref byte index, SACReferenceGroupEntry sacReference)
        {
            sacReference.Tipo = Tipo.Gsm;
            sacReference.NumTel = DecodeRiftelTelNum(byObjsInfo, ref index, RiftelSacNumFieldLength);
        }

        protected virtual void ExtractRiftelSacSms(byte[] byObjsInfo, ref byte index, SACReferenceGroupEntry sacReference)
        {
            sacReference.Tipo = Tipo.Sms;
            sacReference.NumTel = DecodeRiftelTelNum(byObjsInfo, ref index, RiftelSacNumFieldLength);
        }

        protected string DecodeRiftelTelNum(byte[] byObjsInfo, ref byte index, byte fieldLen)
        {
            byte[] field = new byte[fieldLen];
            Array.Copy(byObjsInfo, index, field, 0, fieldLen);
            index += fieldLen;

            if (field.All(b => b == 0))
                return string.Empty;

            //string strField = StringByteHelper.ByteArrayToString(field);
            //LoggerManager.Debug($"fieldLen: {fieldLen}: field {strField}");

            string sTelNum = Encoding.ASCII.GetString(field);

            //Usato per verificare la terminazione del RiftelServer letto dagli apparati.
            //Purtroppo nei campi che arrivano dagli apparati ci si trova un po' di sporcizia
            //private static char[] stringTerminators = new char[] { '\0', ' ', '\t', '\n' };
            int len = sTelNum.IndexOfAny(new char[] { '\0', ' ', '\t', '\n' });

            //Se sTelNum non contiene nessuno dei caratteri ricercati allora IndexOfAny restituisce -1.
            //In tal caso vuol dire la stringa non è terminata, quindi prendo un numero di caratteri pari alla lunghezza del campo
            //Quindi metto len pari a fieldLen
            //Prendo comunque un numero massimo di bytes pari alla lunghezza del campo.
            //Avevo anche considerato il caso in cui len è maggiore di fieldLen, ossia in cui uno dei terminatori di stringa viene
            //trovato nell'array di bytes oltre il campo dedicato al numero di telefono, ma questo non è possibile perchè all'inizio
            //del metodo si istanzia "field" come lungo "fieldLen" bytes, quindi non è possibile che il terminatore di stringa di
            //dentro l'array field abbia un indice superiore a fieldLen  
            if (len == -1)
                len = fieldLen;

            sTelNum = sTelNum.Substring(0, len);
            //Rimuovo i controlli di validità. Se sull'apparato c'è un numero di telefono non valido dobbiamo comunque riportarlo.
            //bool validTelNum = SimDataHelper.isAValidTelNumber(sTelNum) || SimDataHelper.isAValidTelNumberNoPlus(sTelNum);
            //sTelNum = validTelNum ? sTelNum : string.Empty;
            return sTelNum;
        }

        protected string DecodeRiftelIPAdd(byte[] byObjsInfo, ref byte index)
        {
            byte[] ipAddByteArray = new byte[4];
            Array.Copy(byObjsInfo, index, ipAddByteArray, 0, ipAddByteArray.Length);
            index += 4;

            string strIpAdd = string.Empty;

            //Se i bytyes sono 00000000 restituisco stringa vuota
            if (ipAddByteArray.All(b => b == 0))
                return strIpAdd;

            IPAddress ipAddress = null;
            try
            {
                ipAddress = new IPAddress(ipAddByteArray);
            }
            catch (Exception)
            {
                ipAddress = null;
            }

            //strIpAdd = ipAddress == null ? string.Empty : ipAddress.ToString();
            if (ipAddress != null)
                strIpAdd = ipAddress.ToString();

            return strIpAdd;
        }

        protected string DecodeRiftelPort(byte[] byObjsInfo, ref byte index)
        {
            string strPort = string.Empty;
            ushort port = 0;

            try
            {
                //port = BitConverter.ToUInt16(byObjsInfo, index);
                //port = UintHelper.SwapUshort(port);
                port = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, index, 2);
                strPort = port == 0 ? string.Empty : port.ToString();
            }
            catch
            {
                strPort = string.Empty;
                port = 0;
            }

            index += 2;
            return strPort;
        }

        protected virtual string DecodeRiftelServer_SMS_GSM_GPRS(byte[] byObjsInfo, ref byte index)
        {
            //Questa estrazione va bene solo per il tipo di riferimento SMS_GSM_GPRS che contiene numero di telefono ed inditizzo IP.
            //Il formato del campo è diverso per CTRV2 e CTRV8 pertanto devo fare l'override di questo metodo.

            //Estraggo il numero di telefono lungo 14 bytes
            string sTelNum = DecodeRiftelTelNum(byObjsInfo, ref index, 14);

            //Estraggo l'indirizzo IP di 4 bytes
            string strIpAdd = DecodeRiftelIPAdd(byObjsInfo, ref index);

            //Estraggo la porta (2 bytes)
            string strPort = DecodeRiftelPort(byObjsInfo, ref index);

            //Compongo la stringa totale da inserire nella IStrategyResult
            //string totalString = sTelNum + ";" + strIpAdd + ";" + strPort;

            string[] toBeJoined = new string[] { sTelNum, strIpAdd, strPort };
            string totalString = JoinTotalString(";", toBeJoined);

            return totalString;
        }

        protected virtual string JoinTotalString(string separator, string[] toBeJoined)
        {
            toBeJoined = toBeJoined.Where(s => !string.IsNullOrEmpty(s)).ToArray();
            return string.Join(separator, toBeJoined);
        }

        protected virtual void ExtractRiftelServerTelNum_SMS_GSM_GPRS(ServRefType servRefType, byte[] byObjsInfo, ref byte index, IStrategyResult sr)
        {
            string totalString = DecodeRiftelServer_SMS_GSM_GPRS(byObjsInfo, ref index);

            LoggerManager.Debug($"ID {sr.IDTLT} Tipo {servRefType}: value: {totalString}");
            sr.CurrentDeviceConfiguration.SimData.TelephoneNumber = totalString;
        }

        protected virtual bool DatiConfigurazioneGetVoluntary(CtrObj voluntaryObjId, byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            int profile;
            switch (voluntaryObjId)
            {
                case CtrObj.CfgSpontanee0:
                    profile = 0;
                    break;
                case CtrObj.CfgSpontanee1:
                    profile = 1;
                    break;
                case CtrObj.CfgSpontanee2:
                    profile = 2;
                    break;
                default:
                    return false;
            }
            for (int i = 1; i <= 6; i++)
            {
                VoluntaryConfiguration voluntaryConfiguration = new VoluntaryConfiguration();
                voluntaryConfiguration.Profile = profile;
                voluntaryConfiguration.StructureToTransmit = byObjsInfo[ix];
                ix++;

                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                if (nVal != 0)
                {
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VoluntaryConfigurations.Add(voluntaryConfiguration);
                }

                voluntaryConfiguration.ObjectToTransmit = CtrObjVal.ConvertObjectIdToString((CtrObj)nVal);
                ix += 2;

                voluntaryConfiguration.Period = byObjsInfo[ix];
                ix++;

                LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(voluntaryConfiguration)}");
            }
            return true;
        }

        public bool DatiAlarmEventGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)CtrObj.EventiA);
            uint nValLen = (uint)objProps.valLength;
            MeterEvent alarmEvent = new MeterEvent();
            if ((byTypeAtt & 0x02) != 0)
            {
                byte year = byObjsInfo[ix++];
                byte month = byObjsInfo[ix++];
                byte day = byObjsInfo[ix++];
                byte hour = byObjsInfo[ix++];
                byte minute = byObjsInfo[ix++];

                // ora + 30 se ora estiva
                if (hour >= 30)
                {
                    hour -= 30;
                }
                // minuto + 60 se shift orario in corso
                if (minute >= 60)
                {
                    minute -= 60;
                }

                if (CalendarHelper.IsAValidDate(year + 2000, month, day, hour, minute, 0))
                {
                    alarmEvent.DataEvento = new DateTime(year + 2000, month, day, hour, minute, 0);
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella lettura della data");
                    return false;
                }


                alarmEvent.ProgressivoEvento = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;

                byte type = byObjsInfo[ix++];
                switch (type & 0x03)
                {
                    case 0:
                        alarmEvent.InizioFine = EventStartEnd.NonDefinito;
                        break;

                    case 1:
                        alarmEvent.InizioFine = EventStartEnd.Inizio;
                        break;

                    case 2:
                        alarmEvent.InizioFine = EventStartEnd.Fine;
                        break;

                    default:
                        LoggerManager.Warn($"ID {sr.IDTLT}: evento {alarmEvent.ProgressivoEvento}, InizioFine: 3 non valido");
                        return false;
                }

                alarmEvent.HexEvento = byObjsInfo[ix++].ToString("X");
                alarmEvent.InfoAggiuntive1 = UintHelper.ByteArrToUInt(byObjsInfo, ix, 4).ToString();
                ix += 4;
                alarmEvent.InfoAggiuntive2 = UintHelper.ByteArrToUInt(byObjsInfo, ix, 4).ToString();
                ix += 4;
            }
            if ((byTypeAtt & 0x04) != 0)
                ix++;
            if ((byTypeAtt & 0x08) != 0)
                ix += (byte)nValLen;
            sr.AlarmEvent.Add(alarmEvent);
            LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(alarmEvent)}");
            return true;
        }

        private bool DatiDigitalOuput(CtrObj DOObjId, byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            DigitalOutput digitalOutput = new DigitalOutput();
            digitalOutput.Name = string.Empty;
            char[] charArrayName = new char[10];
            byte[] byteOid3bytes = new byte[3];
            string[] byteOidstringArray = new String[3];
            int i = 0;

            if ((byTypeAtt & 0x02) != 0)
            {
                CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)DOObjId);
                uint nValLen = (uint)objProps.valLength;

                for (i = 0; i < 10; i++)
                {
                    if ((byObjsInfo[ix + i] >= 32) && (byObjsInfo[ix + i] <= 126))
                    {
                        //e' un ascii
                        charArrayName[i] = Convert.ToChar(byObjsInfo[ix++]);
                    }
                    else
                    {
                        //non e' un ascii
                        charArrayName[i] = '-';
                        ix++;
                    }
                    digitalOutput.Name = new string(charArrayName);
                }

                digitalOutput.Type = byObjsInfo[ix++];
                digitalOutput.Channel = byObjsInfo[ix++];

                ushort ushortOid2 = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;

                byteOid3bytes[2] = (byte)(ushortOid2 >> 8);
                byteOid3bytes[1] = (byte)((ushortOid2 >> 4) & 15);
                byteOid3bytes[0] = (byte)(ushortOid2 & 15);

                byteOidstringArray[2] = Convert.ToString(byteOid3bytes[2]);
                byteOidstringArray[1] = Convert.ToString(byteOid3bytes[1]);
                byteOidstringArray[0] = Convert.ToString(byteOid3bytes[0]);

                digitalOutput.ObjectID = byteOidstringArray[2] + "." +
                                            byteOidstringArray[1] + "." +
                                            byteOidstringArray[0];

                digitalOutput.Mask = (ushort)UintHelper.ByteArrToUInt(byObjsInfo, ix, 2);
                ix += 2;

                digitalOutput.Prescaler = UintHelper.ByteArrToUInt(byObjsInfo, ix, 3);
                ix += 3;

                LoggerManager.Debug($"ID {sr.IDTLT}: dump:\r\n{LogHelper.DumpObject(digitalOutput)}");

                return true;
            }
            else
            {
                return false;
            }
        }

        protected virtual bool DatiConfigurazioneGetGasComp_I(CtrObj gasCompObjId, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;

            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)gasCompObjId);
            uint nValLen = (uint)objProps.valLength;  //tanto e' sempre 3
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);

            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (ValueAndCheck.Check == ValidityCheck.Invalid)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Oggetto {gasCompObjId}: invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");
                return false;
            }

            ix = (byte)(ix + nValLen);
            switch (gasCompObjId)
            {
                case CtrObj.Z_i:
                    VolumeConversion.Z_i = ValueAndCheck.Value;
                    break;

                case CtrObj.RELDENSITY:
                    VolumeConversion.RELDENSITY = ValueAndCheck.Value;
                    break;

                case CtrObj.AIRDENSITY:
                    VolumeConversion.AIRDENSITY = ValueAndCheck.Value;
                    break;

                case CtrObj.GASDENSITY:
                    VolumeConversion.GASDENSITY = ValueAndCheck.Value;
                    break;

                case CtrObj.H2C:
                    VolumeConversion.H2C = ValueAndCheck.Value;
                    break;

                case CtrObj.COC:
                    VolumeConversion.COC = ValueAndCheck.Value;
                    break;

                case CtrObj.CH4C:
                    VolumeConversion.CH4C = ValueAndCheck.Value;
                    break;

                case CtrObj.N2C:
                    VolumeConversion.N2C = ValueAndCheck.Value;
                    break;

                case CtrObj.CO2C:
                    VolumeConversion.CO2C = ValueAndCheck.Value;
                    break;

                case CtrObj.Zb_i:
                    VolumeConversion.Zb_i = ValueAndCheck.Value;
                    break;

                //case CTRObj.PCS_i:
                //    VolumeConversion.PCS_i = ValueAndCheck.Value;
                //    break;

                case CtrObj.PCS_i_V2:
                case CtrObj.PCS_i_V8:
                    VolumeConversion.PCS = ValueAndCheck.Value;
                    break;

                default:
                    break;
            }
            return true;
        }

        protected virtual bool DatiGetGSM(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            bool retval = false;

            if ((byTypeAtt & 0x02) != 0)
            {
                sr.MeterInfo.RadioSignal1 = GetValoreCampoGsm((double)byObjsInfo[ix++], sr.MeterInfo.VF);
                LoggerManager.Debug($"ID {sr.IDTLT}: sr.MeterInfo.GSMSignal: {sr.MeterInfo.RadioSignal1}");
                retval = true;
            }
            return retval;
        }

        protected virtual double GetValoreCampoGsm(double valoreGrezzo, string VF)
        {
            LoggerManager.Debug($"GSM raw value: {valoreGrezzo}");

            sbyte tmp = (sbyte)valoreGrezzo;
            if (tmp >= -113 && tmp <= -51)
            {
                return tmp;
            }
            if (tmp >= 0 && tmp <= 31)
            {
                return RadioLevel.ConvertCSQ((byte)tmp);
            }
            LoggerManager.Warn($"GSM value {valoreGrezzo} out of range");
            return valoreGrezzo;
        }

        protected virtual bool DatiConfParametersGet(CtrObj objId, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            //In realtà questo metodo è molto simile al DatiConfigurazioneGetGasComp_I e potrebbe andare bene per tutti i valori su 3 bytes
            if ((byTypeAtt & 0x02) == 0)
                return false;

            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)objId);
            uint nValLen = (uint)objProps.valLength;
            uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen); //sempre 3

            (double Value, ValidityCheck Check) = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            if (Check == ValidityCheck.Invalid)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Object {objId}: invalid! qlf: {qlf}, nVal: {nVal}, nValLen: {nValLen}, validity: {Check}, value: {Value}");
                return false;
            }

            ix += (byte)nValLen;

            //Per il dump
            if (objProps.valType == CtrObjType.SingleVal)
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Entity {objProps.destNameCode} - Value: {Value}");
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Value: {Value}");
            }

            SaveConfParamsOnIStrategyResult(objId, Value, sr);

            return true;
        }

        protected virtual void SaveConfParamsOnIStrategyResult(CtrObj objId, double? dVal, IStrategyResult sr)
        {
            ConfigParametersGroup ConfigParameters = GetSrConfigParameters(sr);
            if (ConfigParameters == null)
                return;

            switch (objId)
            {
                case CtrObj.Imp_Vm:
                    ConfigParameters.Imp_Vm = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Imp_Vm: {dVal}");
                    break;

                case CtrObj.Imp_Vbs:
                    ConfigParameters.Imp_Vbs = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Imp_Vbs: {dVal}");
                    break;

                case CtrObj.Pb:
                    ConfigParameters.Pb = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Pb: {dVal}");
                    break;

                case CtrObj.Ppcs:
                    //ConfigParameters.PresRifPCS = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Pp: {dVal}");
                    break;

                case CtrObj.Pro:
                    //ConfigParameters.PresRifMassVol = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Pro: {dVal}");
                    break;

                case CtrObj.Pris:
                    //ConfigParameters.PresRifRiserva = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Pris: {dVal}");
                    break;

                case CtrObj.Ppre:
                    //ConfigParameters.PresRifPreset = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ppre: {dVal}");
                    break;

                case CtrObj.Tb:
                    ConfigParameters.Tb = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Tb: {dVal}");
                    break;

                case CtrObj.Tpcs:
                    //ConfigParameters.TempRifPCS = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Tpcs: {dVal}");
                    break;

                case CtrObj.Tcb:
                    //ConfigParameters.TempCombPCS = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Tcb: {dVal}");
                    break;

                case CtrObj.Tro:
                    //ConfigParameters.TempRifMassVol = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Tro: {dVal}");
                    break;

                case CtrObj.Tris:
                    ConfigParameters.Tris = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Tris: {dVal}");
                    break;

                case CtrObj.Tpre:
                    //ConfigParameters.TempRifPreset = dVal;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Tpre: {dVal}");
                    break;

                default:
                    break;
            }
        }


        //TODO: Mettere un bel ciclo
        protected virtual bool DatiTempRefAllGet(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            //Contiene un buffer di 18 bytes in cui si hanno i 5 valori di 3 bytes ciascuno per le varie temperature di riferimento.
            if ((byTypeAtt & 0x02) == 0)
                return false;

            ConfigParametersGroup ConfigParameters = GetSrConfigParameters(sr);
            if (ConfigParameters == null)
                return false;

            uint nValLen = 3;
            uint nVal;
            double Value;

            //Primo valore: Tb
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Tb", out Value))
                return false;
            ConfigParameters.Tb = Value;
            ix += (byte)nValLen;

            //Secondo valore: Tpcs
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Tpcs", out Value))
                return false;
            ix += (byte)nValLen;

            //Terzo valore: Tcb
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Tcb", out Value))
                return false;
            ix += (byte)nValLen;

            //Quarto valore: Tro 
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Tro", out Value))
                return false;
            ix += (byte)nValLen;

            //Quinto valore: Tris
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Tris", out Value))
                return false;
            ConfigParameters.Tris = Value;
            ix += (byte)nValLen;

            //Sesto valore: Tpre
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Tpre", out Value))
                return false;
            ix += (byte)nValLen;

            return true;
        }

        protected virtual bool DatiPressRefAllGet(byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            //Contiene un buffer di 15 bytes in cui si hanno i 5 valori di 3 bytes ciascuno per le varie pressioni di riferimento.

            if ((byTypeAtt & 0x02) == 0)
                return false;

            ConfigParametersGroup ConfigParameters = GetSrConfigParameters(sr);
            if (ConfigParameters == null)
                return false;

            uint nValLen = 3;
            uint nVal;
            double Value;

            //Primo valore: Pb
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Pb", out Value))
                return false;
            ConfigParameters.Pb = Value;
            ix += (byte)nValLen;

            //Secondo valore: Ppcs
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Ppcs", out Value))
                return false;
            ix += (byte)nValLen;

            //Terzo valore: Pro 
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Ppcs", out Value))
                return false;
            ix += (byte)nValLen;

            //Quarto valore: Pris 
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Pris", out Value))
                return false;
            ConfigParameters.Pris = Value;
            ix += (byte)nValLen;

            //Quinto valore: Ppre
            nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
            if (!ExtractTableEntry(qlf, nVal, nValLen, sr.IDTLT, "Ppre", out Value))
                return false;
            ix += (byte)nValLen;

            return true;
        }

        private bool ExtractTableEntry(byte qlf, uint nVal, uint nValLen, string idtlt, string objName, out double value)
        {
            (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);
            value = ValueAndCheck.Value;
            if (ValueAndCheck.Check == ValidityCheck.Invalid)
            {
                LoggerManager.Warn($"ID {idtlt}: Oggetto {objName} invalid! qlf: {qlf} nVal: {nVal} nValLen: {nValLen}  validità: {ValueAndCheck.Check} valore: {ValueAndCheck.Value}");
                return false;
            }
            LoggerManager.Debug($"ID {idtlt}: {objName}: {ValueAndCheck.Value}");
            return true;
        }

        protected virtual bool DatiConfigurazioneGetTotPf(CtrObj totPfObjId, byte byTypeAtt, byte qlf, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            bool retVal = false;
            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)totPfObjId);
            MeterReading meterRd = new MeterReading();
            meterRd.PhysicalQuantity = objProps.destNameCode;
            uint nValLen = (uint)objProps.valLength;

            meterRd.TariffId = CtrQlf.GetFascia(qlf);
            if ((byTypeAtt & 0x02) != 0)
            {
                uint nVal = UintHelper.ByteArrToUInt(byObjsInfo, ix, nValLen);
                ix += (byte)nValLen;
                (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);

                meterRd.Value = ValueAndCheck.Value;
                meterRd.Check = ValueAndCheck.Check;
                meterRd.Timestamp = DateTime.Now;
                sr.Readings.Add(meterRd);
                retVal = true;
            }
            return retVal;
        }

        #region Estrazione degli stati istantanei degli ingressi digitali


        private bool ExtractDinPhisicalStatus(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;
            return ExtractDinStatus(byObjsInfo, ref ix, sr, DinStatusType.Physical);
        }

        private bool ExtractDinLogicalStatus(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            if ((byTypeAtt & 0x02) == 0)
                return false;
            return ExtractDinStatus(byObjsInfo, ref ix, sr, DinStatusType.Logical);
        }

        private bool ExtractDinStatus(byte[] byObjsInfo, ref byte ix, IStrategyResult sr, DinStatusType dinStatusType)
        {
            DateTime timeStamp = DateTime.Now;
            byte dinStatusBitmask = byObjsInfo[ix++];
            byte mask = 0x01;
            byte dinStatus = 0;
            //LoggerManager.Debug($"ID {sr.IDTLT} dinStatusBitmask: 0x{dinStatusBitmask:X2} ");
            char[] bitmaskChars = new char[8];
            for (int i = 0; i < 8; i++)
            {
                dinStatus = (byte)(dinStatusBitmask & (mask << i));
                bitmaskChars[i] = dinStatus == 0 ? '0' : '1'; //Per la stampa
                //LoggerManager.Debug($"ID {sr.IDTLT}  index: {i} dinStatus: {bitmaskChars[i]}");

                DinStatusInfo dinStatusInfo = CreateDinStatusInfo(dinStatus, i, dinStatusType, timeStamp);
                if (dinStatusInfo != null)
                    sr.DinStatusInfos.Add(dinStatusInfo);
            }
            bitmaskChars = bitmaskChars.Reverse().ToArray();
            LoggerManager.Debug($"ID {sr.IDTLT} dinStatusBitmask: 0x{dinStatusBitmask:X2} (0b{new string(bitmaskChars)})");

            return true;
        }

        private DinStatusInfo CreateDinStatusInfo(byte dinStatus, int dinBitIndex, DinStatusType dinStatusType, DateTime timeStamp)
        {
            int dinNumber = BitIndexToDinNumber(dinBitIndex);
            if (dinNumber == -1)
                return null;

            DinStatusInfo dinStatusInfo = new DinStatusInfo
            {
                DinNumber = dinNumber,
                InfoType = DinInfoType.StatusReading,
                Timestamp = timeStamp,
                ProgressivoDin = EpochLibrary.Millenniumm.FromDateTime(timeStamp)
            };

            switch (dinStatusType)
            {
                case DinStatusType.Physical:
                    //Secondo la specifica CTR l'oggetto Stat_DI è mappato come segue:
                    //1 = closed
                    //0 = open
                    if (dinStatus == 0)
                        dinStatusInfo.PhysicalStatus = DinPhysicalStatus.Open;
                    else
                        dinStatusInfo.PhysicalStatus = DinPhysicalStatus.Closed;
                    break;

                case DinStatusType.Logical:
                    //Secondo la specifica CTR l'oggetto SA_DI è mappato come segue:
                    //1= ingresso in allarme
                    //0 = ingresso in stato normale
                    if (dinStatus == 0)
                        dinStatusInfo.LogicalStatus = DinLogicalStatus.Normal;
                    else
                        dinStatusInfo.LogicalStatus = DinLogicalStatus.Active;
                    break;
            }
            return dinStatusInfo;
        }

        /// <summary>
        /// Esegue la mappatura tra indice del bit, all'interno del byte che contiene lo stato degli ingressi digitali,  
        /// ed il numero di ingresso digitale.
        /// </summary>
        /// <param name="dinBitIndex">Indice del bit nel byte che contiene lo stato degli ingressi digitali</param>
        /// <returns>Restituisce il numero di ingresso digitale associato a quel bit oppure -1 nel caso in cui
        /// a quel bit non sia associato nessun ingresso digitale fisico.
        /// quando</returns>
        protected virtual int BitIndexToDinNumber(int dinBitIndex)
        {
            return dinBitIndex + DinOffset;
        }

        #endregion Estrazione degli stati istantanei degli ingressi digitali


        #region Estrazione dati richiesti solo da TammMobile

        protected bool AnContGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            bool retVal = true;
            if ((byTypeAtt & 0x02) != 0)
            {
                try
                {
                    byte[] baTipo = new byte[4];
                    Array.Copy(byObjsInfo, ix, baTipo, 0, 4);
                    ((TerminaleExtraInfo)sr.InternalInfo).anagraficaContatore.TipoCont = StringByteHelper.ByteArrayToString(baTipo);
                    ix += 4;

                    ((TerminaleExtraInfo)sr.InternalInfo).anagraficaContatore.Calibro = (float)UintHelper.ByteArrToUInt(byObjsInfo, ix, 3);
                    ix += 3;

                    MatricolaContatoreGet(byTypeAtt, byObjsInfo, ref ix, sr);
                }
                catch
                {
                    retVal = false;
                }
            }

            if ((byTypeAtt & 0x04) != 0)    //access
            {
                ix++;
            }

            if ((byTypeAtt & 0x08) != 0)    //def
            {
                ix += 20;
            }

            return retVal;
        }

        protected virtual void MatricolaContatoreGet(byte byTypeAtt, byte[] byObjsInfo, ref byte ix, IStrategyResult sr)
        {
            byte[] val = new byte[16];
            Array.Copy(byObjsInfo, ix, val, 0, 16);
            ((TerminaleExtraInfo)sr.InternalInfo).anagraficaContatore.MatricolaCont = StringByteHelper.ByteArrayToString(val);
            ix += 16;
        }

        #endregion Estrazione dati richiesti solo da TammMobile

        #endregion estrazioni generiche

        #region Post processing dati

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            ProcessEvents(sr.Events);
            ProcessDiag(sr);
        }

        #region descrizione diagnostica

        public void ProcessDiag(IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT}: sr.MeterInfo.DiagnosticaRidotta = 0x{sr.InternalInfo.DiagnosticaRidotta.ToString("X2", CultureInfo.InvariantCulture)}");
            sr.DiagnosticInformation = ProcessDiag(sr.InternalInfo.DiagnosticaRidotta);
        }

        public virtual List<MeterDiag> ProcessDiag(ushort DiagMask)
        {
            return StringBitHelper.BitmappedFlagsToList(DiagMask, MeterDiagBits);
        }

        private static readonly MeterDiag?[] MeterDiagBits = new MeterDiag?[] {
            null,
            MeterDiag.Low_battery,
            MeterDiag.Registro_eventi_90,
            MeterDiag.Allarme_generico,
            MeterDiag.No_connessione_convertitore,
            MeterDiag.Registro_eventi_pieno,
            MeterDiag.Disallineamento_clock,
            MeterDiag.Allarme_hardware,               //Convertitore
            MeterDiag.Temperatura_fuori_range,
            MeterDiag.Pressione_fuori_range,
            MeterDiag.Portata_contatore_fuori_limite,
            MeterDiag.Errore_valvola_in_chiusura,
            MeterDiag.Errore_valvola_in_apertura,
            null,
            null,
            null
        };

        #endregion descrizione diagnostica


        #region descrizione degli eventi

        private void ProcessEvents(List<MeterEvent> lme)
        {
            if (lme?.Count > 0)
            {
                foreach (MeterEvent meterEv in lme)
                {
                    CtrProcessaDatiEvento(meterEv);
                }
            }
        }


        public virtual void CtrProcessaDatiEvento(MeterEvent meterEv)
        {
            ushort.TryParse(meterEv.HexEvento, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort us);
            byte byCode = (byte)us;

            string strVal1 = meterEv.InfoAggiuntive1;
            string strVal3 = meterEv.InfoAggiuntive2;
            uint.TryParse(strVal1, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint dwVal1);
            uint.TryParse(strVal3, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint dwVal3);

            //gestione info aggiuntive
            InfoAggiuntiveGet(byCode, 0, dwVal1, dwVal3, out string InfoAggiuntive1, out string InfoAggiuntive2);
            meterEv.InfoAggiuntive1 = InfoAggiuntive1;
            meterEv.InfoAggiuntive2 = InfoAggiuntive2;
            //gestione info aggiuntive

            meterEv.SourceQueue = (int)LogSource.standard;
        }

        /// <summary>
        /// Restituisce la stringa mnemonica usata nell'Enum che ha lo stesso valore del parametro
        /// </summary>
        /// <param name="wID">word con il valore numerico dell'oggetto CTR</param>
        /// <returns>stringa con il valore mnemonico dell'oggetto CTR</returns>
        public static string DescrizioneCTR(ushort wID)
        {
            string result;
            result = string.Format("{0:X}.{1:X}.{2:X}", (byte)(wID >> 8), (byte)((wID >> 4) & 0x0F), (byte)(wID & 0x0F));
            ushort iTmp = wID;
            if (Enum.IsDefined(typeof(CtrObj), iTmp))
                result += string.Format(" [{0}]", ((CtrObj)iTmp).ToString());
            return result;
        }

        public void InfoAggiuntiveGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2)
        {
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;
            bool aggiornaInfo1DaEventoCustom = true;
            if (ctrEventManager.IsReservedBelow(eventCode))
            {
                InfoAggiuntiveReservedBelowGet(eventCode, totVbQlf, addField1, addField3, out InfoAggiuntive1, out InfoAggiuntive2);
            }
            else if (ctrEventManager.IsStandardEvent(eventCode))
            {
                InfoAggiuntiveStandardGet(eventCode, totVbQlf, addField1, addField3, out InfoAggiuntive1, out InfoAggiuntive2);
            }
            if (ctrEventManager.IsReservedAbove(eventCode))
            {
                InfoAggiuntiveReservedAboveGet(eventCode, totVbQlf, addField1, addField3, out InfoAggiuntive1, out InfoAggiuntive2);
            }
            if (ctrEventManager.IsCustomEvent(eventCode))
            {
                InfoAggiuntiveCustomGet(eventCode, totVbQlf, addField1, addField3, out InfoAggiuntive1, out InfoAggiuntive2, out aggiornaInfo1DaEventoCustom);
            }

            if (string.IsNullOrEmpty(InfoAggiuntive1) && aggiornaInfo1DaEventoCustom)
            {
                //Gli eventi custom possono contenere informazioni da visualizzare nelle info aggiuntive oppure no.
                //Aggiorno le info aggiuntive solo se non sono state riempite fino ad ora, ed in caso di eventi custom, 
                //se l'evento custom non contiene i dati da mostrare nelle info aggiuntive. 
                InfoAggiuntive1Get(totVbQlf, addField1, out InfoAggiuntive1);
            }
        }

        protected void InfoAggiuntiveReservedBelowGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2)
        {
            InfoAggiuntive1 = InfoAggiuntive2 = string.Empty;
            LoggerManager.Warn($"No additional info for code 0x{eventCode:X2}");
        }

        public virtual void InfoAggiuntiveStandardGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2)
        {
            ushort wObjId;
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;

            switch (eventCode)
            {
                case 0x30:
                    InfoAggiuntive2 = ctrEventManager.GetError((byte)addField3);
                    break;

                case 0x31:
                case 0x32:
                    wObjId = (ushort)(addField3 & 0x0000FFFF);
                    InfoAggiuntive2 = $"Oggetto {DescrizioneCTR(wObjId)}";
                    break;

                case 0x33:
                    InfoAggiuntive2 = string.Format("Profilo {0}, Operatore {1}, S/T {2}, S/T code {3:x}",
                                                    ctrEventManager.GetProfilo((byte)((addField3 & 0x0F000000) >> 24)), //Profilo: secondo nibble
                                                    (byte)(addField3 >> 28),                                             //Identificativo Operatore: primo nibble
                                                    ctrEventManager.GetST((byte)((addField3 & 0x00FF0000) >> 16)),      //S/T: secondo byte
                                                    (ushort)(addField3 & 0x0000FFFF)                                     //S/T code: terzo e quarto byte
                                                    );
                    break;

                case 0x34:
                    //Struttura | 0 | Obj.id1 | Obj.id0 | attributo |
                    wObjId = (ushort)((addField1 & 0x00FFFF00) >> 8);
                    InfoAggiuntive1 = $"Oggetto {DescrizioneCTR(wObjId)}, attributo modificato: ";
                    byte attb = (byte)(addField1 & 0xFF);
                    if (attb == 0)
                        InfoAggiuntive1 += ".acces";
                    else if (attb == 1)
                        InfoAggiuntive1 += ".val";
                    else
                        InfoAggiuntive1 += $".val [{attb}]";

                    CtrObjProps objProps = CtrObjsInfo.GetObjProps(wObjId);

                    if (objProps == null)
                    {
                        LoggerManager.Warn($"Oggetto {DescrizioneCTR(wObjId)} non trovato");
                        break;
                    }

                    uint nValLen = (uint)objProps.valLength;
                    if (nValLen <= 3)
                    {
                        byte qlf = (byte)((addField3 & 0xFF000000) >> 24);
                        byte Fascia = CtrQlf.GetFascia(qlf);
                        uint nVal = (addField3 & 0x00FFFFFF);
                        (double Value, ValidityCheck Check) ValueAndCheck = CtrQlf.GetValueAndCheck(qlf, nVal, nValLen);

                        InfoAggiuntive2 = string.Format($"Valore precedente: {ValueAndCheck.Value} Fascia: {Fascia} Check: {ValueAndCheck.Check}");
                    }
                    break;

                case 0x35:
                    byte guastoCode = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = ctrEventManager.GetGuasto(guastoCode);
                    break;

                case 0x36:
                case 0x3B:
                    break;

                case 0x37:
                    if (addField3 != 0)
                        InfoAggiuntive2 = $"TresBat.val: {addField3}";
                    break;

                case 0x38:
                case 0x3D:
                    if (addField1 != 0)
                    {
                        byte byAnno = (byte)((addField1 & 0xFF000000) >> 24);
                        byte byMese = (byte)((addField1 & 0x00FF0000) >> 16);
                        byte byGiorno = (byte)((addField1 & 0x0000FF00) >> 8);
                        byte byGiornoSettimana = (byte)(addField1 & 0x000000FF);
                        InfoAggiuntive1 = ctrEventManager.GetGiornoSettimana(byGiornoSettimana);
                        InfoAggiuntive1 = InfoAggiuntive1 + (InfoAggiuntive1 == string.Empty ? "" : " ") + byGiorno + "/" + byMese + "/" + (byAnno + 2000);
                    }
                    if (addField3 != 0)
                    {
                        byte byOra = (byte)((addField3 & 0xFF000000) >> 24);
                        byte byMinuti = (byte)((addField3 & 0x00FF0000) >> 16);
                        byte bySecondi = (byte)((addField3 & 0x0000FF00) >> 8);
                        byte byGMT = (byte)(addField3 & 0x000000FF);
                        InfoAggiuntive2 = $"{byOra}:{byMinuti}:{bySecondi} GMT:{byGMT}";
                    }
                    break;

                case 0x3A:
                    InfoAggiuntive2 = $"Sub code a cura dei costruttori: {addField3}";
                    break;

                case 0x3C:
                    byte numeroSigillo = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = ctrEventManager.GetSigillo(numeroSigillo);
                    break;

                case 0x3E:
                    {
                        InfoAggiuntive1 = $"NEM prima del reset: {addField1}";
                        InfoAggiuntive2 = $"numero di eventi cancellati: {addField3}";
                    }
                    break;

                case 0x3F:
                    if (addField1 == 0)
                        InfoAggiuntive1 = "Gestione automatica ora legale: inattiva";
                    else if (addField1 == 1)
                        InfoAggiuntive1 = "Gestione automatica ora legale: attiva";
                    else
                        InfoAggiuntive1 = "Gestione automatica ora legale: valore non valido";
                    byte byMeseInizio = (byte)((addField3 & 0xFF000000) >> 24);
                    byte byGiornoInizio = (byte)((addField3 & 0x00FF0000) >> 16);
                    byte byMeseFine = (byte)((addField3 & 0x0000FF00) >> 8);
                    byte byGiornoFine = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = $"Inizio: {byGiornoInizio}/{byMeseInizio}  Fine: {byGiornoFine} {byGiornoFine}";
                    //infoAggiuntive1Modified = true;
                    break;

                case 0x40:
                    InfoAggiuntive1 = "Ampiezza buffer eventi: " + addField1;
                    byte byEvCode3 = (byte)((addField3 & 0xFF000000) >> 24);
                    byte byEvCode2 = (byte)((addField3 & 0x00FF0000) >> 16);
                    byte byEvCode1 = (byte)((addField3 & 0x0000FF00) >> 8);
                    byte byEvCode0 = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = $"Ultimi 4 eventi: {byEvCode3} {byEvCode2} {byEvCode1} {byEvCode0}";
                    break;

                case 0x41:
                case 0x42:
                    byte byAPT = (byte)((addField1 & 0x00FF0000) >> 16);
                    ushort usIDPT = (ushort)(addField1 & 0x0000FFFF);
                    InfoAggiuntive1 = "Prog. tariff. " + usIDPT + ((byAPT == 0) ? " abilitato" : " disabilitato");
                    {
                        byte byAnno = (byte)((addField3 & 0x00FF0000) >> 16);
                        byte byMese = (byte)((addField3 & 0x0000FF00) >> 8);
                        byte byGiorno = (byte)(addField3 & 0x000000FF);
                        InfoAggiuntive2 = $"Data entrata in vigore: {byGiorno}/{byMese}/{byAnno + 2000}";
                    }
                    break;

                case 0x43:
                    {
                        InfoAggiuntive1 = $"Identificativo nuovo software: {addField1}";

                        byte byAnno = (byte)((addField3 & 0x00FF0000) >> 16);
                        byte byMese = (byte)((addField3 & 0x0000FF00) >> 8);
                        byte byGiorno = (byte)(addField3 & 0x000000FF);
                        InfoAggiuntive2 = $"Data di entrata in vigore: {byGiorno}/{byMese}/{byAnno}";
                    }
                    break;

                case 0x44:
                    InfoAggiuntive2 = $"Identificativo nuovo software: {addField3}";
                    break;

                case 0x45:
                    break;

                case 0x46:
                    InfoAggiuntive2 = ctrEventManager.GetTentativoDiFrode((byte)addField3);
                    break;

                case 0x47:
                    byte oldSD = (byte)((addField3 & 0x0000FF00) >> 8);
                    byte newSD = (byte)(addField3 & 0x000000FF);
                    InfoAggiuntive2 = $"old SD: {oldSD} new SD: {newSD}";
                    break;

                case 0x48:
                    InfoAggiuntive2 = $"Profilo: {ctrEventManager.GetProfilo((byte)addField3)}";
                    break;

                //Dal 0x49 al 0x4D sono stati definiti in versioni successive del protocollo

                default:
                    LoggerManager.Warn($"Codice {eventCode} non gestito");
                    break;
            }

        }

        public virtual void InfoAggiuntive1Get(byte totVbQlf, uint addField1, out string InfoAggiuntive1)
        {
            InfoAggiuntive1 = $"Tot_Vb: {addField1}";
        }

        protected virtual void InfoAggiuntiveReservedAboveGet(byte eventCode, byte totVbQlf, uint addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2)
        {
            InfoAggiuntive1 = InfoAggiuntive2 = string.Empty;
            LoggerManager.Warn($"No additional info for code 0x{eventCode:X2}");
        }

        public virtual void InfoAggiuntiveCustomGet(byte eventCode, byte totVbQlf, ulong addField1, uint addField3, out string InfoAggiuntive1, out string InfoAggiuntive2, out bool aggiornaInfo1DaEventoCustom)
        {
            aggiornaInfo1DaEventoCustom = false;
            InfoAggiuntive1 = string.Empty;
            InfoAggiuntive2 = string.Empty;
        }

        #endregion descrizione degli eventi

        #endregion Post processing dati

        #region formattazione valori e pacchetti

        /// <summary>
        /// Metodo per la formattazione di uno o più valori da spedire al dispositivo remoto con un oggetto di comunicazione
        /// </summary>
        /// <param name="id">Oggetto di comunicazione coinvolto</param>
        /// <param name="value">Valori (formattati come stringa) da spedire al dispositivo</param>
        /// <returns>True se non si sono presentati errori nella formattazione</returns>
        public virtual byte[] FormatValue(CtrObj id, string value)
        {
            byte[] bytes = null;
            CtrObjProps props = CtrObjsInfo.GetObjProps((ushort)id);
            if (props == null)
                throw new ArgumentException("Unknown object id.", "id");

            switch (props.valType)
            {
                case CtrObjType.SingleVal:
                    {
                        //Per gestire i valori decimali scritti con la virgola
                        value = value.Replace(',', '.');

                        double d = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                        bytes = CtrObjVal.FormatSingleValue(props.valLength, d);
                    }
                    break;

                case CtrObjType.SingleVal_HM:   //NON viene riempito anche il cmapo valore??????
                    {
                        int numberOfBytes = props.valLength;
                        DateTime date = XmlConvert.ToDateTime(value, "HHmm");
                        bytes = new byte[numberOfBytes + 1];
                        bytes[0] = 0;
                        if (numberOfBytes > 1)
                        {
                            bytes[bytes.Length - 2] = (byte)date.Hour;
                            bytes[bytes.Length - 1] = (byte)date.Minute;
                        }
                    }
                    break;

                case CtrObjType.SingleVal_DHM:  //NON viene riempito anche il cmapo valore??????
                    {
                        int numberOfBytes = props.valLength;
                        DateTime date = XmlConvert.ToDateTime(value, "ddHHmm");
                        bytes = new byte[numberOfBytes + 1];
                        bytes[0] = 0;
                        if (numberOfBytes > 2)
                        {
                            bytes[bytes.Length - 3] = (byte)date.Day;
                            bytes[bytes.Length - 2] = (byte)date.Hour;
                            bytes[bytes.Length - 1] = (byte)date.Minute;
                        }
                    }
                    break;

                case CtrObjType.SingleVal_mDHM:   //NON viene riempito anche il cmapo valore??????
                    {
                        int numberOfBytes = props.valLength;
                        DateTime date = XmlConvert.ToDateTime(value, "MMddHHmm");
                        bytes = new byte[numberOfBytes + 1];
                        bytes[0] = 0;
                        if (numberOfBytes > 3)
                        {
                            bytes[bytes.Length - 4] = (byte)date.Month;
                            bytes[bytes.Length - 3] = (byte)date.Day;
                            bytes[bytes.Length - 2] = (byte)date.Hour;
                            bytes[bytes.Length - 1] = (byte)date.Minute;
                        }
                    }
                    break;


                case CtrObjType.SingleVal_MDMD:
                    {
                        int numberOfBytes = 1 + props.valLength + 4;
                        bytes = new byte[numberOfBytes];
                        string[] valueParts = value.Split(';');
                        bytes[0] = 0; //.Qlf
                        bytes[1 + 0] = XmlConvert.ToByte(valueParts[0]);
                        bytes[1 + 1] = XmlConvert.ToByte(valueParts[1].Substring(0, 2));
                        bytes[1 + 2] = XmlConvert.ToByte(valueParts[1].Substring(2, 2));
                        bytes[1 + 3] = XmlConvert.ToByte(valueParts[2].Substring(0, 2));
                        bytes[1 + 4] = XmlConvert.ToByte(valueParts[2].Substring(2, 2));
                    }
                    break;

                //In realtà questa gestione va bene solo per l'oggetto inbound E.0.1
                case CtrObjType.Time_MdsWithoutQlf:
                    bytes = FormatInboundCommand(value);
                    break;

                case CtrObjType.ByteCoupleWithQlf:
                    {
                        string[] valueParts = value.Split(';');

                        bytes = new byte[1 + 2];
                        bytes[0] = 0;//qlf
                        bytes[1 + 0] = XmlConvert.ToByte(valueParts[0]);
                        bytes[1 + 1] = XmlConvert.ToByte(valueParts[1]);
                    }
                    break;

                case CtrObjType.Voluntary:
                    {
                        int sizeOfSlot = 4;
                        int maxNumOfSlots = 4;

                        string[] singleIDs = value.Split(';');
                        int numOfSlots = Math.Min(singleIDs.Length, maxNumOfSlots);
                        int numberOfBytes = 1 + maxNumOfSlots * sizeOfSlot;
                        bytes = new byte[numberOfBytes];
                        int ix = 0;
                        for (int slot = 0; slot < numOfSlots; ++slot)
                        {
                            string singleID = singleIDs[slot];
                            byte[] bytesOfArgumentId = CtrObjVal.ConvertObjectIdToBytes(CtrObjVal.ParseObjectId(singleID));

                            bytes[1 + ix] = 0x53;
                            bytes[2 + ix] = bytesOfArgumentId[0];
                            bytes[3 + ix] = bytesOfArgumentId[1];
                            bytes[4 + ix] = 1;

                            ix += sizeOfSlot;
                        }
                    }
                    break;

                case CtrObjType.SingleByte:
                    {
                        bytes = new byte[4];
                        bytes[1] = Convert.ToByte(value, CultureInfo.InvariantCulture);
                        bytes[2] = 0x0f;
                    }
                    break;

                case CtrObjType.Octet:
                    {
                        bytes = new byte[1 + props.valLength];
                        bytes[0] = 0;//qlf
                        for (int i = 0; i < value.Length; i += 2)
                        {
                            string xd = value.Substring(i, 2);
                            bytes[1 + i / 2] = byte.Parse(xd, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        }
                    }
                    break;

                case CtrObjType.PeriodoFatturazValue:
                    {
                        string[] valueParts = value.Split(';');

                        bytes = new byte[1 + 40];

                        int j = 0;
                        for (int i = 0; i < 3; i++)
                        {
                            bytes[j++] = Convert.ToByte(valueParts[i], CultureInfo.InvariantCulture);
                        }
                        bytes[j] = 0xF;
                    }
                    break;

                case CtrObjType.VisualizzaStampaMessaggioValue:
                    {
                        string[] valueParts = value.Split(';');

                        int numberOfBytes = props.valLength;
                        bytes = new byte[numberOfBytes + 1];

                        bytes[0] = 0;
                        bytes[1] = 0;

                        bytes[2] = 1;   //Display locale

                        bytes[3] = (byte)(DateTime.Now.Year - 2000); //Giorno validità
                        bytes[4] = (byte)DateTime.Now.Month;
                        bytes[5] = (byte)DateTime.Now.Day;

                        bytes[6] = 0;
                        bytes[7] = 1;       //1 giorno di validità


                        //int i = 0;
                        int j = 8;

                        //ushort val = Convert.ToUInt16(valueParts[i++], CultureInfo.InvariantCulture);
                        //bytes[j++] = (byte)((val >> 8) & 0xFF);
                        //bytes[j++] = (byte)(val & 0xFF);

                        //bytes[j++] = Convert.ToByte(valueParts[i++], CultureInfo.InvariantCulture);

                        //for (; i < 4; i++)
                        //{
                        //DateTime date = XmlConvert.ToDateTime(valueParts[i], "yyMMddHH");
                        //bytes[j++] = (byte)date.Year;
                        //bytes[j++] = (byte)date.Month;
                        //bytes[j++] = (byte)date.Day;
                        //bytes[j++] = (byte)date.Hour;
                        //}

                        Encoding.ASCII.GetBytes(valueParts[4], 0, Math.Min(valueParts[4].Length, numberOfBytes - j + 1), bytes, j);
                    }
                    break;

                case CtrObjType.DOValue:
                    {
                        string[] valueParts = value.Split(';');
                        bytes = new byte[1 + 19];

                        int index = 0;
                        bytes[index++] = 0;

                        for (int i = 0; i < 10; i++)
                        {
                            bytes[index++] = 0;
                        }

                        if (valueParts[0].Contains("true"))
                        {
                            //devo abilitare il contatore ossia mettere il byte
                            //.val(TIPO) a normalmente aperto (0) Conteggio (1)
                            //il byte va a 1
                            bytes[index++] = 1;

                            //canale = 1
                            bytes[index++] = 1;

                            //Gli ObjectId
                            string[] oidStrings = valueParts[1].Split('.');
                            string[] newOidStrings = new string[3];
                            string oidString = string.Empty;
                            byte[] oidByteArray;
                            for (int j = 0; j < 3; j++)
                            {
                                if (oidStrings[j].Length == 1)
                                {
                                    newOidStrings[j] = "0" + oidStrings[j];
                                }
                                else
                                {
                                    newOidStrings[j] = oidStrings[j];
                                }
                                oidString = oidString + newOidStrings[j];
                            }
                            oidByteArray = Enumerable.Range(0, oidString.Length).Where(x => 0 == x % 2).Select(x => Convert.ToByte(oidString.Substring(x, 2), 16)).ToArray();

                            byte shift = 16;
                            bytes[index++] = oidByteArray[0];
                            bytes[index++] = (byte)((oidByteArray[1] * shift) + oidByteArray[2]);

                            //2 bytes per la mask
                            bytes[index++] = 0;
                            bytes[index++] = 0;
                        }
                        else //if (valueParts[0].Contains("false"))
                        {
                            //devo disabilitare il contatore ossia mettere il byte
                            //.val(TIPO) a normalmente aperto (0), stato diagnostico (3)
                            //il byte va a 3
                            bytes[index++] = 3;

                            //canale = 1
                            bytes[index++] = 1;

                            //L'objectid va a 00
                            bytes[index++] = 0x00;
                            bytes[index++] = 0x00;

                            //2 bytes per la mask
                            bytes[index++] = 0xFF;
                            bytes[index++] = 0xFF;
                        }

                        //3 bytes per il prescaler (metto il prescaler a 1
                        bytes[index++] = 0;
                        bytes[index++] = 0;
                        bytes[index++] = 1;
                    }
                    break;

                case CtrObjType.IdSigillo_ore:
                    {
                        string[] valueParts = value.Split(';');
                        //non devo mettere il primo byte a 0 nelle execute
                        bytes = new byte[2];
                        for (int j = 0; j < valueParts.Length; j++)
                        {
                            bytes[j] = Convert.ToByte(valueParts[j], 16);
                        }
                    }
                    break;

                case CtrObjType.SingleHexVal:
                    {
                        //non devo mettere il primo byte a 0 nelle execute
                        bytes = new byte[1];
                        bytes[0] = Convert.ToByte(value, 16);
                    }
                    break;

                case CtrObjType.KEY_MANAGEMENT:
                    {
                        //NB: Questo va bene solo in versione V2 perche' in versione V8 la KEY_MANAGEMENT si modifica con una execute
                        //e non una write
                        //1) Qui sarebbe necessario un controllo sulla sunghezza della chiave che deve essere una stringa di 32 caratteri.
                        //2) Per il momento modifico solo la KeyC_0
                        bytes = new byte[17];
                        bytes[0] = 0;
                        //bytes[0] = (byte)(TimeZone.CurrentTimeZone.IsDaylightSavingTime(DateTime.Now) ? 0x20 : 0x00);
                        for (int i = 0; i < 16; i++)
                        {
                            bytes[i + 1] = (byte)int.Parse(value.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        }
                    }
                    break;

                case CtrObjType.Bin2x:  //value := 1 valore in formato decimale su 16 bit (da 0 a 65.535)
                    {
                        //non devo mettere il primo byte a 0 nelle execute
                        UInt16 valore = Convert.ToUInt16(value);
                        bytes = new byte[2];
                        bytes[0] = (byte)(valore >> 8);
                        bytes[1] = (byte)(valore & 0xFF);
                    }
                    break;

                case CtrObjType.Bin3Bin3:        //2 valori interi (anziché in virgola mobile per semplificare il codice)  (su 24 bit: 0 - 16.777.215)
                    {                            //ore autonomia residua per batteria principale e secondaria
                        string[] valueParts = value.Split(';');
                        UInt32 valore;
                        bytes = new byte[7];
                        bytes[0] = 0;   //.qlf
                        valore = Convert.ToUInt32(valueParts[0], CultureInfo.InvariantCulture);
                        bytes[1] = (byte)(valore >> 16);
                        bytes[2] = (byte)(valore >> 8);
                        bytes[3] = (byte)(valore);
                        valore = Convert.ToUInt32(valueParts[1], CultureInfo.InvariantCulture);
                        bytes[4] = (byte)(valore >> 16);
                        bytes[5] = (byte)(valore >> 8);
                        bytes[6] = (byte)(valore);
                    }
                    break;

                case CtrObjType.GprsDce:
                    {
                        string[] valueParts = value.Split(';');
                        bytes = FormatAPNCommand(valueParts);
                    }
                    break;

                case CtrObjType.PinDce:
                    {
                        bytes = FormatPinDce(value);
                    }
                    break;

            }
            return bytes;
        }

        #region formattazione pacchetto per comando APN

        protected virtual byte[] FormatAPNCommand(string[] values)
        {
            if ((values.Length <= 0) || (values.Length > 4))
                return new byte[0];

            Dictionary<int, byte[]> arguments = BuildArgumentsArray(values);
            return BuildApnPacketPayload(arguments);
        }

        protected virtual Dictionary<int, byte[]> BuildArgumentsArray(string[] values)
        {
            Dictionary<int, byte[]> arguments = new Dictionary<int, byte[]>();

            for (int i = 0; i < values.Length; i++)
            {
                if (!string.IsNullOrEmpty(values[i]))
                {
                    arguments[i] = Encoding.ASCII.GetBytes(values[i]);
                }
                else
                {
                    break;
                }
            }
            return arguments;
        }

        protected virtual byte[] BuildApnPacketPayload(Dictionary<int, byte[]> arguments)
        {
            int destIndex = 0;

            //Non dimenticare un byte per il qualificatore.
            byte[] bytes = new byte[apnLength];
            bytes[destIndex++] = 0; //qlf
            if (torrBytePresent)
            {
                bytes[destIndex++] = torrByteValue;
            }

            for (int i = 0; i < arguments.Count; i++)
            {
                if (arguments[i] != null)
                {
                    Array.Copy(arguments[i], 0, bytes, destIndex, arguments[i].Length);
                    destIndex += (arguments[i].Length + 1);
                }
                else
                {
                    break;
                }
            }

            return bytes;
        }

        #endregion formattazione pacchetto per comando APN


        #region formattazione pacchetti per comando modifica finestra inbound

        protected virtual byte[] FormatInboundCommand(string value)
        {
            CallingWindow[] cwArray = CommonCommandsDecoder.ExtractCallingWindowArray(value);
            return BuildInboundPacketData(cwArray);
        }

        protected virtual byte[] BuildInboundPacketData(CallingWindow[] cwArray)
        {
            byte[] bytes = null;
            //Nel CTR posso dare una sola finestra di chiamata, quindi dovrei scartare tutti i comandi che hanno più di una finestra.
            //In realtà accetto anche comandi che abbiano più di una finestra di chiamata (2 o 3), il significato di questi comandi 
            //non sarà quello di impostare più finestre, ma sarà quello di leggere l'intervallo tra le due finestre ed impostarlo come 
            //periodicità della finestra all'interno del mese.
            if ((cwArray == null) || (cwArray.Length == 0))
            {
                LoggerManager.Error("Wrong command format");
                return bytes;
            }

            if (cwArray.Length == 1)
            {
                bytes = BuildEveryDayInboundPacketData(cwArray[0]);
            }
            else
            {
                bytes = BuildPeriodicInboundPacketData(cwArray);
            }

            return bytes;
        }

        protected virtual byte[] BuildEveryDayInboundPacketData(CallingWindow cw)
        {
            //In questo caso anno, mese, giorno e giorno della settimana devono avere tutti la wildcard. 
            if ((cw.start_year != 0xFFFF) || (cw.start_month != 0xFF) || (cw.start_day != 0xFF) || (cw.start_weekDay != 0xFF))
            {
                LoggerManager.Error("Wrong command format: year, month, day and day of week must be wildcards");
                return null;
            }
            return BuildInboundPacketDataBytes(cw, 1);
        }

        protected virtual byte[] BuildPeriodicInboundPacketData(CallingWindow[] cwArray)
        {
            int i = 0;
            //Curiosità Ho fatto delle prove facendo i test sulle wildcard con due cicli (come adesso) o con un ciclo solo.
            //Ho visto che con due cicli è più veloce.

            //In questo caso anno e mese devono avere la wildcard. 
            //Prendo in considerazione solo le prime due finestre per calcolare la periodicità
            for (i = 0; i < 2; i++)
            {
                if ((cwArray[i].start_year != 0xFFFF) || (cwArray[i].start_month != 0xFF))
                {
                    LoggerManager.Error("Wrong command format: year and month must be wildcards");
                    return null;
                }
            }

            //Ma il giorno non deve avere una wildcard
            //Prendo in considerazione solo le prime due finestre per calcolare la periodicità
            for (i = 0; i < 2; i++)
            {
                if (cwArray[i].start_day == 0xFF)
                {
                    LoggerManager.Error("Wrong command format: day can't be a wildcard");
                    return null;
                }
            }

            //Prendo il modulo in modo da avere un valore positivo anche se le finestre non sono in ordine.
            int period = Math.Abs(cwArray[1].start_day - cwArray[0].start_day);

            //Per calcolare il period uso solo le prime due finestre.
            //I restanti dati li prendo dalla prima finestra

            //Attenzione!! l'invio del comando con period == 0 fa si che il meter chiami solo il primo del mese.
            //Potrebbe essere fatto a posta ma ne dubito, quindi se period è 0 metto period = 1 in modo che il misuratore
            //chiami tutti i giorni.
            if (period == 0)
                period = 1;
            return BuildInboundPacketDataBytes(cwArray[0], (byte)period);
        }

        protected virtual byte[] BuildInboundPacketDataBytes(CallingWindow cw, byte period)
        {
            byte[] bytes = new byte[1 + 5];
            bytes[0] = 0;//qlf

            //Faccio la richiesta ogni period
            bytes[1] = (byte)(40 + period);
            bytes[2] = 0x00; //Calcolo il ritardo dalla OFG 

            switch (cw.type)
            {
                //Disabilito la chiamata
                case 'D':
                case 'd':
                    //Per disabilitare la chiamata metto P_mese a 0
                    bytes[1] = 0x00;
                    bytes[3] = 0x00;
                    bytes[4] = 0x00;
                    bytes[5] = 0x00;
                    break;

                case 'R':
                case 'r':
                    bytes[3] = 0xFF;
                    bytes[4] = 0xFF;
                    bytes[5] = 0xFF;
                    break;

                case 'F':
                case 'f':
                    if (!CompleteImboundPacketWithInterval(cw, bytes))
                        return null;
                    break;

                default:
                    LoggerManager.Error("Wrong command format: only \'F\', \'R\' or \'D\' are admitted values");
                    return null;
            }
            return bytes;
        }

        protected virtual bool CompleteImboundPacketWithInterval(CallingWindow cw, byte[] bytes)
        {
            DateTime ofg = DateTime.Today.Add(BaseTime.OFG);
            LoggerManager.Debug($"ofg: {ofg}");

            DateTime timeStart = DateTime.Today.AddHours(cw.start_hour);
            timeStart = timeStart.AddMinutes(cw.start_minute);
            timeStart = timeStart.AddSeconds(cw.start_second);
            LoggerManager.Debug($"timeStart: {timeStart}");

            TimeSpan interval = timeStart.Subtract(ofg);
            if (interval.TotalMilliseconds < 0)
            {
                interval = interval.Add(new TimeSpan(24, 0, 0));
            }
            LoggerManager.Debug($"interval.TotalSeconds: {interval.TotalSeconds}");

            if ((interval.TotalSeconds >= 0) && (interval.TotalSeconds <= 86400))
            {
                ushort usInterval = (ushort)interval.TotalSeconds;
                bytes[3] = 0x00;
                bytes[4] = (byte)((usInterval >> 8) & 0xFF);
                bytes[5] = (byte)(usInterval & 0xFF);
                return true;
            }
            else
            {
                LoggerManager.Error("Wrong command format");
                return false;
            }
        }

        #endregion

        #region formattazione pacchetto modifica PIN DCE

        public abstract byte[] FormatPinDce(string value);

        protected abstract bool CheckPinValue(string value);

        #endregion formattazione pacchetto modifica PIN DCE



        #endregion formattazione valori e pacchetti

        protected virtual bool CheckEstraiTotalizzatoreTraceC(OutType destNameCode)
        {
            return DataHelper.GetPeriodFromOutType(destNameCode) == DataHelper.Period.Hour;
        }

    }
}
