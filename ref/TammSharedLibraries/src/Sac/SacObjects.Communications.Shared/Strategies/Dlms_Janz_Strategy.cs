using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_Janz_Strategy : DlmsBaseStrategy, IPacketDecode
    {
        readonly Dictionary<OutType, DateTime> last_known_values;
        List<ILastKnownValueTimestamp> last_known_values_update;

        public Dlms_Janz_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new Dlms_Janz_DataManager(anagrafica.OFGC, (TimeZoneHelper.Zone)anagrafica.TMZ, (TimeZoneHelper.Zone)anagrafica.TMZ);
            MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 25;
            //MAX_DAYS_NUMBER_PER_REQUEST_OF_QUARTERHOUR = 4;
            //LOAD_TODAY_UNCOMPLETE_TRACES = true;

            ILKVTDB lkvtDB = SacApplication.Current.GetLKVTDB();
            last_known_values = lkvtDB.GetLastValues(anagrafica.KPDR);
            last_known_values_update = new List<ILastKnownValueTimestamp>();
            blockRequestHelper = new DlmsJanzBlockRequestHelper(anagrafica, (Dlms_DataManager)BaseDataMan, LOAD_TODAY_UNCOMPLETE_TRACES);
            ((DlmsJanzBlockRequestHelper)blockRequestHelper).lastKnownValues = last_known_values;
            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.PowerMeter);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            sr.InternalInfo ??= new ExtraInfo();
            sr.InternalInfo.KPDR = anagrafica.KPDR; //Necessario per poterlo passare al DataManager per la estrazione delle CTV
            sr.InnerResultsAdapter.Clear(); //Non è un GW, questa operazione potrebbe essere inserita nel costruttore della sr in funzione del DeviceConfiguration
            LoggerManager.Debug("ID {0} - Esecuzione strategia su richiesta", anagrafica.IDTLT);

            sr.Bookmark = BookMarks.Login;
            _Protocol.RequestRelease();            //Qui rilascio la associazione senza password

            uint FrameCounter = (uint)(anagrafica.Parameters.parameters.FCON ?? 1);
            byte[] managementKey = StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT);

            _Protocol.SetupSecurityMaterial(anagrafica.Profile, CipheringType.GloGeneral, FrameCounter, DlmsProtocol.UNITS_MANAGEMENT_SYSTEM_TITLE, DlmsProtocol.GetSysT(IDTLT));

            ushort ProfileProprietaryJANZ = 0x04;
            executeResult = _Protocol.AssociationWithSecurityLevelLow(anagrafica, ProfileProprietaryJANZ, true);
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                sr.CommunicationResult = executeResult;
                return sr;
            }

            //ReadConfig();
            //Configure();

            object[] raw = NonPersistentRequests.Remove(IDTLT);
            bool someDataCollected = false;
            try
            {
                //CLOCK - Gestione orologio
                sr.Bookmark = BookMarks.Clock;
                HandlingClock(sr, raw.FirstOrDefault(t => t is ContarRequestSetClock) as ContarRequestSetClock);
                //DBASE - Lettura misure mancanti
                if (raw.Any(t => t is ContarRequestReadData))
                    someDataCollected |= HandlingMeasures(raw.Where(t => t is ContarRequestReadData).Cast<ContarRequestReadData>());
                //EVENT - Lettura eventi
                sr.Bookmark = BookMarks.Events;
                someDataCollected |= HandlingEvents(raw.Where(t => t is ContarRequestReadEvent).Select(t => t as ContarRequestReadEvent));
                //Comandi
                availableCommands = (raw.FirstOrDefault(t => t is CommandsContainer) as CommandsContainer) ?? new CommandsContainer();
                someDataCollected |= SendCommands(sr, new JanzCommandsFromMDM(this));
                //Altro ?
                //Dati preiodici
                //AskForPeriodicData(sr, ref someDataCollected);
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info("ID {0} - Terminating strategy: {1}", anagrafica.IDTLT, ex.Message);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception: {1}", ex, anagrafica.IDTLT, ex.Message);
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error("ID {0} - Strategy terminated for {1}", anagrafica.IDTLT, executeResult);
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("ID {0} - Reading meter information", anagrafica.IDTLT);
            //base.AskForMeterInformation(sr, ref bResultFilled);
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                //LoadValue(sr, DlmsObjectId.GPRSParameters, DlmsAttributeId.Attr2);
                List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>()
                {
                    (DlmsObjectId.GPRSParameters, DlmsAttributeId.Attr2),
                    (DlmsObjectId.VF_CONTAR, DlmsAttributeId.Attr2)
                };
                MultipleRequestLoad(Requests, sr);
            }
            else
            {
                LoggerManager.Warn("ID {0} - override virtual method not executed for previous error {1}", sr.IDTLT, executeResult);
            }
        }

        void ReadConfig()
        {
            //object dummy;           
            //AskValue(DlmsObjectId.Dbase_Billing_Period_1_T1, DlmsAttributeId.Attr3, out dummy);
            //AskValue(DlmsObjectId.Dbase_Billing_2, DlmsAttributeId.Attr3, out dummy);
        }


        void Configure()
        {
            DataParametersBuilder listaParametri = new DataParametersBuilder();
            listaParametri.OpenArray();
            AddStructure(listaParametri, DlmsClass.C0008, "0000010000FF", DlmsAttributeId.Attr2);   //Clock
            AddStructure(listaParametri, DlmsClass.C0001, "0000600A07FF", DlmsAttributeId.Attr2);   //Status
            AddStructure(listaParametri, DlmsClass.C0003, "0100011D00FF", DlmsAttributeId.Attr2);   // 1.0.1.29.0.255
            AddStructure(listaParametri, DlmsClass.C0003, "0100021D00FF", DlmsAttributeId.Attr2);   // 1.0.2.29.0.255
            AddStructure(listaParametri, DlmsClass.C0003, "0100051D00FF", DlmsAttributeId.Attr2);   // 1.0.5.29.0.255
            AddStructure(listaParametri, DlmsClass.C0003, "0100061D00FF", DlmsAttributeId.Attr2);   // 1.0.6.29.0.255
            AddStructure(listaParametri, DlmsClass.C0003, "0100071D00FF", DlmsAttributeId.Attr2);   // 1.0.7.29.0.255
            AddStructure(listaParametri, DlmsClass.C0003, "0100081D00FF", DlmsAttributeId.Attr2);   // 1.0.8.29.0.255
            listaParametri.CloseArray();
            SendSetRequest(DlmsObjectId.LoadProfileRecordingPeriod1, DlmsAttributeId.Attr3, listaParametri.Lista);
        }

        void AddStructure(DataParametersBuilder listaParametri, DlmsClass cl, string obis, DlmsAttributeId Attr)
        {
            listaParametri.OpenStructure();
            listaParametri.AddLongUnsigned((UInt16)cl);
            //listaParametri.AddOctetString(((UInt64)obis).ToString("X12"));
            listaParametri.AddOctetString(obis);
            listaParametri.AddInteger((sbyte)Attr);
            listaParametri.AddLongUnsigned(0);
            listaParametri.CloseStructure();
        }

        #region Gestione richieste

        bool HandlingClock(IStrategyResult sr, ContarRequestSetClock crsc)
        {
            if (crsc == null)
                return false;
            ClockHandlerDateTimeLimited ch = new ClockHandlerDateTimeLimited(this, TimeSpan.FromMinutes(10));
            return ch.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, false);
            //if (crsc.offset.Duration() > TimeSpan.FromMinutes(5))
            //    //1) Giudico la segnalazione dell'UDP sull'orario poco affidabile e procedo con una nuova lettura dell'orologio, tanto il meter non va a batteria
            //    return ch.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, false);
            //else
            //{
            //    //2) Sfrutto l'offset già calcolato sulla push per settare l'orologio senza generare ulteriore traffico inutile
            //    sr.MeterInfo.ClockDisplacement = crsc.offset.TotalSeconds;
            //    bool result = ch.SetClock();
            //    if (!result)
            //        sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
            //    return result;
            //}
        }

        //readonly DateTime FAR_IN_THE_FUTURE = new DateTime(2020, 1, 1); //Inutilizzabile perché il meter pensa sia 'troppa roba'

        bool HandlingMeasures(IEnumerable<ContarRequestReadData> crsc)
        {
            bool got_something = false;
            foreach (ContarRequestReadData item in crsc)
            {
                if (item is ContarRequestReadDataDailies)
                {
                    DateTime interval_end = ThisDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                    if ((interval_end - item.begin).TotalDays > MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY)
                        interval_end = item.begin.AddDays(MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY);
                    LoggerManager.Debug("ID {0} - Reading dailies since {1}", anagrafica.IDTLT, interval_end);
                    got_something |= ReadSelection(Dlms_Janz_DataManager.JanzDaily_ProfileElement.Obis, item.begin, interval_end) > 0;
                }
                else if (item is ContarRequestReadDataBillingPeriods)
                {
                    DateTime interval_end = ThisDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                    LoggerManager.Debug("ID {0} - Reading billings since {1}", anagrafica.IDTLT, interval_end);
                    got_something |= ReadSelection(Dlms_Janz_DataManager.JanzDaily_BillingProfileElement.Obis, item.begin, interval_end) > 0;
                }
                else
                {
                    //Occorre leggere un po' per volta perché il GdM non risponde se chiedo più di due ore
                    //for (DateTime i = item.begin + _DataManager.BaseTime.OFG; i < item.begin.AddDays(1).Date + _DataManager.BaseTime.OFG; i += TimeSpan.FromHours(2))
                    //{
                    //    got_something |= ReadSelection(Dlms_Janz_DataManager.JanzQuarter_ProfileElement.obis, i, i + TimeSpan.FromSeconds(7199)) > 0;   //2h-1"
                    //}
                    DateTime interval_end = ThisDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                    if ((interval_end - item.begin).TotalDays > MAX_DAYS_NUMBER_PER_REQUEST_OF_QUARTERHOUR)
                        interval_end = item.begin.AddDays(MAX_DAYS_NUMBER_PER_REQUEST_OF_QUARTERHOUR);
                    LoggerManager.Debug("ID {0} - Reading load profile since {1}", anagrafica.IDTLT, interval_end);
                    got_something |= ReadSelection(Dlms_Janz_DataManager.JanzQuarter_ProfileElement.Obis, item.begin, interval_end) > 0;
                }
            }
            return got_something;
        }

        bool HandlingEvents(IEnumerable<ContarRequestReadEvent> lista)        //{ 1, LogSorceIndex, Last known event value, Last event value on meter
        {
            int iResult = 0;
            foreach (ContarRequestReadEvent item in lista)
            {
                foreach (Dlms_DataManager.Dlms_LogSourceInfo logSource in ThisDataManager.ActualLogSources)
                {
                    if (logSource.EventType == item.EventType)
                    {
                        LoggerManager.Debug("ID {0} - Asking event logs from source {1} since {2}", IDTLT, logSource.EventType, item.begin);

                        int x = AskSingleEventLogByTime(logSource.LogObjId, ref item.begin);
                        //ATTENZIONE!!! Nel test sottostante aggiungo il caso in cui X == 0.
                        //Aggiorno il numero di eventi anche quando dalla lettura non è arrivato nessun evento nuovo.
                        //E' necessario perchè il nuovo evento potrebbe essere stato letto nella gestione di una event notification. 
                        //Nella gestione della EventNotification infatti non siamo in grado di aggiornare il numero di eventi perchè
                        //La EventNotification non contiene l'array di contatori.
                        if (x >= 0)
                        {
                            iResult += x;
                            //Ipotesi forse un po' azzardata: se ho letto qualcosa ... ho letto tutto
                            ILastKnownValueTimestamp tmp = SacApplication.Current.GetLastKnownValueTimestamp();
                            tmp.Grandezza = OutType.Evento0 + (item.EventType - LogSource.standard);
                            tmp.KPDR = anagrafica.KPDR;
                            //Nel caso delle event notification il nuovo valore deve essere dato dal vecchio valore più il numero di eventi letti.
                            tmp._valore = item.cnt + (item.notification ? x : 0);
                            last_known_values_update.Add(tmp);
                        }
                    }
                }
            }
            return iResult > 0;   //True è stato letto almeno un evento (da confermare in PP)
        }

        #endregion

        #region Post Process

        public override void OffLineExecute(IStrategyResult sr) //Inserita per non dover chiamare le funzioni di Post Process del Datamanger
        {
            base.OffLineExecute(sr);
            LastKnownValuesUpdate(sr);
        }
        /// <summary>
        /// Recupero Last Values per aggiornamento della tabella LKVT
        /// </summary>
        /// <param name="sr"></param>
        private void LastKnownValuesUpdate(IStrategyResult sr)
        {
            //Eventi
            //Gli eventi sono già gestiti in fase di lettura: HandlingEvents()
            //Misure Giornaliere e Mensili
            last_known_values_update.AddRange(BuildLastKnownMeasure(sr.Readings));
            //Misure Curve
            last_known_values_update.AddRange(BuildLastKnownLoad(sr.SamplesList));
            //Data dell'evento
            last_known_values_update.AddRange(BuildLastKnownEventTimeStamp(sr.Events));
            //
            if (last_known_values_update.Count > 0)
            {
                ILKVTDB lkvtDB = SacApplication.Current.GetLKVTDB();

                lkvtDB.SetLastValues(last_known_values_update);
            }
        }

        List<ILastKnownValueTimestamp> BuildLastKnownMeasure(List<MeterReading> measures)
        {
            List<ILastKnownValueTimestamp> result = new List<ILastKnownValueTimestamp>();
            GetLastMeasure(OutType.Tot_EP_g, OutType.Tot_EP, measures, result);       //APT
            GetLastMeasure(OutType.Tot_EP_pf, OutType.Tot_EP_pf, measures, result);    //APM
            return result;
        }

        void GetLastMeasure(OutType grandezzaIN, OutType grandezzaOUT, List<MeterReading> measures, List<ILastKnownValueTimestamp> result)
        {
            IEnumerable<DateTime> collection;
            collection = measures.Where(t => t.PhysicalQuantity == grandezzaIN && t.Timestamp.TimeOfDay < TimeSpan.FromMinutes(1)).Select(t => t.Timestamp);
            if (collection.Any())
            {
                ILastKnownValueTimestamp tmp = SacApplication.Current.GetLastKnownValueTimestamp();
                tmp.Grandezza = grandezzaOUT;
                tmp.KPDR = anagrafica.KPDR;
                tmp.UtcTimestamp = ThisDataManager.BaseTime.ConvertRemoteToUTC(collection.Max());
                result.Add(tmp);
            }
        }

        /// <summary>
        /// Ritorna il timestamp dell'ultimo campione letto se sono presenti tutti dal LKV
        /// </summary>
        /// <param name="loads"></param>
        /// <returns></returns>
        List<ILastKnownValueTimestamp> BuildLastKnownLoad(List<SingleSample> ssList)
        {
            if (ssList.Count == 0)
                return new List<ILastKnownValueTimestamp>(0);
            DateTime time_end;

            //Raggruppo i singleSample per data e tratto i gruppo come prima venivano trattate le CTV
            List<IGrouping<DateTime, SingleSample>> loads = ssList.GroupBy(ss => ss.TimeStamp).ToList();

            if (loads.Count > 4)
            {
                //Misure che arrivano da una strategia, non da una push.
                //Avendo chiesto tutto, se ci sono 'buchi' è perché il meter non ha le informazioni
                time_end = loads.Max(g => g.Key);
            }
            else
            {
                //Individuazione del periodo sulla base dell'intervallo tra due campioni consecutivi
                DateTime[] x1 = loads.OrderBy(g => g.Key).Select(g => g.Key).ToArray();
                TimeSpan delta = TimeSpan.MaxValue;
                for (int i = 1; i < x1.Length; i++)
                {
                    TimeSpan d = x1[i] - x1[i - 1];
                    if (d < delta)
                        delta = d;
                }
                DateTime time_begin = BeginTimestampToRequest(OutType.EP, 30);
                //if (last_known_values.TryGetValue(OutType.EP, out time_begin))
                //    time_begin = _DataManager.BaseTime.ConvertUTCToRemoteTime(time_begin);
                time_end = x1.Last();
                for (DateTime d = time_begin; d <= time_end; d += delta)
                {
                    var x = loads.FirstOrDefault(g => (g.Key - d).Duration() < TimeSpan.FromMinutes(1));
                    if (x == null)
                        return new List<ILastKnownValueTimestamp>(0);
                }
            }
            List<ILastKnownValueTimestamp> result = new List<ILastKnownValueTimestamp>(1);
            ILastKnownValueTimestamp tmp = SacApplication.Current.GetLastKnownValueTimestamp();
            tmp.Grandezza = OutType.EP;
            tmp.KPDR = anagrafica.KPDR;
            tmp.UtcTimestamp = ThisDataManager.BaseTime.ConvertRemoteToUTC(time_end);
            result.Add(tmp);
            return result;
        }

        public List<ILastKnownValueTimestamp> BuildLastKnownEventTimeStamp(List<MeterEvent> eventi)
        {
            List<ILastKnownValueTimestamp> result = new List<ILastKnownValueTimestamp>();

            //Devo esaminare tutti gli eventi letti e salvarmi la data dell'evento più recente di ciascuna coda.
            DateTime maxDataCoda;
            DateTime maxDataCodaUTC;
            OutType grandezza;
            DateTime last = DateTime.MinValue;
            bool presentInDB = false;
            IEnumerable<int> code = eventi.Select(m => m.SourceQueue).Distinct();
            foreach (int coda in code)
            {
                maxDataCoda = eventi.Where(m => m.SourceQueue == coda).Max(mc => mc.DataEvento);
                maxDataCodaUTC = ThisDataManager.BaseTime.ConvertRemoteToUTC(maxDataCoda); //riporto ad UTC per il confronto
                grandezza = OutType.Evento0Time + coda - (int)LogSource.standard;

                presentInDB = last_known_values.TryGetValue(grandezza, out last);

                //Se la coda non era presente, o la coda era già presente e la data del nuovo evento è maggiore della data del vecchio inserisco la nuova data
                if (!presentInDB || (presentInDB && maxDataCodaUTC > last))
                {
                    ILastKnownValueTimestamp tmp = SacApplication.Current.GetLastKnownValueTimestamp();
                    //La sottrazione sarebbe inutile perchè LogSource.standard vale 0.
                    tmp.Grandezza = grandezza;
                    tmp.KPDR = anagrafica.KPDR;
                    tmp.UtcTimestamp = maxDataCodaUTC;
                    result.Add(tmp);
                }
            }
            return result;
        }

        #endregion

        #region Pacchetti singoli (ricevuti in UDP)

        //Metodo richiesto da IPacketDecode
        public string Id { get { return anagrafica.IDTLT; } }

        //Metodo richiesto da IPacketDecode
        public string KPDR { get { return anagrafica.KPDR; } }

        public List<PreProtected_BaseRequest> GenerateRequests(IEnumerable<IStrategyResult> Risultati, bool DaysLimitationActive, bool FlagCF20SkipActive) { return new List<PreProtected_BaseRequest>(); }

        public void PostProcessResults(List<IStrategyResult> Risultati)
        {
            //Required by IPacketDecode
        }

        //Metodo richiesto da IPacketDecode
        //public List<PreProtected_BaseRequest> Decode(IEnumerable<PushData> item, out Dictionary<DateTime, StrategyResultLite> DataResult, out List<PushData> FailedDecode)
        //{
        //    throw new Exception("Decode not implemented for Dlms_Contar_Strategy - " + anagrafica.IDTLT);
        //}

        //Metodo richiesto da IPacketDecode
        public IStrategyResult DecodeSinglePayload(PushMessage dataMessage)
        {
            //Preparazione strategia contenitore
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.PowerMeter);
            try
            {
                sr.IDTLT = anagrafica.IDTLT;
                sr.InternalInfo = new ExtraInfo();
                sr.CommunicationEndTime = sr.CommunicationStartTime = dataMessage.UtcTimestamp.ToLocalTime(); //Orario di connessione per il SAC
                sr.CommMode = CommunicationMode.Asynchronous;
                if (dataMessage.Payload != null)
                {
                    sr.MeterInfo.RxBytes = dataMessage.Payload.Length;
                    sr.MeterInfo.RxPackets = 1;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception working with data: {1}", ex, anagrafica.IDTLT, ex.Message);
                return null;
            }
            //Riempimento del contenitore
            return DecodeSinglePayload(sr, dataMessage);
        }

        private IStrategyResult DecodeSinglePayload(IStrategyResult sr, PushMessage dataMessage)
        {
            try
            {
                string xmlPDU = null;
                uint FrameCounter = (uint)(anagrafica.Parameters.parameters.FCON ?? 1);   //Per il Decoding non dovrebbe servire ma importante per eventuali richieste di comandi
                byte[] managementKey = StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT);
                SecurityMaterial sm = DlmsProtocol.BuildSecurityMaterial(managementKey, managementKey, FrameCounter, DlmsProtocol.UNITS_MANAGEMENT_SYSTEM_TITLE, DlmsProtocol.GetSysT(IDTLT));

                if (sm == null)
                {
                    LoggerManager.Debug("ID {0} - Missing keys", anagrafica.IDTLT);
                    sr.CommunicationResult = MeterCommunicationResult.KO_SecurityMissing;
                    return sr;
                }

                /*
                 * In NB-IoT l'header è di tipo TCP quindi lungo 8 byte mentre in WMBus è di tipo SHORT quindi lungo 2 byte
                 * Nel caso del WMBus il primo byte sarà sempre != 0 perché indica il profilo con cui stiamo
                 * spedendo il pacchetto mentre in TCP sarà sempre == 0
                 * Il valore del primo byte può quindi essere usato come discriminate dei due tipi di intestazione
                */
                byte[] Packet = dataMessage.Payload.Skip(dataMessage.Payload[0] == 0 ? 8 : 2).ToArray();
                //Se il pacchetto è una GlobalCiphered il SysT potrebbe essere presente (come in NB-IoT)
                if (Packet.Length > 1 && Packet[0] == 0xDB && Packet[1] != 0x00)
                {
                    sm.remoteSystemTitle = Packet.Skip(2).Take(Packet[1]).ToArray();
                }

                xmlPDU = LogHelper.StripXmlText(DlmsProtocol.PduToXml(Packet, sm));
                LoggerManager.Debug("Id {0} - Received data: {1}", anagrafica.IDTLT, xmlPDU);

                XmlDocument xDoc = null;
                if (xmlPDU != null)
                {
                    xDoc = new XmlDocument();
                    xDoc.LoadXml(xmlPDU);
                }
                (ThisDataManager as Dlms_Janz_DataManager).ExtractDeviceMessage(sr, dataMessage, xDoc);
                LastKnownValuesUpdate(sr);  //<-- Da verificare

                if (sr.InternalInfo.EventCounters != null)  //CF119
                {
                    List<ContarRequest> Requests = new List<ContarRequest>();
                    CheckCLOCK(sr, Requests);
                    CheckEVENT(sr, Requests);
                    CheckDBASE(sr, Requests);
                    if (Requests.Count > 0)
                        NonPersistentRequests.Insert(IDTLT, Requests.ToArray());
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception working with push: {1}", ex, anagrafica.IDTLT, ex.Message);
                sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
            }
            return sr;
        }

        //controllo opportunità di chiedere una connessione outbound TCP
        void CheckCLOCK(IStrategyResult sr, List<ContarRequest> Requests)
        {
            //Il pacchetto di EventNotification non contiene il clock, quindi, nel caso in cui sia arrivata una EventNotification
            //siamo arrivati fino qui senza che il clockDisplacement sia valorizzato. Verifico che non sia null ed in tal caso esco.
            if (!sr.MeterInfo.ClockDisplacement.HasValue)
                return;

            ClockHandler clock = new ClockHandlerDateTime(this);
            switch (clock.CheckClock(TimeSpan.FromSeconds(sr.MeterInfo.ClockDisplacement.Value)))
            {
                case ClockHandler.ClockSync.Required:
                    {
                        ContarRequestSetClock set_clock = new ContarRequestSetClock();
                        //set_clock.offset = TimeSpan.FromSeconds(sr.MeterInfo.ClockDisplacement.Value); //Rimosso dopo SAL 25/9/18
                        //LoggerManager.Warn("---------------- Saltata la generazione del comando di Set Clock ----------------");
                        LoggerManager.Info("ID {0} - Generated connection request for time offset of {1}", sr.IDTLT, TimeSpan.FromSeconds(sr.MeterInfo.ClockDisplacement.Value));
                        Requests.Add(set_clock);
                    }
                    break;
                case ClockHandler.ClockSync.OutOfRange:
                    LoggerManager.Warn("ID {0} - Time clock is too much out of sync", sr.IDTLT);
                    sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
                    break;
                default:
                    LoggerManager.Debug("ID {0} - Clock offset in valid range", sr.IDTLT);
                    break;
            }
        }

        void CheckEVENT(IStrategyResult sr, List<ContarRequest> Requests)
        {
            //L'estrazione della CF119 produce un array di 14 contatori (byte), uno per ogni sorgente di eventi
            if (sr.InternalInfo.EventCounters != null)
            {
                DateTime[] last_known_event_timestamp = null;   //Verrà popolato in caso di necessità
                //Le variazioni di questi contatori indicano la presenza di nuovi eventi
                foreach (Dlms_DataManager.Dlms_LogSourceInfo item in ThisDataManager.ActualLogSources)
                {
                    int n = (int)item.EventType;
                    OutType x = OutType.Evento0 + n;
                    uint? reported_counter = sr.InternalInfo.EventCounters[n];

                    if (reported_counter.HasValue)
                    {
                        DateTime last = DateTime.MinValue;
                        uint lkv = last_known_values.TryGetValue(x, out last) ? EpochLibrary.Unix.FromDateTime(last) : 0;
                        LoggerManager.Debug("ID {0} - Log source '{1}': last know event is {2}, signaled counter is {3}", sr.IDTLT, item.EventType, lkv, reported_counter);
                        if (reported_counter > (byte)lkv || (byte)lkv - reported_counter > 127)   //Il secondo elemento è per i casi di reset o roll-over
                        {
                            ContarRequestReadEvent read_event = new ContarRequestReadEvent();
                            read_event.EventType = item.EventType;
                            read_event.cnt = (int)reported_counter.Value;
                            //Per recuperare i nuovi eventi occorre 'ripescare' la data dell'ultimo evento noto ed effettuare richieste selettive successive a quella data
                            if (last_known_event_timestamp == null)
                                last_known_event_timestamp = ReadTimestampOfLastKnownEvent();
                            read_event.begin = last_known_event_timestamp[n];
                            LoggerManager.Info("ID {0} - Generated connection request for log source '{1}' since {2}", sr.IDTLT, item.EventType, read_event.begin);
                            Requests.Add(read_event);
                        }
                    }
                }
            }

            //Entro qui dentro quando è arrivata una event notification.
            if ((sr.InternalInfo.EventCounters == null) && (sr.AlarmEvent.Count > 0))
            {
                DateTime[] last_known_event_timestamp = null;   //Verrà popolato in caso di necessità
                foreach (MeterEvent me in sr.AlarmEvent)
                {
                    //Seleziono la coda
                    OutType x = OutType.Evento0 + me.SourceQueue;

                    //Leggo il numero di eventi letti per quella coda: mi servirà per popolare il campo cnt della richiesta.
                    //È necessario perchè poi viene inserito nella lkv. Visto che nella EventNotification non ho i 14 contatori
                    //e non li posso usare per aggiornare la lkv faccio in modo che il valore nella lkv non cambi. 
                    //Questo non dovrebbe causare una doppia lettura dello stesso evento perchè la lettura degli eventi viene fatta per data.
                    DateTime last;
                    uint lkv = last_known_values.TryGetValue(x, out last) ? EpochLibrary.Unix.FromDateTime(last) : 0;

                    //Preparo la richiesta
                    ContarRequestReadEvent read_event = new ContarRequestReadEvent();
                    read_event.EventType = (LogSource)me.SourceQueue;
                    read_event.cnt = (int)lkv;
                    read_event.notification = true;

                    //Per recuperare i nuovi eventi occorre 'ripescare' la data dell'ultimo evento noto ed effettuare richieste selettive successive a quella data
                    if (last_known_event_timestamp == null)
                        last_known_event_timestamp = ReadTimestampOfLastKnownEvent();
                    read_event.begin = last_known_event_timestamp[me.SourceQueue];
                    LoggerManager.Debug("ID {0} - Generated connection request for log source '{1}' since {2}", sr.IDTLT, me.SourceQueue, read_event.begin);
                    Requests.Add(read_event);
                }
            }
        }
        DateTime[] ReadTimestampOfLastKnownEvent()
        {
            //Non è detto che gli eventi siano anche nel DB del SAC, perciò, se leggo la data dell'evento più recente di ogni coda
            //estraendola degli eventi nel SAC potrebbe non essere aggiornata.
            //Per ovviare a questo uso i last known values. Mano a mano che leggo gli eventi aggiorno, per ogni coda, la data
            //dell'evento più recente di quella coda. In questo modo qui sono in grado di rileggerli.

            OutType grandezza;
            DateTime last;
            DateTime[] dates = new DateTime[14];
            for (int i = 0; i < dates.Length; i++)
            {
                grandezza = OutType.Evento0Time + i;
                if (last_known_values.TryGetValue(grandezza, out last))
                {
                    //Dentro la LKVT tutti i timestamp sono in UTC
                    dates[i] = ThisDataManager.BaseTime.ConvertUTCToRemoteTime(last);
                }
            }
            return dates;
        }

        void CheckDBASE(IStrategyResult sr, List<ContarRequest> Requests)
        {
            DateTime remote_conventional_day_beginUTC = ThisDataManager.BaseTime.ConvertRemoteToUTC(ThisDataManager.BaseTime.ConventionalNow.Date);
            DateTime last_known;

            //Giornalieri
            last_known = BeginTimestampToRequest(OutType.Tot_EP, 45);
            if (last_known < remote_conventional_day_beginUTC)
            {
                ContarRequestReadDataDailies tmp = new ContarRequestReadDataDailies();
                tmp.begin = last_known.AddDays(1);
                LoggerManager.Info("ID {0} - Generated connection request for dailies since {1}", anagrafica.IDTLT, tmp.begin);
                //LoggerManager.Warn("ID {0} ---- S K I P P E D  ---------------------", anagrafica.IDTLT);
                Requests.Add(tmp);
            }
            else
                LoggerManager.Debug("ID {0} - No request for dailies: last known is {1}", anagrafica.IDTLT, last_known);

            //Mensili
            last_known = BeginTimestampToRequest(OutType.Tot_EP_pf, 365);
            if (GetCurrentMonth(last_known) < GetCurrentMonth(remote_conventional_day_beginUTC))
            {
                ContarRequestReadDataBillingPeriods tmp = new ContarRequestReadDataBillingPeriods();
                tmp.begin = new DateTime(last_known.Year, last_known.Month, 1).AddMonths(1);
                LoggerManager.Info("ID {0} - Generated connection request for billings since {1}", anagrafica.IDTLT, tmp.begin);
                //LoggerManager.Warn("ID {0} ----- S K I P P E D  ---------------------", anagrafica.IDTLT);
                Requests.Add(tmp);
            }
            else
                LoggerManager.Debug("ID {0} - No request for billings: last known is {1}", anagrafica.IDTLT, last_known);

            //CTV
            last_known = BeginTimestampToRequest(OutType.EP, 30);
            if (last_known < remote_conventional_day_beginUTC)
            {
                ContarRequestReadData tmp = new ContarRequestReadData();
                tmp.begin = last_known;
                LoggerManager.Info("ID {0} - Generated connection request for load profile since {1}", anagrafica.IDTLT, tmp.begin);
                //LoggerManager.Warn("ID {0} ----- S K I P P E D  ---------------------", anagrafica.IDTLT);
                Requests.Add(tmp);
            }
            else
                LoggerManager.Debug("ID {0} - No request for load profiles: last known is {1}", anagrafica.IDTLT, last_known);
        }
        int GetCurrentMonth(DateTime timestamp)
        {
            return timestamp.Year * 256 + timestamp.Month;
        }
        DateTime BeginTimestampToRequest(OutType x, int stored_days)
        {
            DateTime result;
            if (last_known_values.TryGetValue(x, out result))
                result = ThisDataManager.BaseTime.ConvertUTCToRemoteTime(result);
            if (result < anagrafica.DTI)
                result = anagrafica.DTI;
            DateTime adesso = DateTime.Now;
            if ((adesso - result).TotalDays > stored_days)
                result = adesso.AddDays(-stored_days);
            return result;
        }

        #endregion

        #region Requests Classes

        protected abstract class ContarRequest
        {

        }

        protected class ContarRequestSetClock : ContarRequest
        {
            //public TimeSpan offset;
        }
        protected class ContarRequestReadEvent : ContarRequest
        {
            public LogSource EventType;
            public DateTime begin;
            public int cnt;
            public bool notification = false;
        }

        protected class ContarRequestReadData : ContarRequest
        {
            public DateTime begin;
        }
        protected class ContarRequestReadDataDailies : ContarRequestReadData
        {
        }
        protected class ContarRequestReadDataBillingPeriods : ContarRequestReadData
        {
        }

        #endregion
    }

    public class JanzCommandsFromMDM : DLMSCommandsFromMDM
    {
        public JanzCommandsFromMDM(Dlms_Janz_Strategy strategy)
            : base(strategy)
        {
        }

        /// <summary>
        /// Esegue la ricerca della stringa Key per verificare se corrisponde ad un Comando implementato, in caso affermativo effettua il
        /// parse dei parametri e prepara la lista di messaggi da inviare per l'esecuzione della richiesta.
        /// In caso di anomalia viene riportato il valore 'null' e la variabile ErrorMessage contiene la descrizione dell'anomalia.
        /// </summary>
        /// <param name="sKey">Comando da implementare</param>
        /// <param name="value">Stringa di parametri</param>
        /// <returns>Se il comando e i parametri sono validi riporta la lista dei messaggi</returns>
        protected override List<DlmsRequestData> Encode(MdmCommand CommandCode, string value)
        {
            int iParameterRequired = -1;
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.CHANGE_CONTRACT_PROFILE:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            DateTime change = DateTime.ParseExact(sValues[0], "yyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
                            return Command_ChangeContractProfile(change);
                        }
                        break;
                    case MdmCommand.SEASON_PROFILE_TARIFF_TABLE:
                        iParameterRequired = 1;
                        if (sValues.Length >= 1)
                        {
                            PreProtected_SeasonProfileTariffTable tmp = PreProtected_SeasonProfileTariffTable.Parse(sValues);
                            return Command_SeasonProfileTariffTable(tmp);
                        }
                        break;
                    case MdmCommand.WEEK_PROFILE_TARIFF_TABLE:
                        iParameterRequired = 1;
                        if (sValues.Length >= 1)
                        {
                            PreProtected_WeekProfileTariffTable tmp = PreProtected_WeekProfileTariffTable.Parse(sValues);
                            return Command_WeekProfileTariffTable(tmp);
                        }
                        break;

                    case MdmCommand.DAY_PROFILE_TARIFF_TABLE:
                        iParameterRequired = 1;
                        if (sValues.Length >= 1)
                        {
                            PreProtected_DayProfileTariffTable tmp = PreProtected_DayProfileTariffTable.Parse(sValues);
                            return Command_DayProfileTariffTable(tmp);
                        }
                        break;
                    case MdmCommand.SPECIAL_DAYS:
                        iParameterRequired = 1;
                        if (sValues.Length >= 1)
                        {
                            PreProtected_SpecialDaysTable tmp = PreProtected_SpecialDaysTable.Parse(sValues);
                            return Command_SpecialDaysTable(tmp);
                        }
                        break;
                    case MdmCommand.LOG_STORE_PERIOD:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            uint minutes = uint.Parse(sValues[0]);
                            return Command_LoadProfile1StorePeriod(minutes);
                        }
                        break;
                    case MdmCommand.TARIFF_RATES:
                        iParameterRequired = 1;
                        if (sValues.Length >= 1)
                        {
                            PreProtected_TariffRates tmp = PreProtected_TariffRates.Parse(sValues);
                            return Command_TariffRates(tmp);
                        }
                        break;
                    case MdmCommand.DATA_REQ:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return Command_DataRequest(sValues[0]);
                        }

                        break;
                    case MdmCommand.PUSH_PERIOD:
                        iParameterRequired = 2;
                        if (sValues.Length == 2)
                        {
                            return Command_SetPushPeriod(sValues);
                        }
                        break;
                    default:
                        return base.Encode(CommandCode, value);
                }
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = string.Format("Exception parsing command '{0}': {1}", CommandCode, ex.ToString());
                return null;
            }
            ErrorMessage = string.Format("Wrong number of parameters for '{0}' command: provided {1} instead of {2}", CommandCode, sValues.Length, iParameterRequired);
            return null;
        }

        //************************************************************************

        public List<DlmsRequestData> Command_ChangeContractProfile(DateTime change)
        {
            try
            {
                string cosemDatetime = Dlms_DataManager.DateTimeToCompleteCosemString(change);
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                DataParametersBuilder parametersList = new DataParametersBuilder();
                parametersList.AddOctetString(cosemDatetime);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ActivityCalendar, DlmsAttributeId.Attr10, parametersList.Lista));
                return lRequests;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception: {1}", ex, currentStrategy.IDTLT, ex.Message);
                return null;
            }
        }

        public List<DlmsRequestData> Command_SeasonProfileTariffTable(PreProtected_SeasonProfileTariffTable mcr)
        {
            //Limitazioni Janz
            if (mcr.SeasonTable.Length > 12)
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only up to 12 season changes ({0} requested)", mcr.SeasonTable.Length);
                return null;
            }
            if (mcr.SeasonTable.Any(t => t.SeasonID.Length > 1))
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only season ID of lenght 1");
                return null;
            }
            if (mcr.SeasonTable.Any(t => t.WeekId.Length > 1))
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only week ID of lenght 1");
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            foreach (SeasonProfileTariff item in mcr.SeasonTable)
            {
                parametersList.OpenStructure();
                parametersList.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(item.SeasonID));
                parametersList.AddOctetString(item.SeasonChange.ToByteArray());
                parametersList.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(item.WeekId));
                parametersList.CloseStructure();
            }
            parametersList.CloseArray();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ActivityCalendar, DlmsAttributeId.Attr7, parametersList.Lista));
            return lRequests;
        }

        public List<DlmsRequestData> Command_WeekProfileTariffTable(PreProtected_WeekProfileTariffTable mcr)
        {
            //Limitazioni Janz
            if (mcr.WeekTable.Length > 12)
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only up to 12 Week types ({0} requested)", mcr.WeekTable.Length);
                return null;
            }
            if (mcr.WeekTable.Any(t => t.WeekID.Length > 1))
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only week ID of lenght 1");
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            foreach (WeekProfileTariff item in mcr.WeekTable)
            {
                parametersList.OpenStructure();
                parametersList.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(item.WeekID));
                for (int i = 0; i < 7; i++)
                    parametersList.AddUnsigned(item.DayId[i]);
                parametersList.CloseStructure();
            }
            parametersList.CloseArray();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ActivityCalendar, DlmsAttributeId.Attr8, parametersList.Lista));
            return lRequests;
        }

        public List<DlmsRequestData> Command_DayProfileTariffTable(PreProtected_DayProfileTariffTable mcr)
        {
            //Limitazioni Janz
            if (mcr.DayTable.Length > 10)
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only up to 10 Day types ({0} requested)", mcr.DayTable.Length);
                return null;
            }
            if (mcr.DayTable.Any(t => t.Switch.Count > 24))
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only up to 24 tariff swithes in a day");
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            foreach (DayProfileTariff item in mcr.DayTable)
            {
                parametersList.OpenStructure();
                parametersList.AddUnsigned(item.DayID);
                parametersList.OpenArray();
                for (int i = 0; i < item.Switch.Count; i++)
                {
                    parametersList.OpenStructure();
                    parametersList.AddOctetString(new byte[] { (byte)item.Switch[i].Hours, (byte)item.Switch[i].Minutes, 0x00, 0x00 });
                    parametersList.AddOctetString(new byte[] { 0, 0, 0, 0, 0, 0 }); //Dummy per Janz
                    parametersList.AddLongUnsigned(item.Tariff[i]);
                    parametersList.CloseStructure();
                }
                parametersList.CloseArray();
                parametersList.CloseStructure();
            }
            parametersList.CloseArray();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ActivityCalendar, DlmsAttributeId.Attr9, parametersList.Lista));
            return lRequests;
        }

        public List<DlmsRequestData> Command_TariffRates(PreProtected_TariffRates mcr)
        {

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();

            lRequests.AddRange(Command_DayProfileTariffTable(mcr.TariffRatesTot.DaysTable));
            lRequests.AddRange(Command_WeekProfileTariffTable(mcr.TariffRatesTot.WeeksTable));
            lRequests.AddRange(Command_SeasonProfileTariffTable(mcr.TariffRatesTot.SeasonsTable));
            lRequests.AddRange(Command_ChangeContractProfile(mcr.TariffRatesTot.CalendarTime));

            return lRequests;
        }

        public List<DlmsRequestData> Command_SpecialDaysTable(PreProtected_SpecialDaysTable mcr)
        {
            //Limitazioni Janz
            if (mcr.SpecialDaysTable.Length > 100)
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only up to 100 special days ({0} requested)", mcr.SpecialDaysTable.Length);
                return null;
            }
            if (mcr.SpecialDaysTable.Any(t => t.day_ID.Length > 1))
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only Day ID of lenght 1");
                return null;
            }
            if (mcr.SpecialDaysTable.Any(t => t.Index.Length > 2))
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only Index ID of lenght 2");
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            foreach (SpecialDays item in mcr.SpecialDaysTable)
            {
                parametersList.OpenStructure();
                parametersList.AddLongUnsigned(ushort.Parse(item.Index));
                parametersList.AddOctetString(item.SpecialDays_Date.AsValueForDateType);
                parametersList.AddUnsigned(byte.Parse(item.day_ID));
                parametersList.CloseStructure();
            }
            parametersList.CloseArray();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.Special_Days, DlmsAttributeId.Attr2, parametersList.Lista));
            return lRequests;
        }

        public List<DlmsRequestData> Command_LoadProfile1StorePeriod(uint minutes)
        {
            uint[] possibleValues = new uint[] { 5, 10, 15, 20, 30, 60 };
            if (!possibleValues.Contains(minutes))
            {
                ErrorMessage = string.Format("Janz-Contar meters allow only values 5, 10, 15, 20, 30, 60 for load profile store period");
                return null;
            }

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.AddDoubleLongUnsigned(minutes * 60);
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.LoadProfileRecordingPeriod1, DlmsAttributeId.Attr4, parametersList.Lista));
            return lRequests;
        }

        public List<DlmsRequestData> Command_DataRequest(string param)
        {
            switch (param)
            {
                case "SGR":
                    List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                    DataParametersBuilder parametersList = new DataParametersBuilder();
                    lRequests.Add(new DlmsGetRequestData(DlmsObjectId.GPRSParameters, DlmsAttributeId.Attr2, parametersList.Lista));
                    return lRequests;
                default:
                    return null;
            }
        }

        public List<DlmsRequestData> Command_SetPushPeriod(string[] values)
        {
            if (values.Length != 2)
            {
                ErrorMessage = string.Format("Wrong number of parameters {0}", values.Length);
                return null;
            }

            if (values.All(s => string.IsNullOrEmpty(s)))
            {
                ErrorMessage = string.Format("Missing parameters {0}", values.Length);
                return null;
            }

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder parametersList;
            uint minutes = 0;
            for (int i = 0; i < values.Length; i++)
            {
                if (!string.IsNullOrEmpty(values[i]))
                {
                    if (uint.TryParse(values[i], out minutes))
                    {
                        parametersList = new DataParametersBuilder();
                        parametersList.AddDoubleLongUnsigned(minutes * 60);
                        lRequests.Add(new DlmsSetRequestData((DlmsObjectId.CF1_PushPeriod + (uint)(i * 0x100)), DlmsAttributeId.Attr2, parametersList.Lista));
                    }
                }
            }
            return lRequests;
        }

        #region Override di DisconnectControl    .
        public override List<DlmsRequestData> Command_DisconnectControl(PreProtected_DisconnectControl mcr)
        {
            DlmsMethodId methodId;
            string command = mcr.Operation.ToUpper();
            if (command == "CC")       //Comando Chiusura
            {
                methodId = DlmsMethodId.Method1;
            }
            else if (command == "AR")  //Abilita riapertura
            {
                methodId = DlmsMethodId.Method2;
            }
            else if (command == "CAP") //Chiusura e abilitazione apertura con password
            {
                ErrorMessage = string.Format("Command '{0}' not implemented", command);
                return null;
            }
            else if (command == "ARP") //Abilitazione riapertura con pasword
            {
                ErrorMessage = string.Format("Command '{0}' not implemented", command);
                return null;
            }
            else if (command == "AN")  //Annulla precedente comando in corso
            {
                ErrorMessage = string.Format("Command '{0}' not implemented", command);
                return null;
            }
            else if (command == "NC")  //Nessun comando (?)
            {
                ErrorMessage = string.Format("Command '{0}' not implemented", command);
                return null;
            }
            else
            {
                ErrorMessage = string.Format("Command '{0}' unknown", command);
                return null;
            }
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            if (mcr.ActivationDate > DateTime.UtcNow)
            {
                //Utilizzo script per esecuzione nel futuro
                DataParametersBuilder parametersList = new DataParametersBuilder();
                parametersList.OpenStructure();
                parametersList.AddOctetString(new byte[] { 0, 0, 10, 0, 106, 255 });
                parametersList.AddLongUnsigned((ushort)(methodId == DlmsMethodId.Method1 ? 1 : 2));
                parametersList.CloseStructure();
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, parametersList.Lista));
                parametersList = new DataParametersBuilder();
                parametersList.OpenStructure();
                parametersList.AddOctetString(new byte[] { (byte)mcr.ActivationDate.Hour, (byte)mcr.ActivationDate.Minute, (byte)mcr.ActivationDate.Second, 0 });  //Time
                parametersList.AddOctetString(new byte[] { (byte)mcr.ActivationDate.Year, (byte)mcr.ActivationDate.Month, (byte)mcr.ActivationDate.Day, 255 });    //Date 
                parametersList.CloseStructure();
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, parametersList.Lista));
            }
            else
            {
                //Azione immediata
                DataParametersBuilder parametersList = new DataParametersBuilder();
                parametersList.AddInteger(0);
                lRequests.Add(new DlmsActionRequestData(DlmsObjectId.DisconnectControlObject, methodId, parametersList.Lista));
            }
            return lRequests;
        }
        #endregion

        #region Override di APN                  .

        /// <summary>
        /// Set dei soli dati relativi all'APN. ATTENZIONE con le nuove versioni non è
        /// possibile cambiare APN e RIFTEL10 con due comandi distinti nello stesso giorno
        /// </summary>
        /// <param name="apn"></param>
        /// <param name="apnUserName"></param>
        /// <param name="apnPasswprd"></param>
        /// <returns></returns>
        protected override List<DlmsRequestData> Command_Apn(string apn, string apnUserName, string apnPasswprd)
        {
            return null;
        }

        #endregion

        #region Override di AutoConnect          .

        /*
        protected override List<DlmsRequestData> Command_AutoConnect(CallingWindow[] cw)
        {
            //il metersit per ora accetta solo una finestra.
            if (cw.Length == 1)
            {
                return Command_WakeUp1(cw[0]); //Caso di una finestra 
            }
            //Ma posso permettere di inserire anche 2 finestre per ricavare l'intervallo tra le due
            else if (cw.Length == 2)
            {
                int Interval = GetCallingWindowInterval(cw);
                if (Interval < 0)
                    return null;
                cw[0].intervalInSeconds = Interval;
                return Command_WakeUp1(cw[0]);
            }
            else
            {
                LoggerManager.Error("Wrong command format");
                return null;
            }
        }

        private int GetCallingWindowInterval(CallingWindow[] cw)
        {
            int interval = 0;
            //In questo caso non vengono considerati l'anno ed il mese.
            if ((cw[0].start_year != 0xFFFF) || (cw[0].start_month != 0xFF))
            {
                LoggerManager.Error("ID {0} - Wrong command format", currentStrategy.IDTLT);
                return 0;
            }
            if ((cw[1].start_year != 0xFFFF) || (cw[1].start_month != 0xFF))
            {
                LoggerManager.Error("ID {0} - Wrong command format", currentStrategy.IDTLT);
                return 0;
            }

            DateTime start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, cw[0].start_hour, cw[0].start_minute, cw[0].start_second);
            DateTime NextWindow = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, cw[1].start_hour, cw[1].start_minute, cw[1].start_second);
            NextWindow = NextWindow.AddDays(cw[1].start_weekDay - cw[0].start_weekDay);

            interval = (int)(NextWindow - start).TotalSeconds;

            if (interval < 0)
            {
                LoggerManager.Error("ID {0} - Wrong command format", currentStrategy.IDTLT);
                return 0;
            }

            return interval;
        }
        */

        #endregion

        #region Override di Wakeup               .

        protected override List<DlmsRequestData> Command_WakeUp1(CallingWindow cw)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            //string dlmsCommand = Dlms_DataManager.BuildStringFromLogicalName((ulong)DlmsObjectId.AutoConnect);
            string nextWakeUp = string.Empty;

            if (cw.type == 'F' || cw.type == 'f')
            {
                //LoggerManager.Debug("caso F");
                //imposto il nextWakeUp a domani: alla ora indicata da begin_start
                DateTime start = DateTime.Today;
                start = start.AddDays(1);
                start = start.AddHours(cw.start_hour);
                start = start.AddMinutes(cw.start_minute);
                start = start.AddSeconds(cw.start_second);
                LoggerManager.Debug("Caso F: start = {0}", start);


                nextWakeUp = Dlms_DataManager.DateTimeToCosemString(
                    (short)start.Year,
                    (byte)start.Month,
                    (byte)start.Day,
                    Dlms_DataManager.GetUniTsDayOfWeek(start.DayOfWeek),
                    (byte)start.Hour,
                    (byte)start.Minute,
                    (byte)start.Second,
                    1,
                    DateTime.Now.IsDaylightSavingTime()
                    );
            }
            else if (cw.type == 'R' || cw.type == 'r')
            {
                //Non ho modo di impostare ina variazione random in modo che chiami ogni giorno ad ora diversa. Dovrei ridare ogni giorno un comando per 
                //variare randomicamente l'intervallo: 24 ore +/- intervallo random. Invece calcolo l'intervallo random e lo aggiungo all'ora start.
                //In questo modo chiamerà tutti i giorni allo stesso orario: orario fisso ma calcolato randomicamente tra l'istatne di inizio e di fine.

                //LoggerManager.Debug("caso R");

                DateTime start = DateTime.Today.AddHours(cw.start_hour);
                start = start.AddMinutes(cw.start_minute);
                start = start.AddSeconds(cw.start_second);
                LoggerManager.Debug("Caso R: start = {0}", start);


                DateTime end = DateTime.Today.AddHours(cw.end_hour);
                end = end.AddMinutes(cw.end_minute);
                end = end.AddSeconds(cw.end_second);

                if (end < start)
                {
                    end = end.AddDays(1);
                }
                LoggerManager.Debug("end = {0}", end);


                TimeSpan interval = end - start;
                LoggerManager.Debug("interval in seconds = {0}", interval.TotalSeconds);

                int rndIntervalInSeconds = RandomGenerator.Next((int)interval.TotalSeconds); //Posso fare tranquillamente il cast perchè l'intervallo è al massimo di 23:59:59
                LoggerManager.Debug("rndIntervalInSecons = {0}", rndIntervalInSeconds);

                DateTime rndStart = start.AddSeconds(rndIntervalInSeconds);
                if (rndStart.Day == start.Day)
                {
                    rndStart = rndStart.AddDays(1);
                }
                LoggerManager.Debug("rndStart = {0}", rndStart);

                nextWakeUp = Dlms_DataManager.DateTimeToCosemString(
                    (short)rndStart.Year,
                    (byte)rndStart.Month,
                    (byte)rndStart.Day,
                    Dlms_DataManager.GetUniTsDayOfWeek(rndStart.DayOfWeek),
                    (byte)rndStart.Hour,
                    (byte)rndStart.Minute,
                    (byte)rndStart.Second,
                    1,
                    DateTime.Now.IsDaylightSavingTime()
                    );
            }

            DataParametersBuilder paramListBuilder = new DataParametersBuilder();
            paramListBuilder.OpenStructure();
            paramListBuilder.AddOctetString(nextWakeUp);
            //paramListBuilder.AddDoubleLongUnsigned(86400); //24 ore
            paramListBuilder.AddDoubleLongUnsigned((uint)cw.intervalInSeconds);
            paramListBuilder.CloseStructure();

            List<DlmsDataParameter> windowParamList = paramListBuilder.Lista;
            //lRequests.Add(new DlmsSetRequestData(dlmsCommand, DlmsAttributeId.Attr2, windowParamList));
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr2, windowParamList));

            return lRequests;
        }

        #endregion

        #region Override di RifTel               .

        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            if (tipo == "UDP" || tipo == "GPRS")
            {
                if (indirizzo == string.Empty)
                {
                    LoggerManager.Warn("ID {0} - Detected empty IP address to set", currentStrategy.IDTLT);
                    return null;
                }
                System.Net.IPAddress IP;
                if (!System.Net.IPAddress.TryParse(indirizzo, out IP))
                {
                    LoggerManager.Warn("ID {0} - IP address {1} is not valid", currentStrategy.IDTLT, indirizzo);
                    return null;
                }
                //Un controllo sulla porta non si può fare, che sia un numero valido è già stato controllato
                LoggerManager.Debug("ID {0} - Detected valid command RifTel10", currentStrategy.IDTLT);
                return Command_SetGPRSParameters(IP, porta);
            }
            return null;
        }
        public class GPRSParameters
        {
            public UInt32 firewall_ip { get; set; }
            public UInt32 firewall_ip_mask { get; set; }
            public UInt16 reset_period { get; set; }
            public UInt32 remote_ip { get; set; }
            public UInt16 remote_port { get; set; }
            public UInt16 keep_alive { get; set; }
            public UInt16 connection_state { get; set; }
            public UInt16 aux_field_1 { get; set; }
            public UInt32 aux_field_2 { get; set; }
            public UInt32 aux_field_3 { get; set; }
            public string sms_white_list { get; set; }

            public GPRSParameters()
            {

            }

            public bool Extract(object obj)
            {
                try
                {
                    object[] AObj = (object[])obj;
                    if (AObj.Length == 11)
                    {
                        firewall_ip = (UInt32)AObj[0];
                        firewall_ip_mask = (UInt32)AObj[1];
                        reset_period = (UInt16)AObj[2];
                        remote_ip = (UInt32)AObj[3];
                        remote_port = (UInt16)AObj[4];
                        keep_alive = (UInt16)AObj[5];
                        connection_state = (UInt16)AObj[6];
                        aux_field_1 = (UInt16)AObj[7];
                        aux_field_2 = (UInt32)AObj[8];
                        aux_field_3 = (UInt32)AObj[9];
                        sms_white_list = StringByteHelper.ByteArrayToString((byte[])AObj[10]);

                        return true;
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    LoggerManager.Debug("{0}", ex.Message);
                    return false;
                }
            }

            public void UpdateIP(System.Net.IPAddress IP)
            {
                byte[] bytes = IP.GetAddressBytes();
                Array.Reverse(bytes); // flip big-endian(network order) to little-endian
                remote_ip = BitConverter.ToUInt32(bytes, 0);
            }

            public void UpdatePort(ushort port)
            {
                remote_port = port;
            }

            public List<DlmsDataParameter> CreateListDlmsParameter()
            {
                //Creo la lista dei parametri
                DataParametersBuilder paramListBuilder = new DataParametersBuilder();
                paramListBuilder.OpenStructure();
                paramListBuilder.AddDoubleLongUnsigned(firewall_ip);
                paramListBuilder.AddDoubleLongUnsigned(firewall_ip_mask);
                paramListBuilder.AddLongUnsigned(reset_period);
                paramListBuilder.AddDoubleLongUnsigned(remote_ip);
                paramListBuilder.AddLongUnsigned(remote_port);
                paramListBuilder.AddLongUnsigned(keep_alive);
                paramListBuilder.AddLongUnsigned(connection_state);
                paramListBuilder.AddLongUnsigned(aux_field_1);
                paramListBuilder.AddDoubleLongUnsigned(aux_field_2);
                paramListBuilder.AddDoubleLongUnsigned(aux_field_3);
                paramListBuilder.AddOctetString(sms_white_list);
                paramListBuilder.CloseStructure();
                return paramListBuilder.Lista;
            }

        }

        protected List<DlmsRequestData> Command_SetGPRSParameters(System.Net.IPAddress IP, ushort porta)
        {
            GPRSParameters Parameters = AskForGPRSParameters();
            if (Parameters == null)
            {
                LoggerManager.Info("ID {0} - Can't read GPRS structure for update", currentStrategy.IDTLT);
                return null;
            }

            // Aggiorno IP e porta. Se servisse aggiornare altri parametri si potrebbe fare qui 
            Parameters.UpdateIP(IP);
            Parameters.UpdatePort(porta);

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            List<DlmsDataParameter> paramList = Parameters.CreateListDlmsParameter();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.GPRSParameters, DlmsAttributeId.Attr2, paramList));
            return lRequests;

        }

        public GPRSParameters AskForGPRSParameters()
        {
            object Value;
            currentStrategy.AskValue(DlmsObjectId.GPRSParameters, DlmsAttributeId.Attr2, out Value);
            GPRSParameters Param = new GPRSParameters();
            if (Param.Extract(Value))
            {
                return Param;
            }
            return null;
        }


        #endregion

    }

    #region block request helper
    public class DlmsJanzBlockRequestHelper : DlmsBlockRequestHelper
    {
        public Dictionary<OutType, DateTime> lastKnownValues;

        public DlmsJanzBlockRequestHelper(StrategyRegistryEnhanced anagrafica, Dlms_DataManager dataManager, bool loadUncomplete) : base(anagrafica, dataManager, loadUncomplete)
        {
        }

        protected override DaysIntervalsCollection GetMissingDays(OutType otOneForAll, DateTime dtBeginCollection, DateTime dtEndCollection, DataHelper.Period period)
        {
            DateTime begin_of_request;
            if (lastKnownValues.TryGetValue(otOneForAll, out begin_of_request))
            {
                begin_of_request = dataManager.BaseTime.ConvertUTCToRemoteTime(begin_of_request);
                if (period == DataHelper.Period.Day)
                    begin_of_request = new DateTime(begin_of_request.Year, begin_of_request.Month, begin_of_request.Day).AddDays(1) + dataManager.BaseTime.OFG;
                if (period == DataHelper.Period.Billing)
                    begin_of_request = new DateTime(begin_of_request.Year, begin_of_request.Month, 1).AddMonths(1) + dataManager.BaseTime.OFG;
            }
            else
                begin_of_request = dtBeginCollection;
            if (begin_of_request.Date <= dtEndCollection)
                return new DaysIntervalsCollection(new DaysInterval(begin_of_request.Date, dtEndCollection));
            return new DaysIntervalsCollection();
        }
    }
    #endregion block request helper

}



