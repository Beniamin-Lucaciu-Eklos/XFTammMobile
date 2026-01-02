using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpp4_Samgas_SSM_DataManager : Dlms_UNITSpp4_Samgas_DataManager
    {

        public readonly static DlmsProfileElement Daily_SSM_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day_SSM, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,  DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLong),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.OctetString),
        });

        public readonly static DlmsProfileElement Daily_SSM_ProfileElement_V2 = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day_SSM, new CapturedEntityDescriptor[]
{
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,            DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,        DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g,       DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,            DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(GetDailyStatistics(),     OutType.DailyStatistics, OutType.P_avg_g,  DlmsDataType.Structure),
        });


        public readonly static DlmsProfileElement UNITShour_ProfileElementSSM = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour_FiorentiniSSM, new CapturedEntityDescriptor[]
       {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vb_h,         OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.P_h,              OutType.None,      DlmsDataType.DoubleLong),
            new CapturedEntityDescriptor(OutType.T_h,              OutType.T_h,       DlmsDataType.DoubleLongUnsigned),

       });


        private static DlmsProfileElement GetDailyStatistics()
        {
            return new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.DailyStatistics, new CapturedEntityDescriptor[]
            {
                new CapturedEntityDescriptor(OutType.P_avg_g,            OutType.None,      DlmsDataType.DoubleLong),
                new CapturedEntityDescriptor(OutType.P_std_g,            OutType.None,      DlmsDataType.DoubleLong),
                new CapturedEntityDescriptor(OutType.P_max_g,            OutType.None,      DlmsDataType.DoubleLong),
                new CapturedEntityDescriptor(OutType.P_min_g,            OutType.None,      DlmsDataType.DoubleLong),
                new CapturedEntityDescriptor(OutType.T_avg_g,            OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.T_std_g,            OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.T_max_g,            OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.T_min_g,            OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.Qbc_avg_g,          OutType.None,      DlmsDataType.DoubleLongUnsigned),
                new CapturedEntityDescriptor(OutType.Qbc_std_g,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
                new CapturedEntityDescriptor(OutType.Qbc_max_g,          OutType.None,      DlmsDataType.DoubleLongUnsigned),
                new CapturedEntityDescriptor(OutType.Qbc_min_g,          OutType.None,      DlmsDataType.DoubleLongUnsigned),
                new CapturedEntityDescriptor(OutType.GU_avg_g,           OutType.None,      DlmsDataType.Unsigned),
                new CapturedEntityDescriptor(OutType.GU_std_g,           OutType.None,      DlmsDataType.Unsigned),
                new CapturedEntityDescriptor(OutType.GU_max_g,           OutType.None,      DlmsDataType.Unsigned),
                new CapturedEntityDescriptor(OutType.GU_min_g,           OutType.None,      DlmsDataType.Unsigned),
                new CapturedEntityDescriptor(OutType.GD_avg_g,           OutType.None,      DlmsDataType.Unsigned),
                new CapturedEntityDescriptor(OutType.GD_std_g,           OutType.None,      DlmsDataType.Unsigned),
                new CapturedEntityDescriptor(OutType.GD_max_g,           OutType.None,      DlmsDataType.Unsigned),
                new CapturedEntityDescriptor(OutType.GD_min_g,           OutType.None,      DlmsDataType.Unsigned),
                new CapturedEntityDescriptor(OutType.SS_avg_g,           OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.SS_std_g,           OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.SS_max_g,           OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.SS_min_g,           OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.Umu_error_g,        OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.None,               OutType.None,      DlmsDataType.OctetString)
            });
        }

        public Dlms_UNITSpp4_Samgas_SSM_DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, DeviceFirmwareVersion Version, bool HandleStat, DeviceParameters Parameters) //, int sla)
            : base(OFG, RemoteZone, Version)
        {                  
            GetActualDBases(HandleStat);
            ActualLogSources.Clear();
            ActualLogSources.Insert(DlmsObjectId.EventLogMetSsm, LogSource.metrological);
            ActualLogSources.Insert(DlmsObjectId.EventLogAlarmSsm, LogSource.metrological_alarm);
            ActualLogSources.Insert(DlmsObjectId.EventLogEarthQuakeSsm, DlmsObjectId.Event_Counter_for_EarthQuake_log, LogSource.commparameter); //EarthQuake log = 4

            SetDiagConverter(SSMDiagConverter);
            InternalDeviceParameters = Parameters;
        }

        //Puntatore ai DeviceParameters in anagrafica, serve per poter aggiornare le TraceMeasure da dentro il DataManager
        DeviceParameters InternalDeviceParameters;

        public const double Scaler = 0.1; //Per tutti i volumi dell'SSM lo scaler é 10^-1 

        /// Converte il valore double in m3. Potrebbe tener conto di conversioni da un sistema di misura ad un altro
        /// </summary>
        /// <param name="Value"></param>
        /// <returns></returns>
        protected override double ConvertToM3(double Value)
        {
            //Qbc_curr: SCALER (155) cu ft/ h [volume flux: cubic foot per hour]
            //double FromFt3ToM3 = 0.02831684659;
            //[11:54] Federico Avellina
            //Il valore del volume inviato a fine giorno gas è x * (10 ^ -1) CF oppure x * (10 ^ -3) CCF
            //Inoltre le CF riportano litri quindi il coefficiente deve essere moltiplicato per mille
            //From dFt3_To_L = FromFt3ToM3 * 1000 / 10;

            //Il dato è quello letto direttamente dal meter quindi sono ft3 (cubi feet) / 10
            // Se leggo 123 il dato è 12,3 ft3  ->  12,3 * 28.31684659 litri = 12,3 * 0.02831684659 m3
            //Quindi 123 * 0,002831684659 -> m3 

            return (Value * SACUtils.FromFt3ToL / 1000.0) * Scaler;
        }

        /// <summary>
        /// Corrispondenza tra i bit della diagnostica ed i MeterDiag
        /// </summary>
        private MeterDiag?[] SSMDiagConverter = new MeterDiag?[] {
            MeterDiag.Disallineamento_clock,           //B0
            MeterDiag.Registro_eventi_pieno,           //B1
            MeterDiag.Registro_eventi_90,              //B2
            MeterDiag.Algoritmo_in_errore,             //B3
            MeterDiag.Allarme_generico,                //B4
            MeterDiag.Portata_contatore_fuori_limite,  //B5 Errore portata: rilevato overflow oppure flusso inverso
            MeterDiag.Allarme_hardware,                //B6 Errore di memoria
            MeterDiag.Errore_bit_UNITS,                //B7 copia bit meno significativo del registro (device status)
            MeterDiag.Low_battery,                     //B8
            MeterDiag.Livello_batteria_Critico,        //B9 livello batt critico
            MeterDiag.Tampering,                       //B10
            MeterDiag.Aria_Rilevata,                   //B11  SSM custom: Air in gas pipe
            MeterDiag.Perdita_rilevata,                //B12 diversi possibili problemi alla valvola
            MeterDiag.Sincronizzazione_In_Corso,       //B13
            MeterDiag.Pressione_fuori_range,           //B14 SSM custom: pressure error
            MeterDiag.Evento_Terremoto,                //B15 SSM custom: EarthQuake event
        };


        public void GetActualDBases(bool HandleStat)
        {
            ActualDBases = new DlmsDBasess(); //Serve per ripulire i profile delle classi padre
            if (HandleStat)
                ActualDBases.Add(Daily_SSM_ProfileElement_V2);
            else
                ActualDBases.Add(Daily_SSM_ProfileElement);
        }

        /// <summary>
        /// Estrazione di misure provenienti da richieste specifiche per ogni implementazione.
        /// Viene invocata quando sono rilevate PostProcessUnits non riferibili ai DBases
        /// </summary>
        /// <param name="sIDTLT">Stringa per log</param>
        /// <param name="item">Struttura da elaborare</param>
        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnit item)
        {
            DBStandardExtraction(sIDTLT, UNITShour_ProfileElementSSM, item);
        }


        protected void StoreCF03(CompactFrames.DataPush compactFrame, DateTime communicationTimestamp)
        {
            //Il nome UtcLoadProfileTimestamp è fuorviante, in effetti è un remote
            DateTime tmpRemote = (compactFrame as CompactFrames.DataPush_CF97).UtcLoadProfileTimestamp;

            DateTime tmpUTC = BaseTime.ConvertRemoteToUTC(tmpRemote).AddHours(1);

            bool ReceivedAmbiguousDate = false;
            int j = 0;
            for (int i = 24; i >= 0; i--)
            {
                if (compactFrame.ConsumiOrari[i].HasValue)
                {
                    DateTime slotUTC = tmpUTC + TimeSpan.FromHours(j);
                    DateTime slotR;
                    slotR = BaseTime.ConvertUTCToRemoteTime(slotUTC);

                    //Al secondocampione ambiguo sommo 1 secondo per distinguerlo dall'altro e mantenerlo in ordine d'arrivo
                    if (BaseTime.Remote.IsAmbiguousTime(slotR))
                    {
                        if (ReceivedAmbiguousDate)
                            slotR = slotR.AddSeconds(1);
                        else
                            ReceivedAmbiguousDate = true;                        
                    }              
                    GotMeasure(slotR, GetOutType(MeasureType.HourlyFlowrate), ConvertToM3(compactFrame.ConsumiOrari[i].Value), compactFrame.DiagnosticaOraria[i] ?? 0, communicationTimestamp);
                }
                j++;
            }
        }

        protected void StoreCF02(CompactFrames.DataPush compactFrame, DateTime communicationTimestamp)
        {
            //Il nome UtcLoadProfileTimestamp è fuorviante, in effetti è un remote
            DateTime tmpRemote = (compactFrame as CompactFrames.DataPush_CF97).UtcLoadProfileTimestamp;

            DateTime tmp = BaseTime.ConvertRemoteToUTC(tmpRemote);
            bool NotReceivedAmbiguousDate = true;

            for (int i = 0; i < compactFrame.ConsumiOrari.Length; i++)
                if (compactFrame.ConsumiOrari[i].HasValue)
                {
                    DateTime slotUTC = tmp - TimeSpan.FromHours(i);
                    DateTime slotR;
                    slotR = BaseTime.ConvertUTCToRemoteTime(slotUTC);

                    if (BaseTime.Remote.IsAmbiguousTime(slotR) && NotReceivedAmbiguousDate)
                    {
                        NotReceivedAmbiguousDate = false;
                        slotR = slotR.AddSeconds(1);
                    }             
                    GotMeasure(slotR, GetOutType(MeasureType.HourlyFlowrate), ConvertToM3(compactFrame.ConsumiOrari[i].Value), compactFrame.DiagnosticaOraria[i] ?? 0, communicationTimestamp);
                }
        }


        /// <summary>
        /// Versione più complicata che gestisce il DST
        /// </summary>
        /// <param name="compactFrame"></param>
        /// <param name="communicationTimestamp"></param>
        protected override void StoreCF97(CompactFrames.DataPush compactFrame, DateTime communicationTimestamp)
        {
            if (compactFrame is CompactFrames.DataPush_CF03)
                StoreCF03(compactFrame, communicationTimestamp);
            else
                StoreCF02(compactFrame, communicationTimestamp);           
        }

        protected override bool FixDstStartInvalid(MeterTrace mt)
        {
            return true;
        }

        /// <summary>
        /// Crea i consumi a partire dai totalizzatori,
        /// </summary>
        /// <param name="sr"></param>
        protected override void CreateDemandsFromTotalizer(IStrategyResult sr)
        {
            MeasureDescriptor[] TotalizersForDemands = MeasuresContainer.Where(md => md.Grandezza==OutType.Tot_Vb_h).OrderBy(t => t.Timestamp_R).ToArray();
            List<MeasureDescriptor> LocalMeasuresContainer = new List<MeasureDescriptor>();

            for (int i = 1; i < TotalizersForDemands.Length; i++)
            {
                double Demand = TotalizersForDemands[i].Valore - TotalizersForDemands[i - 1].Valore;
                LocalMeasuresContainer.Add(CreateMeasureDescriptor(OutType.Qb_h, TotalizersForDemands[i].Timestamp_R, Demand));
            }

            UpdateTraceMeasure(LocalMeasuresContainer, sr.IDTLT);

            //Inserimento nel MeasureContainer per successiva aggregazione
            AcquireMeasures(LocalMeasuresContainer);
        }

        /// <summary>
        /// Aggiorna le traceMeasure con i valori in LocalMeasuresContainer
        /// Se già presenti li rimuove da LocalMeasuresContainer
        /// </summary>
        /// <param name="LocalMeasuresContainer"></param>
        /// <param name="Idtlt"></param>
        private void UpdateTraceMeasure(List<MeasureDescriptor> LocalMeasuresContainer, string Idtlt)
        {
            TimeSpan OneHour = TimeSpan.FromHours(1);

            foreach (var item in LocalMeasuresContainer.GroupBy(t => (BaseTime.ConvertRemoteToConventionalTime(t.Timestamp_R) - OneHour).Date))
            {
                int x = item.Count();
                if (InternalDeviceParameters.MeasureAcquired(OutType.Qb_h, item.Key))
                    LoggerManager.Debug($"ID {Idtlt} - Acquired {x} measure {OutType.Qb_h} for {item.Key}");
                else
                {
                    LoggerManager.Debug($"ID {Idtlt} - Skipping {x} already known {OutType.Qb_h} measure for {item.Key}");
                    foreach (MeasureDescriptor md in item)
                    {
                        LocalMeasuresContainer.Remove(md);
                    }
                }
            }
        }


        MeasureDescriptor CreateMeasureDescriptor(OutType Type, DateTime Timestamp, double Valore)
        {
           return  new MeasureDescriptor() { Valore = Valore, Grandezza = Type, Timestamp_R = Timestamp, Fascia = 0, Check = ValidityCheck.Ok };
        }
        protected override List<MeasureDescriptor> AutoEstrazioneValori(CapturedEntityDescriptor[] elemento, XmlNodeList nodeList, DateTime dtTimeStamp_R, ValidityCheck vStato)
        {
            List<MeasureDescriptor> result = base.AutoEstrazioneValori(elemento, nodeList, dtTimeStamp_R, vStato);

            // Non voglio applicare le conversioni USA per la struttura delle DailyStatistics, 
            // lo faccio alla fine di tutta l'estrazione altrimenti vengono fatte due volte
            if (elemento.Length < 26)
            {
                foreach (MeasureDescriptor MD in result)
                {
                    switch (MD.Grandezza)
                    {
                        case OutType.Tot_Vb_g:
                        case OutType.Tot_Vme_g:
                        case OutType.Tot_Vb_h:
                        case OutType.Qbc_avg_g:
                        case OutType.Qbc_std_g:
                        case OutType.Qbc_max_g:
                        case OutType.Qbc_min_g:
                            MD.Valore = ConvertToM3(MD.Valore);
                            break;
                        case OutType.T_h:
                        case OutType.T_avg_g:
                        case OutType.T_std_g:
                        case OutType.T_max_g:
                        case OutType.T_min_g:
                            //Il dato che arriva è in gradi kelvin moltiplicato per 100
                            MD.Valore *= 0.01;
                            break;
                        case OutType.P_h:
                        case OutType.P_std_g:
                        case OutType.P_avg_g:
                        case OutType.P_max_g:
                        case OutType.P_min_g:
                            //Il dato che arriva è in psi (pound per square inch) moltiplicato per 1000
                            //Devo trasformarlo in bar secondo la formula bar = psi * 0,0689465
                            MD.Valore *= 0.0000689465;
                            break;
                    }
                }
            }
            return result;
        }

        protected override void AcquireMeasures(IEnumerable<MeasureDescriptor> news)
        {
            //Non si può usare il metodo base perché rimuoverebbe le doppie misure della fine DST

            IEnumerable<MeasureDescriptor> tmp = news.Except(MeasuresContainer);
            MeasuresContainer.AddRange(tmp);


            //La misura scartata potrebbe essere quella ambigua del giorno di fine DST,
            //nel caso la sposto di 1 secondo e la inserisco lo stesso

            //Quando entro con le Qb_h il duplicato in news non c'è perchè è già stato sommato un secondo al timestamp quindi sono tutti differenti
            
            var duplicates = news
            .GroupBy(p => p)
            .Where(g => g.Count() > 1)
            .Select(g => new { Measure = g.Key, Count = g.Count() })
            .ToList();

           
            foreach (var item in duplicates)
            {
                if (BaseTime.Remote.IsAmbiguousTime(item.Measure.Timestamp_R))
                {
                    // Quella doppia è per via della fine DST.
                    // Attenzione, la Except ha inserito il primo che ha trovato quindi ora dobbiamo
                    // inserire l'altro che ha il Tot_Vb_h più grande (se sono uguali non importa l'ordine) 

                    //Non ho altro modo di ordinare le pressioni e le temperature,
                    //potrei farlo solo con il totalizzatore basandomi sul consum maggiore
                    var DuplicateMeasure = news.Where(t => t.Timestamp_R == item.Measure.Timestamp_R && t.Grandezza == item.Measure.Grandezza).ToArray();
                    DuplicateMeasure[1].Timestamp_R = DuplicateMeasure[1].Timestamp_R.AddSeconds(1);
                    MeasuresContainer.Add(DuplicateMeasure[1]); 
                    LoggerManager.Debug($"Measure ambiguos shifted by 1 senond: {DuplicateMeasure[1].Dump()}");                     
                }
            }

        }

        protected override void ReadingsCleanUp(string sIDTLT, DateTime? dti = null)
        {
            // Devo togliere solo il primo campione del giorno che è stato richiesto per poter creare le portate. 
            //Però se sono stati chiesti giorni consecutivi non posso cancellarlo perchè serve per concludere il giorno precedente
            //Nota: in ElementsForPostProcess ci sono 4 richieste per giorno ma devo cancellare solo il valore della prima che ha ora = OFG

            List<string> FirstRequests = ElementsForPostProcess.Where(t => t.Request.ObjectId == DlmsObjectId.Dbase_Hour_FiorentiniSSM && BaseTime.ConvertUTCToRemoteTime(DateTime.Parse(t.Request.lParamList[0].value)).Hour == BaseTime.OFG.Hours).Select(t => t.Request.lParamList[0].value).ToList();
            
            List<DateTime> ToDeleteNotConsecutive = DateToDeleteNotConsecutive(FirstRequests);

            List <MeasureDescriptor> MeasureToDelete= new List<MeasureDescriptor>();

            foreach ( var Date in ToDeleteNotConsecutive)
            {
                MeasureToDelete.AddRange(GetMeasuresToDelete(Date));
            }
            foreach (var MeasureDescriptorToDelete in MeasureToDelete)
            {
                LoggerManager.Debug($"{sIDTLT} - Deleted measure not useful: '{MeasureDescriptorToDelete.Grandezza}' of {MeasureDescriptorToDelete.Valore} at {MeasureDescriptorToDelete.Timestamp_R}");
                //ReadingsCleanUp(sIDTLT, MeasureDescriptorToDelete);
                MeasuresContainer.Remove(MeasureDescriptorToDelete);
            }
           
            base.ReadingsCleanUp(sIDTLT, dti);
        }

        /// <summary>
        /// Ricava le date non consecutive dalla lista di date in ingresso, saranno gli unici valori da cancellare
        /// </summary>
        /// <param name="AllFirstRequest"></param>
        /// <returns></returns>
        private List<DateTime> DateToDeleteNotConsecutive(List<string> AllFirstRequest)
        {
            
            if (AllFirstRequest == null || AllFirstRequest.Count == 0)
                return new();

            List<DateTime> AllFirstDateRequest = new ();

            foreach (string Date in AllFirstRequest)
            {
                AllFirstDateRequest.Add(BaseTime.ConvertUTCToRemoteTime(DateTime.Parse(Date)));
            }

            List<DateTime> Result = new()
            {
                AllFirstDateRequest[0]
            };

            for (int i = 1; i< AllFirstDateRequest.Count; i++)
            {
                if (AllFirstDateRequest[i] > AllFirstDateRequest[i - 1].Add(TimeSpan.FromDays(1)))
                    Result.Add(AllFirstDateRequest[i]);
            }

            return Result;

        }

        private List<MeasureDescriptor> GetMeasuresToDelete(DateTime TimeStamp_R)
        {
            List<MeasureDescriptor> Result = new List<MeasureDescriptor>();
            
            if (GetMeasureToDelete(TimeStamp_R, OutType.T_h, out MeasureDescriptor TempToDelete)) 
                Result.Add(TempToDelete);
            if (GetMeasureToDelete(TimeStamp_R, OutType.P_h, out MeasureDescriptor PressToDelete))
                Result.Add(PressToDelete);
            if (GetMeasureToDelete(TimeStamp_R, OutType.Tot_Vb_h, out MeasureDescriptor TotToDelete))
                Result.Add(TotToDelete);
            return Result;
        }

        private bool GetMeasureToDelete(DateTime TimeStamp_R, OutType Type, out MeasureDescriptor MeasureToDelete)
        {
            MeasureToDelete = MeasuresContainer.Where(md => md.Grandezza == Type && md.Timestamp_R == TimeStamp_R).FirstOrDefault();

            return MeasureToDelete != null;
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            //Fiorentini ha chiesto di non invalidare le misure con la diagnostica
            return ValidityCheck.Ok;
        }

        protected override ValidityCheck CheckMeasureWithDiagnostic(byte[] status)
        {
            //Fiorentini ha chiesto di non invalidare le misure con la diagnostica
            return ValidityCheck.Ok;
        }

        /// <summary>
        /// Necessario override perchè nel Daily_SSM_ProfileElement_V2 la Grandezza e GrandezzaTM non coincidono per i DailyStatistics
        /// </summary>
        /// <param name="Grandezza"></param>
        /// <param name="GrandezzaTM"></param>
        /// <param name="Timestamp"></param>
        /// <param name="DTNow"></param>
        /// <returns></returns>
        protected override MeasureDescriptor InsertMeasure(OutType Grandezza, OutType GrandezzaTM, DateTime Timestamp, DateTime DTNow)
        {
            return new MeasureDescriptor() { Check = validity_for_missing_values, Grandezza = GrandezzaTM, Timestamp_R = Timestamp };
        }

        #region eventi

        protected class EventLogEarthQuake : EventLog
        {
            public ushort Counter { get; set; }
            public float MaxPgaX { get; set; }
            public float MaxPgaY { get; set; }
            public float MaxFreqX { get; set; }
            public float MaxFreqY { get; set; }
            public uint MaxASCE { get; set; }
            public ushort Duration { get; set; }
            public float Intensity { get; set; }

            public override bool FillInfoAggiuntive(MeterEvent me)
            {
                me.InfoAggiuntive1 = $"Max ASCE = {MaxASCE}; Duration = {Duration}; Intensity = {Intensity}";
                me.InfoAggiuntive2 = $"Max Pga X = {MaxPgaX}; Max Pga Y = {MaxPgaY}; Max Freq X = {MaxFreqX}; Max Freq Y = {MaxFreqY}";
                return true;
            }
        }

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            try
            {
                XmlNodeList xmlElementsList = nodeStructure.SelectNodes("*");

                if (xmlElementsList.Count == 9) //EarthQuake
                {
                    return ExtractEarthQuake(xmlElementsList);
                }
                else //Metrologici e allarmi
                {
                    return ExtractMetr(xmlElementsList);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"Error while extracting event logs: {ex.Message}", ex);
                return null;
            }
        }

        protected EventLog ExtractMetr(XmlNodeList xmlElementsList)
        {
            //Per il FIORENTINI_SSM_NBIOT la struttura degli eventi metrologici è identica a quella dei non metrologici
            UNITS_GdMEventLog eventLog = new UNITS_GdMEventLog
            {
                DateTime = BaseTime.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(CosemHexStringToInt(xmlElementsList[0].Attributes[0].Value))),
                IdEvent = CosemHexStringToByte(xmlElementsList[1].Attributes[0].Value),
                Counter = CosemHexStringToUshort(xmlElementsList[2].Attributes[0].Value),
                TotVb = CosemHexStringToUint(xmlElementsList[3].Attributes[0].Value) / 10,  //applico lo scaler ma non il coefficiente perchè il valore lo lascio in cubic feet
                Diagnostic = CosemHexStringToUint(xmlElementsList[5].Attributes[0].Value),
                //Nota: i valori non sono convertiti perchè sono stringhe visualizzate a portale
                //Quindi: P = psi, Tot_vb = cubi feet, T = Kelvin
                User = $"{CosemHexStringToInt(xmlElementsList[3].Attributes[0].Value) / 10.0}/{CosemHexStringToInt(xmlElementsList[4].Attributes[0].Value) / 10.0};P: {CosemHexStringToInt(xmlElementsList[6].Attributes[0].Value) / 1000.0}, T: {CosemHexStringToInt(xmlElementsList[7].Attributes[0].Value) / 100.0}, D: {CosemHexStringToInt(xmlElementsList[4].Attributes[0].Value):X4}"
            };
            return eventLog;
        }

        protected EventLog ExtractEarthQuake(XmlNodeList xmlElementsList)
        {
            EventLogEarthQuake eventLog = new EventLogEarthQuake
            {
                DateTime = BaseTime.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(CosemHexStringToInt(xmlElementsList[0].Attributes[0].Value))),
                IdEvent = 571, //571 = RILEVAZIONE TERREMOTO  è lo stesso degli allarmi, i due eventi saranno però su code diverse ed avranno informazioni diverse
                Counter = CosemHexStringToUshort(xmlElementsList[1].Attributes[0].Value),
                MaxPgaX = CosemHexStringToFloat(xmlElementsList[2].Attributes[0].Value),
                MaxPgaY = CosemHexStringToFloat(xmlElementsList[3].Attributes[0].Value),
                MaxFreqX = CosemHexStringToFloat(xmlElementsList[4].Attributes[0].Value),
                MaxFreqY = CosemHexStringToFloat(xmlElementsList[5].Attributes[0].Value),
                MaxASCE = CosemHexStringToUint(xmlElementsList[6].Attributes[0].Value),
                Duration = CosemHexStringToUshort(xmlElementsList[7].Attributes[0].Value),
                Intensity = CosemHexStringToFloat(xmlElementsList[8].Attributes[0].Value)
            };
            return eventLog;
        }

        protected override MeterEvent BuildUNITSEvent(EventLog eventLog, LogSource logSrc)
        {
            if (logSrc == LogSource.commparameter)
                return BuildUNITSEventEarthQuake(eventLog, logSrc);
            else
                return BuildUNITSEventMet(eventLog, logSrc);
        }

        protected MeterEvent BuildUNITSEventMet(EventLog eventLog, LogSource logSrc)
        {
            MeterEvent meterEvent = new MeterEvent();
            UNITS_GdMEventLog specificEvent = (UNITS_GdMEventLog)eventLog;

            meterEvent.DataEvento = specificEvent.DateTime;
            meterEvent.ProgressivoEvento = specificEvent.Counter;
            meterEvent.HexEvento = specificEvent.IdEvent.ToString("X2", System.Globalization.CultureInfo.InvariantCulture);
            string[] User = specificEvent.User.Split(';');
            meterEvent.InfoAggiuntive1 = $"{User[0]}";
            meterEvent.InfoAggiuntive2 = $"{User[1]}";
            meterEvent.SourceQueue = (int)logSrc;

            EgId.EInfoBase EventInformation = GetEventDescription(specificEvent.IdEvent, logSrc);
            meterEvent.Descrizione = EventInformation.description;
            meterEvent.InizioFine = EventInformation.fase;
            meterEvent.GlobalID = EventInformation.globalID;

            return meterEvent;
        }

        protected MeterEvent BuildUNITSEventEarthQuake(EventLog eventLog, LogSource logSrc)
        {
            MeterEvent meterEvent = new MeterEvent();
            EventLogEarthQuake specificEvent = (EventLogEarthQuake)eventLog;

            meterEvent.DataEvento = specificEvent.DateTime;
            meterEvent.ProgressivoEvento = specificEvent.Counter;
            meterEvent.HexEvento = specificEvent.IdEvent.ToString("X2", System.Globalization.CultureInfo.InvariantCulture);
            meterEvent.SourceQueue = (int)logSrc;
            meterEvent.Descrizione = "EarthQuake Event";
            meterEvent.InizioFine = EventStartEnd.NonDefinito;
            meterEvent.GlobalID = specificEvent.IdEvent; //sto supponendo di usare lo stesso numero per Hex evento e Egid
            specificEvent.FillInfoAggiuntive(meterEvent);
            return meterEvent;
        }

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            if (logSrc == LogSource.metrological_alarm)
            {
                return GetAlarmDescription(id);
            }
            else
                return GetEventDescriptionMet(id);
        }

        protected virtual EgId.EInfoBase GetAlarmDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.SSM_AlarmDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }
       
        protected EgId.EInfoBase GetEventDescriptionMet(ushort id)
        {
            EgId.EInfoBase Result;

            if (EventDescriptors.SSM_EventDescription.TryGetValue(id, out Result))
                return Result;

            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);

        }
     
        #endregion


        protected override bool Store_ValveConfigurationPGV(IStrategyResult sr, object oResult)
        {
            UInt16 tmp = (UInt16)oResult;
            string result = new string(Convert.ToString(tmp, 2).Reverse().ToArray()).PadRight(16, '0');
            LoggerManager.Debug($"ID {sr.IDTLT} - Valve programs: {result}");
            (sr.CurrentDeviceConfiguration as GasMeterConfiguration).ValveConfigurationPGVUS = result;
            return true;
        }




    }
}
