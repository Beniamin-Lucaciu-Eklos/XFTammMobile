using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsDataManagerTnv : MeasureStorageDataManager
    {

        #region Type definitions ================================================================================================

        protected enum Tariff
        {
            F1 = 0,
            F2 = 1,
            F3 = 2
        }

        public class EventLog : IComparable
        {
            public DateTime DateTime { get; set; }
            public ushort IdEvent { get; set; }

            public int CompareTo(object obj)
            {
                EventLog tmp = obj as EventLog;
                //ASC
                return this.DateTime.CompareTo(tmp.DateTime);
            }
            public virtual bool FillInfoAggiuntive(MeterEvent me)
            {
                return true;
            }
        }

        public class DlmsLogSourceInfo
        {
            public LogSource EventType;
            public DlmsObjectId LogObjId, SelectorId;
            public DlmsLogSourceInfo(DlmsObjectId objId, LogSource logSrc)
            {
                this.LogObjId = objId;
                EventType = logSrc;
            }
            public DlmsLogSourceInfo(DlmsObjectId objId, DlmsObjectId selector, LogSource logSrc)
            {
                this.LogObjId = objId;
                this.SelectorId = selector;
                EventType = logSrc;
            }
        }

        public class LogSources : IEnumerable
        {
            protected List<DlmsLogSourceInfo> _logSource;
            public LogSources()
            {
                _logSource = new List<DlmsLogSourceInfo>();
            }

            public LogSources(IEnumerable<DlmsLogSourceInfo> init)
            {
                _logSource = new List<DlmsLogSourceInfo>(init);
            }

            public void Insert(DlmsObjectId objId, LogSource logSrc)
            {
                _logSource.Add(new DlmsLogSourceInfo(objId, logSrc));
            }

            public void Insert(DlmsObjectId objId, DlmsObjectId selector, LogSource logSrc)
            {
                _logSource.Add(new DlmsLogSourceInfo(objId, selector, logSrc));
            }

            public void Clear()
            {
                _logSource.Clear();
            }

            public LogSource GetSourceForLog(DlmsObjectId oId)
            {
                return _logSource.First(t => t.LogObjId == oId).EventType;  //Solleva eccezione in caso di ObjectId non usato
            }

            public DlmsLogSourceInfo GetInfoForLog(LogSource src)
            {
                return _logSource.First(t => t.EventType == src);
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return _logSource.GetEnumerator();
            }

            public int Count
            {
                get
                {
                    return _logSource.Count;
                }
            }
        }

        #endregion Type definitions ================================================================================================

        #region Local variables and Constructor =================================================================================

        public LogSources ActualLogSources;
        public DlmsDBasess ActualDBases = new DlmsDBasess();
        public string[] ReadFirmwareVersions;
        protected ValidityCheck validity_for_missing_values;

        public List<DlmsPostProcessUnitTnv> ElementsForPostProcess; //Per ora è una variabile solo del DLMS ma potrebbe essere estesa anche ad altri protocolli
        public List<DlmsPostProcessUnitTnv> EventsForPostProcess;   //Per ora è una variabile solo del DLMS ma potrebbe essere estesa anche ad altri protocolli

        protected Scalers UnityConverter;

        //protected ClockValue GetDeviceClockValue(DateTime timestamp)
        //{
        //    ClockValue cv = new ClockValue();
        //    cv.When = timestamp;
        //    cv.Gmt = BaseTime.TMZ;
        //    cv.IsLegal = BaseTime.IsRemoteDst(timestamp);
        //    return cv;
        //}

        public DlmsDataManagerTnv()
        {
            BaseTime = new TimeZoneHelper();
            CommonInitializer();
        }

        //Costruttore che consente di creare direttamente un TimeZoneHelper con i parametri desiderati
        public DlmsDataManagerTnv(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            //Questa parte di creazione del Basetime si potrebbe spostare addirittura nel BaseDataManager
            if ((ofgc < 0) || (ofgc > 23))
            {
                LoggerManager.Error($"OFG {ofgc} is out of range");
                throw new ArgumentOutOfRangeException(string.Format($"OFG {ofgc} is out of range"));
            }
            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);
            CommonInitializer();
        }

        private void CommonInitializer()
        {
            ActualLogSources = new LogSources();
            ElementsForPostProcess = new List<DlmsPostProcessUnitTnv>();
            EventsForPostProcess = new List<DlmsPostProcessUnitTnv>();
            ReadFirmwareVersions = new string[] { "--", "--" };
            validity_for_missing_values = ValidityCheck.Null;
        }

        #endregion Local variables and Constructor =================================================================================

        #region PostProcessing ==================================================================================================

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            ProcessElements(sr);
            ProcessDiag(sr);    //Cosa fa? È tutto vuoto!?!
            ProcessEventi(sr);
        }

        protected virtual void ProcessElements(IStrategyResult sr)
        {
            try
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Starting postprocessing phase for {ElementsForPostProcess.Count} elements");
                foreach (DlmsPostProcessUnitTnv item in ElementsForPostProcess)
                {
                    DlmsProfileElement elemento = ActualDBases.GetProfileInfo(item.Request.ObjectId);
                    if (elemento != null)
                    {
                        DBStandardExtraction(sr.IDTLT, elemento, item);    //Struttura dati standard
                    }
                    else
                    {
                        DBCustomExtraction(sr.IDTLT, item);            //Struttura dati specifica: occorre derivare il metodo per la sua estrazione
                    }
                }
                //Creazione dei consumi a partire dai totalizzatori 
                CreateDemandsFromTotalizer(sr);
                ReadingsCleanUp(sr.IDTLT);
                ReadingsAggregation(sr);
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Exception while postprocessing some elements: {e}");
            }
        }
        protected virtual void CreateDemandsFromTotalizer(IStrategyResult sr)
        {
            //Nulla
        }


        /// <summary>
        /// Estrazione delle misure dalle risposte dei ProfileGeneric standard
        /// </summary>
        /// <param name="sIDTLT">Stringa per log</param>
        /// <param name="elemento">ProfileGeneric da processare</param>
        /// <param name="ppu">Struttura contenente le informazioni di Request e Response</param>
        protected void DBStandardExtraction(string sIDTLT, DlmsProfileElement elemento, DlmsPostProcessUnitTnv ppu)
        {
            DlmsReceivedData dlmsReceivedData = ppu.dlmsReceivedData;
            FilterPostProcessUnit(ref elemento, dlmsReceivedData);
            ppu = new DlmsPostProcessUnitTnv(ppu.Request, dlmsReceivedData);

            List<MeasureDescriptor> lTmp = AutoEstrazione(elemento, ppu.dlmsReceivedData);
            if (lTmp != null)
            {
                LoggerManager.Info($"ID {sIDTLT} - {lTmp.Count} measures retrieved");
                AcquireMeasures(lTmp);
            }
            else
            {
                LoggerManager.Warn($"ID {sIDTLT} - Failed data extraction");
            }
            //Un po' di informazioni sul log: piuttosto prolisso se in DEBUG ma più essenziale in INFO
            lTmp = ReadingsMissingValues(elemento, ppu.Request.lParamList, lTmp);
            if (lTmp.Count > 0)
            {
                LoggerManager.Info($"ID {sIDTLT} - {lTmp.Count} measures introduced with NULL validity");
                if (LoggerManager.GetInstance().GetLogger(LoggerType.TextFile).MinLoggerLevel <= LoggerLevel.Debug)
                {
                    foreach (IGrouping<DateTime, MeasureDescriptor> MeaseureCollection in lTmp.GroupBy(t => t.Timestamp_R))
                    {
                        string str = string.Join(",", MeaseureCollection.Select(t => t.Grandezza).ToList().ConvertAll<string>(g => g.ToString()).ToArray());
                        LoggerManager.Debug($"ID {sIDTLT} - {MeaseureCollection.Key} NULL measure for '{str}'");
                    }
                }
                AcquireMeasures(lTmp);
            }
            else
            {
                LoggerManager.Debug($"ID {sIDTLT} - No NULL measure introduced");
            }
        }


        protected virtual List<MeasureDescriptor> ClearNotRequestedMeasures(List<MeasureDescriptor> lTmp, DlmsPostProcessUnitTnv ppu)
        {
            return lTmp;
        }


        /// <summary>
        /// Metodo per poter manipolare l'xml response del PostProcessUnit prima che vengano eseguite le operazioni del DBStandardExtraction
        /// </summary>
        /// <param name="elemento">profileElement presente associato nel dataManager tramite postProcessUnit.Request.ObjectId</param>
        /// <param name="docXmlResponse">xml response proveniente da postProcessUnit.docXmlResponse</param>
        protected virtual void FilterPostProcessUnit(ref DlmsProfileElement elemento, DlmsReceivedData dlmsReceivedData)
        { }

        /// <summary>
        /// Estrazione di misure provenienti da richieste specifiche per ogni implementazione.
        /// Viene invocata quando sono rilevate PostProcessUnits non riferibili ai DBases
        /// </summary>
        /// <param name="sIDTLT">Stringa per log</param>
        /// <param name="item">Struttura da elaborare</param>
        protected virtual void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnitTnv item)
        {
            LoggerManager.Warn($"ID {sIDTLT} - Specific PostProcessUnit not supported, yet");
        }

        #region Autoestrazione records da db ==================================================================================

        /// <summary>
        /// Verifica misure non ricevute. È essenziale per riconoscere, ad esempio, le Letture mancanti, oppure se mancano tutte le misure di un giorno per una curva.
        /// </summary>
        /// <param name="element">Profilo</param>
        /// <param name="lp">Parametri usati per la richiesta dati (estremi intervallo di tempo riferiti al METER!)</param>
        /// <param name="readings">Lista delle misure ricevute</param>
        /// <returns>Lista delle misure mancanti</returns>
        protected List<MeasureDescriptor> ReadingsMissingValues(DlmsProfileElement element, List<DlmsDataParameter> lp, List<MeasureDescriptor> readings)
        {
            List<MeasureDescriptor> lResult = new List<MeasureDescriptor>();
            //Verifica presenza limiti temporali della richiesta
            if (lp == null || lp.Count < 2)
                return lResult;
            //I parametri di limitazione dell'accesso sono in orario del Device mentre le misure estratte sono in orario Remoto, occorre riallineare

            //DateTime dtBeginRequest_D = DateTime.Parse(lp[0].value);
            //DateTime dtEndRequest_D = DateTime.Parse(lp[1].value);
            //for (DateTime ics_D = dtBeginRequest_D; ics_D <= dtEndRequest_D; ics_D = DateTimePeriodicIncrement(ics_D, element.periodo))
            //{
            //    //Per natura dei record dei Profile Generic o i dati sono tutti presenti o tutti assenti
            //    //Quindi ricerco il primo elemento nella data richiesta il cui ObisType sia presente tra i campi del record
            //    //if (readings.FirstOrDefault(t=>TimeValid(ics_D, t.Timestamp_R) && Array.Exists(element.CapturedEntity, a=>a.PhysicalQuantity == t.PhysicalQuantity)) == null)
            //    if (MeasureIsMissing(ics_D, element, readings))
            //    {
            //        //Se non sono prsenti li inserisco tutti con validità NULL
            //        //ClockValue cv = GetDeviceClockValue(ics);
            //        DateTime ics_R = BaseTime.ConvertDeviceToRemoteTime(ics_D);
            //        foreach (CapturedEntityDescriptor oec in element.CapturedEntity.Where(t => t.GrandezzaTM != OutType.None))  //Occorre GrandezzeTM per evitare di dichiare mancanti anche orario e stato
            //        {
            //            lResult.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, PhysicalQuantity = oec.PhysicalQuantity, Timestamp_R = ics_R });
            //        }
            //    }
            //}

            CreateMissingDaysFromRequest(element, lp, out DateTime dtBeginRequest_R, out DateTime dtEndRequest_R);
            DateTime DTNow = DateTime.Now;
            for (DateTime ics_R = dtBeginRequest_R; ics_R <= dtEndRequest_R; ics_R = DateTimePeriodicIncrement(ics_R, element.Periodo))
            {
                //Per natura dei record dei Profile Generic o i dati sono tutti presenti o tutti assenti
                //Quindi ricerco il primo elemento nella data richiesta il cui ObisType sia presente tra i campi del record
                if (MeasureIsMissing(ics_R, element, readings))
                {
                    //Se non sono presenti li inserisco con validità dipendente dal particolare dispositivo
                    foreach (CapturedEntityDescriptor oec in element.CapturedEntity.Where(t => t.GrandezzaTM != OutType.None))  //Occorre GrandezzeTM per evitare di dichiare mancanti anche orario e stato
                    {
                        lResult.Add(InsertMeasure(oec.Grandezza, oec.GrandezzaTM, ics_R, DTNow));
                    }
                }
            }
            return lResult;
        }

        protected virtual void CreateMissingDaysFromRequest(DlmsProfileElement element, List<DlmsDataParameter> lp, out DateTime dtBeginRequest_R, out DateTime dtEndRequest_R)
        {
            dtBeginRequest_R = BaseTime.ConvertDeviceToRemoteTime(DateTime.Parse(lp[0].value));
            dtEndRequest_R = BaseTime.ConvertDeviceToRemoteTime(DateTime.Parse(lp[1].value));
        }

        protected virtual MeasureDescriptor InsertMeasure(OutType Grandezza, OutType GrandezzaTM, DateTime Timestamp, DateTime DTNow)
        {
            return new MeasureDescriptor() { Check = validity_for_missing_values, Grandezza = Grandezza, Timestamp_R = Timestamp };
        }

        protected virtual bool MeasureIsMissing(DateTime ics_D, DlmsProfileElement element, List<MeasureDescriptor> readings)
        {
            return (readings == null) ?
                true :
                (readings.FirstOrDefault(t => DelayIsAcceptable(t.Timestamp_R - ics_D) && Array.Exists(element.CapturedEntity, a => a.Grandezza == t.Grandezza)) == null);
        }

        private DateTime DateTimePeriodicIncrement(DateTime current, DataHelper.Period p)
        {
            switch (p)
            {
                case DataHelper.Period.QuarterHour:
                    return current.AddMinutes(15);
                case DataHelper.Period.Hour:
                    return current.AddHours(1);
                case DataHelper.Period.Day:
                    return current.AddDays(1);
                case DataHelper.Period.Billing:
                    return current.AddMonths(1);
                default:
                    throw new ArgumentException("Impossible to be here");
            }
        }

        protected List<MeasureDescriptor> AutoEstrazione(DlmsProfileElement elemento, DlmsReceivedData dlmsReceivedData)
        {
            //Le seguenti tre righe dovrebbero essere superflue ma meglio essere sicuri
            if (dlmsReceivedData == null || dlmsReceivedData.ArrayElements <= 0)
                return null;           //Meglio tornare null per indicare che qualcosa è andato storto e non è possibile sapere se i dati fossero comunque presenti

            List<MeasureDescriptor> ResultList = new List<MeasureDescriptor>();

            DlmsValueAndType[] fields = dlmsReceivedData.dlmsValueAndType.value as DlmsValueAndType[];
            foreach (DlmsValueAndType field in fields)
            {
                DlmsValueAndType[] structFields = field.value as DlmsValueAndType[];
                DateTime dtTimeStamp_R = ExtractRecordTimestamp(elemento.CapturedEntity, structFields);
                dtTimeStamp_R = FixTimeStamp(elemento, dtTimeStamp_R);
                ValidityCheck vStato = ExtractRecordStatus(elemento, structFields);
                ResultList.AddRange(AutoEstrazioneValori(elemento.CapturedEntity, structFields, dtTimeStamp_R, vStato));
            }
            return ClearResult(ResultList, elemento);
        }


        protected virtual DateTime FixTimeStamp(DlmsProfileElement elemento, DateTime dttimeStamp)
        {
            return dttimeStamp;
        }


        protected virtual List<MeasureDescriptor> ClearResult(List<MeasureDescriptor> lResult, DlmsProfileElement elemento)
        {
            return lResult;
        }

        protected virtual List<MeasureDescriptor> AutoEstrazioneValori(CapturedEntityDescriptor[] elemento, DlmsValueAndType[] fields, DateTime dtTimeStamp_R, ValidityCheck vStato)
        {
            List<MeasureDescriptor> lResult = new List<MeasureDescriptor>();
            for (int i = 0; i < elemento.Length; ++i)
            {
                if (elemento[i].Grandezza == OutType.None)
                    continue;

                List<MeasureDescriptor> lrTemp;
                lrTemp = (i >= fields.Length)  //Potrebbero essere disponibili meno valori di quelli attesi: in tal caso i mancanti assumono validità NULL
                    ? lrTemp = new List<MeasureDescriptor>() { new MeasureDescriptor() { Timestamp_R = dtTimeStamp_R, Grandezza = elemento[i].Grandezza, Valore = 0, Check = ValidityCheck.Null, Fascia = elemento[i].Fascia } }
                    : BuildMeasureDescriptor(elemento[i], fields[i], dtTimeStamp_R, vStato);

                if (lrTemp != null)
                    lResult.AddRange(lrTemp);
            }
            return lResult;
        }


        //TODO (Simone): Verificare se spostabile in DlmsProfileElement
        protected List<MeasureDescriptor> BuildMeasureDescriptor(CapturedEntityDescriptor elemento, DlmsValueAndType Node, DateTime timeStamp, ValidityCheck vStato)
        {
            try
            {
                if (elemento.DataType == DlmsDataType.Structure)
                {
                    DlmsValueAndType[] ContainedNodes = Node.GetAllChildren();
                    return AutoEstrazioneValori(elemento.StructureDlmsProfileElement.CapturedEntity, ContainedNodes, timeStamp, vStato);
                }
                else
                {
                    //Se il tipo di dato non è una struttura, allora è un valore semplice
                    MeasureDescriptor md = BuildSimpleMeasureDescriptor(elemento, Node, timeStamp, vStato);
                    if (md is null)
                        return new List<MeasureDescriptor>(0);
                    return new List<MeasureDescriptor>() { md };
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"Exception extracting {elemento.Grandezza}: {ex.Message}");
                return new List<MeasureDescriptor>() { new MeasureDescriptor() { Timestamp_R = timeStamp, Grandezza = elemento.Grandezza, Valore = 0, Check = ValidityCheck.Null } }; //TODO (Simone) Meglio invalido?
            }
        }


        protected MeasureDescriptor BuildSimpleMeasureDescriptor(CapturedEntityDescriptor elemento, DlmsValueAndType valueAndType, DateTime timeStamp, ValidityCheck vStato)
        {
            switch (elemento.Grandezza)
            {
                //Grandezze che non riportano valori
                case OutType.Clock:
                case OutType.StatoDispositivo:
                case OutType.None:
                    return null;
                //Grandezze che rappresentano un tempo --------------------------------------------------------------------
                case OutType.ETimeStampMaxP_m:
                case OutType.ETimeStampMaxP_F1_m:
                case OutType.ETimeStampMaxP_F2_m:
                case OutType.ETimeStampMaxP_F3_m:
                case OutType.ETimeStampMaxP_F4_m:
                case OutType.ETimeStampMaxPexp_F1_m:
                case OutType.ETimeStampMaxPexp_F2_m:
                case OutType.ETimeStampMaxPexp_F3_m:
                case OutType.ETimeStampMaxPexp_F4_m:
                case OutType.Qmax_time:
                    return ExtractTime(elemento, valueAndType, timeStamp, vStato);
                //Grandezze con valore numerico ---------------------------------------------------------------------------
                default:
                    return ExtractValue(elemento, valueAndType, timeStamp, vStato);
            }
        }

        #region Spostare questi metodi all'interno della classe 'CapturedEntityDescriptor'
        //Consentirebbe di rendere privato il metodo di ScaleAndConvert e forse non ci sarebbe necessità di estrarre il ValueAndType

        private static MeasureDescriptor ExtractTime(CapturedEntityDescriptor elemento, DlmsValueAndType valueAndType, DateTime timeStamp, ValidityCheck vStato)
        {
            MeasureDescriptor result = new MeasureDescriptor() { Timestamp_R = timeStamp, Grandezza = elemento.Grandezza, Valore = 0, Check = vStato, Fascia = elemento.Fascia };
            DateTime dt;

            if (valueAndType.dlmsDataType == DlmsDataType.DoubleLongUnsigned)
            {
                uint UtcTimestamp = (uint)valueAndType.value;

                //if (uint.TryParse((byte[])valueAndType.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint UtcTimestamp))
                dt = EpochLibrary.Unix.ToDateTime(UtcTimestamp);
                //else
                //    dt = DateTime.MaxValue;
            }
            else
                dt = CosemOctetStringToDateTime((byte[])valueAndType.value);

            if (dt != DateTime.MaxValue)
            {
                result.Valore = elemento.ScaleAndConvert(dt.Ticks);
            }
            else
            {
                result.Valore = 0;
                result.Check = ValidityCheck.Invalid;
            }

            return result;
        }

        private static MeasureDescriptor ExtractValue(CapturedEntityDescriptor elemento, DlmsValueAndType valueAndType, DateTime timeStamp, ValidityCheck vStato)
        {
            MeasureDescriptor result = new MeasureDescriptor() { Timestamp_R = timeStamp, Grandezza = elemento.Grandezza, Valore = 0, Check = vStato, Fascia = elemento.Fascia };

            //Estrazione valore numerico perdo di precisione per valori con più di 52bit significativi
            if (CosemNumericValueToDouble(valueAndType, out double dTemp))
            {
                if (double.IsNaN(dTemp))        //Condizione inserita il 13/01/14 per intercettare i NaN (in precedenza erano presi in considerazione solo nelle readings)
                {
                    result.Valore = 0;
                    result.Check = ValidityCheck.Invalid;
                }
                else
                {
                    result.Valore = elemento.ScaleAndConvert(dTemp);
                }
            }
            else
            {
                result.Valore = 0;
                result.Check = ValidityCheck.Invalid;
            }

            return result;
        }

        #endregion

        protected ValidityCheck ExtractRecordStatus(DlmsProfileElement elemento, DlmsValueAndType[] fields)
        {
            int xx = Array.FindIndex(elemento.CapturedEntity, e => e.Grandezza == OutType.StatoDispositivo);
            if (xx >= 0)
            {
                byte[] byData;
                try
                {
                    object oResult = fields[xx].value;
                    switch (fields[xx].dlmsDataType)
                    {
                        case DlmsDataType.BitString:
                            return CheckRecordValidity(elemento.Obis, (BitArray)oResult);       //In Itron ed Elster EK280 è BITSTRING

                        case DlmsDataType.DoubleLongUnsigned:
                            UInt32 u32Tmp = (uint)oResult;
                            byData = BitConverter.GetBytes(u32Tmp);                             //In Landis è DBL-LNG-UNS
                            break;
                        case DlmsDataType.Long64Unsigned:
                            UInt64 u64Tmp = (ushort)oResult;
                            byData = BitConverter.GetBytes(u64Tmp);                             //In Elster ThemisPlus
                            break;
                        case DlmsDataType.Unsigned:
                            byte u8Tmp = (byte)oResult;
                            byData = new byte[] { u8Tmp }; // BitConverter.GetBytes(u8Tmp);    //In Elster ThemisPlus
                            break;
                        case DlmsDataType.LongUnsigned:
                            UInt16 u16Tmp = (ushort)oResult;
                            byData = BitConverter.GetBytes(u16Tmp);                             //In UNI/TS
                            break;
                        default:
                            return ValidityCheck.Ok;
                    }
                    return CheckRecordValidity(elemento.Obis, byData);
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"Exception checking validity: {ex}", ex.Message);
                }
            }
            return ValidityCheck.Ok;
        }

        protected virtual ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            //Vale la pena loggare che per questo test di validità non è stato fornito alcun metodo di verifica? Purtroppo non è presente il PDR identificativo
            //NO! In UZB il log è a Information quindi questa riga a livello Warning esce ad ogni valore di curva letto, troppo
            //LoggerManager.Warn("E' stato eseguito un test di validità senza alcun metodo di verifica");
            return ValidityCheck.Ok;
        }

        protected virtual ValidityCheck CheckRecordValidity(DlmsObjectId obisId, BitArray status)
        {
            return ValidityCheck.Ok;
        }

        protected DateTime ExtractRecordTimestamp(CapturedEntityDescriptor[] capturedEntity, DlmsValueAndType[] fields)
        {
            int x = Array.FindIndex(capturedEntity, e => e.Grandezza == OutType.Clock);
            if (x < 0)
            {
                throw new FormatException("Dbase senza TimeStamp!!!");
            }
            DateTime dt_R, dt_D;

            switch (fields[x].dlmsDataType)
            {
                case DlmsDataType.OctetString:
                    dt_D = CosemOctetStringToClockValueDate((byte[])fields[x].value);
                    dt_R = BaseTime.ConvertDeviceToRemoteTime(dt_D);
                    break;

                case DlmsDataType.DateTime:
                    dt_D = (DateTime)fields[x].value;
                    //LoggerManager.Error("Pre: {0}", dt_R);                    
                    dt_R = BaseTime.ConvertDeviceToRemoteTime(dt_D);
                    //LoggerManager.Error("Pos: {0}", dt_R);
                    break;
                case DlmsDataType.DoubleLongUnsigned:
                    dt_D = EpochLibrary.Unix.ToDateTime((uint)fields[x].value);
                    dt_R = BaseTime.ConvertUTCToRemoteTime(dt_D);
                    break;
                default:
                    throw new InvalidOperationException($"Unknown type {fields[x].dlmsDataType} for date time");
            }
            if (dt_R == DateTime.MinValue)
                dt_R = TimeConversionError(dt_D);

            dt_R = new DateTime((long)capturedEntity[x].ScaleAndConvert(dt_R.Ticks));
            return dt_R;
        }

        protected virtual DateTime TimeConversionError(DateTime dt_D)
        {
            LoggerManager.Debug("Time conversion exception not handled", dt_D);
            return DateTime.MinValue;
        }

        #endregion

        //------------------- Diagnostica -----------------------------------------------------------------------------

        protected virtual void ProcessDiag(IStrategyResult sr)
        {
            if (sr.InternalInfo.DiagnosticaRidottaBia != null)
            {
                string biaString = BitArrayHelper.BitArrayToString(sr.InternalInfo.DiagnosticaRidottaBia);
                LoggerManager.Debug($"ID {sr.IDTLT} - sr.MeterInfo.DiagnosticaRidotta: {biaString}");
            }
        }

        //------------------- Eventi ----------------------------------------------------------------------------------

        protected virtual void ProcessEventi(IStrategyResult sr)
        {
            foreach (DlmsPostProcessUnitTnv item in EventsForPostProcess)
            {
                DateTime dtSelectiveaccessStart = DateTime.Parse(item.Request.lParamList[0].value); //Recupero la data di inizio richiesta per usarla come filtro nel caso la risposta sia la lista completa (bug di ItronCIG)
                LogSource logSrc = ActualLogSources.GetSourceForLog(item.Request.ObjectId);
                List<MeterEvent> lme = ExtractSimpleEventLogs(item.dlmsReceivedData, dtSelectiveaccessStart, logSrc, sr.IDTLT);
                sr.Events.AddRange(lme);
            }
            int n = sr.Events.Count;
            LoggerManager.Debug($"ID {sr.IDTLT} - {n} events read");
            if (n > 0)
            {
                //Recupero degli orari degli ultimi eventi letti
                DateTime[] maxEventTimestamp = new DateTime[Enum.GetNames(typeof(LogSource)).Length];

                string sLog = string.Empty;
                foreach (var source in sr.Events.GroupBy(evento => evento.SourceQueue))
                {
                    maxEventTimestamp[source.Key] = source.Any() ? source.Max(ev => ev.DataEvento) : DateTime.MinValue;
                    sLog += $"[{source.Key}]:{maxEventTimestamp[source.Key]} ";
                }
                LoggerManager.Debug($"ID {sr.IDTLT} - Most recent event load: {sLog}");
            }
        }


        protected void CheckValidMeterInfo(MeterInfo mi)
        {
            //Se la versione firmware non è completa in tutte le sue parti meglio cancellarla
            if (mi != null && mi.VF != null && mi.VF.Contains("--"))
                mi.VF = null;
        }

        #endregion

        #region DataNotification

        /// <summary>
        /// Recupera il corretto byte[] dalla DataNotification in quanto UNITS-12 ha una struttura che può contenere fino a 2 CF (estraiamo solo la prima).
        /// </summary>
        /// <param name="oReceived">Nel caso di struttura UNITS-12 è un object[], negli altri casi è un byte[]</param>
        /// <returns></returns>
        public object DataNotificationResolver(object oReceived)
        {
            //(TODO) Potrebbe ritornare un IEnumerable<object> ?
            if (oReceived is DlmsValueAndType[])
            {
                DlmsValueAndType[] vPush = oReceived as DlmsValueAndType[];
                int Quantity = vPush.Length;
                if (Quantity > 0)
                {
                    if (Quantity > 1)
                        LoggerManager.Warn($"Structure contains {Quantity} elements, only the first is decoded");
                    if (vPush[0].dlmsDataType == DlmsDataType.OctetString)
                    {
                        return (byte[])vPush[0].value;
                    }
                }
            }
            return oReceived; // Se non è un object[] lo restituisco esattamente come è arrivato
        }

        #endregion

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            return false;
        }

        #region EventLog ======================================================================================================

        public List<MeterEvent> EventLogsImmediateExtract(DlmsObjectId id, DlmsReceivedData dlmsReceivedData, string sLog)
        {
            LogSource logSrc = ActualLogSources.GetSourceForLog(id);
            return ExtractSimpleEventLogs(dlmsReceivedData, DateTime.MinValue, logSrc, sLog);
        }

        protected List<MeterEvent> ExtractSimpleEventLogs(DlmsReceivedData dlmsReceivedData, DateTime dtStartTime, LogSource logSrc, string sLog)
        {
            List<MeterEvent> extractedEvents = new List<MeterEvent>();
            List<EventLog> eventLogs = new List<EventLog>();

            if (!ExtractEventLogsFromDlmsReceivedData(dlmsReceivedData, eventLogs))
            {
                LoggerManager.Warn($"ID {sLog} - impossible to retrive events from source {logSrc}");
                return extractedEvents;
            }
            LoggerManager.Debug($"ID {sLog} - received {eventLogs.Count} events from source {logSrc}");
            if (eventLogs.Count == 0)
                return extractedEvents;
            int cnt = 0;
            DateTime dtPresente = BaseTime.ConvertLocalToRemoteTime(DateTime.Now.AddMinutes(10));   //Aggiunti alcuni minuti per consentire una tolleranza di asincronia del clock
                                                                                                    //Filtraggio eventi precedenti e ricerca ultimo evento recuperato
            foreach (EventLog el in eventLogs)
            {
                //filtraggio eventi del futuro ... ?!? Possibile? Ebbene sì, almeno con l'Itron in prova :-)
                if (el.DateTime > dtPresente)
                    LoggerManager.Warn($"ID {sLog} - received a future event! Event ID {el.IdEvent} dated {el.DateTime}");

                //Si perde un evento se l'istante in cui si verifica è lo stesso del campo DTI (trascurabile)
                else if (el.DateTime > dtStartTime && FillStrategyResultWithEvent(el, extractedEvents, logSrc))
                {
                    cnt++;
                    ////recupero data ultimo evento
                    //if (dtLastLoaded < el.DateTime)
                    //    dtLastLoaded = el.DateTime;
                }
            }
            return extractedEvents;
        }

        protected virtual bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            throw new NotImplementedException("Calling of a base method");
            //Meglio ridefinire la strategia astratta?
        }

        protected MeterEvent FillEventShared(DeviceEventInfoV1 item, EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            return new MeterEvent
            {
                DataEvento = eventLog.DateTime,
                ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(eventLog.DateTime),
                InizioFine = SharedMappedHelper.TimingToStartEnd(item.Timing),
                HexEvento = item.RawCode,
                GlobalID = (int)item.Value,
                SourceQueue = (int)logSrc,
                Descrizione = string.IsNullOrEmpty(item.RawDescription) ? eventLog.IdEvent.ToString("X") : item.RawDescription
            };
        }

        private bool ExtractEventLogsFromDlmsReceivedData(DlmsReceivedData dlmsReceivedData, List<EventLog> eventLogs)
        {
            if (dlmsReceivedData.dlmsValueAndType.dlmsDataType != DlmsDataType.Array)
                return false;

            FixTimeStamp((DlmsValueAndType[])dlmsReceivedData.dlmsValueAndType.value);

            foreach (DlmsValueAndType dlmsValueAndType in (DlmsValueAndType[])dlmsReceivedData.dlmsValueAndType.value)
            {
                if (dlmsValueAndType.dlmsDataType == DlmsDataType.Structure)
                {
                    ExtractEventLogsFromStruct(dlmsValueAndType, eventLogs);
                }
            }

            //Sort Eventlog list
            eventLogs.Sort();
            return true;
        }

        /// <summary>
        /// Trasforma il formato dei Timestamp nel caso in cui non sia standard. Il base non fa nulla.  
        /// </summary>
        /// <param name="Structures"></param>
        /// <returns></returns>
        public virtual void FixTimeStamp(DlmsValueAndType[] Structures)
        {
            //nel base non fa nulla
        }

        protected virtual void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            //UnixTime        DoubleLongUnsigned
            //EventCounter    LongUnsigned  55
            //IdEvent         Unsigned 20 Forse è l'eventID?
            //Diag            LongUnsigned 18432 
            //Totalizer       DoubleLongUnsigned 220
            //PanasonicEventLog currEventLog = new PanasonicEventLog();
            //currEventLog.DateTime = CalendarHelper.unixTimeToDateTime((uint)((DlmsValueAndType[])dlmsValueAndType.value)[0].value); //c'è bisogno di convertire in orario Remoto?
            //currEventLog.EventCounter = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[1].value); 
            //currEventLog.IdEvent = (byte)(((DlmsValueAndType[])dlmsValueAndType.value)[2].value);
            //currEventLog.Diag = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[3].value);
            //currEventLog.Totalizer = (uint)(((DlmsValueAndType[])dlmsValueAndType.value)[4].value);

            EventLog currEventLog = new EventLog();
            currEventLog.DateTime = CosemOctetStringToClockValueDate(((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value)); //c'è bisogno di convertire in orario Remoto?
            //currEventLog.Counter = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[1].value);
            currEventLog.IdEvent = (byte)(((DlmsValueAndType[])dlmsValueAndType.value)[2].value);
            //currEventLog.Diagnostic = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[3].value);
            //currEventLog.TotVb = (uint)(((DlmsValueAndType[])dlmsValueAndType.value)[4].value);
            //currEventLog.User = "Pana";

            eventLogs.Add(currEventLog);
        }

        public List<MeterEvent> CreateDummyEvents(uint start, uint stop, int SourceQueue, DateTime DataEvento)
        {
            List<MeterEvent> tmp = new List<MeterEvent>();
            for (uint i = start; i <= stop; i++)
            {
                MeterEvent dummy = new MeterEvent();
                dummy.ProgressivoEvento = i;
                dummy.Descrizione = "WARNING: event not available in the device any more";
                dummy.DataEvento = DataEvento;
                dummy.HexEvento = "FF";
                dummy.GlobalID = EgId.EventoNonPiùDisponibile;
                dummy.InizioFine = EventStartEnd.NonDefinito;
                dummy.SourceQueue = SourceQueue;
                tmp.Add(dummy);
            }
            return tmp;
        }

        #endregion

        #region Options

        protected virtual bool IsPgvSupported { get { return false; } }

        #endregion

        #region Metodi di Store: da un 'object' al popolamento della 'IStrategyResult'

        //Molto simile alla EstraiDati si differenzia perchè la Estrai opera su una stringa mentre questa su di un Object che qualcuno ha già estratto
        //In questo modo ho diviso il processo di Estrazione dalla trama dal processo di memorizzazione nella strategy result
        public virtual bool StoreObject(IStrategyResult sr, DlmsObjectId oID, DlmsAttributeId attrIDforLog, object oResult)
        {
            if (oResult == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - No object to extract for {oID}/{attrIDforLog}");
                return false;
            }
            try
            {
                //In caso di necessità switchare ulteriormente per attributo
                switch (oID)
                {
                    case DlmsObjectId.ListeningWindow1:
                        return Store_ListeningWindow1(sr, oResult);
                    case DlmsObjectId.ConventionalGasDayStart:
                        return Store_ConventionalGasDayStart(sr, oResult);
                    case DlmsObjectId.Firmware_version:
                    case DlmsObjectId.Firmware_version_Fio_Aquo_NBioT:
                        return Store_Firmware_version(sr, oResult, FirmwareCategory.metrological);
                    case DlmsObjectId.FirmwareVersionNonMetrological:
                    case DlmsObjectId.VF_ACTARIS:
                    case DlmsObjectId.VF_CONTAR:
                    case DlmsObjectId.VF_SONATA:
                        return Store_Firmware_version(sr, oResult, FirmwareCategory.non_metrological);
                    case DlmsObjectId.CCbatteryremain:
                        return Store_CCbatteryremain(sr, oResult);
                    case DlmsObjectId.BatteryResidual:
                        return Store_BatteryResidual(sr, oResult);
                    case DlmsObjectId.Diagnostic_longformat:
                        return Store_Diagnostic_longformat(sr, oResult);
                    case DlmsObjectId.Diagnostic_shortformat:
                        return Store_Diagnostic_shortformat(sr, oResult);
                    case DlmsObjectId.AntiFraudTotalizer:
                        return Store_AntiFraudTotalizer(sr, oResult);
                    case DlmsObjectId.SynchronizationRegister:
                        return Store_SynchronizationRegister(sr, oResult);
                    case DlmsObjectId.DisconnectControlObject:
                        return Store_DisconnectControlObject(sr, oResult, attrIDforLog);
                    case DlmsObjectId.EventCounter:
                        return Store_EventCounter(sr, oResult);
                    case DlmsObjectId.ActiveFirmwareIdentifier1:
                        return Store_ActiveFirmwareIdentifier1(sr, oResult);
                    case DlmsObjectId.Pb_reference: //[ELSTER 12345678900000] <Float32 Value="47C5E680" />
                        return Store_Pb_reference(sr, oResult);
                    case DlmsObjectId.Tb_reference: //>[ELSTER 12345678900000] <DoubleLongUnsigned Value="0000708F" />
                        return Store_Tb_reference(sr, oResult);
                    case DlmsObjectId.BatteryVoltage:
                        return Store_BatteryVoltage(sr, oResult);
                    case DlmsObjectId.ModemBatteryRemainThemis:
                        return Store_ModemBatteryRemainThemis(sr, oResult);
                    case DlmsObjectId.ModemBatteryVoltageThemis:
                        return Store_ModemBatteryVoltageThemis(sr, oResult);
                    case DlmsObjectId.RSSIThemis:
                        return Store_RSSIThemis(sr, oResult);
                    case DlmsObjectId.AirVolumicmass:
                        return Store_AirVolumicMass(sr, oResult);
                    case DlmsObjectId.CO2:
                        return Store_CO2(sr, oResult);
                    case DlmsObjectId.CurrentZcomputationformula:
                        return Store_CurrentZcomputationformula(sr, oResult);
                    case DlmsObjectId.Densityofgas_baseconditions:
                        return Store_Densityofgas_baseconditions(sr, oResult);
                    case DlmsObjectId.H2:
                        return Store_H2(sr, oResult);
                    case DlmsObjectId.N2:
                        return Store_N2(sr, oResult);
                    case DlmsObjectId.CH4:
                        return Store_CH4(sr, oResult);
                    case DlmsObjectId.CO:
                        return Store_CO(sr, oResult);
                    case DlmsObjectId.PCS:
                        return Store_PCS(sr, oResult);
                    case DlmsObjectId.Relativedensity:
                        return Store_Relativedensity(sr, oResult);
                    case DlmsObjectId.Date_Time:
                        return Store_Date_Time(sr, oResult);
                    case DlmsObjectId.AEMBatteryLifeTime:
                        return Store_BatteryResidual(sr, oResult);
                    case DlmsObjectId.ModemFirmwareVersion:
                        //return Store_FirmwareVersionNonMetrological(sr, oResult);
                        return Store_Firmware_version(sr, oResult, FirmwareCategory.modem);
                    case DlmsObjectId.GSM_Diagnostic:
                        return Store_GsmDiagnostic(sr, oResult);
                    case DlmsObjectId.Pdr:
                        return Store_Pdr(sr, oResult);
                    case DlmsObjectId.AbstractDeviceStatus:
                        return Store_AbstractDeviceStatus(sr, oResult);
                    case DlmsObjectId.PushScheduler3:
                        return Store_PushScheduler3(sr, oResult);
                    //Totalizzatori ISTANTANEI Elettrici
                    //case DlmsObjectId.IstTotEAP:
                    //    return Store_IstTotEAP(sr, oResult);
                    //case DlmsObjectId.IstTotEAS:
                    //    return Store_IstTotEAS(sr, oResult);
                    //case DlmsObjectId.IstTotERIP:
                    //    return Store_IstTotERIP(sr, oResult);
                    //case DlmsObjectId.IstTotERCS:
                    //    return Store_IstTotERCS(sr, oResult);
                    //case DlmsObjectId.IstTotERIS:
                    //    return Store_IstTotERIS(sr, oResult);
                    //case DlmsObjectId.IstTotERCP:
                    //    return Store_IstTotERCP(sr, oResult);
                    case DlmsObjectId.VTotAttuale:
                        return Store_VTotAttuale(sr, oResult);
                    case DlmsObjectId.AutoConnect:
                    case DlmsObjectId.CallingPeriod:
                        return Store_Autoconnect(sr, oResult);

                    case DlmsObjectId.ValveConfigurationPGV:
                        return StoreValveConfigurationPGV(sr, oResult);        //Condizionato da IsPgvSupported
                    case DlmsObjectId.DaysWithoutCommsThreshold:
                        return StoreDaysWithoutCommsThreshold(sr, oResult);    //Condizionato da IsPgvSupported
                    case DlmsObjectId.TamperingAttemptsThreshold:
                        return StoreTamperingAttemptsThreshold(sr, oResult);   //Condizionato da IsPgvSupported
                    case DlmsObjectId.LTE_MONITORING:
                        //return Store_ECL(sr, oResult);
                        return Store_LTE_MONITORING(sr, attrIDforLog, oResult);
                    case DlmsObjectId.IM_Setup:
                        return Store_IM_SETUP(sr, oResult);
                    case DlmsObjectId.AlarmMask:
                        return StoreAlarmMask(sr, oResult);
                    case DlmsObjectId.Snapshot_Period:
                        return Store_SnapshotPeriod(sr, oResult);
                    case DlmsObjectId.IntegratedCircuitCardID:
                    case DlmsObjectId.IntegratedCircuitCardIDTexnopark:
                        return StoreIntegratedCircuitCardID(sr, oResult);
                    case DlmsObjectId.Vb_Month_current:
                    case DlmsObjectId.Vm_Month_current:
                    case DlmsObjectId.Vb_Month_previous:
                    case DlmsObjectId.Vm_Month_previous:
                    case DlmsObjectId.MetersitVtotErrCondBillPer0:
                    case DlmsObjectId.MetersitVtotErrCondBillPer1:
                    case DlmsObjectId.MetersitVtotErrCondBillPer2:
                    case DlmsObjectId.MetersitVtotErrCondCurrVal:
                    case DlmsObjectId.Dbase_15:
                    case DlmsObjectId.Dbase_Billing:
                    case DlmsObjectId.Dbase_Billing_current:
                    case DlmsObjectId.Dbase_Hour:
                    case DlmsObjectId.Dbase_Day:
                    case DlmsObjectId.Dbase_Month:
                    //case DlmsObjectId.AutoConnect:
                    case DlmsObjectId.LoadProfilePeriod1_4:
                    case DlmsObjectId.LoadProfilePeriod1_2:
                    case DlmsObjectId.Dbase_Billing_Period_Schema1:
                    case DlmsObjectId.Dbase_Billing_Period_Schema1_L:
                    case DlmsObjectId.CustomImageTransfer:
                    case DlmsObjectId.CustomPassiveClientServerSettings:
                    case DlmsObjectId.Event_Log_Met:
                    case DlmsObjectId.Event_Log_Std:
                    case DlmsObjectId.Event_Counter_for_Metol_log:
                    case DlmsObjectId.Event_Counter_for_Standard_log:
                    case DlmsObjectId.GPRSAPN:
                    case DlmsObjectId.GPRSauthenticationmode:
                    case DlmsObjectId.GPRSpassword:
                    case DlmsObjectId.PINcode:
                    case DlmsObjectId.GPRSuser:
                    case DlmsObjectId.listeningdataport:
                    case DlmsObjectId.listeningmaintenanceport:
                    case DlmsObjectId.listeningwindowoverride:
                    case DlmsObjectId.outgoingsocketremoteaddress:
                    case DlmsObjectId.outgoingsocketremoteport:
                    case DlmsObjectId.outgoingsockettries:
                    case DlmsObjectId.ListeningWindow2:
                    case DlmsObjectId.ListeningWindow3:
                    case DlmsObjectId.ListeningWindow4:
                    case DlmsObjectId.ListeningWindow5:
                    case DlmsObjectId.Alarmregister:
                    case DlmsObjectId.C:
                    case DlmsObjectId.GasDeviceStatus:
                    case DlmsObjectId.Pressure:
                    case DlmsObjectId.Qb:
                    case DlmsObjectId.Qb_conv:
                    case DlmsObjectId.Qm:
                    case DlmsObjectId.Temperature:
                    case DlmsObjectId.Tot_Vm:
                    case DlmsObjectId.Vmtotalizerinalarmcondition:
                    case DlmsObjectId.VTotAttAllarmeF1:
                    case DlmsObjectId.VTotAttAllarmeF2:
                    case DlmsObjectId.VTotAttAllarmeF3:
                    case DlmsObjectId.VTotAttF1:
                    case DlmsObjectId.VTotAttF2:
                    case DlmsObjectId.VTotAttF3:
                    case DlmsObjectId.Z:
                    case DlmsObjectId.Zb_Z:
                    case DlmsObjectId.ConverterType:
                    case DlmsObjectId.Currently_active_tariff:
                    case DlmsObjectId.Default_lowest_tariff_register:
                    case DlmsObjectId.Firmwaredigitalsignature:
                    case DlmsObjectId.MeterType:
                    case DlmsObjectId.ItalGasMode:
                    case DlmsObjectId.InputPulseWeight:
                    case DlmsObjectId.Imagetransfer:
                    case DlmsObjectId.Reseteventbuffer:
                    case DlmsObjectId.FunctionChangeMode:
                    case DlmsObjectId.DataBasereset:
                    case DlmsObjectId.CurrentAssociation:
                    case DlmsObjectId.COSEMLogicalDeviceName:
                    case DlmsObjectId.LoadProfileRecordingPeriod1:
                    case DlmsObjectId.ManufacturingNumber:
                    case DlmsObjectId.DeviceID:
                    case DlmsObjectId.ErrorObjectsNumber:
                    case DlmsObjectId.ErrorObject:
                    case DlmsObjectId.EventLog1:
                    case DlmsObjectId.EventLog1_ACTARIS:
                    case DlmsObjectId.SAP_assignment:
                    case DlmsObjectId.Event_Log_Modem:
                    case DlmsObjectId.Event_Log_Modem_Par:
                    default:
                        throw new NotImplementedException("Not implemented yet");
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception retrieving value for {oID} - Possible different implementation: {ex.Message}", ex);
            }
            return false;
        }

        /// <summary>
        /// Stores the integrated circuit card ID which is a VisibleString
        /// </summary>
        /// <returns><see langword="true"/> if the integrated circuit card ID was successfully stored; otherwise, <see langword="false"/>. </returns>
        private bool StoreIntegratedCircuitCardID(IStrategyResult sr, object oResult)
        {
            try
            {
                sr.CurrentDeviceConfiguration.SimData ??= new SIMDataGroup();
                sr.CurrentDeviceConfiguration.SimData.ICCID = StringByteHelper.StripNonVisibleChar((string)oResult);
                return true;
            }
            catch (Exception e)
            {
                LoggerManager.Debug($"ID {sr.Id} Exception storing ICCID: {e.Message}");
                return false;
            }
        }

        //DlmsObjectId.ListeningWindow1 - Attr2
        protected virtual bool Store_ListeningWindow1(IStrategyResult sr, object oResult)
        {
            DlmsValueAndType[] values = (DlmsValueAndType[])oResult;
            byte[] byDateTimeOn = (byte[])values[0].value,
                   byDateTimeOff = (byte[])values[1].value;
            if (byDateTimeOn.Length != 12 || byDateTimeOff.Length != 12)
                return false;
            //Verifica esistenza oggetti ed eventuale loro creazione
            if (sr.CurrentDeviceConfiguration == null)
                sr.CurrentDeviceConfiguration = new DeviceConfiguration();
            if (sr.CurrentDeviceConfiguration.WakeUpConfiguration == null)
                sr.CurrentDeviceConfiguration.WakeUpConfiguration = new StrategyWindow();
            //Nota: viene estratta solo l'ora in attesa di riconfigurare opportunamente la struttura WakeUpConfiguration
            sr.CurrentDeviceConfiguration.WakeUpConfiguration.TimeON = byDateTimeOn[5];
            sr.CurrentDeviceConfiguration.WakeUpConfiguration.TimeOFF = byDateTimeOff[5];
            sr.CurrentDeviceConfiguration.WakeUpConfiguration.DOFF = 0;
            sr.CurrentDeviceConfiguration.WakeUpConfiguration.DON = sr.CurrentDeviceConfiguration.WakeUpConfiguration.TimeOFF - sr.CurrentDeviceConfiguration.WakeUpConfiguration.TimeON;
            sr.CurrentDeviceConfiguration.WakeUpConfiguration.HTimeOFF = sr.CurrentDeviceConfiguration.WakeUpConfiguration.TimeOFF;
            sr.CurrentDeviceConfiguration.WakeUpConfiguration.HTimeON = sr.CurrentDeviceConfiguration.WakeUpConfiguration.TimeON;
            sr.CurrentDeviceConfiguration.WakeUpConfiguration.ODAY = "11111111111111111111111111111111";
            LoggerManager.Debug($"ID {sr.IDTLT} - Got Listening Window values: TimeOn={byDateTimeOn[5]}, TimeOff={byDateTimeOff[5]}");

            // Before esc, set the autoconnect for the meter with ListeningWindow (Do it better):
            string cwYearStart, cwMonthStart, cwDayStart, cwDayWeekStart, cwHourStart, cwMinuteStart, cwSecondStart, cwHourEnd, cwMinuteEnd, cwSecondEnd;
            int year = byDateTimeOn[0] * 256 + byDateTimeOn[1];
            cwYearStart = (year == 0xFFFF) ? "AAAA" : year.ToString();
            cwMonthStart = (byDateTimeOn[2] == 255) ? "MM" : byDateTimeOn[2].ToString();
            cwDayStart = (byDateTimeOn[3] == 255) ? "GG" : byDateTimeOn[3].ToString();
            cwDayWeekStart = (byDateTimeOn[4] == 255) ? "W" : byDateTimeOn[4].ToString();
            cwHourStart = byDateTimeOn[5].ToString();
            cwMinuteStart = byDateTimeOn[6].ToString();
            cwSecondStart = byDateTimeOn[7].ToString();
            cwHourEnd = byDateTimeOff[5].ToString();
            cwMinuteEnd = byDateTimeOff[6].ToString();
            cwSecondEnd = byDateTimeOff[7].ToString();
            TimeSpan durata = new TimeSpan(byDateTimeOff[5], byDateTimeOff[6], byDateTimeOff[7]) - new TimeSpan(byDateTimeOn[5], byDateTimeOn[6], byDateTimeOn[7]);
            //sr.CurrentDeviceConfiguration.AutoConnect = string.Format("F;{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10}", durata.TotalSeconds, cwYearStart, cwMonthStart, cwDayStart, cwDayWeekStart, cwHourStart, cwMinuteStart, cwSecondStart, cwHourEnd, cwMinuteEnd, cwSecondEnd);
            sr.CurrentDeviceConfiguration.AutoConnect = $"F;{durata.TotalSeconds};{cwYearStart};{cwMonthStart};{cwDayStart};{cwDayWeekStart};{cwHourStart};{cwMinuteStart};{cwSecondStart};{cwHourEnd};{cwMinuteEnd};{cwSecondEnd}";
            LoggerManager.Debug($"ID {sr.IDTLT} - Got AUTOCONNECT: {sr.CurrentDeviceConfiguration.AutoConnect}");
            return true;
        }

        protected virtual bool Store_LoadProfileRecordingPeriod1(IStrategyResult sr, object oResult)
        {
            throw new NotImplementedException("Calling of a base method");
        }

        protected virtual bool Store_Autoconnect(IStrategyResult sr, object oResult)
        {
            throw new NotImplementedException("Calling of a base method");
        }

        protected bool Store_SnapshotPeriod(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            byte eob = (byte)oResult;
            (sr.CurrentDeviceConfiguration as GasMeterConfiguration).EOB = eob;
            LoggerManager.Debug($"ID {sr.IDTLT} - End Of Billing Period : {eob} months");
            return true;
        }

        protected virtual bool Store_PushScheduler3(IStrategyResult sr, object oResult)
        {
            throw new NotImplementedException("Calling of a base method");
        }

        protected virtual bool Store_ConventionalGasDayStart(IStrategyResult sr, object oResult)
        {
            //Il tipo previsto da DLMS è OCTET_STRING (TIME)
            if (sr.CurrentDeviceConfiguration == null)
                sr.CurrentDeviceConfiguration = new DeviceConfiguration();
            DlmsTimeValue TimeVal = new DlmsTimeValue(oResult);
            sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = TimeVal.Hour;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got start of conventional gas day: {sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour}");
            return true;
        }

        //DlmsObjectId.Firmware_version UNI-TS - Attr2
        protected virtual bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asOctetString(sr, oResult as byte[], objId);
        }
        protected bool Store_VF_asOctetString(IStrategyResult sr, byte[] bVersion, FirmwareCategory objId)
        {
            string sVersion = StringByteHelper.ByteArrayToString(bVersion);
            return Store_VF(sr, sVersion, objId);
        }

        protected bool Store_VF_asAsciiString(IStrategyResult sr, byte[] bVersion, FirmwareCategory objId)
        {
            string sVersion = Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(bVersion));
            return Store_VF(sr, sVersion, objId);
        }

        protected bool StoreVFDottedNumbers(IStrategyResult sr, byte[] bVersion, FirmwareCategory objId)
        {
            string[] sParts = new string[bVersion.Length];
            for (int i = 0; i < bVersion.Length; i++)
            {
                sParts[i] = bVersion[i].ToString();
            }
            string sVersion = string.Join(".", sParts);
            return Store_VF(sr, sVersion, objId);
        }

        /// <summary>
        /// Recupera la versione firmware in formato 2.03 (due numeri separati da un punto) e la memorizza nella StrategyResult
        /// </summary>
        /// <remarks>La versione è nel tipo 1.23/01.23, su richiesta di Fiorentini</remarks>
        /// <param name="sr"></param>
        /// <param name="bVersion"></param>
        /// <param name="objId"></param>
        /// <returns></returns>
        protected bool StoreVFAsTwoDottedNumbers(IStrategyResult sr, byte[] bVersion, FirmwareCategory objId)
        {
            //Esempio VF da OctetString 010300000000 ==> 1.03
            string[] sParts = new string[bVersion.Length];

            //Solo i primi 2 byte sono significativi
            sParts[0] = bVersion[0].ToString();

            //Il secondo deve essere nel formato 01, 02, 03, 04, 05, 06, 07, 08, 09, 10
            sParts[1] = bVersion[1].ToString("00");

            //Concatenati con '.', senza spazi
            string sVersion = string.Join(".", sParts[0], sParts[1]);

            return Store_VF(sr, sVersion, objId);
        }

        protected bool Store_VF_asDecimalSequence(IStrategyResult sr, byte[] bVersion, FirmwareCategory objId)
        {
            StringBuilder sb = new StringBuilder(bVersion.Length * 2);
            for (int i = 0; i < bVersion.Length; i++)
            {
                if (bVersion[i] > 99)
                    throw new ArgumentOutOfRangeException("bVersion", "Version above 99");
                sb.Append(bVersion[i].ToString("00"));
            }
            return Store_VF(sr, sb.ToString(), objId);
        }
        protected bool Store_VF_asDecimal(IStrategyResult sr, byte[] bVersion, FirmwareCategory objId)
        {
            string sVersionhex = StringByteHelper.ByteArrayToString(bVersion);
            string sVersion = Int32.Parse(sVersionhex, System.Globalization.NumberStyles.HexNumber).ToString();
            return Store_VF(sr, sVersion, objId);
        }

        protected virtual UInt16 SetPgvBit6(UInt16 oResult)
        {
            return oResult;
        }

        protected virtual bool StoreValveConfigurationPGV(IStrategyResult sr, object oResult)
        {
            if (!IsPgvSupported)
                throw new MethodAccessException("Method not available");
            UInt16 tmp = SetPgvBit6((UInt16)oResult);
            string result = new string(Convert.ToString(tmp, 2).Reverse().ToArray()).PadRight(16, '0');
            LoggerManager.Debug($"ID {sr.IDTLT} - Valve programs: {result}");
            (sr.CurrentDeviceConfiguration as GasMeterConfiguration).ValveConfigurationPGV = result;
            return true;
        }

        protected virtual bool StoreDaysWithoutCommsThreshold(IStrategyResult sr, object oResult)
        {
            if (!IsPgvSupported)
                throw new MethodAccessException("Method not available");
            ushort tmp = (ushort)((DlmsValueAndType[])oResult)[0].value;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got Threshold for number of days without comms: {tmp}");
            (sr.CurrentDeviceConfiguration as GasMeterConfiguration).DaysWithoutCommsThreshold = tmp;
            return true;
        }

        protected virtual bool StoreTamperingAttemptsThreshold(IStrategyResult sr, object oResult)
        {
            if (!IsPgvSupported)
                throw new MethodAccessException("Method not available");
            uint tmp = (uint)((DlmsValueAndType[])oResult)[0].value;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got Threshold for number of tampering attempts: {tmp}");
            (sr.CurrentDeviceConfiguration as GasMeterConfiguration).TamperingAttemptsThreshold = tmp;
            return true;
        }


        protected virtual bool StoreAlarmMask(IStrategyResult sr, object oResult)
        {
            UInt32 tmp = (UInt32)oResult;
            string result = new string(Convert.ToString(tmp, 2).Reverse().ToArray()).PadRight(32, '0');
            result = result.Substring(0, 27); //Su richiesta di Gabriele vengono salvati solo i 27 bit che hanno un significato
            LoggerManager.Debug($"ID {sr.IDTLT} - Alarm Mask: {result}");
            (sr.CurrentDeviceConfiguration as GasMeterConfiguration).AlarmMask = result;
            return true;
        }


        public enum FirmwareCategory
        {
            standalone,
            metrological,
            non_metrological,
            modem,
        }

        protected bool Store_VF(IStrategyResult sr, string sVersion, FirmwareCategory objId)
        {
            if (string.IsNullOrEmpty(sVersion))
                return false;
            switch (objId)
            {
                case FirmwareCategory.standalone:
                case FirmwareCategory.metrological:
                    ReadFirmwareVersions[0] = sVersion;
                    break;

                case FirmwareCategory.non_metrological:
                    ReadFirmwareVersions[1] = sVersion;
                    break;

                case FirmwareCategory.modem:
                    ReadFirmwareVersions[1] = sVersion;
                    break;

                default:
                    throw new ArgumentException("Invalid object id for firmware version");
            }
            LoggerManager.Debug($"ID {sr.IDTLT} - Got {objId} firmware version: {sVersion}");
            sr.MeterInfo.VF = ReadFirmwareVersions[0] + "/" + ReadFirmwareVersions[1];
            return true;
        }

        protected bool StoreBatteriesResidual(IStrategyResult sr, DlmsValueAndType[] oResult)
        {
            if (oResult == null)
                return false;
            bool result = Store_BatteryResidual(sr, oResult[0]?.value);
            result |= Store_CCbatteryremain(sr, oResult[1]?.value);
            return result;
        }

        //DlmsObjectId.BatteryResidual long-unsigned: Itron Focus Compact
        protected virtual bool Store_BatteryResidual(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            UInt16 BatteryResidual = (UInt16)oResult;
            //BatteryResidual contiene la percentuale moltiplicata per 100 (si chiama perdiecimila invece che percento?) di carica della batteria

            //Attenzione!! Qui metto il valore in BatteryCharge4: tempo residuo della batteria del modem. 
            //Se alcuni meter usassero questo obis per la batteria del metrologico (come fa il ThemisPlus) dovrei caricare il valore
            //in sr.MeterInfo.BatteryCharge2, perciò sarebbe necessario sovrascrivere questo metodo per quel particolare device.
            //sr.MeterInfo.BatteryModem = (double)BatteryResidual * 5.0 * 365.0 * 24.0 / 10000.0; //Ipotesi che al 100% duri 5 anni
            //Come Richiesto dagli specialit, nel caso di una sola batteria lo mettiamo nel DataLogger,
            sr.MeterInfo.BatteryDataLogger = (double)BatteryResidual * 5.0 * 365.0 * 24.0 / 10000.0; //Ipotesi che al 100% duri 5 anni
            LoggerManager.Debug($"ID {sr.IDTLT} - Got modem battery estimated residual time: {sr.MeterInfo.BatteryDataLogger} hours");
            return true;
        }

        //DlmsObjectId.CCbatteryremain UNI-TS - Attr2 -- CCbatteryremain BAT1 -- OBIS 0-1:96.6.6.255 --> Va su MODEM
        protected virtual bool Store_CCbatteryremain(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            UInt32 BatteryResidualInSeconds = (UInt32)oResult;
            sr.MeterInfo.BatteryModem = BatteryResidualInSeconds / 3600; //Tempo residuo in ore
            LoggerManager.Debug($"ID {sr.IDTLT} - Support battery estimated residual time: {sr.MeterInfo.BatteryModem} hours");
            return true;
        }

        //DlmsObjectId.Diagnostic_longformat - Attr2
        protected virtual bool Store_Diagnostic_longformat(IStrategyResult sr, object oResult)
        {
            sr.InternalInfo.DiagnosticaRidottaBia = (BitArray)oResult;
            string biaString = BitArrayHelper.BitArrayToString(sr.InternalInfo.DiagnosticaRidottaBia);
            LoggerManager.Debug($"ID {sr.IDTLT} - sr.MeterInfo.DiagnosticaRidotta: {biaString}");

            return true;
        }

        protected virtual bool Store_Diagnostic_shortformat(IStrategyResult sr, object oResult)
        {
            sr.InternalInfo.DiagnosticaRidottaBia = (BitArray)oResult;
            string biaString = BitArrayHelper.BitArrayToString(sr.InternalInfo.DiagnosticaRidottaBia);
            LoggerManager.Debug($"ID {sr.IDTLT} - sr.MeterInfo.DiagnosticaRidotta: {biaString}");

            return true;
        }

        //DlmsObjectId.AntiFraudTotalizer - Attr2
        protected virtual bool Store_AntiFraudTotalizer(IStrategyResult sr, object oResult)
        {
            UInt32 UniTsAntiFraudTotalizer = (UInt32)oResult;
            //sr.MeterInfo.????????????? = UniTsAntiFraudTotalizer;  §§
            LoggerManager.Debug($"ID {sr.IDTLT} - Got current Anti-Fraud Totalizer: {UniTsAntiFraudTotalizer} [Information not reported in Straregy Result]");
            //LoggerManager.Debug("ID {0} - Information not reported in Straregy Result", sr.IDTLT);
            return true;
        }

        //DlmsObjectId.DisconnectControlObject
        protected bool Store_DisconnectControlObject(IStrategyResult sr, object oResult, DlmsAttributeId attrID)
        {
            switch (attrID)
            {
                case DlmsAttributeId.Attr2:
                    bool outputState = (bool)oResult;
                    updateOutputState(outputState, sr);
                    break;

                case DlmsAttributeId.Attr3:
                    byte controlState = (byte)oResult;
                    updateControlState(controlState, sr);
                    break;

                case DlmsAttributeId.Attr4:
                    byte controlMode = (byte)oResult;
                    LoggerManager.Debug($"ID {sr.IDTLT} - Got control mode: {controlMode} [Information not reported in Straregy Result]");
                    //LoggerManager.Debug("ID {0} - Information not reported in Straregy Result", sr.IDTLT);
                    break;
            }
            return true;
        }

        protected virtual void updateOutputState(bool outputState, IStrategyResult sr)
        {
            //Attenzione: Questa estrazione segue le indicazioni riportate nella versione 10 del blue book in cui True significa valvola CHIUSA, ossia Utenza DISCONNESSA.
            //Nel blue book 11 e 12 invece True significa utenza CONNESSA, che nel caso del gas corrisponde a valvola aperta. Il contrario. 
            if (sr.CurrentDeviceConfiguration == null)
                sr.CurrentDeviceConfiguration = new DeviceConfiguration();
            if (sr.CurrentDeviceConfiguration.ValveStatus == null)
                sr.CurrentDeviceConfiguration.ValveStatus = new ValveStatusGroup();
            sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = outputState ? ValveStatus.DISCONNECTED : ValveStatus.CONNECTED;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got current valve status: {sr.CurrentDeviceConfiguration.ValveStatus.valveStatus}");
        }

        protected void updateControlState(byte controlState, IStrategyResult sr)
        {
            if (sr.CurrentDeviceConfiguration == null)
                sr.CurrentDeviceConfiguration = new DeviceConfiguration();
            if (sr.CurrentDeviceConfiguration.ValveStatus == null)
                sr.CurrentDeviceConfiguration.ValveStatus = new ValveStatusGroup();
            sr.CurrentDeviceConfiguration.ValveStatus.controlState = (ControlState)controlState;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got current control state: {sr.CurrentDeviceConfiguration.ValveStatus.controlState}");
        }

        //DlmsObjectId.EventCounter
        protected virtual bool Store_EventCounter(IStrategyResult sr, object oResult)
        {
            UInt16 Cnt = (UInt16)oResult;
            sr.InternalInfo.wLastConsecutiveEventId = Cnt;
            LoggerManager.Debug($"ID {sr.IDTLT} - Current standard (non metrological) event counter: {Cnt}");
            return true;
        }

        protected bool Store_Pdr(IStrategyResult sr, object oResult)
        {
            sr.CurrentDeviceConfiguration.PDR = ValObjToString(oResult);
            LoggerManager.Debug($"ID {sr.IDTLT} - The reported PDR is {sr.CurrentDeviceConfiguration.PDR}");
            return true;
        }

        private static string ValObjToString(object pdrObj)
        {
            if (pdrObj is string sObj)
                return sObj;
            if (pdrObj is byte[])
            {
                byte[] array = (byte[])pdrObj;
                return Encoding.ASCII.GetString(array, 0, array.Length);
            }
            throw new NotImplementedException();
        }

        //Implementazione degli ISTANTANEI
        protected virtual double GetIstantaneo(object oResult, OutType Grandezza)
        {
            UInt64 retVal;
            UInt32 tmp;
            switch (Grandezza)
            {
                case OutType.Tot_Vb:
                    tmp = (UInt32)oResult;
                    retVal = tmp;
                    break;

                default:
                    retVal = (UInt64)oResult;
                    break;

            }
            return retVal;
        }

        protected bool GetMisuraIstantanea(object oResult, OutType Grandezza, string sIDTLT, sbyte scaler)
        {
            //Si potrebbe creare una tabella con queste tre colonne: 
            //OutType ---  tipo --- UnityConverter 
            //similmente a quanto fatto per i profili. Alla stessa maniera si potrebbero creare delle tabelle custom per i vari device nel caso in 
            //cui il tipo o lo unit converter siano diversi da quella di default. Da prendere in considerazione nel caso in cui si debbano estrarre 
            //altre grandezze istantanee. In questo modo a questo metodo sarebbe sufficiente passare l'OutType.
            try
            {
                double x = GetIstantaneo(oResult, Grandezza);

                if (scaler != 0)
                {
                    //Se lo scaler è diverso da 0, significa che è stato definito un fattore di scala per la grandezza
                    x *= Math.Pow(10, scaler);
                }

                MeasureDescriptor md = new MeasureDescriptor() { Check = ValidityCheck.Ok, Grandezza = Grandezza, Timestamp_R = BaseTime.ConvertLocalToRemoteTime(DateTime.Now), Valore = x };
                LoggerManager.Debug($"ID {sIDTLT} - Measure of {Grandezza} is {x}");
                MeasuresContainer.Add(md);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sIDTLT} - Exception extracting {Grandezza}: {ex.Message}", ex);
                return false;
            }
        }

        protected virtual bool Store_VTotAttuale(IStrategyResult sr, object oResult)
        {
            return GetMisuraIstantanea(oResult, OutType.Tot_Vb, sr.IDTLT, -3);
        }

        //DlmsObjectId.SynchronizationRegister - Attr2
        protected virtual bool Store_SynchronizationRegister(IStrategyResult sr, object oResult)
        {
            object[] Synchronization_Register_Type = (object[])oResult;
            UInt32 NumberOfSynchronizations = (UInt32)(Synchronization_Register_Type[0]);
            UInt32 IncreasedSeconds = (UInt32)(Synchronization_Register_Type[1]);
            UInt32 DecreasedSeconds = (UInt32)(Synchronization_Register_Type[2]);
            //sr.MeterInfo.????????????? = NumberOfSynchronizations;  §§
            //sr.MeterInfo.????????????? = IncreasedSeconds;  §§
            //sr.MeterInfo.????????????? = DecreasedSeconds;  §§
            //LoggerManager.Debug("ID {0} - Synchronization Register counter is at #{1} (+{2}/-{3})", sr.IDTLT, NumberOfSynchronizations, IncreasedSeconds, DecreasedSeconds);
            LoggerManager.Debug($"ID {sr.IDTLT} - Synchronization Register counter is at #{NumberOfSynchronizations} (+{IncreasedSeconds}/-{DecreasedSeconds}) [Information not reported in Straregy Result]");
            //LoggerManager.Debug("ID {0} - Information not reported in Straregy Result", sr.IDTLT);
            return true;
        }

        protected bool Store_ActiveFirmwareIdentifier1(IStrategyResult sr, object oResult)
        {
            sr.MeterInfo.VF = ValObjToString(oResult);
            LoggerManager.Debug($"ID {sr.IDTLT} - Firmware identifier: {sr.MeterInfo.VF}");
            return true;
        }

        protected virtual bool Store_BatteryVoltage(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - Default implementation not defined for BatteryVoltage");
            return true;
        }
        protected virtual bool Store_ModemBatteryRemainThemis(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - Default implementation not defined for ModemBatteryRemainThemis");
            return true;
        }
        protected virtual bool Store_ModemBatteryVoltageThemis(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - Default implementation not defined for ModemBatteryVoltageThemis");
            return true;
        }
        protected virtual bool Store_RSSIThemis(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - Default implementation not defined for RSSIThemis");
            return true;
        }
        protected virtual bool Store_AirVolumicMass(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - Default implementation not defined for AirVolumicMass");
            return true;
        }
        protected virtual bool Store_CO2(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            VolumeConversion.CO2C = (Single)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got CO2 concentration: {VolumeConversion.CO2C}");
            return true;
        }

        protected virtual bool Store_CurrentZcomputationformula(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            VolumeConversion.Z_i = (byte)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got current Z computation formula: {VolumeConversion.Z_i}");
            return true;
        }
        protected virtual bool Store_Densityofgas_baseconditions(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            VolumeConversion.GASDENSITY = (Single)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got density of gas at base conditions: {VolumeConversion.GASDENSITY}");
            return true;
        }
        protected virtual bool Store_H2(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            VolumeConversion.H2C = (Single)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got H2 concentration: {VolumeConversion.H2C}");
            return true;
        }
        protected virtual bool Store_N2(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            VolumeConversion.N2C = (Single)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got N2 concentrtion: {VolumeConversion.N2C}");
            return true;
        }
        protected virtual bool Store_CH4(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - CH4 concentration not implemented");
            return true;
        }
        protected virtual bool Store_CO(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - CO concentration not implemented");
            return true;
        }
        protected virtual bool Store_PCS(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            VolumeConversion.PCS = (Single)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got PCS: {VolumeConversion.PCS}");
            return true;
        }
        protected virtual bool Store_Relativedensity(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            VolumeConversion.RELDENSITY = (Single)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got relative density: {VolumeConversion.RELDENSITY}");
            return true;
        }
        protected virtual bool Store_Pb_reference(IStrategyResult sr, object oResult)
        {
            ConfigParametersGroup ConfigParameters = GetSrConfigParameters(sr);
            if (ConfigParameters == null)
                return false;

            ConfigParameters.Pb = (Single)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got Pb_reference: {ConfigParameters.Pb}");
            return true;
        }
        protected virtual bool Store_Tb_reference(IStrategyResult sr, object oResult)
        {
            ConfigParametersGroup ConfigParameters = GetSrConfigParameters(sr);
            if (ConfigParameters == null)
                return false;

            ConfigParameters.Tb = (Single)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got Tb_reference: {ConfigParameters.Tb}");
            return true;
        }

        protected virtual bool Store_Date_Time(IStrategyResult sr, object oResult)
        {
            //ATTENZIONE ATTRIBUTO 8
            sr.CurrentDeviceConfiguration.AutomaticDSTHandling = (bool)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got automatic handling of DST: {sr.CurrentDeviceConfiguration.AutomaticDSTHandling}");
            return true;
        }

        protected virtual bool Store_Events(IStrategyResult sr, LogSource src, object[] vResult)
        {
            LoggerManager.Error($"ID {sr.IDTLT} - No extracting for {src} events");
            return false;
        }

        protected bool Store_GsmDiagnostic(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;

            //Sostituisco il valore solo se non è già stato impostato. Altrimenti lascio che venga inserito nelle NetworkInfo Dal metodo successivo
            if (!sr.MeterInfo.RadioSignal1.HasValue)
            {
                DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;
                byte signal_quality = (byte)oVector[2].value;
                if (signal_quality != 99)
                    sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertCSQ(signal_quality); //da Blue Book 12.2 §4.7.8
                LoggerManager.Debug($"ID {sr.IDTLT} - Got GSM signal: {sr.MeterInfo.RadioSignal1}dBm");
            }

            return StoreGsmDiagnosticExtra(sr, oResult);
        }

        protected bool StoreGsmDiagnosticExtra(IStrategyResult sr, object oResult)
        {
            try
            {
                DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;
                if (oVector.Length == 7)
                    return StoreGsmDiagnosticExtraV1(sr, oResult);
                else if (oVector.Length == 4)
                    return StoreGsmDiagnosticExtraV0(sr, oResult);
                else
                    return false;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error(Ex.Message);
                return false;
            }
        }

        protected bool StoreGsmDiagnosticExtraV1(IStrategyResult sr, object oResult)
        {
            try
            {
                if (sr.InternalInfo.NetMonitoring == null)
                    sr.InternalInfo.NetMonitoring = new NetworkMonitoring();

                DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;

                sr.InternalInfo.NetMonitoring.CellId = (uint)oVector[0].value;
                sr.InternalInfo.NetMonitoring.LocationID = (ushort)oVector[1].value;
                byte SignalStrength = (byte)oVector[2].value;
                if (SignalStrength != 99)
                    sr.InternalInfo.NetMonitoring.SignalQuality = RadioLevel.ConvertCSQ(SignalStrength);
                byte Ber = (byte)oVector[3].value;
                if (Ber < 8)
                    sr.InternalInfo.NetMonitoring.Ber = Ber;

                sr.InternalInfo.NetMonitoring.Mcc = (ushort)oVector[4].value;
                sr.InternalInfo.NetMonitoring.Mnc = (ushort)oVector[5].value;
                sr.InternalInfo.NetMonitoring.ChannelNumber = (uint)oVector[6].value;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got Cell_Info V1: cell_ID {sr.InternalInfo.NetMonitoring.CellId}; location_ID {sr.InternalInfo.NetMonitoring.LocationID};" +
                    $" signal_strength {sr.InternalInfo.NetMonitoring.SignalQuality} dBm; ber {sr.InternalInfo.NetMonitoring.Ber}; mcc {sr.InternalInfo.NetMonitoring.Mcc};" +
                    $" mnc {sr.InternalInfo.NetMonitoring.Mnc}; channel_number {sr.InternalInfo.NetMonitoring.ChannelNumber}");
                return true;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error(Ex.Message);
                return false;
            }
        }

        protected virtual bool StoreGsmDiagnosticExtraV0(IStrategyResult sr, object oResult)
        {
            try
            {
                if (sr.InternalInfo.NetMonitoring == null)
                    sr.InternalInfo.NetMonitoring = new NetworkMonitoring();

                DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;

                sr.InternalInfo.NetMonitoring.CellId = (ushort)oVector[0].value;
                sr.InternalInfo.NetMonitoring.LocationID = (ushort)oVector[1].value;
                byte SignalStrength = (byte)oVector[2].value;
                if (SignalStrength != 99)
                    sr.InternalInfo.NetMonitoring.SignalQuality = RadioLevel.ConvertCSQ(SignalStrength);
                byte Ber = (byte)oVector[3].value;
                if (Ber < 8)
                    sr.InternalInfo.NetMonitoring.Ber = Ber;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got Cell_Info V0: cell_ID {sr.InternalInfo.NetMonitoring.CellId}; location_ID {sr.InternalInfo.NetMonitoring.LocationID};" +
                   $" signal_quality {sr.InternalInfo.NetMonitoring.SignalQuality} dBm; ber {sr.InternalInfo.NetMonitoring.Ber}");

                return true;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error(Ex.Message);
                return false;
            }
        }

        protected virtual bool StoreLteSignalLevel(IStrategyResult sr, object oResult)
        {
            //LTE_qos_type::= structure (Attr2 dell'LTE Monitoring) (BlueBook 12-2)
            //{
            //    T3402: long-unsigned,
            //    T3412: long-unsigned,
            //    RSRQ: unsigned,
            //    RSRP: unsigned,
            //    qRxlevMin: integer
            //}

            //RSRP
            if (oResult == null)
                return false;
            DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;
            byte signal_quality = (byte)oVector[3].value;
            sr.MeterInfo.RadioSignal1 = ConvertRSRP_dbm(signal_quality);
            LoggerManager.Debug($"ID {sr.IDTLT} - Got RSRP signal level: {sr.MeterInfo.RadioSignal1}dBm");
            return StoreLteSignalLevelExtra(sr, oResult);
        }
        protected double? ConvertRSRP_dbm(byte RSRP)
        {
            //(0) –140dBm,
            //(1) –139 dBm,
            //(2... 94) –138…-45 dBm,
            //(95) –44dBm,
            //(99) Not known or not detectable;

            return (RSRP == 99) ? null : (double?)RSRP - 140;
            //Nota: sul manuale la descrizione del passaggio tra RSRP a dbm non è coerente.  
            //Per numeri bassi la formula corretta è quella qui applicata: x-140
            //Per numeri alti (sicuramente 94 e 95) la formula dovrebbe essere x-139. 
            //Su internet si trovano tabelle che confermano la x-140. 
            //e che specificano che il valore atteso per RSRP può arrivare a 97
        }

        protected double? ConvertRSRQ_dbm(byte RSRQ)
        {
            if (RSRQ > 31)
                return null;

            return RSRQ * 0.5 - 19.5;
            //(0) –19,5dB,
            //(1) –19 dB,
            //(2...31) –18,5…-3,5 dB,
            //(32) –3dB,
            //(99) Not known or not detectable;
        }

        protected virtual bool StoreLteSignalLevelExtra(IStrategyResult sr, object oResult)
        {
            try
            {
                sr.InternalInfo.NetMonitoring ??= new NetworkMonitoring();

                DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;
                if (oVector.Length != 5)
                    return false;

                sr.InternalInfo.NetMonitoring.T3402 = (ushort)oVector[0].value;
                sr.InternalInfo.NetMonitoring.T3412 = (ushort)oVector[1].value;

                sr.InternalInfo.NetMonitoring.RSRQ = ConvertRSRQ_dbm((byte)oVector[2].value);

                sr.InternalInfo.NetMonitoring.RSRP = ConvertRSRP_dbm((byte)oVector[3].value);

                sr.InternalInfo.NetMonitoring.QRxlevMin = (sbyte)oVector[4].value;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got lte_quality_of_service: T3402 {sr.InternalInfo.NetMonitoring.T3402}; T3412 {sr.InternalInfo.NetMonitoring.T3412};" +
                   $" RSRQ {sr.InternalInfo.NetMonitoring.RSRQ} dBm; RSRP {sr.InternalInfo.NetMonitoring.RSRP} dBm; qRxlevMin {sr.InternalInfo.NetMonitoring.QRxlevMin}");

                return true;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error storing LteSignalLevelExtra: {Ex.Message}");
                return false;
            }
        }

        protected bool StoreECL(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            sr.MeterInfo.RadioSignal2 = Convert.ToDouble(oResult);      //(byte)oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got ECL: {sr.MeterInfo.RadioSignal2}");
            return StoreECLExtra(sr, oResult);
        }

        protected bool StoreECLExtra(IStrategyResult sr, object oResult)
        {
            try
            {
                if (sr.InternalInfo.NetMonitoring == null)
                    sr.InternalInfo.NetMonitoring = new NetworkMonitoring();

                sr.InternalInfo.NetMonitoring.Ecl = (byte)oResult;

                return true;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error(Ex.Message);
                return false;
            }
        }

        protected bool Store_LTE_MONITORING(IStrategyResult sr, DlmsAttributeId attr, object oResult)
        {
            //l'attr può essere 2 o -3 (Metersit 3)
            if (attr == DlmsAttributeId.Attr2)
            {
                return StoreLteSignalLevel(sr, oResult);
            }
            else
            {
                //Suppongo sia ECL (unsigned)
                return StoreECL(sr, oResult);
            }
        }

        protected virtual bool Store_IM_SETUP(IStrategyResult sr, object oResult)
        {
            LoggerManager.Error($"ID {sr.IDTLT} - BASE METHOD CALLED: NOT IMPLEMENTED YET!");
            return false;
        }

        protected virtual bool Store_AbstractDeviceStatus(IStrategyResult sr, object oResult)
        {
            LoggerManager.Error($"ID {sr.IDTLT} - BASE METHOD CALLED: NOT IMPLEMENTED YET!");
            return false;
        }

        #endregion

        #region Support methods ===============================================================================================

        public const short NOT_SPECIFIED_DLMS_DEVIATION = -32768;
        public const sbyte NOT_SPECIFIED_GMT_DEVIATION = -127;
        public const short NOT_SPECIFIED_DLMS_DEVIATION_NOT_STANDARD = -1; //0xFFFF

        public static bool CosemNumericValueToDouble(DlmsValueAndType valueAndType, out double dValue)
        {
            dValue = double.MinValue;
            switch (valueAndType.dlmsDataType)
            {
                case DlmsDataType.DoubleLong:          //Int32
                    int ii = (int)valueAndType.value;
                    dValue = (double)ii;
                    return true;

                case DlmsDataType.DoubleLongUnsigned:  //UInt32
                    uint ui = (uint)valueAndType.value;
                    dValue = (double)ui;
                    return true;

                case DlmsDataType.Integer:             //sbyte
                    sbyte sb = (sbyte)valueAndType.value;
                    dValue = (double)sb;
                    return true;

                case DlmsDataType.Long:                //Int16
                    short s = (short)valueAndType.value;
                    dValue = (double)s;
                    return true;

                case DlmsDataType.Unsigned:            //byte
                    byte b = (byte)valueAndType.value;
                    dValue = (double)b;
                    return true;

                case DlmsDataType.LongUnsigned:        //UInt16
                    ushort us = (ushort)valueAndType.value;
                    dValue = (double)us;
                    return true;

                case DlmsDataType.Long64:              //Int64
                    long l = (long)valueAndType.value;
                    dValue = (double)l;
                    return true;

                case DlmsDataType.Long64Unsigned:      //UInt64
                    ulong ul = (ulong)valueAndType.value;
                    dValue = (double)ul;
                    return true;

                case DlmsDataType.Float32:             //Single
                    float f = (float)valueAndType.value;
                    dValue = (double)f;
                    return true;

                case DlmsDataType.Float64:             //Double
                    dValue = (double)valueAndType.value;
                    return true;

                default:
                    return false;
            }
            //return false;
        }


        public static string DateTimeToCosemString(ClockValue cv)
        {
            if (cv == null)
                return null;

            return DateTimeToCosemString((short)cv.When.Year, (byte)cv.When.Month, (byte)cv.When.Day, 0,
                                         (byte)cv.When.Hour, (byte)cv.When.Minute, (byte)cv.When.Second, cv.Gmt, cv.IsLegal);
        }
        public static string DateTimeToCosemString(DateTime dateTime)
        {
            ClockValue cv = new ClockValue();
            cv.When = dateTime;
            cv.IsLegal = dateTime.IsDaylightSavingTime();
            cv.Gmt = NOT_SPECIFIED_GMT_DEVIATION;
            return DateTimeToCosemString(cv);
        }

        public static string DateTimeToCompleteCosemString(DateTime dateTime)
        {
            ClockValue cv = new ClockValue();
            cv.When = dateTime;
            cv.IsLegal = dateTime.IsDaylightSavingTime();
            cv.Gmt = NOT_SPECIFIED_GMT_DEVIATION;
            string result = DateTimeToCosemString(cv);
            int dayofweek = (int)dateTime.DayOfWeek;
            if (dayofweek == 0)
                dayofweek = 7;
            result = result.Substring(0, 8) + "0" + dayofweek.ToString() + result.Substring(10, 6) + "00" + result.Substring(18);
            return result;
        }

        /// <summary>
        /// Conversione in stringa DLMS dell'orario passato dai parametri. In caso di singoli parametri invalidi vengono inseriti i corrispondenti indicatori
        /// </summary>
        /// <param name="year">Valido se maggiore di 0</param>
        /// <param name="month">Valido se compreso tra 1 e 12</param>
        /// <param name="day">Valido se maggiore di 0</param>
        /// <param name="day_of_week">Valido se compreso tra 1 e 12</param>
        /// <param name="hour">Valido se minore di 24</param>
        /// <param name="minute">Valido se minore di 60</param>
        /// <param name="second">Valido se minore di 60</param>
        /// <param name="sGmtDeviation">Sempre valido (cmq il valore -32768 implica invalidità)</param>
        /// <returns></returns>
        public static string DateTimeToCosemString(short year, byte month, byte day, byte day_of_week, byte hour, byte minute, byte second, sbyte sbGmt, bool bDST)
        {
            StringBuilder sb = new StringBuilder(24);
            //DATE  -------------------------------------------------------------
            sb.Append(DateToCosemString(year, month, day, day_of_week));
            //TIME  -------------------------------------------------------------
            if (hour < 24)
                sb.Append(hour.ToString("X2", CultureInfo.InvariantCulture));    // hour
            else
                sb.Append("FF");
            if (minute < 60)
                sb.Append(minute.ToString("X2", CultureInfo.InvariantCulture));  // minute
            else
                sb.Append("FF");
            if (second < 60)
                sb.Append(second.ToString("X2", CultureInfo.InvariantCulture));  // second
            else
                sb.Append("FF");
            sb.Append("FF");                                                     //hundreds
            //GMT   -------------------------------------------------------------
            short sGmtDeviation = (short)((sbGmt == NOT_SPECIFIED_GMT_DEVIATION) ? NOT_SPECIFIED_DLMS_DEVIATION : (sbGmt + (bDST ? 1 : 0)) * 60); //Introdotto il DST per conformità al DLMS
            sb.Append(sGmtDeviation.ToString("X4", CultureInfo.InvariantCulture));// deviation
            //DST   -------------------------------------------------------------
            if (bDST)
                sb.Append("80");                                                 // clock status with DST ON
            else
                sb.Append("00");                                                 // clock status with DST OFF
            return sb.ToString();
        }
        //Realizzare una TimeToCosemString ??
        public static string DateTimeToCosemString(short year, byte month, byte day, byte day_of_week, byte hour, byte minute, byte second)
        {
            return DateTimeToCosemString(year, month, day, day_of_week, hour, minute, second, NOT_SPECIFIED_GMT_DEVIATION, false);
        }

        public static string DateToCosemString(DateTime timestamp)
        {
            return DateToCosemString(timestamp.Year, timestamp.Month, timestamp.Day, 0xFF);
        }

        public static string DateToCosemStringWithDayOfWeek(DateTime timestamp)
        {
            return DateToCosemString(timestamp.Year, timestamp.Month, timestamp.Day, (byte)timestamp.DayOfWeek);
        }

        public static string DateToCosemString(int year, int month, int day)
        {
            return DateToCosemString(year, month, day, 0xFF);
        }

        //Potrebbe essere utili mantenere una struttura completa per gestire date particolari tipo 'ultima domenica di febbraio', etc
        public static string DateToCosemString(int year, int month, int day, byte day_of_week)
        {
            StringBuilder sb = new StringBuilder(10);
            //DATE  -------------------------------------------------------------
            if (year > 0)                                                        // year
                sb.Append(year.ToString("X4", CultureInfo.InvariantCulture));
            else
                sb.Append("FFFF");
            if (month > 0 && month < 13)                                         // month
                sb.Append(month.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (day > 0)                                                         // day
                sb.Append(day.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (day_of_week > 0 && day_of_week < 8)                              // day_of_week
                sb.Append(day_of_week.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            return sb.ToString();
        }

        public static byte GetUniTsDayOfWeek(DayOfWeek dow)
        {
            return (dow == DayOfWeek.Sunday) ? (byte)7 : (byte)dow;
        }

        public static string TimeToCosemString(TimeSpan timestamp)
        {
            return TimeToCosemString(timestamp.Hours, timestamp.Minutes, timestamp.Seconds);
        }

        public static string TimeToCosemString(int hour, int minute, int second)
        {
            StringBuilder sb = new StringBuilder(10);
            //DATE  -------------------------------------------------------------
            if (hour >= 0 && hour < 23)
                sb.Append(hour.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (minute >= 0 && minute < 59)
                sb.Append(minute.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (second >= 0 && second < 59)
                sb.Append(second.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            sb.Append("00");
            return sb.ToString();
        }

        /// <summary>
        /// Converte la stringa ricevuta in un DateTime con indicazione del DST
        /// </summary>
        /// <param name="cosemString">OCTET STRING SIZE(12) formattato come da BlueBook 4.1.6.1</param>
        /// <returns>ClockValue completo, se il GMT è indefinito lo setta a 0</returns>
        public static ClockValue CosemOctetStringToClockValue(string cosemString)
        {
            ClockValue cvResult = new ClockValue();
            //Orario
            cvResult.When = CosemOctetStringToDateTime(cosemString);
            if (cvResult.When == DateTime.MaxValue)
                return null;
            //DST
            int iClockStatus = int.Parse(cosemString.Substring(22, 2), NumberStyles.HexNumber);
            cvResult.IsLegal = (iClockStatus & 0x80) != 0;
            //GMT
            short sDeviation = CosemHexStringToShort(cosemString.Substring(18, 4));

            if (sDeviation != NOT_SPECIFIED_DLMS_DEVIATION) // 0x8000
            {
                if (sDeviation == NOT_SPECIFIED_DLMS_DEVIATION_NOT_STANDARD)  //0xFFFF
                {
                    cvResult.Gmt = NOT_SPECIFIED_GMT_DEVIATION;
                    return cvResult;
                }
                cvResult.Gmt = (sbyte)(sDeviation / 60);
                if (cvResult.IsLegal)   //Introdotto per conformità allo standard DLMS (blueBook pag 42)
                    cvResult.Gmt--;
            }
            else
            {
                cvResult.Gmt = NOT_SPECIFIED_GMT_DEVIATION;
            }
            return cvResult;
        }

        /// <summary>
        /// Converte l'array di byte ricevuto
        /// </summary>
        /// <param name="cosemString">OCTET STRING SIZE(12) formattato come da BlueBook 4.1.6.1</param>
        /// <returns>ClockValue completo, se il GMT è indefinito lo setta a -127</returns>
        public static ClockValue CosemOctetStringToClockValue(byte[] cosemData)
        {
            ClockValue cvResult = new ClockValue();
            //Orario
            int iAnno = (int)(cosemData[0]) * 256 + cosemData[1],
                iMese = cosemData[2],
                iGiorno = cosemData[3],
                iOra = cosemData[5],
                iMinuto = cosemData[6],
                iSecondo = cosemData[7];
            if (!CalendarHelper.IsAValidDate(iAnno, iMese, iGiorno, iOra, iMinuto, iSecondo))
                return null;
            cvResult.When = new DateTime(iAnno, iMese, iGiorno, iOra, iMinuto, iSecondo);
            //DST
            cvResult.IsLegal = (cosemData[11] & 0x80) != 0;
            //GMT
            short sDeviation = (short)((short)(cosemData[9]) * 256 + cosemData[10]);

            if (sDeviation != NOT_SPECIFIED_DLMS_DEVIATION) // 0x8000
            {
                if (sDeviation == NOT_SPECIFIED_DLMS_DEVIATION_NOT_STANDARD)  //0xFFFF
                {
                    cvResult.Gmt = NOT_SPECIFIED_GMT_DEVIATION;
                    return cvResult;
                }
                cvResult.Gmt = (sbyte)(sDeviation / 60);
                if (cvResult.IsLegal)   //Introdotto per conformità allo standard DLMS (blueBook pag 42)
                    cvResult.Gmt--;
            }
            else
            {
                cvResult.Gmt = NOT_SPECIFIED_GMT_DEVIATION;
            }
            return cvResult;
        }

        public static DateTime CosemOctetStringToClockValueDate(byte[] cosemData)
        {
            ClockValue cv = CosemOctetStringToClockValue(cosemData);
            if (cv != null)
                return cv.When;
            return DateTime.MaxValue;
        }

        /// <summary>
        /// Converte la stringa ricevuta in un DateTime
        /// </summary>
        /// <param name="cosemString">OCTET STRING SIZE(12) formattato come da BlueBook 4.1.6.1</param>
        /// <returns>Data e ora senza riferimenti al DST o al GMT</returns>
        public static DateTime CosemOctetStringToDateTime(string cosemString) //Simone//Quanto ritornato è formalmente sbagliato: nell'offset c'è indicato quanto serve per ottenere un tempo UTC!
        {
            //I metodi TryParse e isAValidDate dovrebbero impedire il sollevarsi di eccezioni ma per tranquillità mantengo il try-catch
            try
            {
                int iAnno, iMese, iGiorno, iOra, iMinuto, iSecondo;
                if (int.TryParse(cosemString.Substring(0, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iAnno) &&
                    int.TryParse(cosemString.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iMese) &&
                    int.TryParse(cosemString.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iGiorno) &&
                    int.TryParse(cosemString.Substring(10, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iOra) &&
                    int.TryParse(cosemString.Substring(12, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iMinuto) &&
                    int.TryParse(cosemString.Substring(14, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iSecondo))
                {
                    if (CalendarHelper.IsAValidDate(iAnno, iMese, iGiorno, iOra, iMinuto, iSecondo))
                    {
                        return new DateTime(iAnno, iMese, iGiorno, iOra, iMinuto, iSecondo);
                    }
                }
            }
            catch (Exception ex)
            {
                // Gabriele: device sends events with strange date values (e.g. year 2050 or 65535)
                // bugfix to avoid error while parsing                
                LoggerManager.Error($"Exception {ex.Message}", ex);
            }
            LoggerManager.Warn($"Conversion error in COSEM string '{cosemString}' (DataType: DateTime)");
            return DateTime.MaxValue;
        }

        public static DateTime CosemOctetStringToDateTime(byte[] cosemOctectString)
        {
            switch (cosemOctectString.Length)
            {
                case 6:
                    return CosemOctetStringToDateTimeShortArray(cosemOctectString);
                case 12:
                    return CosemOctetStringToClockValueDate(cosemOctectString);
                default:
                    throw new InvalidOperationException($"Invalid length {cosemOctectString.Length} for dateTime byte array.");
            }
        }

        private static DateTime CosemOctetStringToDateTimeShortArray(byte[] cosemOctectString)
        {
            try
            {
                if (cosemOctectString.Length > 6)
                    throw new InvalidOperationException($"Invalid length for dateTime byte array: Received {cosemOctectString.Length} expected 6");

                if (CalendarHelper.IsAValidDate(cosemOctectString[0], cosemOctectString[1], cosemOctectString[2], cosemOctectString[3], cosemOctectString[4], cosemOctectString[5]))
                {
                    return new DateTime(cosemOctectString[0], cosemOctectString[1], cosemOctectString[2], cosemOctectString[3], cosemOctectString[4], cosemOctectString[5]);
                }
            }
            catch (Exception ex)
            {
                // Gabriele: device sends events with strange date values (e.g. year 2050 or 65535)
                // bugfix to avoid error while parsing                
                LoggerManager.Error($"Exception {ex.Message}", ex);
            }
            //LoggerManager.Warn("Conversion error in COSEM string '{0}' (DataType: DateTime)", cosemString);
            return DateTime.MaxValue;
        }

        //Attenzione questo metodo accetta anche orari di 27 ore, 84 minuti e 725 secondi ... giusto per fare un esempio
        public static TimeSpan CosemOctetStringToTime(byte[] cosem)
        {
            if (cosem.Length != 4 || cosem.Any(t => t == 255))
            {
                LoggerManager.Warn($"Conversion error in COSEM string '{StringByteHelper.ByteArrayToString(cosem)}' (DataType: Time)");
                return TimeSpan.MaxValue;
            }
            return TimeSpan.FromHours(cosem[0]) + TimeSpan.FromMinutes(cosem[1]) + TimeSpan.FromSeconds(cosem[2]) + TimeSpan.FromMilliseconds(cosem[3] * 10);
        }

        public static DateTime CosemOctetStringToDate(byte[] cosem)
        {
            if (cosem.Length != 5)
            {
                LoggerManager.Warn($"Conversion error in COSEM string '{StringByteHelper.ByteArrayToString(cosem)}' (DataType: Date)");
                return DateTime.MaxValue;
            }
            try
            {
                return new DateTime(cosem[0] * 256 + cosem[1], cosem[2], cosem[3]); //,0,0,0, DateTimeKind.Utc);
            }
            catch (Exception)
            {
                LoggerManager.Warn($"Conversion error in COSEM string '{StringByteHelper.ByteArrayToString(cosem)}' (DataType: Date)");
                return DateTime.MaxValue;
            }
        }

        /// <summary>
        /// Funzione di servizio per passare da stringa di '1' e '0' ad un array di boolean
        /// </summary>
        /// <param name="bitString">Sequenza di '1' e '0'</param>
        /// <returns>Il primo bit della stringa è il bit di ordine 0 dell'array</returns>
        public static bool[] CosemBitStringToArray(string bitString)
        {
            int size = bitString.Length;
            bool[] Result = new bool[size];
            for (int i = 0; i < size; i++)
            {
                Result[i] = (bitString[i] == '1');
            }
            return Result;
        }
        /// <summary>
        /// Converte la sequenza di '1' e '0' raggruppandoli in un array di byte. Se la sequenza non contiene un numero esatto di byte
        /// (la lunghezza non è un multiplo di 8) la stringa subisce un padding di '0'
        /// Versione adattata all'array di bool
        /// </summary>
        /// <param name="bitString">Sequenza di '1' e '0'</param>
        /// <returns>Il primo bit della stringa è il bit di ordine 0 e di indice 0 dell'array ritornato</returns>
        public static byte[] CosemBitStringToBytes_LittleEndian(bool[] bitString)
        {
            int nBytes = ((bitString.Length - 1) >> 3) + 1;
            byte[] Result = new byte[nBytes];
            for (int i = 0; i < bitString.Length; i++)
            {
                if (bitString[i])
                    Result[i >> 3] |= (byte)(1 << (i & 0x07));
            }
            return Result;
        }


        /// <summary>
        /// Converte la sequenza di '1' e '0' raggruppandoli in un array di byte. Se la sequenza non contiene un numero esatto di byte
        /// (la lunghezza non è un multiplo di 8) la stringa subisce un padding di '0'
        /// </summary>
        /// <param name="bitString">Sequenza di '1' e '0'</param>
        /// <returns>Il primo bit della stringa è il bit di ordine 0 e di indice 0 dell'array ritornato</returns>
        public static byte[] CosemBitStringToBytes_LittleEndian(string bitString)
        {
            //i BIT si succedono in little endian nella stringa
            bitString = new string(bitString.ToCharArray().Reverse().ToArray()); //se inverto l'array il primo bit della stringa finisce nell'ultimo byte dell'array
            return CosemBitStringToBytes_BigEndian(bitString);
        }

        /// <summary>
        /// Converte la sequenza di '1' e '0' raggruppandoli in un array di byte. Se la sequenza non contiene un numero esatto di byte
        /// (la lunghezza non è un multiplo di 8) la stringa subisce un padding di '0'
        /// </summary>
        /// <param name="bitString">Sequenza di '1' e '0'</param>
        /// <returns>L'ultimoo bit della stringa è il bit di ordine 0 e di indice 0 dell'array ritornato</returns>
        public static byte[] CosemBitStringToBytes_BigEndian(string bitString)
        {
            //i BIT si succedono in Big Endian Format nella stringa
            int numOfBytes = bitString.Length >> 3;                     //         / 8;
            int iResto = bitString.Length - (numOfBytes << 3);          //Dovrebbe essere più veloce dell'operazione di modulo
            if (iResto != 0)
            {
                numOfBytes++;
                bitString = new string('0', 8 - iResto) + bitString;    //Padding della stringa
            }
            byte[] result = new byte[numOfBytes];
            for (int i = 0; i < numOfBytes; ++i)
            {
                result[numOfBytes - i - 1] = Convert.ToByte(bitString.Substring(i << 3, 8), 2); //I byte vengono memorizzati in ordine inverso nell'array
            }
            return result;
        }

        /// <summary>
        /// Converte la stringa passata in un Int16 in BigEndian
        /// La stringa deve essere della lunghezza esatta di 4 caratteri (2 byte)
        /// </summary>
        /// <param name="hex">Stringa di 4 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static int CosemHexStringToInt16(string hex)
        {
            byte[] bytes = StringByteHelper.StringToByteArray(hex);
            Array.Reverse(bytes);
            int value = BitConverter.ToInt16(bytes, 0);
            return value;
        }

        /// <summary>
        /// Converte la stringa passata in un float in BigEndian
        /// La stringa deve essere della lunghezza esatta di 8 caratteri (4 byte)
        /// </summary>
        /// <param name="hex">Stringa di 8 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static float CosemHexStringToFloat(string hex)
        {
            byte[] bytes = StringByteHelper.StringToByteArray(hex);
            Array.Reverse(bytes);
            float value = BitConverter.ToSingle(bytes, 0);
            return value;
        }

        /// <summary>
        /// Converte la stringa passata in un double in BigEndian
        /// La stringa deve essere della lunghezza esatta di 16 caratteri (8 byte)
        /// </summary>
        /// <param name="hex">Stringa di 16 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static double CosemHexStringToDouble(string hex)
        {
            byte[] bytes = StringByteHelper.StringToByteArray(hex);
            Array.Reverse(bytes);
            double value = BitConverter.ToDouble(bytes, 0);
            return value;
        }

        /// <summary>
        /// Converte la stringa passata in un UInt in BigEndian
        /// La stringa non deve superare la lunghezza di 8 caratteri (4 byte)
        /// </summary>
        /// <param name="hex">Stringa di max 8 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static uint CosemHexStringToUint(string hex)
        {
            return uint.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converte la stringa passata in un Int in BigEndian
        /// La stringa non deve superare la lunghezza di 8 caratteri (4 byte)
        /// </summary>
        /// <param name="hex">Stringa di max 8 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static int CosemHexStringToInt(string hex)
        {
            return int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converte la stringa passata in un bYTE in BigEndian
        /// La stringa non deve superare la lunghezza di 2 caratteri (1 byte)
        /// </summary>
        /// <param name="hex">Stringa di max 2 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static byte CosemHexStringToByte(string hex)
        {
            return byte.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converte la stringa passata in un sbyte in BigEndian
        /// La stringa non deve superare la lunghezza di 2 caratteri (1 byte)
        /// </summary>
        /// <param name="hex">Stringa di max 2 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static sbyte CosemHexStringToSignedByte(string hex)
        {
            return sbyte.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converte la stringa passata in un short in BigEndian
        /// La stringa non deve superare la lunghezza di 4 caratteri (2 byte)
        /// </summary>
        /// <param name="hex">Stringa di max 4 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static short CosemHexStringToShort(string hex)
        {
            return short.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converte la stringa passata in un ushort in BigEndian
        /// La stringa non deve superare la lunghezza di 4 caratteri (2 byte)
        /// </summary>
        /// <param name="hex">Stringa di max 4 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static ushort CosemHexStringToUshort(string hex)
        {
            return ushort.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converte la stringa passata in un long in BigEndian
        /// La stringa non deve superare la lunghezza di 16 caratteri (8 byte)
        /// </summary>
        /// <param name="hex">Stringa di max 16 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static long CosemHexStringToLong(string hex)
        {
            return long.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converte la stringa passata in un ulong in BigEndian
        /// La stringa non deve superare la lunghezza di 16 caratteri (8 byte)
        /// </summary>
        /// <param name="hex">Stringa di max 16 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static ulong CosemHexStringToUlong(string hex)
        {
            return ulong.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converte la stringa passata in un bool
        /// La stringa non deve superare la lunghezza di 8 caratteri (4 byte) ma dovrebbe essere di 2 soli (1 byte)
        /// </summary>
        /// <param name="hex">Stringa di max 8 caratteri esadecimali</param>
        /// <returns>Il valore convertito</returns>
        public static bool CosemHexStringToBool(string hex)
        {
            return int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture) != 0;
        }

        public static string CosemBitStringToBitstring(string hex)
        {
            return hex; // TODO(Gabriele): implementare
        }

        public static string CosemHexStringToString(string hex, DlmsDataType dataType)
        {
            try
            {
                switch (dataType)
                {
                    case DlmsDataType.OctetString:
                        //return HexToChars(hex);   <-- un OctetString potrebbe contenere dei valori che NON sono rappresentabili come caratteri, questa conversione va bene per il tipo 'VisibleString'
                        return hex;                 //<-- Questa conversione dovrebbe ritornare un array di byte ma come li metto in formato stringa? Lascio la stringa così com'è.
                    case DlmsDataType.VisibleString:
                        return StringByteHelper.DecodeOctetStringAsAsciiString(hex, false);
                    case DlmsDataType.Bcd:
                    case DlmsDataType.Integer:
                        return CosemHexStringToSignedByte(hex).ToString();
                    case DlmsDataType.Long:
                        return CosemHexStringToShort(hex).ToString();
                    case DlmsDataType.DoubleLong:
                        return CosemHexStringToInt(hex).ToString();
                    case DlmsDataType.Long64:
                        return CosemHexStringToLong(hex).ToString();
                    case DlmsDataType.Unsigned:
                        return CosemHexStringToByte(hex).ToString();
                    case DlmsDataType.LongUnsigned:
                        return CosemHexStringToUshort(hex).ToString();
                    case DlmsDataType.DoubleLongUnsigned:
                        return CosemHexStringToUint(hex).ToString();
                    case DlmsDataType.Long64Unsigned:
                        return CosemHexStringToUlong(hex).ToString();
                    case DlmsDataType.DateTime:
                        return CosemOctetStringToDateTime(hex).ToString();
                    case DlmsDataType.Bool:
                        return CosemHexStringToBool(hex).ToString();
                    case DlmsDataType.BitString:
                        return CosemBitStringToBitstring(hex);
                    case DlmsDataType.Float32:
                        return CosemHexStringToFloat(hex).ToString();
                    case DlmsDataType.Enum:
                        return CosemHexStringToUlong(hex).ToString();
                    default:
                        throw new NotImplementedException("DlmsDataType not yet supported");
                }
            }
            catch (NotImplementedException)
            {
                throw;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Conversion error in COSEM string {hex} (DataType: {dataType})", ex);
                return string.Empty;
            }
        }

        #region Tools

        //I metodo sottostanti hanno zero References: Sono i duplicati di altrettanti metodi
        //presi dal Dlms_DataManager spesso anche gli originali avevalo zero references.
        //Li lascio perchè potrebbero essere utili per stampe di log o altro.

        private static string FloatStringToHexString(string floatString)
        {
            float f = float.Parse(floatString);
            return FloatToHexString(f);
        }

        public static string FloatToHexString(float fValue)
        {
            byte[] b = BitConverter.GetBytes(fValue);
            Array.Reverse(b);
            return StringByteHelper.ByteArrayToString(b);
        }

        public static string DoubleToHexString(double dValue)
        {
            byte[] b = BitConverter.GetBytes(dValue);
            Array.Reverse(b);
            return StringByteHelper.ByteArrayToString(b);
        }

        /// <summary>
        /// Conversione di un indirizzo IP in un UInt32. Il primo byte dell'IP deve essee il byte più significativo dell'UInt32
        /// </summary>
        /// <param name="ipAddress">Indirizzo da convertire nel classico formato x.x.x.x</param>
        /// <returns>0 nel caso di errore nel parsing dell'indirizzo</returns>
        public static uint ConvertIPToUInt(string ipAddress)
        {
            if (IPAddress.TryParse(ipAddress, out IPAddress ip))
            {
                byte[] bytes = ip.GetAddressBytes();

                return (uint)((bytes[0] << 24) | (bytes[1] << 16) | (bytes[2] << 8) | bytes[3]);
            }
            else
                return 0;
        }

        public static ulong BuildLogicalNameAndAttrIdFromString(string ln, out string strObjId, out DlmsAttributeId attrId)
        {
            bool formatOk = false;
            ulong retVal = 0;
            DlmsAttributeId dlmsAttrId = DlmsAttributeId.Attr2;
            string strToParse = ln;
            if (ln.IndexOf(':') != -1)
            {
                string[] tmp = ln.Split(':');
                if (tmp.Length == 2)
                {
                    strToParse = tmp[0];
                    bool parsed = byte.TryParse(tmp[1], out byte byteAttrId);
                    if (parsed && byteAttrId > 0 && Enum.IsDefined(typeof(DlmsAttributeId), byteAttrId))
                    {
                        dlmsAttrId = (DlmsAttributeId)Enum.ToObject(typeof(DlmsAttributeId), byteAttrId);
                        formatOk = true;
                    }
                }
            }
            else
            {
                formatOk = true;
            }

            if (formatOk)
            {
                retVal = BuildLogicalNameFromString(strToParse);
            }
            strObjId = strToParse;
            attrId = dlmsAttrId;
            return retVal;
        }

        /// <summary>
        /// Codifica un numero (di solito corrispondente ad un ObjectID) in formato ulong.
        /// </summary>
        /// <param name="ln">Stringa di 6 valori separati da ; in decimale BigEndian</param>
        /// <returns></returns>
        public static ulong BuildLogicalNameFromString(string ln)
        {
            string[] tmp = ln.Split(';');
            ulong result = 0;
            for (int i = 0; i < tmp.Length; i++)
            {
                byte tmpInt = byte.Parse(tmp[i]);
                result = (result << 8) | tmpInt;
            }
            return result;
        }

        /// <summary>
        /// Codifica un numero (di solito corrispondente ad un ObjectID) in formato stringa. I valori dei singoli componenti sono espressi in decimali
        /// separati da ';' in formato BigEndian
        /// Non viene usata la BitConvert perchè utilizza il formato LittleEndian
        /// </summary>
        /// <param name="ln">Numero da scomporre</param>
        /// <returns>Stringa di 6 valori separati da ';'</returns>
        public static string BuildStringFromLogicalName(ulong ln)
        {
            string[] sParts = new string[6];
            for (int i = 5; i >= 0; i--)
            {
                sParts[i] = ((byte)ln).ToString();
                ln = ln >> 8;
            }
            return string.Join(";", sParts);
        }

        #endregion Tools

        #endregion

        #region  Scaler Elettrici

        //Inseriti qui perchè i DataManager degli elettrici DLMS derivano direttamente da Dlms_DataManager
        public class Scalers
        {
            public sbyte LoadProfile;
            public sbyte Totalizzatori;
            public sbyte Massimi;

            public Scalers(sbyte LP, sbyte Tot, sbyte Max)
            {
                LoadProfile = LP;
                Totalizzatori = Tot;
                Massimi = Max;
            }
        }

        public void SetScaler(sbyte LP, sbyte Tot, sbyte Max)
        {
            UnityConverter = new Scalers(LP, Tot, Max);
        }

        public void SetScaler(sbyte LP)
        {
            UnityConverter = new Scalers(LP, 0, 0);
        }

        public double? ApplyTotalizzatori(double? value)
        {
            if (UnityConverter.Totalizzatori != 0)
            {
                return value * Math.Pow(10, UnityConverter.Totalizzatori);
            }
            return value;
        }

        public double? ApplyMassimi(double? value)
        {
            if (UnityConverter.Massimi != 0)
            {
                return value * Math.Pow(10, UnityConverter.Massimi);
            }
            return value;
        }

        /// <summary>
        /// Imposta il corretto scaler letto direttamente dal dispositivo
        /// </summary>
        /// <param name="elemento"></param>
        protected void SetCorrectScaler(DlmsProfileElement elemento)
        {
            foreach (CapturedEntityDescriptor CD in elemento.CapturedEntity)
            {
                switch (CD.Grandezza)
                {
                    case OutType.EP_15:
                    case OutType.EQInd_15:
                    case OutType.EQexpCap_15:
                    case OutType.EPexp_15:
                    case OutType.EQCap_15:
                    case OutType.EQexpInd_15:
                        CD.Scaler = UnityConverter.LoadProfile;
                        break;
                    case OutType.EEA_m:
                    case OutType.EERInd_m:
                    case OutType.EERCap_m:
                    case OutType.EEAexp_m:
                    case OutType.EERexpCap_m:
                    case OutType.EERexpInd_m:
                    case OutType.Tot_EP_pf:
                    case OutType.Tot_EQInd_pf:
                    case OutType.Tot_EQexpCap_pf:
                    case OutType.Tot_EPexp_pf:
                    case OutType.Tot_EQCap_pf:
                    case OutType.Tot_EQexpInd_pf:
                    case OutType.Tot_EP_Curr:
                    case OutType.Tot_EPexp_Curr:
                    case OutType.Tot_EQInd_Curr:
                    case OutType.Tot_EQCap_Curr:
                    case OutType.Tot_EQexpInd_Curr:
                    case OutType.Tot_EQexpCap_Curr:
                        CD.Scaler = UnityConverter.Totalizzatori;
                        break;
                    case OutType.EMaxP_m:
                    case OutType.EMaxPexp_m:
                        CD.Scaler = UnityConverter.Massimi;
                        break;
                }
            }
        }

        #endregion
    }

    public class DlmsPostProcessUnitTnv
    {
        public readonly DlmsBaseRequestData Request;
        public readonly DlmsReceivedData dlmsReceivedData;
        public DlmsPostProcessUnitTnv(DlmsBaseRequestData Request, DlmsReceivedData dlmsReceivedData)
        {
            this.Request = Request;
            this.dlmsReceivedData = dlmsReceivedData;
        }
    }

}
