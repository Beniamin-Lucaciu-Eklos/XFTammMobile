using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public abstract class CtrBaseStrategy : BaseStrategy, ICtrBaseStrategy
    {
        protected CtrDataManager mDataManager { get { return (CtrDataManager)BaseDataMan; } }
        protected CtrBaseProtocol ctrBaseProtocol { get { return (CtrBaseProtocol)baseProtocol; } }

        public new ICtrBaseProtocol Protocol => (ICtrBaseProtocol)base.baseProtocol;
        public new ICtrDataManager DataManager => (ICtrDataManager)base.BaseDataMan;

        protected bool isNotConfigured; //Era in base ma è tipica di CTR

        //Il profilo da usare in tutte le comunicazioni CTR.

        //Tuttavia dobbiamo gestire anche il profilo 1 perchè ci sono alcuni meter che rispondono col profilo 1
        //Inoltre dobbiamo fare distinzione tra i profilo indicato nei pacchetti inviati e ricevuti dal meter e
        //il valore di profilo utilizzato per recuperare chiavi e password. Nelle anagrafiche c'è un solo profilo
        //e non è detto che ci sia per sempre, quindi quando il meter risponde usando il profilo 1 si deve stare
        //attenti a dove andare a recuperare la chiave e la password.

        //Punto unico di definizione del profilo e del canale da usare per le comunicazioni CTR.
        //Il SAC fa tutte le sue richieste utilizzando il profilo 0 e canale 1. Si deve comunque essere pronti a
        //gestire eventuali risposte del meter che nel pacchetto riportano un profilo o un canale diversi.
        //Attenzione!! Questo valori di profilo non è più utilizzabile per recuperare le chiavi da anagrafica.
        //In anagrafica le chiavi e password sono tutte contenute in un solo elemento del dizionario dei profili,
        //e probabilmente il dizionario dei profili sparità. 
        public const byte channel = 1;

        protected const int MaxNumberOfIDsInAQuery = 3;
        public int IndicativeNumberOfTraceRequests { get; set; } = 60;
        protected const int MAX_NUMBER_OF_EVENTS_QUERIES = 10;
        protected const ushort MaxNumberOfEventsInASession = 30;
        protected const int AnswerTimeout = 60000;                  //5000

        protected const string StringToDisplayInIndentificationResponse = "Configurazione OK";

        protected int dayIntervalForDailyTraces = 15;
        //protected MDMCommandsToCTRObjectsConverter commandConverter = new MDMCommandsToCTRObjectsConverter();
        //protected ProcedureData procedureData = new ProcedureData();
        protected bool waitForEndSessionAnswer = true; //metto true, ma sono 5 true e 5 false
        protected bool identExtracted = false;

        private MeterInfo privMeterInfo;
        protected virtual MeterInfo meterInfo
        {
            get { return privMeterInfo; }
            set { privMeterInfo = value; }
        }

        protected bool syncroClockSent = false;
        protected byte SET_CLOCK_MODE;

        protected Codeves codeves;
        protected CtrFunctions AnswerFunction = CtrFunctions.ANSWER;

        protected ClockInLimits clockInLimits = ClockInLimits.NullValue;
        public enum ClockInLimits
        {
            NullValue,
            BelowLower,
            Between,
            OverUpper,
        }
        protected string TraceCString = "TraceC";
        public CtrCommandManager ctrCommandManager; //Messo public per i test

        public CtrBaseStrategy(ICtrBaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            codeves = new Codeves(anagrafica.Parameters.parameters);
            //Per i CTR non è ammesso impostare il massimo ad un valore diverso da 120 minuti
            TimeLimitToSkipSetClock.Upper = TimeSpan.FromMinutes(120);
        }

        protected virtual void SendCommands(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {sr.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
                return;
            }

            //Se durante la esecuzione dei comandi ci sono errori di comunicazione viene aggiornata la 
            //executeResult del ctrCommandManager
            ctrCommandManager.SendCommands(channel, passw, sr, ref bResultFilled);

            //Se durante la esecuzione dei comandi ci sono errori di comunicazione viene aggiornata la 
            //executeResult del ctrCommandManager.
            //Aggiorno la executeResult della strategia con la executeResult del ctrCommandManager.
            //In questo modo riporto anche sulla strategia eventuali errori di comunicazione avvenuti
            //nella fase di invio di comandi.
            executeResult = ctrCommandManager.executeResult;
        }

        #region estraiDati

        /// <summary>
        /// Estrazione dei dati senza salvataggio in TraceMeasure.
        /// Utile per quegli oggetti che vengono chiesti senza la necessità di tenerne traccia:
        /// identification, tabelle, eventi, o alcuni registri come sigilli, batterie, campo GSM 
        /// e simili.
        /// </summary>
        /// <param name="dataPack">Il pacchetto ricevuto</param>
        /// <param name="sr">La StrategyResult da popolare</param>
        /// <returns></returns>
        protected bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            return BaseDataMan.EstraiDati(dataPack, sr);
        }


        /// <summary>
        /// Da utilizzare con le voluntary, ossia quando non si conosce il tipo di pacchetto che si sta estraendo.
        /// In un SMS possono esserci delle traces o dei register, e quando decodifico il  pacchetto
        /// non so cosa contenga perchè il pacchetto non è arrivato a seguito di iuna richiesta.
        /// </summary>
        /// <param name="dataPack">Il pacchetto ricevuto</param>
        /// <param name="sr">La StrategyResult da popolare</param>
        /// <returns></returns>
        protected bool EstraiDatiAndMeasureAcquire(object dataPack, IStrategyResult sr)
        {
            CtrPacket ctrPack = (CtrPacket)dataPack;

            if ((((CtrStructs)ctrPack.ByStruct) == CtrStructs.TRACE) ||
                (((CtrStructs)ctrPack.ByStruct) == CtrStructs.TRACE_C))
            {
                return EstraiDatiAndMeasureAcquireTrace(dataPack, sr);
            }
            return BaseDataMan.EstraiDati(dataPack, sr);
        }

        /// <summary>
        /// Da utilizzare quando si vuole estrarre un register ed inserirlo nella traceMeasure.
        /// </summary>
        /// <param name="dataPack">Il pacchetto ricevuto</param>
        /// <param name="sr">La StrategyResult da popolare</param>
        /// <param name="ctrObject">L'oggetto CTR</param>
        /// <param name="tmCheck">Indica se si deve inserire in TraceMeasure</param>
        /// <param name="date">La data da inserire in TraceMeasure</param>
        /// <returns></returns>
        public virtual bool EstraiDatiAndMeasureAcquireRegister(object dataPack, IStrategyResult sr, CtrObj ctrObject, bool tmCheck, DateTime date)
        {
            bool retVaL = BaseDataMan.EstraiDati(dataPack, sr);
            if ((retVaL) && (tmCheck))
            {
                CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)ctrObject);
                OutType otGrandezza = objProps.destNameCode;
                anagrafica.Parameters.MeasureAcquired(otGrandezza, date);
            }

            return retVaL;
        }


        /// <summary>
        /// Da utilizzare quando si sta estraendo un acchetto Trace o TraceC.
        /// I dati del pacchetto vengono estratti in MeterReading se sono delle traces di
        /// totalizzatori, oppure in Metertrace, se sono delle traces di campioni orari o quartorari. 
        /// </summary>
        /// <param name="dataPack">Il pacchetto ricevuto</param>
        /// <param name="sr">La StrategyResult da popolare</param>
        /// <returns></returns>
        public bool EstraiDatiAndMeasureAcquireTrace(object dataPack, IStrategyResult sr)
        {
            CtrPacket ctrPack = (CtrPacket)dataPack;

            if (((CtrStructs)ctrPack.ByStruct != CtrStructs.TRACE) &&
                ((CtrStructs)ctrPack.ByStruct != CtrStructs.TRACE_C))
            {
                return BaseDataMan.EstraiDati(dataPack, sr);
            }

            OutType outType = ((CtrDataManager)BaseDataMan).GetTraceOutType(ctrPack, (CtrStructs)ctrPack.ByStruct, (CtrFunctions)ctrPack.ByFunct);
            if (outType == OutType.None)
                return BaseDataMan.EstraiDati(dataPack, sr);


            List<MeterTrace> tracesBefore = sr.Trace.Where(mr => mr.PhysicalQuantity == outType).ToList();
            List<MeterReading> readingsBefore = sr.Readings.Where(mr => mr.PhysicalQuantity == outType).ToList();


            //Anche in caso di errore durante la estrazione posso aver estratto qualcosa
            bool retVaL = BaseDataMan.EstraiDati(dataPack, sr);


            List<MeterTrace> tracesAfter = sr.Trace.Where(mr => mr.PhysicalQuantity == outType).ToList();
            List<MeterReading> readingsAfter = sr.Readings.Where(mr => mr.PhysicalQuantity == outType).ToList();

            List<MeterTrace> tracesAdded = tracesAfter.Where(mr => !tracesBefore.Contains(mr)).ToList();
            List<MeterReading> readingAdded = readingsAfter.Where(mr => !readingsBefore.Contains(mr)).ToList();

            //Ho selezionato le date di tutte e sole le MeterReading/MeterTrace che ho estratto 
            //* Se la MeterReading/MeterTrace era già in traceMeasure allora devo toglierla
            //  dalla strategyResult perchè è già presente.
            //* Se la data non era già in traceMeasure allora devo lasciarla nella strategyResult
            //  ma devo chiamare la MeasureAcquired per inserirla nella TraceMeasure.



            //Processo prima le MeterTraces
            List<MeterTrace> tracesToBeRemoved = new List<MeterTrace>();
            foreach (MeterTrace mt in tracesAdded)
            {
                //* Se la MeterTrace era già presente in TraceMeasure la metto tra quelle che
                //  devono essere rimosse dalla strategyResult.
                //* Se la MeterTrace non era già presente in TraceMeasure acquisisco
                //* Acquisendo subito la MeterTrace evito di inserire eventuali doppioni
                //  (che comunque non ci saranno mai)
                //  Rimuovendo le MeterTrace tutte insieme alla fine evito errori in caso di 
                //  doppioni (che comunque non ci saranno mai)
                if ((anagrafica.Parameters.IsMeasurePresent(mt.PhysicalQuantity, mt.ReferenceDate)))
                    tracesToBeRemoved.Add(mt);
                else
                    //toBeAcquired.Add(mr);
                    anagrafica.Parameters.MeasureAcquired(mt.PhysicalQuantity, mt.ReferenceDate);
            }
            //Rimuovo tutte le MeterTrace che devo rimuovere
            sr.Trace.RemoveAll(mt => tracesToBeRemoved.Contains(mt));





            //Poi processo le MeterReading
            DateTime tmTimestamp;
            List<MeterReading> readingsToBeRemoved = new List<MeterReading>();
            foreach (MeterReading mr in readingAdded)
            {
                //* Se la MeterReading era già presente in TraceMeasure la metto tra quelle che
                //  devono essere rimosse dalla strategyResult.
                //* Se la MeterReading non era già presente in TraceMeasure acquisisco
                //* Acquisendo subito la MeterReading evito di inserire eventuali doppioni
                //  (che comunque non ci saranno mai)
                //  Rimuovendo le MeterReading tutte insieme alla fine evito errori in caso di 
                //  doppioni (che comunque non ci saranno mai)

                //Attenzione!! la data dei totalizzatori nelle MeterReading è impostata alla OFG del 
                //giorno successivo alla data di riferimento del campione nella Trace.
                //Quando vado a fare le richieste all'apparato la data che uso è la data di riferimento
                //del campione e della Trace, pertando mi farebbe comodo che la data inserita nella
                //TraceMeasure per un certo totalizzatore non sia la data di chiusura del campione,
                //ma sia la data di riferimento. Quindi se una meterReading ha il timestamp alle ore
                //OFG del giorno X devo inserire in TM le ore 00 del giorno X-1. questo solo per le 
                //MeterReading perchè contengono i totalizzatori, non si fa per le meterTrace che
                //contengono le curve.
                tmTimestamp = mr.Timestamp.AddDays(-1).AddHours(-anagrafica.OFGC);
                if ((anagrafica.Parameters.IsMeasurePresent(mr.PhysicalQuantity, tmTimestamp)))
                    readingsToBeRemoved.Add(mr);
                else
                    //toBeAcquired.Add(mr);
                    anagrafica.Parameters.MeasureAcquired(mr.PhysicalQuantity, tmTimestamp);
            }

            //Rimuovo tutte le MeterReading che devo rimuovere
            sr.Readings.RemoveAll(mr => readingsToBeRemoved.Contains(mr));



            if (retVaL)
                LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati riuscita");
            else
                LoggerManager.Warn($"ID {sr.IDTLT}: Estrazione dati fallita");

            return retVaL;
        }

        #endregion estraiDati

        #region update codeves

        protected virtual void TrimEvents(IStrategyResult sr)
        {
            if (sr.Events.Count == 0)
                return;

            //Rintraccio i Progressivi degli eventi letti nel primo pacchetto
            //Ci dovrebbero essere sempre, ma se non ce ne fossero perchè ci sono stati errori durante 
            //la decodifica allora è giusto che qui abbia un array vuoto.
            //La lista invece non è mai null perchè viene creata nel costruttore dal dataManager
            ReadOnlyCollection<uint> firstPacketProgressivi = ((CtrDataManager)BaseDataMan).EventsInFirstPacket;

            //Verifico se ci sono altri eventi oltre a quelli letti nel primo pacchetto.
            IEnumerable<MeterEvent> otherEvents = sr.Events.Where(me => !firstPacketProgressivi.Contains(me.ProgressivoEvento));

            if (!otherEvents.Any())
            {
                //Se non ho letto altri eventi allora si possono verificare due casi:
                //1) Non c'erano nuovi eventi da leggere, in tal caso tutti gli eventi che ho letto devono avere un progressivo minore
                //   o uguale al lastKnown e devo rimuovere tutti gli eventi che ho letto per evitare errori di chiave duplicata al 
                //   momento dell'inserimento nel DB =>> Rimuovo tutti gl eventi che hanno progressivo minore o uguale al lastKnownEvent.
                //2) C'erano alcuni nuovi eventi da leggere, meno di sei, dei sei eventi letti alcuni devono essere tenuti, altri 
                //   devono essere buttati. In particolare devono essere buttati quelli che hanno progressivo minore o uguale
                //   al lastKnown. Sempre per evitare errori di chieve duplicata al momento dell'inserimento nel DB.
                //   Anche in questo caso rimuovo tutti gl eventi che hanno progressivo minore o uguale al lastKnownEvent.

                uint lastKnown = codeves.GetLastKnown(LogSource.standard);
                sr.Events.RemoveAll(me => me.ProgressivoEvento <= lastKnown);
                return;
            }

            //Recupero il massimo progressivo degli eventi letti nei restanti pacchetti
            uint maxProgressivoOther = otherEvents.Max(me => me.ProgressivoEvento);

            //Attenzione!! Rimuovo tutti gli eventi che hanno progressivo maggiore (staccato) dal massimo pregressivo letto nei secondi pacchetti.
            //Sicuramente coincide con la rimozione degli eventi letti nel primo pacchetto quando questi sono staccati dai restanti, ma, per assurdo,
            //potrebbe esserci un evento nel primo pacchetto che ha progressivo piu basso del massimo progressivo letto nei restanti pacchetti.
            //Quindi questo modo di rimozione è più prudente rispetto a rimuovere tutti gli eventi il cui progressivo è contenuto in firstPacketProgressivi.
            if (!firstPacketProgressivi.Any(p => p == maxProgressivoOther + 1))
                sr.Events.RemoveAll(me => me.ProgressivoEvento > maxProgressivoOther);

            uint maxCodeve = sr.Events.Max(me => me.ProgressivoEvento);
            codeves.SetLastKnown(LogSource.standard, maxCodeve);
            codeves.UpdateAnagrafica(sr.Events);
        }

        #endregion update codeves


        #region null validity trace measures

        private List<MeterTrace> nullValTraceList = null;


        /// <summary>
        /// Il metodo aggiunge una misura fittizia con valore 0 e validità null ad una lista di MeterTrace.
        /// Alla fine del ciclo di richieste la lista di MeterTrace verrà aggiunta alla StrategyResult.
        /// Questo serve per la gestione delle ripartenze. Così si evita di chiedere sempre dei dati 
        /// non presenti sul misuratore
        /// </summary>
        /// <param name="IDTLT">L'IDTLT dell'apparato. Serve solo per i log</param>
        /// <param name="when">la data di riferimento a cui aggiungere la misura fittizia</param>
        /// <param name="outType">il tipo di dato: almeno inizialmente sarà P_h, T_h, Qb_h e Qm_1h</param>
        /// <returns>true o false</returns>
        public virtual bool AddNullValidityTrace(string IDTLT, DateTime when, OutType outType)
        {
            LoggerManager.Warn($"ID {IDTLT}: Aggiungo alla lista una MeterTrace con data di riferimento {when}");

            if (nullValTraceList == null)
            {
                nullValTraceList = new List<MeterTrace>();
            }

            bool retVal = false;
            if ((outType == OutType.P_h) || (outType == OutType.T_h) || (outType == OutType.Qb_h) || (outType == OutType.Qm_1h))
            {
                MeterTrace meterTr = new MeterTrace();
                meterTr.ReferenceDate = when;
                meterTr.TraceReadingTime = DateTime.Now;
                meterTr.SummerTime = when.IsDaylightSavingTime();
                meterTr.Diag = 0;
                meterTr.Period = 1; //Non posso saperlo
                meterTr.PhysicalQuantity = outType;
                meterTr.Values = new double[25];
                meterTr.Check = new ValidityCheck[25];
                for (int i = 0; i < 25; i++)
                {
                    meterTr.Check[i] = ValidityCheck.Null;
                }
                meterTr.TariffId = new byte[25];
                nullValTraceList.Add(meterTr);
                retVal = true;
            }
            return retVal;
        }


        public virtual void AddNullValidityTracesToSr(IStrategyResult sr)
        {
            if (nullValTraceList != null)
            {
                LoggerManager.Info($"Id {sr.IDTLT} - Adding {nullValTraceList.Count} MeterTrace to StrategyResult");
                sr.Trace.AddRange(nullValTraceList);

                foreach (MeterTrace mt in nullValTraceList)
                {
                    //Prima aggiungevo la trace nulla se non presente tra le traces della StrategyResult.
                    //Adesso la aggiungo se non è presente nella traceMeasure. Verifica se è corretto.
                    //Faccio così per omogeneità con quanto fatto nel metodo estraiDatiAndMeasureAcquireTrace
                    if (!(anagrafica.Parameters.IsMeasurePresent(mt.PhysicalQuantity, mt.ReferenceDate)))
                    {
                        sr.Trace.Add(mt);
                        anagrafica.Parameters.MeasureAcquired(mt.PhysicalQuantity, mt.ReferenceDate);
                    }
                }
            }
        }

        public virtual void ClearNullValidityTraceList(string sLogId)
        {
            if (nullValTraceList != null)
            {
                LoggerManager.Info($"Id {sLogId} - Cleaning MeterTrace list from {nullValTraceList.Count} elements");
                nullValTraceList.Clear();
            }
            else
            {
                LoggerManager.Info($"Id {sLogId} - MeterTrace list is already empty");
            }
        }

        #endregion null validity trace measures

        public static void UpdateStatoComando((MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) sendReceiveResult, ref StatoComando statoComando)
        {
            if ((sendReceiveResult.CommunicRes != MeterCommunicationResult.OK_OK) || (sendReceiveResult.PacketStatus != StatoPacchetto.Pacchetto_atteso))
                statoComando = StatoComando.Ko;
        }

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {

            switch (Grandezza)
            {
                case OutType.Qb_h:
                    return 0;
                case OutType.P_h:
                    return 1;
                case OutType.T_h:
                    return 2;
                case OutType.Qm_1h:
                    return 3;
                case OutType.Tot_Vb_g:
                    return 4;
                case OutType.Tot_Vme_g:
                    return 5;
                default:
                    return -1;
            }
        }

        private static Dictionary<Costruttore, ValueAndTypeCouple[]> QueryObjectsDictionary = null;

        private static void BuildDictionary()
        {
            QueryObjectsDictionary = new Dictionary<Costruttore, ValueAndTypeCouple[]>();

            foreach (Costruttore cost in Enum.GetValues(typeof(Costruttore)))
            {
                switch (cost)
                {
                    case Costruttore.AIMAG:
                    case Costruttore.CPL_ECOR:
                    case Costruttore.DeD_IMPFC:
                    case Costruttore.DED_IMPFR:
                    case Costruttore.ELGAS_PICOELCOR:
                    case Costruttore.ELSTER_MTU155:
                    case Costruttore.FAST:
                    case Costruttore.FIORENTINI_MODUS:
                    case Costruttore.FIMIGAS_UNIGAS300:
                    case Costruttore.FIORENTINI_EXPLORER:
                    case Costruttore.FIORENTINI_HM:
                    case Costruttore.FLONIDAN_UNIFLO:
                    case Costruttore.IGS:
                    case Costruttore.SACOFGAS:
                    case Costruttore.SENECA:
                    case Costruttore.TECNOSYSTEM_ECOCUBO:
                    case Costruttore.TECNOSYSTEM_PITAGORA:
                    case Costruttore.METRIX_MX3000:
                    case Costruttore.WATERTECH_WTGS:
                    case Costruttore.FIORENTINI_MODUSSLIM_SG:
                    case Costruttore.FIORENTINI_MODUS_SG:
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CtrObj.P_h), new ValueAndTypeCouple(CtrObj.T_h), new ValueAndTypeCouple(CtrObj.Qb_h), new ValueAndTypeCouple(CtrObj.Qm_1h) });
                        break;
                    case Costruttore.CPL_EG:
                    case Costruttore.SICONIA_EG:
                        //Mi baso sul fatto che tutti i CPL_EG sono di classe AB1 qindi non hanno il Qm_1h, perciò tolgo la richiesta.
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CtrObj.P_h), new ValueAndTypeCouple(CtrObj.T_h), new ValueAndTypeCouple(CtrObj.Qb_h) });
                        break;
                    case Costruttore.ZENNER:
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CtrObj.Vb_g), new ValueAndTypeCouple(CtrObj.DiagRidStoricaDay) });
                        break;
                    case Costruttore.DRESSER_GSM_CTR:
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CtrObj.Tot_Vb_pf), new ValueAndTypeCouple(CtrObj.Tot_Vme_pf) });
                        break;
                    case Costruttore.METERITALIA_F4_CTR:
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CtrObj.Tot_Vb_g), new ValueAndTypeCouple(CtrObj.Tot_Vbe_g)/*, new ValueAndTypeCouple(CTRStructs.TABLE_DECF2)*/ });
                        break;
                    default:
                        //questi non sono costruttori di apparati CTR
                        break;
                }

            }
        }


        private CTRObjectLists FetchIDsByCategoryAndSla()
        {
            CTRObjectLists objectListsToQuery = new CTRObjectLists();
            FetchPhase(objectListsToQuery);
            CustomIdsCorrection(objectListsToQuery);
            return objectListsToQuery;
        }


        protected void FetchPhase(CTRObjectLists objectListsToQuery)
        {
            string key = string.Empty;

            LoggerManager.Debug($"ID {anagrafica.IDTLT}: COST:{anagrafica.COST}, CLA:{anagrafica.CLA}, CODSLA:{anagrafica.CODSLA}, DISCO:{anagrafica.DISCO}");

            bool constBasedSearch = (anagrafica.CODSLA == 0);
            if (!constBasedSearch)
            {
                key = key + anagrafica.CLA.ToString() + ";" + anagrafica.CODSLA.ToString() + ";" + anagrafica.DISCO.ToString();
                constBasedSearch = !SlaBasedObjectSelection(key, objectListsToQuery);
            }
            if (constBasedSearch)
            {
                ConstructorBasedObjectSelection(anagrafica.COST, objectListsToQuery);
            }
        }


        private bool SlaBasedObjectSelection(string key, CTRObjectLists objectListsToQuery)
        {
            SlaEntry slaEntry = null;

            slaEntry = SLACache.GetSlaCacheArray(key);
            if (slaEntry == null)
                return false;

            LoggerManager.Debug($"ID {anagrafica.IDTLT}: trovata una slaEntry con la chiave richiesta: {key}");
            for (int index = 0; index < slaEntry.Dati.Length; index++)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: slaEntry.dati[{index}] = {slaEntry.Dati[index]}");
                string[] stringParts = slaEntry.Dati[index].Split(';');
                FlagSLA queryPeriod;
                if (stringParts.Length == 2)
                {
                    try
                    {
                        queryPeriod = (FlagSLA)Enum.Parse(typeof(FlagSLA), stringParts[1]);
                    }
                    catch (ArgumentException)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT}: La stringa \"{stringParts[1]}\" relativa al periodo non è valida. Uso \"Giornaliero\"");
                        queryPeriod = FlagSLA.Giornaliero;
                    }
                    switch (stringParts[0])
                    {
                        case "TOTVBPFC":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.AddStructDataToTableList(CtrStructs.TABLE_DECF);
                            }
                            break;

                        case "TOTVBPFP":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.AddStructDataToTableList(CtrStructs.TABLE_DECF);
                            }
                            break;

                        case "TOTVB":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                //objectListsToQuery.AddCtrObjToRegisterList(CTRObj.Tot_Vb);
                                objectListsToQuery.AddCtrObjToTraceCDList(CtrObj.Tot_Vb_g);
                            }
                            break;

                        case "TOTVM":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                //objectListsToQuery.addCtrObjToRegisterList(CTRObj.Tot_Vm);
                                objectListsToQuery.AddCtrObjToTraceCDList(CtrObj.Tot_Vm_g);
                            }
                            break;

                        case "TOTVBPFC123":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.AddStructDataToTableList(CtrStructs.TABLE_DECF);
                            }
                            break;

                        case "TOTVMALL":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.AddCtrObjToRegisterListTmCheck(CtrObj.Tot_Vme);
                            }
                            break;

                        case "TOTVMALL123":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.AddStructDataToTableList(CtrStructs.TABLE_DECF);
                            }
                            break;

                        case "TOTVBPFP123":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.AddStructDataToTableList(CtrStructs.TABLE_DECF);
                            }
                            break;

                        case "QBCMAXG":
                            objectListsToQuery.AddCtrObjToTraceCDList(CtrObj.Qbc_max_g);
                            break;

                        case "DIAG":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                AddDiagObjects(objectListsToQuery);
                            }
                            break;

                        case "QBH":
                            objectListsToQuery.AddCtrObjToTraceCHList(CtrObj.Qb_h);
                            break;

                        case "QMH":
                            objectListsToQuery.AddCtrObjToTraceCHList(CtrObj.Qm_1h);
                            break;

                        case "VBG":
                            //objectListsToQuery.addCtrObjToTraceDList(CTRObj.Tot_Vb_g);
                            objectListsToQuery.AddCtrObjToTraceDList(CtrObj.Vb_g);
                            break;

                        case "PMH":
                            if ((anagrafica.COST == Costruttore.FIORENTINI_EXPLORER) || (anagrafica.COST == Costruttore.TECNOSYSTEM_ECOCUBO))
                            {
                                objectListsToQuery.AddCtrObjToTraceHList(CtrObj.P_h);
                            }
                            else
                            {
                                objectListsToQuery.AddCtrObjToTraceCHList(CtrObj.P_h);
                            }
                            break;

                        case "TMH":
                            if ((anagrafica.COST == Costruttore.FIORENTINI_EXPLORER) || (anagrafica.COST == Costruttore.TECNOSYSTEM_ECOCUBO))
                            {
                                objectListsToQuery.AddCtrObjToTraceHList(CtrObj.T_h);
                            }
                            else
                            {
                                objectListsToQuery.AddCtrObjToTraceCHList(CtrObj.T_h);
                            }
                            break;

                        case "QBQMPMTM15":
                            if (IsQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.AddCtrObjToTrace15List(CtrObj.Qb_15);
                                objectListsToQuery.AddCtrObjToTrace15List(CtrObj.Qm_15);
                                objectListsToQuery.AddCtrObjToTrace15List(CtrObj.P_15);
                                objectListsToQuery.AddCtrObjToTrace15List(CtrObj.T_15);
                            }
                            break;

                            //case "PROVA":
                            //    //Utile per debug
                            //    break;
                    }
                }
            }
            return true;
        }

        private void ConstructorBasedObjectSelection(Costruttore cost, CTRObjectLists objectListsToQuery)
        {
            if (QueryObjectsDictionary == null)
            {
                BuildDictionary();
            }
            if (QueryObjectsDictionary.ContainsKey(cost))
            {
                ValueAndTypeCouple[] objectsToQuery = null;
                QueryObjectsDictionary.TryGetValue(cost, out objectsToQuery);
                objectListsToQuery.AddObjects(cost, objectsToQuery);
            }
        }



        //Questo metodo è utile per apportare correzioni custom agli object ID da richiedere.
        //Ad esempio per IGS, se l'oggetto P_h compare tra le query da eseguire si puo' aggiungere anche il Tot_Vme_g 
        //per correggere il valore che arriva nelle trace di P_h e che sappiamo essere sbagliato.
        //Anche negli HM25 (Fiorentini V8) possiamo aggiungere l'oggetto Tot_Vb_g perchè quello che arriva nelle traces di Qb_h è sbagliato.
        //Lo uso anche in CPL per togliere le richieste di P_h e T_h quando il CIA è EG25 o 10G25 e negli Zenner per la richiesta dello stato della valvola.
        protected virtual void CustomIdsCorrection(CTRObjectLists objectListsToQuery)
        {
        }

        protected virtual void AddDiagObjects(CTRObjectLists objectListsToQuery)
        {
            objectListsToQuery.AddCtrObjToTraceCDList(CtrObj.DiagRidStoricaDay);
            objectListsToQuery.AddCtrObjToRegisterListNoTmCheck(CtrObj.ALL_PA);
            objectListsToQuery.AddCtrObjToRegisterListNoTmCheck(CtrObj.GSM1);
            //Per i CPL devo usare un altro oggetto: il CTRObj.BatterieOreUtilizzo
            objectListsToQuery.AddCtrObjToRegisterListNoTmCheck(CtrObj.BatterieAutonomiaResidua);
        }

        private void FetchIDsByCategoryAndSlaBackup(out CtrObj[] registerBIDs, out CtrObj[] traceBIDs, out CtrObj[] traceCBIDs)
        {
            registerBIDs = new CtrObj[] { };
            traceBIDs = new CtrObj[] { };
            traceCBIDs = new CtrObj[] { };

            switch (anagrafica.CLA)
            {
                case Classe.A:
                    {
                        switch (anagrafica.CODSLABK)
                        {
                            case 0:
                                break;

                            case 1:
                                registerBIDs = new CtrObj[]
                                {
                                };

                                traceBIDs = new CtrObj[]
                                {
                                };

                                traceCBIDs = new CtrObj[]
                                {
                                    CtrObj.Qb_h,
                                    CtrObj.Qm_1h,
                                };

                                break;
                        }
                    }
                    break;

                case Classe.A1:
                case Classe.A2:
                    switch (anagrafica.CODSLABK)
                    {
                        default:
                            break;
                    }
                    break;
                case Classe.B:
                    switch (anagrafica.CODSLABK)
                    {
                        case 0:
                            registerBIDs = new CtrObj[]
                                {
                                };

                            traceBIDs = new CtrObj[]
                                {
                                };

                            traceCBIDs = new CtrObj[]
                                {
                                    CtrObj.Qb_h,
                                    CtrObj.Qm_1h,
                                };
                            break;

                        default:
                            break;
                    }
                    break;
                case Classe.C:
                    switch (anagrafica.CODSLABK)
                    {
                        default:
                            break;
                    }
                    break;
            }
        }

        protected void AskForDataByCategoryAndSla(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CTRObjectLists objectListsToQuery = FetchIDsByCategoryAndSla();
                try
                {
                    if (objectListsToQuery.registerListTmCheck.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query per {objectListsToQuery.registerListTmCheck.Count} oggetti register con controllo sulla presenza del dato");
                        AskForRegister(objectListsToQuery.registerListTmCheck.ToArray(), byChannel, passw, sr, ref bResultFilled, true);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query register con controllo sulla presenza del dato schedulata");
                    }

                    if (objectListsToQuery.registerListNoTmCheck.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query per {objectListsToQuery.registerListNoTmCheck.Count} oggetti register senza controllo sulla presenza del dato");
                        AskForRegister(objectListsToQuery.registerListNoTmCheck.ToArray(), byChannel, passw, sr, ref bResultFilled, false);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query register senza controllo sulla presenza del dato schedulata");
                    }



                    if (objectListsToQuery.trace15List.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query trace per {objectListsToQuery.trace15List.Count} oggetti quartorari");
                        //Trace
                        AskForTrace(false, objectListsToQuery.trace15List.ToArray(), byChannel, passw, (byte)TracePeriod.period15min, sr, ref bResultFilled);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query trace di oggetti quartorari schedulata");
                    }

                    if (objectListsToQuery.traceHList.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query trace per {objectListsToQuery.traceHList.Count} oggetti orari");
                        //Trace
                        AskForTrace(false, objectListsToQuery.traceHList.ToArray(), byChannel, passw, (byte)TracePeriod.period1h, sr, ref bResultFilled);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query trace di oggetti orari schedulata");
                    }

                    if (objectListsToQuery.traceDList.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query trace per {objectListsToQuery.traceDList.Count} oggetti giornalieri");
                        //Trace
                        AskForTrace(false, objectListsToQuery.traceDList.ToArray(), byChannel, passw, (byte)TracePeriod.period1g, sr, ref bResultFilled);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query trace di oggetti giornalieri schedulata");
                    }

                    if (objectListsToQuery.traceMList.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query trace per {objectListsToQuery.traceMList.Count} oggetti mensili");
                        //Trace
                        AskForTrace(false, objectListsToQuery.traceMList.ToArray(), byChannel, passw, (byte)TracePeriod.period1m, sr, ref bResultFilled);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query trace di oggetti mensili schedulata");
                    }

                    if (objectListsToQuery.traceYList.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query trace per {objectListsToQuery.traceYList.Count} oggetti annuali");
                        //Trace
                        AskForTrace(false, objectListsToQuery.traceYList.ToArray(), byChannel, passw, (byte)TracePeriod.period1y, sr, ref bResultFilled);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query trace di oggetti annuali schedulata");
                    }




                    if (objectListsToQuery.traceCHList.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query traceC per {objectListsToQuery.traceCHList.Count} oggetti orari");
                        //TraceC
                        AskForTrace(true, objectListsToQuery.traceCHList.ToArray(), byChannel, passw, (byte)TraceCPeriod.period1h, sr, ref bResultFilled);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query traceC di oggetti orari schedulata");
                    }

                    if (objectListsToQuery.traceCDList.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query traceC per {objectListsToQuery.traceCDList.Count} oggetti giornalieri");
                        //TraceC
                        AskForTrace(true, objectListsToQuery.traceCDList.ToArray(), byChannel, passw, (byte)TraceCPeriod.period1g, sr, ref bResultFilled);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query traceC di oggetti giornalieri schedulata");
                    }

                    if (objectListsToQuery.traceCMList.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query traceC per {objectListsToQuery.traceCMList.Count} oggetti mensili");
                        //TraceC
                        AskForTrace(true, objectListsToQuery.traceCMList.ToArray(), byChannel, passw, (byte)TraceCPeriod.period1m, sr, ref bResultFilled);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query traceC di oggetti mensili schedulata");
                    }



                    if (objectListsToQuery.tablesList.Count > 0)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Schedulate query per {objectListsToQuery.tablesList.Count} strutture TABLE_DEC, TABLE_DE0 o TABLE_DECF");
                        foreach (CtrStructs tableToQuery in objectListsToQuery.tablesList)
                        {
                            AskForTable(byChannel, passw, tableToQuery, sr, ref bResultFilled);
                        }
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Nessuna query di strutture TABLE_DEC, TABLE_DE0 o TABLE_DECF schedulata");
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"Errore: {ex.Message + Environment.NewLine + ex.StackTrace}");
                }
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        protected void AskForDigitalOutput(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrObj[] registerBIDs = new CtrObj[]
                                        {
                                                CtrObj.Conf_DO_1,
                                                CtrObj.Conf_DO_2,
                                                CtrObj.Conf_DO_3,
                                                CtrObj.Conf_DO_4,
                                                CtrObj.Conf_DO_5,
                                                CtrObj.Conf_DO_6,
                                                CtrObj.Conf_DO_7,
                                                CtrObj.Conf_DO_8
                                        };

                AskForRegister(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        protected void AskForRifTelSac(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrObj[] registerBIDs = new CtrObj[]
                                        {
                                                CtrObj.RifTelSAC1,
                                                CtrObj.RifTelSAC2,
                                                CtrObj.RifTelSAC3,
                                                CtrObj.RifTelSAC4,
                                                CtrObj.RifTelSAC5,
                                                CtrObj.RifTelSAC6,
                                                CtrObj.RifTelSAC7,
                                                CtrObj.RifTelSAC8
                                        };

                AskForRegister(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        protected void AskForRifTelServer(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrObj[] registerBIDs = new CtrObj[]
                                        {
                                                CtrObj.RifTelServer1,
                                                CtrObj.RifTelServer2,
                                                CtrObj.RifTelServer3,
                                                CtrObj.RifTelServer4
                                        };

                AskForRegister(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        protected void AskForWakeUpWindow(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrObj[] registerBIDs = new CtrObj[] { CtrObj.WakeUp };
                AskForRegister(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }


        public List<byte[]> BuildBackupUntimedQueriesForCategoryAndSla(byte byChannel, byte[] passw, StrategyRegistryEnhanced srAnagrafica)
        {
            List<byte[]> queryDumps = new List<byte[]>();
            CtrObj[] registerBIDs, traceBIDs, traceCBIDs;
            FetchIDsByCategoryAndSlaBackup(out registerBIDs, out traceBIDs, out traceCBIDs);
            try
            {
                queryDumps.AddRange(BuildBackupQueriesForCategoryRegister(registerBIDs, byChannel, passw, srAnagrafica));
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Errore: " + ex.Message + Environment.NewLine + ex.StackTrace, ex);
            }

            return queryDumps;
        }

        public List<byte[]> BuildBackupTimedQueriesForCategoryAndSla(byte byChannel, byte[] passw, StrategyRegistryEnhanced srAnagrafica, DateTime period)
        {
            List<byte[]> queryDumps = new List<byte[]>();
            CtrObj[] registerBIDs, traceBIDs, traceCBIDs;
            FetchIDsByCategoryAndSlaBackup(out registerBIDs, out traceBIDs, out traceCBIDs);

            try
            {
                queryDumps.AddRange(BuildBackupQueriesForTableTrace(traceBIDs, byChannel, passw, 2, srAnagrafica, period));
                queryDumps.AddRange(BuildBackupQueriesForTableTraceC(traceCBIDs, byChannel, passw, 1, srAnagrafica, period));
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Errore: " + ex.Message, ex);
            }
            return queryDumps;
        }

        protected virtual void AskForMeterConfigurationParameters(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            List<CtrObj> ctrObjectList = GetMeterConfigurationObjectList(sr.IDTLT);
            AskForRegister(ctrObjectList.ToArray(), byChannel, passw, sr, ref bResultFilled, false);
        }


        protected virtual List<CtrObj> GetMeterConfigurationObjectList(string pdr)
        {
            List<CtrObj> ctrObjectList = new List<CtrObj>();
            if (!identExtracted)
            {
                LoggerManager.Debug($"ID {pdr}: Non sono riuscito a recuperare i dati dalla authentication");
                ctrObjectList.Add(CtrObj.StatoDispositivo);
            }

            ctrObjectList.Add(CtrObj.StatoSigilli);
            ctrObjectList.Add(CtrObj.WakeUp);
            ctrObjectList.Add(CtrObj.RifTelSAC1);
            ctrObjectList.Add(CtrObj.RifTelSAC2);
            ctrObjectList.Add(CtrObj.CfgSpontanee0);
            ctrObjectList.Add(CtrObj.CfgSpontanee1);
            ctrObjectList.Add(CtrObj.CfgSpontanee2);

            //Composizione del gas
            ctrObjectList.Add(CtrObj.Z_i);
            ctrObjectList.Add(CtrObj.RELDENSITY);
            ctrObjectList.Add(CtrObj.AIRDENSITY);
            ctrObjectList.Add(CtrObj.GASDENSITY);
            ctrObjectList.Add(CtrObj.H2C);
            ctrObjectList.Add(CtrObj.COC);
            ctrObjectList.Add(CtrObj.CH4C);
            ctrObjectList.Add(CtrObj.N2C);
            ctrObjectList.Add(CtrObj.CO2C);

            //Attenzione! Zb_i (A.C.7) non esiste nelle versioni di protocollo inferiori alla V8.
            //Ma posso lo stesso metterlo qui. Le richieste di questo oggetto causano problemi solo ai 
            //misuratori Fiorentini con verione firmware 2v50. In tal caso il misuratore risponde con
            //un NACK con codice 0x41 (Accesso non autorizzato) mentre sarebbe più correto che rispondesse
            //con un NACK con codice 0x43 (Oggetto non implementato). 
            //Questo metodo AskForMeterConfigurationParameters è sovrascritto nella CTRV2_Socket_PF_Rx_Strategy
            //quindi per risolvere il problema è bastato togliere Zb_i dalla lista degli oggetti da richiedere 
            //in CTRV2.
            //Per quanto riguarda il CTRV3, fino ad ora non ci sono stati problemi, penso che i misuratori 
            //rispondano alla richiesta di un oggetto inesistente con un NACK con codice 0x43 (Oggetto non 
            //implementato), oppure, più probabilmente, con una answer con qualificatore ad FF come fa il 
            //Fiorentini con versione firmware 2v51. Se si verificassero problemi anche per la CTRV3 dovrei 
            //togliere da qui la richiesta dell'oggetto Zb_i, ma sarebbe necessaria una sovrascrittura di questo 
            //metodo in tutte le strategie CTR con versioni dalla 8 in su. 
            //Potrebbe valer la pena creare una strategia base per ogni versione di protocollo. La strategia 
            //stabilisce quali oggetti chiedere ed in linea di principio nn dovrebbe dipendere dalla versione di 
            //protocollo, ma se gli oggetti da chiedere cambiano col protocollo anche la strategia deve andargli dietro.
            ctrObjectList.Add(CtrObj.Zb_i);

            //ctrObjectList.Add(CTRObj.PCS_i);
            //Qui metto la V8 e non la V2 perchè è più usata
            ctrObjectList.Add(CtrObj.PCS_i_V8);
            //Composizione del gas

            //Riferimenti del server
            ctrObjectList.Add(CtrObj.RifTelServer1);
            //ctrObjectList.Add(CTRObj.RifTelServer2);
            //ctrObjectList.Add(CTRObj.RifTelServer3);
            //ctrObjectList.Add(CTRObj.RifTelServer4);
            //Riferimenti del server

            //Parametri. Gli oggetti contenuti in ConfigParametersGroup. In ConfigParametersGroup ci sono anche molti oggetti commentati.
            //Se fosse necessario fare delle richiesta anche per qualcuno di essi dovrei inserirli qui. 
            ctrObjectList.Add(CtrObj.Imp_Vm);
            ctrObjectList.Add(CtrObj.Imp_Vbs);
            ctrObjectList.Add(CtrObj.Pb);
            ctrObjectList.Add(CtrObj.Pris);
            ctrObjectList.Add(CtrObj.Tb);
            ctrObjectList.Add(CtrObj.Tris);

            return ctrObjectList;
        }


        protected virtual List<CtrObj> GetMeterInformationObjectList(IStrategyResult sr)
        {
            List<CtrObj> ctrObjectList = new List<CtrObj>();
            if (!identExtracted)
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Non sono riuscito a recuperare i dati dalla authentication");
                ctrObjectList.Add(CtrObj.ALL_PA);
            }
            ctrObjectList.Add(CtrObj.Indirizzo);
            ctrObjectList.Add(CtrObj.BatterieAutonomiaResidua);
            ctrObjectList.Add(CtrObj.GSM1);

            return ctrObjectList;
        }

        protected virtual void AskForMeterInformation(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            List<CtrObj> ctrObjectList = GetMeterInformationObjectList(sr);
            AskForRegister(ctrObjectList.ToArray(), byChannel, passw, sr, ref bResultFilled, false);
        }

        protected bool IsInRangeForSet(TimeSpan Difference)
        {
            if ((Difference >= TimeLimitToSkipSetClock.Lower && Difference <= TimeLimitToSkipSetClock.Upper) ||
                       (Difference >= -TimeLimitToSkipSetClock.Upper && Difference <= -TimeLimitToSkipSetClock.Lower))
                return true;
            return false;

        }

        protected bool IsOutOfRangeForSet(TimeSpan Difference)
        {
            if ((Difference < -TimeLimitToSkipSetClock.Upper) || (Difference > TimeLimitToSkipSetClock.Upper))
                return true;

            return false;
        }

        protected virtual void AdjustClock(byte byChannel, byte[] passw, IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Clock;
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                GetClock(passw, sr);
                if (sr.InternalInfo.clockValue == null)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT}: No clock time got from device");
                    return;
                }

                if (!isNotConfigured)
                {
                    TimeSpan tsDifference = CalculateTsDifference(sr.InternalInfo.clockValue.When);
                    sr.MeterInfo.ClockDisplacement = tsDifference.TotalSeconds;
                    if (IsInRangeForSet(tsDifference))
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Dispositivo è configurato e la differenza di orario è tale da consentire un cambio di orario");
                        clockInLimits = ClockInLimits.Between;
                        SetClock(passw, SyncNow());

                    }
                    else if (IsOutOfRangeForSet(tsDifference))
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Dispositivo è configurato e la differenza di orario è troppo alta. Impossibile cambiare orario");
                        sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
                        clockInLimits = ClockInLimits.OverUpper;
                        //Devo inviare una set clock con una differenza minore di 2 ore: leggi email di Marco Palestro di giovedì 6 settembre 2012 16:17
                        SendSetDateTimeTemp(byChannel, passw, sr.InternalInfo.clockValue, tsDifference);
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Dispositivo è configurato e la differenza di orario è bassa, non effettuo il cambio di orario");
                        clockInLimits = ClockInLimits.BelowLower;
                    }
                }
                else
                {
                    SetClock(passw, SyncNow());
                }
            }
            else
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        public virtual TimeSpan CalculateTsDifference(DateTime deviceWhen)
        {
            DateTime deviceNow = ((CtrDataManager)BaseDataMan).BaseTime.ConvertLocalToDeviceTime(DateTime.Now);
            TimeSpan tsDifference = deviceNow.Subtract(deviceWhen);// positivo se l'orologio del device va indietro
            LoggerManager.Info($"ID {anagrafica.IDTLT}: Current time on device: {deviceWhen}, Current local time converted to device time: {deviceNow}, Time difference {tsDifference.TotalSeconds}");
            return tsDifference;
        }

        protected virtual void SendSetDateTimeTemp(byte byChannel, byte[] passw, ClockValue currentDeviceClock, TimeSpan tsDifference)
        {
            //Metodo vuoto. C'è un override nella classe CTRV2_Socket_PF_Rx_Strategy per un fix sui Fiorentini.

            //Workaround per deriva dell'orario sui Fiorentini (Edison)
            //Devo inviare una set clock che abbia una differenza di 1 ora e 59 minuti rispetto al clock dell'apparato
            //Vedi email di Marco Palestro giovedì 6 settembre 2012 16:17.
        }

        public virtual ClockValue SyncNow()
        {
            return BuildClockValue(DateTime.Now);
        }

        public virtual ClockValue BuildClockValue(DateTime dt)
        {
            ClockValue result = new ClockValue();
            DateTime deviceDt = ((CtrDataManager)BaseDataMan).BaseTime.ConvertLocalToDeviceTime(dt);
            result.When = deviceDt;

            //BaseUtcOffset non considera DST quindi questa è la differenza rispetto ad UTC dovuta alla sola posizione geografica ed è fissa.
            int baseOffset = ((CtrDataManager)BaseDataMan).BaseTime.Device.BaseUtcOffset.Hours;

            //GetUtcOffset considera DST quindi questa è la differenza rispetto ad UTC Comprensiva della correzione dovuta a DST.
            int totalOffset = ((CtrDataManager)BaseDataMan).BaseTime.Device.GetUtcOffset(deviceDt).Hours;
            result.Gmt = (sbyte)baseOffset;
            result.IsLegal = baseOffset != totalOffset;

            return result;
        }

        protected virtual void SendDisplayString(byte byChannel, byte[] passw, string message)
        {
            LoggerManager.Warn("Base method was called");
        }

        protected virtual bool IsDeviceStateNotConfigured(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Warn("Base method was called");
            return true;
        }


        public virtual bool GetClock(byte[] passw, IStrategyResult sr)
        {
            bool bResultFilled = false;
            AskForRegister(new CtrObj[] { CtrObj.ClockLongFormat }, 0, passw, sr, ref bResultFilled, false);
            if (bResultFilled)
                return true;
            return false;
        }

        public virtual bool SetClock(byte[] passw, ClockValue currentDeviceClock)
        {
            LoggerManager.Warn("Base method was called");
            return false;
        }

        public virtual void SendConfigurationStatus(byte byChannel, byte[] passw, CtrConfigurationChange modo)
        {
            LoggerManager.Warn("Base method was called");
        }

        //protected virtual void AskForRegister(CTRObj[] categoryIDs, byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled, bool tmCheck)
        //{
        //    LoggerManager.Warn("Base method was called");
        //}


        #region verifica della presenza della misura nelle TraceMeasure

        protected virtual DateTime GetEarlierDayToBeRequested()
        {
            return DateTime.Today.AddDays(-PersistentStoreGlobals.MEASURE_RANGE_MAX_DAYS_STORED - 1);
        }

        //Public per il metodo di test
        public virtual bool IsMeasurePresent(CtrObj ctrObject, DateTime when)
        {
            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)ctrObject);
            OutType otGrandezza = objProps.destNameCode;

            if ((otGrandezza.ToString()).EndsWith("_g"))
            {
                return IsDailyTracePresent(otGrandezza, when);
            }

            if ((otGrandezza.ToString()).EndsWith("_pf"))
            {
                return CheckForMonthlyMeasurePresence(otGrandezza, when);
            }

            return CheckForMeasurePresence(otGrandezza, when);
        }

        protected bool IsDailyTracePresent(OutType otGrandezza, DateTime when)
        {
            //Qui ho aggiunto un giorno perchè la MeterReading viene salvata con la data di chiusura del totalizzatore, e non con la data di riferimento del totalizzatore. 
            //Visto che il totalizzatore del giorno X viene chiuso alle 6 di mattina del giorno X+1, per sapere se devo chiedere la traceC del giorno X devo vedere se nella 
            //TraceMeasure è presente il giorno X+1.
            //DateTime startDate = when.Date.AddDays(1);

            //No, con le utime modifiche, nel caso di MeterReading, nella TraceMeasure viene inserita la data diriferimento della
            //lettura e non la data di campionamento
            DateTime startDate = when.Date;
            if (startDate <= anagrafica.DTI)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Date {when} is before DTI {anagrafica.DTI} measure can not be present but return true so request will not be sent.");
                return true;
            }

            DateTime storeLimit = GetEarlierDayToBeRequested();
            if (startDate <= storeLimit)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Date {when} is before storage limit {anagrafica.DTI} measure must not be requested. Return true so request will not be sent.");
                return true;
            }

            int days = IntervalToCheckForDailyTrace(startDate, storeLimit);
            return CheckForDailyTracePresence(otGrandezza, startDate, days);
        }


        protected int IntervalToCheckForDailyTrace(DateTime startDate, DateTime storeLimit)
        {
            DateTime lowerLimit = DateTime.Compare(anagrafica.DTI, storeLimit) > 0 ? anagrafica.DTI : storeLimit;
            //Per lo stesso motivo per cui ho aggiunto un giorno al primo giorno dell'intervallo aggiungo un giorno anche all'ultimo.
            //il DTI non può essere presente nella traceMeasure ci sarà il giorno successivo.
            //Anche quando lowerLimit è pari storeLimit è giusto aggiungere un giorno per ottenere la data di cui si deve verificare la presenza in TM
            //perchè in tal caso storeLimit è pari alla data dell'ultimo totalizzatore presente nell'apparato. tale totalizzatore si chiude la mattina
            //del giorno dopo. 
            lowerLimit = lowerLimit.AddDays(1);

            int daysFromLowerLimit = (int)(startDate - lowerLimit).TotalDays * -1;
            int days = Math.Max(-14, daysFromLowerLimit);
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: anagrafica.DTI: {anagrafica.DTI} storeLimit: {storeLimit} lowerLimit: {lowerLimit} days: {days}.");
            return days;
        }

        protected virtual bool CheckForDailyTracePresence(OutType otGrandezza, DateTime startDate, int days)
        {
            return anagrafica.Parameters.AreAllMeasuresPresent(otGrandezza, startDate, days);
        }

        protected virtual bool CheckForMonthlyMeasurePresence(OutType otGrandezza, DateTime when)
        {
            return anagrafica.Parameters.IsMontlyMeasurePresent(otGrandezza, when.Year, when.Month);
        }

        protected virtual bool CheckForMeasurePresence(OutType otGrandezza, DateTime when)
        {
            return anagrafica.Parameters.IsMeasurePresent(otGrandezza, when);
        }

        #endregion verifica della presenza della misura nelle TraceMeasure

        public virtual void AskForTable(byte byChannel, byte[] passw, CtrStructs tableStructure, IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Warn("Base method was called");
        }

        protected virtual List<byte[]> BuildBackupQueriesForCategoryRegister(CtrObj[] categoryIDs, byte byChannel, byte[] passw, StrategyRegistryEnhanced srAnagrafica)
        {
            LoggerManager.Warn("Base method was called");
            return new List<byte[]>();
        }

        protected virtual List<byte[]> BuildBackupQueriesForTableTrace(CtrObj[] traceBIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyRegistryEnhanced srAnagrafica, DateTime when)
        {
            LoggerManager.Warn("Base method was called");
            return new List<byte[]>();
        }

        protected virtual List<byte[]> BuildBackupQueriesForTableTraceC(CtrObj[] traceCBIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyRegistryEnhanced srAnagrafica, DateTime when)
        {
            LoggerManager.Warn("Base method was called");
            return new List<byte[]>();
        }

        //Questo metodo deve restituire true quando si verifica una condizione particolare per cui, a fronte di un NACK non temporaneo, non
        //devo inserire una TraceMeasure con valore 0 e validità null. Un esempio di utilizzo di questo metodo è nei CPL Ecor4.
        //Nel comportamento normale, a seguito di un NACK generico dovrei inserire una TraceMeasure con valore 0 e validità null, ma questo
        //non va bene per gli Ecor4. Devo fare una eccezione. Per non riscrivere il metodo AskForTrace anche nella classe
        //CTRV8_Socket_CPL_Rx_Strategy riscrivo solo il metodo che verifica una condizione custom.
        //Questo sistema può rivelarsi utile anche in altre occasioni. Il metodo base restituisce false perchè di solito non c'è nessuna
        //eccezione alla regola, e la TraceMeasure con valore 0 e validità null deve essere inserita.
        //L'unico problema che potrebbe presentarsi se il metodo viene usato per gestire più eccezioni alla regola potrebbe essere il tipo e
        //numero di argomenti da passare al metodo. Nel caso dell'Ecor4 la decisione è presa in base alla CIA del misuratore ed al codice del
        //NACK, ma in altri casi potrebbe essere presa sulla base di altri parametri ed allora questo metodo non andrebbe più bene.
        protected virtual bool CustomExceptionCondition(CtrAckNackCodes AckNackCode)
        {
            return false;
        }

        public override void End()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: waitForEndSessionAnswer: {waitForEndSessionAnswer}");
            baseProtocol.EndSession(waitForEndSessionAnswer);
        }

        protected virtual GeneralPacket FillCtrTraceCDataPkt(CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            LoggerManager.Warn("Base method was called");
            return new GeneralPacket(0);
        }

        protected virtual GeneralPacket FillCtrTraceDataPkt(CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            LoggerManager.Warn("Base method was called");
            return new GeneralPacket(0);
        }

        protected virtual GeneralPacket FillCtrQueryRegisterPacket(byte[] passw)
        {
            LoggerManager.Warn("Base method was called");
            return new GeneralPacket(0);
        }

        protected virtual void CompleteCtrQueryRegisterPacket(GeneralPacket reqData, ushort value, ref byte indexInWIdObjArray)
        {
            LoggerManager.Warn("Base method was called");
        }

        #region Ask for Traces

        public virtual void AskForTrace(bool useTraceC, CtrObj[] categoryIDs, byte byChannel, byte[] passw, byte byPeriod, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Execute result: {executeResult} stop method execution");
                return;
            }

            sr.Bookmark = BookMarks.Traces;

            ushort numbOfConsecutiveNacks = 0;
            int numberOfTraceRequested = 0;
            bool executeQuery = false;
            DateTime when = GetEarlierDayToBeRequested();
            string traceType = useTraceC ? TraceCString : "Trace";
            CtrStructs traceStruct = useTraceC ? CtrStructs.TRACE_C : CtrStructs.TRACE;

            if (categoryIDs.Length > 0)
            {
                if (when < anagrafica.DTI.Date)
                    when = anagrafica.DTI.Date.AddDays(-1);

                bool firstQuery = true; //Questo potrei rimuoverlo
                bool started = false; //Per le stampe
                while (numberOfTraceRequested <= IndicativeNumberOfTraceRequests)
                {
                    if (executeResult == MeterCommunicationResult.OK_OK)
                    {
                        string stringaLog = string.Empty; //Serve solo per il log
                        ComputeNewQueryDataForTrace(useTraceC, byPeriod, ref when, ref executeQuery, ref stringaLog, ref firstQuery, sr);

                        if (!executeQuery)
                        {
                            if (started)
                                LoggerManager.Debug($"ID {sr.IDTLT} Stop sending requests");
                            break;
                        }

                        bool allPresent = categoryIDs.All(id => IsMeasurePresent(id, when));
                        //Se per il giorno da richedere ho già tutte le misure evito le richieste.
                        //Se invece arrivo alla data odierna eseguo la fine del ciclo altrimenti si rimarrebbe nel loop.
                        //Uso il controllo su executequery perchè è più raffinato del controllo sulla data.
                        //In realtà non sarebbe necessario perchè se executeQuery è false ci si ferma prima.
                        if ((allPresent)/* && (executeQuery)*/)
                            continue;

                        LoggerManager.Debug("ID {0} Start " + traceType + " " + stringaLog, sr.IDTLT, byPeriod, when);
                        started = true;

                        for (int index = 0; index < categoryIDs.Length; index++)
                        {
                            CtrObjProps objProps = CtrObjsInfo.GetObjProps((ushort)categoryIDs[index]);

                            if (objProps == null)
                            {
                                LoggerManager.Warn($"ID {sr.IDTLT} Undefined properties for object 0x{(ushort)categoryIDs[index]:X2}, CtrObj:{categoryIDs[index]}");
                                continue;
                            }

                            if (IsMeasurePresent(categoryIDs[index], when))
                                continue;

                            //Incremento il contatore solo se ricevo ACK o ANSWER
                            //numberOfTraceRequested++;

                            GeneralPacket reqData = FillCtrTraceGenPkt(useTraceC, categoryIDs[index], passw, byPeriod, when);
                            CtrPacket pckTC = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);

                            LoggerManager.Debug($"ID {sr.IDTLT} Asking {traceType} for CLA:{anagrafica.CLA} SLA:{anagrafica.CODSLA} ID:{(ushort)(categoryIDs[index]):X2}, CtrObj:{categoryIDs[index]} for day {when.Date}");
                            ctrBaseProtocol.PackSend(pckTC, true);

                            // attende il pacchetto di Answer Trace e lo interpreta
                            CtrPacket answPack;
                            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
                            if (nRx > 0)
                            {
                                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, AnswerFunction, traceStruct);
                                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                                {
                                    if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
                                    {
                                        //E' la prima risposta dopo un certo numero di NACK iniziali.
                                        LoggerManager.Debug($"ID {sr.IDTLT} First Answer after {numbOfConsecutiveNacks} consecutives NACKs");
                                        AddNullValidityTracesToSr(sr);
                                    }

                                    //Incremento il contatore solo se ricevo ANSWER
                                    numberOfTraceRequested++;

                                    //Azzero il numero dei NACK consecutivi
                                    numbOfConsecutiveNacks = 0;

                                    LoggerManager.Debug($"ID {sr.IDTLT} Received Answer packet");
                                    if (!EstraiDatiAndMeasureAcquireTrace(answPack, sr))
                                    {
                                        LoggerManager.Warn($"ID {sr.IDTLT} Extraction failure");
                                    }
                                    else
                                    {
                                        LoggerManager.Debug($"ID {sr.IDTLT} Extraction success");
                                        //Se è necessario chiede i totalizzatori mancanti o da sostituire
                                        //a quelli arrivati nelle traces orarie
                                        AskForMissingTotalizers(categoryIDs[index], byChannel, passw, when, sr);
                                    }

                                    // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                                    bResultFilled = true;
                                }
                                else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                                {
                                    LoggerManager.Debug($"ID {sr.IDTLT} Received NACK packet");
                                    AckNackPacket nackPkt = new AckNackPacket(answPack);

                                    //Incremento il numero dei NACK consecutivi
                                    numbOfConsecutiveNacks++;
                                    sr.NackTraceAnswers++;
                                    if (nackPkt.AckNackCode == CtrAckNackCodes.ACC_DEN)
                                    {
                                        //Password errata
                                        executeResult = MeterCommunicationResult.KO_SecurityMissing;
                                        break;
                                    }

                                    if ((!ctrBaseProtocol.IsATemporaryNack(nackPkt.AckNackCode)) && (!CustomExceptionCondition(nackPkt.AckNackCode)))
                                    {
                                        AddNullValidityTrace(sr.IDTLT, when, objProps.destNameCode);
                                    }
                                }
                                else
                                {
                                    LoggerManager.Debug($"ID {sr.IDTLT} Received unexpected packet");
                                }
                            }
                            else
                            {
                                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                                break;
                            }
                        }

                        if (when == DateTime.Today)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} All requests sent for today");
                            break;
                        }
                        LoggerManager.Debug("ID {0} End " + traceType + " " + stringaLog, sr.IDTLT, byPeriod, when);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT} No object to be requested");
            }

            if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
            {
                //Sono arrivato in fondo senza risposte valide.
                LoggerManager.Debug($"ID {sr.IDTLT} No positive answer after {numbOfConsecutiveNacks} consecutive NACKs result: {executeResult} data rif: {when}");
            }
            ClearNullValidityTraceList(sr.IDTLT);
        }

        #endregion Ask for Traces


        #region Compute new Trace query data

        protected void ComputeNewQueryDataForTrace(bool useTraceC, byte byPeriod, ref DateTime when, ref bool executeQuery, ref string stringaLog, ref bool firstQuery, IStrategyResult sr)
        {
            if (useTraceC)
                ComputeNewTraceCQueryData(byPeriod, ref when, ref executeQuery, ref stringaLog, ref firstQuery, sr);
            else
                ComputeNewTraceQueryData(byPeriod, ref when, ref executeQuery, ref stringaLog, ref firstQuery, sr);
        }


        protected virtual void ComputeNewTraceCQueryData(byte byPeriod, ref DateTime when, ref bool executeQuery, ref string stringaLog, ref bool firstQuery, IStrategyResult sr)
        {
            int dayInterval = 1;
            DateTime newDate;
            TimeSpan interval;
            executeQuery = true;

            switch (byPeriod)
            {
                case (byte)TraceCPeriod.period1h:
                    //ogni ora
                    dayInterval = 1;
                    when = when.AddDays(dayInterval);
                    //stringaLog = "ciclo di richieste campioni orari (period = {1}) per il giorno {2:dd/MM/yyyy}";
                    stringaLog = "requests cycle for hourly samples (period = {1}) of day {2:dd/MM/yyyy}";
                    //Questo perchè voglio fare anche le richieste per l'anno in corso
                    if (when >= DateTime.Today)
                    {
                        executeQuery = false;
                    }
                    break;

                case (byte)TraceCPeriod.period1g:
                    //ogni 15 giorni
                    dayInterval = dayIntervalForDailyTraces;
                    when = when.AddDays(dayInterval);
                    //stringaLog = "ciclo di richieste campioni giornalieri (period = {1}) per i 15 giorni antecedenti al {2:dd/MM/yyyy}";
                    stringaLog = "requests cycle for daily samples (period = {1}) of 15 days before {2:dd/MM/yyyy}";

                    //L'ultimo giorno per cui devo fare le query è il giorno antecedente e quello in corso.
                    //In realtà il > non si può verificare
                    if (when >= DateTime.Today.AddDays(dayInterval - 1))
                    {
                        executeQuery = false;
                    }
                    if ((when >= DateTime.Today) && (when < DateTime.Today.AddDays(dayInterval - 1)))
                    {
                        when = DateTime.Today.AddDays(-1);
                    }

                    break;

                case (byte)TraceCPeriod.period1m:
                    //ogni mese dell'anno
                    if (firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
                        //comunicato era in un anno antecedente all'anno corrente devo ripetere la richiesta 
                        //di quell'anno per avere i restanti campioni. 
                        //Riparto dal giorno della ultima comunicazione del misuratore
                        dayInterval = 1;
                        firstQuery = false;
                    }
                    else if (!firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se non sono alla prima richiesta del ciclo, ma la precedente richiesta era relativa ad un anno
                        //antecedente al corrente devo incrementare del numero di giorni uguale a quello dell'anno della
                        //precedente richiesta
                        newDate = when;
                        newDate = newDate.AddYears(1);
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    else if ((when.Year == DateTime.Now.Year) && (DateTime.Compare(when, DateTime.Now.AddMonths(-1)) <= 0))
                    {
                        //Se invece l'ultima richiesta era relativa all'anno in corso, ma non al mese in corso, 
                        //devo ripetere la richiesta dell'anno per avere i mesi mancanti. 
                        //Credo che questo caso possa capitare solo quando sono alla prima richiesta del ciclo,
                        //ma non lo metto nella condizione.
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    else
                    {
                        //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    when = when.AddDays(dayInterval);
                    //Questo perchè voglio fare anche le richieste per l'anno in corso
                    if (when > DateTime.Today)
                    {
                        when = DateTime.Today;
                    }
                    //stringaLog = "ciclo di richieste dei 12 campioni mensili (period = {1}) antecedenti al mese {2:MM/yyyy}";
                    stringaLog = "requests cycle for 12 montly samples (period = {1}) before month {2:dd/MM/yyyy}";
                    break;

                default:
                    executeQuery = false;
                    LoggerManager.Error($"ID {sr.IDTLT}: Error: invalid period {byPeriod}");
                    return;
            }
        }

        protected virtual void ComputeNewTraceQueryData(byte byPeriod, ref DateTime when, ref bool executeQuery, ref string stringaLog, ref bool firstQuery, IStrategyResult sr)
        {
            int dayInterval = 1;
            DateTime newDate;
            TimeSpan interval;
            executeQuery = true;

            switch (byPeriod)
            {
                case (byte)TracePeriod.period15min:
                    //ogni 15 minuti
                    dayInterval = 1;
                    when = when.AddDays(dayInterval);
                    if (when >= DateTime.Today)
                    {
                        executeQuery = false;
                    }
                    stringaLog = "ciclo di richieste campioni quartorari (period: {1}) per il giorno {2:dd/MM/yyyy}";
                    break;

                case (byte)TracePeriod.period1h:
                    //ogni ora
                    dayInterval = 1;
                    when = when.AddDays(dayInterval);
                    if (when >= DateTime.Today)
                    {
                        executeQuery = false;
                    }
                    stringaLog = "ciclo di richieste campioni orari (period: {1}) per il giorno {2:dd/MM/yyyy}";
                    break;

                case (byte)TracePeriod.period1g:
                    //ogni giorno del mese
                    if (firstQuery && (DateTime.Compare(when, DateTime.Now.AddMonths(-1)) <= 0))
                    {
                        //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
                        //comunicato era in un mese antecedente al mese corrente devo ripetere la richiesta 
                        //di quel mese per avere i restanti campioni. 
                        //Riparto dal giorno della ultima comunicazione del misuratore
                        dayInterval = 1;
                        firstQuery = false;

                    }
                    else if (!firstQuery && (DateTime.Compare(when, DateTime.Now.AddMonths(-1)) <= 0))
                    {
                        //Se non sono alla prima richiesta del ciclo, ma la precedente richiesta era relativa ad un mese
                        //antecedente al corrente devo incrementare del numero di giorni uguale a quello del mese della
                        //precedente richiesta
                        newDate = when;
                        newDate = newDate.AddMonths(1);
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    else if ((DateTime.Compare(when, DateTime.Now.AddMonths(-1)) > 0) &&
                             (DateTime.Compare(when, DateTime.Now) <= 0) &&
                             (when.Month == DateTime.Now.Month))
                    {
                        //Se la precedente richiesta, sia essa la prima del ciclo o no, è stata fatta nel mese corrente
                        //ripeto la richiesta dello stesso mese per ottenere i campioni mancanti
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    else
                    {
                        //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    when = when.AddDays(dayInterval);
                    if (when > DateTime.Today)
                    {
                        when = DateTime.Today;
                    }
                    stringaLog = "ciclo di richieste campioni giornalieri (period = {1}) per il mese {2:MM/yyyy}";
                    break;

                case (byte)TracePeriod.period1m:
                    //ogni mese dell'anno
                    if (firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
                        //comunicato era in un anno antecedente all'anno corrente devo ripetere la richiesta 
                        //di quell'anno per avere i restanti campioni. 
                        //Riparto dal giorno della ultima comunicazione del misuratore
                        dayInterval = 1;
                        firstQuery = false;
                    }
                    else if (!firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se non sono alla prima richiesta del ciclo, ma la precedente richiesta era relativa ad un anno
                        //antecedente al corrente devo incrementare del numero di giorni uguale a quello dell'anno della
                        //precedente richiesta
                        newDate = when;
                        newDate = newDate.AddYears(1);
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    else if ((when.Year == DateTime.Now.Year) && (DateTime.Compare(when, DateTime.Now.AddMonths(-1)) <= 0))
                    {
                        //Se invece l'ultima richiesta era relativa all'anno in corso, ma non al mese in corso, 
                        //devo ripetere la richiesta dell'anno per avere i mesi mancanti. 
                        //Credo che questo caso possa capitare solo quando sono alla prima richiesta del ciclo,
                        //ma non lo metto nella condizione.
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    else
                    {
                        //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    when = when.AddDays(dayInterval);
                    //Questo perchè voglio fare anche le richieste per l'anno in corso
                    if (when > DateTime.Today)
                    {
                        when = DateTime.Today;
                    }
                    stringaLog = "ciclo di richieste campioni mensili (period = {1}) per l'anno {2:yyyy}";

                    break;

                case (byte)TracePeriod.period1y:
                    //una volta all'anno
                    if (firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
                        //comunicato era in un anno antecedente all'anno corrente ripeto la richiesta 
                        //di quell'anno per sucurezza. 
                        //Riparto dal giorno della ultima comunicazione del misuratore
                        dayInterval = 1;
                        firstQuery = false;

                    }
                    else if (!firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se la precedente richiesta, che non è la prima, è stata fatta in un anno precedente al corrente
                        //devo incrementare di un numero di giorni pari a quelli dell'anno dell'ultima richiesta.
                        //Questa singola richiesta dovrebbe bastare perchè contiene tutti i valori annuali fino al corrente, ma per 
                        //sicurezza preferisco fare anche le richieste riferite agli anni successivi fino al corrente
                        newDate = when;
                        newDate = newDate.AddYears(1);
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    else
                    {
                        //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi (Non capita mai)
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                    }
                    when = when.AddDays(dayInterval);
                    //Se c'è voglio anche il valore annuale per l'anno in corso
                    if (when > DateTime.Today)
                    {
                        when = DateTime.Today;
                    }
                    stringaLog = "ciclo di richieste campioni annuali (period = {1}) dall'anno {2:yyyy}";
                    break;

                default:
                    executeQuery = false;
                    LoggerManager.Error($"ID {sr.IDTLT}: Errore: period {byPeriod} non valido");
                    return;
            }
        }

        #endregion Compute new Trace query data

        #region Ask for Registers

        //TMBL [CTR_SAC] public for Tamm Mobile
        public virtual void AskForRegister(CtrObj[] categoryIDs, byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled, bool tmCheck)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Execute result: {executeResult} stop method execution");
                return;
            }

            byte numberOfIDsInAQuery = 0;
            GeneralPacket reqData = FillCtrQueryRegisterPacket(passw);
            //Attenzione. Il ciclo "for" più in basso deve essere fatto su tutti e soli gli oggetti di cui si inviano le query
            //altrimenti si rischia di sbagliare la composizione delle trame, o addirittura di non inviare il pacchetto.
            //Per questo motivo faccio subito il controllo della presenza in trace measure ed elimino gli oggetti di cui non 
            //devo fare le query.
            CtrObj[] objectsToQuery;
            if (tmCheck)
            {
                objectsToQuery = (from tmpObject in categoryIDs where (!IsMeasurePresent(tmpObject, DateTime.Today)) select tmpObject).ToArray();
            }
            else
            {
                objectsToQuery = categoryIDs;
            }
            for (int index = 0; index < objectsToQuery.Length; index++)
            {
                CompleteCtrQueryRegisterPacket(reqData, UintHelper.SwapUshort((ushort)objectsToQuery[index]), ref numberOfIDsInAQuery);

                LoggerManager.Debug($"ID {sr.IDTLT} Asking register for CLA:{anagrafica.CLA} SLA:{anagrafica.CODSLA} ID:{(ushort)(categoryIDs[index]):X2}, CtrObj:{categoryIDs[index]}");

                if ((numberOfIDsInAQuery == MaxNumberOfIDsInAQuery) || (index == objectsToQuery.Length - 1))
                {
                    CtrPacket pckQR = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);

                    ctrBaseProtocol.PackSend(pckQR, true);

                    // attende il pacchetto di Answer Register e lo interpreta
                    CtrPacket answPack;
                    int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, AnswerFunction, CtrStructs.REGISTER);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} Ricevuto pacchetto di tipo Answer");
                            if (!EstraiDatiAndMeasureAcquireRegister(answPack, sr, objectsToQuery[index], tmCheck, DateTime.Today))
                            {
                                LoggerManager.Warn($"ID {sr.IDTLT} Estrazione dati fallita");
                            }
                            else
                            {
                                LoggerManager.Debug($"ID {sr.IDTLT} Estrazione dati riuscita");
                            }

                            // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                            bResultFilled = true;
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            AckNackPacket nackPkt = new AckNackPacket(answPack);
                            if (nackPkt.AckNackCode == CtrAckNackCodes.ACC_DEN)
                            {
                                //Password errata
                                executeResult = MeterCommunicationResult.KO_SecurityMissing;
                                break;
                            }
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT} Ricevuto pacchetto non di tipo Answer");
                        }
                    }
                    else
                    {
                        executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                        break;
                    }
                }

                if ((numberOfIDsInAQuery == MaxNumberOfIDsInAQuery) && (index < objectsToQuery.Length - 1))
                {
                    //Ho riempito la PDU, ma ancora non ho finito gli oggetti: devo creare una nuova PDU.
                    numberOfIDsInAQuery = 0;
                    reqData = FillCtrQueryRegisterPacket(passw);
                }
            }
        }

        #endregion Ask for Registers


        #region Fill CTR Packets

        protected virtual GeneralPacket FillCtrTraceGenPkt(bool useTraceC, CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            if (useTraceC)
                return FillCtrTraceCDataPkt(ctrObj, passw, byPeriod, when);
            else
                return FillCtrTraceDataPkt(ctrObj, passw, byPeriod, when);
        }

        //TMBL [CTR_SAC] Invio pacchetto con send/receive
        public (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendWriteExecutePacket(GeneralPacket reqData, byte byChannel)
        {
            CtrPacket pkt = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);
            MeterCommunicationResult commRes = ctrBaseProtocol.SendReceivePacket(pkt, out StatoPacchetto pktStatus);
            return (commRes, pktStatus);
        }

        #endregion Fill CTR Packets

        #region Missing totalizers

        protected virtual void AskForMissingTotalizers(CtrObj grandezza, byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            //Questo metodo deve essere vuoto. Codifica il comportamento di default, quando le trace_C sono implementate bene e non è necessario 
            //chiedere i totalizzatori mancanti.
        }

        #endregion Missing totalizers

        protected virtual bool IgnoreCondition(StrategyCommand command)
        {
            return false;
        }

        public virtual void AskForEvents(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Warn("Base method was called");
        }

        public virtual void AskForPeriodicData(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            sr.Bookmark = BookMarks.Periodics;
            PeriodicUpdate periods = GetAskDataPeriods();
            LoggerManager.Debug($"periods: {periods}");
            if (periods.HasFlag(PeriodicUpdate.Informations))
            {
                AskForPeriodicDataPeriod0(byChannel, passw, sr, ref bResultFilled);
                sr.ComunicInfo.informations = ComInfo.PeriodicDataRead.Done;
                anagrafica.Parameters.parameters.DTUPD = sr.ComunicInfo.LastInstantPeriodicRequest(false, anagrafica.PUPP).Value.Date;
            }
            if (periods.HasFlag(PeriodicUpdate.Parameters))
            {
                AskForPeriodicDataPeriod1(byChannel, passw, sr, ref bResultFilled);
                sr.ComunicInfo.parameters = ComInfo.PeriodicDataRead.Done;
                anagrafica.Parameters.parameters.DTUPP = sr.ComunicInfo.LastParameterPeriodicRequest(false, anagrafica.PUPD).Value.Date;
            }
        }

        public void AskForPeriodicDataPeriod0(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            AskForMeterInformation(byChannel, passw, sr, ref bResultFilled);
        }

        public void AskForPeriodicDataPeriod1(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            AskForMeterConfigurationParameters(byChannel, passw, sr, ref bResultFilled);
        }

        #region SLA

        protected virtual bool IsQueryToExecute(FlagSLA queryPeriod)
        {
            bool retVal = false;

            if ((queryPeriod == FlagSLA.Giornaliero) ||
                 ((queryPeriod == FlagSLA.Settimanale) && (DateTime.Now.DayOfWeek == DayOfWeek.Monday)) ||
                 ((queryPeriod == FlagSLA.Mensile) && (DateTime.Now.Day == 1)))
            {
                retVal = true;
            }

            return retVal;
        }

        protected class ValueAndTypeCouple
        {
            public ushort value;
            public Type type;

            public ValueAndTypeCouple(CtrObj ctrObj)
            {
                value = (ushort)ctrObj;
                type = ctrObj.GetType();
            }

            public ValueAndTypeCouple(CtrStructs ctrStruct)
            {
                value = (ushort)ctrStruct;
                type = ctrStruct.GetType();
            }

        }

        protected class CTRObjectLists
        {
            public List<CtrObj> registerListTmCheck;
            public List<CtrObj> registerListNoTmCheck;

            public List<CtrObj> trace15List;
            public List<CtrObj> traceHList;
            public List<CtrObj> traceDList;
            public List<CtrObj> traceMList;
            public List<CtrObj> traceYList;

            public List<CtrObj> traceCHList;
            public List<CtrObj> traceCDList;
            public List<CtrObj> traceCMList;

            public List<CtrStructs> tablesList;

            public CTRObjectLists()
            {
                registerListTmCheck = new List<CtrObj>();
                registerListNoTmCheck = new List<CtrObj>();

                trace15List = new List<CtrObj>();
                traceHList = new List<CtrObj>();
                traceDList = new List<CtrObj>();
                traceMList = new List<CtrObj>();
                traceYList = new List<CtrObj>();

                traceCHList = new List<CtrObj>();
                traceCDList = new List<CtrObj>();
                traceCMList = new List<CtrObj>();
                tablesList = new List<CtrStructs>();
            }

            public void Clear()
            {
                registerListTmCheck = new List<CtrObj>();
                registerListNoTmCheck = new List<CtrObj>();

                trace15List = new List<CtrObj>();
                traceHList = new List<CtrObj>();
                traceDList = new List<CtrObj>();
                traceMList = new List<CtrObj>();
                traceYList = new List<CtrObj>();

                traceCHList = new List<CtrObj>();
                traceCDList = new List<CtrObj>();
                traceCMList = new List<CtrObj>();
                tablesList = new List<CtrStructs>();
            }

            public void AddCtrObjToRegisterListTmCheck(CtrObj ctrObj)
            {
                if (!registerListTmCheck.Contains(ctrObj))
                {
                    registerListTmCheck.Add(ctrObj);
                }
            }

            public void AddCtrObjToRegisterListNoTmCheck(CtrObj ctrObj)
            {
                if (!registerListNoTmCheck.Contains(ctrObj))
                {
                    registerListNoTmCheck.Add(ctrObj);
                }
            }

            public void AddCtrObjToTrace15List(CtrObj ctrObj)
            {
                if (!trace15List.Contains(ctrObj))
                {
                    trace15List.Add(ctrObj);
                }
            }

            public void AddCtrObjToTraceHList(CtrObj ctrObj)
            {
                if (!traceHList.Contains(ctrObj))
                {
                    traceHList.Add(ctrObj);
                }
            }

            public void AddCtrObjToTraceDList(CtrObj ctrObj)
            {
                if (!traceDList.Contains(ctrObj))
                {
                    traceDList.Add(ctrObj);
                }
            }

            public void AddCtrObjToTraceMList(CtrObj ctrObj)
            {
                if (!traceMList.Contains(ctrObj))
                {
                    traceMList.Add(ctrObj);
                }
            }

            public void AddCtrObjToTraceYList(CtrObj ctrObj)
            {
                if (!traceYList.Contains(ctrObj))
                {
                    traceYList.Add(ctrObj);
                }
            }

            public void AddCtrObjToTraceCHList(CtrObj ctrObj)
            {
                if (!traceCHList.Contains(ctrObj))
                {
                    traceCHList.Add(ctrObj);
                }
            }

            public void AddCtrObjToTraceCDList(CtrObj ctrObj)
            {
                if (!traceCDList.Contains(ctrObj))
                {
                    traceCDList.Add(ctrObj);
                }
            }

            public void AddCtrObjToTraceCMList(CtrObj ctrObj)
            {
                if (!traceCMList.Contains(ctrObj))
                {
                    traceCMList.Add(ctrObj);
                }
            }

            public void AddStructDataToTableList(CtrStructs structData)
            {
                if (!tablesList.Contains(structData))
                {
                    tablesList.Add(structData);
                }
            }

            public void Remove(CtrObj ctrobj)
            {
                if (registerListTmCheck.Contains(ctrobj))
                {
                    registerListTmCheck.Remove(ctrobj);
                }

                if (registerListNoTmCheck.Contains(ctrobj))
                {
                    registerListNoTmCheck.Remove(ctrobj);
                }

                if (trace15List.Contains(ctrobj))
                {
                    trace15List.Remove(ctrobj);
                }

                if (traceHList.Contains(ctrobj))
                {
                    traceHList.Remove(ctrobj);
                }

                if (traceDList.Contains(ctrobj))
                {
                    traceDList.Remove(ctrobj);
                }

                if (traceMList.Contains(ctrobj))
                {
                    traceMList.Remove(ctrobj);
                }

                if (traceYList.Contains(ctrobj))
                {
                    traceYList.Remove(ctrobj);
                }

                if (traceCHList.Contains(ctrobj))
                {
                    traceCHList.Remove(ctrobj);
                }

                if (traceCDList.Contains(ctrobj))
                {
                    traceCDList.Remove(ctrobj);
                }

                if (traceCMList.Contains(ctrobj))
                {
                    traceCMList.Remove(ctrobj);
                }
            }

            public void Remove(CtrStructs tableStruct)
            {
                if (tablesList.Contains(tableStruct))
                {
                    tablesList.Remove(tableStruct);
                }
            }

            public void AddObjects(Costruttore cost, ValueAndTypeCouple[] couples)
            {
                foreach (ValueAndTypeCouple couple in couples)
                {
                    if (couple.type == typeof(CtrStructs))
                    {
                        AddStructDataToTableList((CtrStructs)couple.value);
                    }
                    else
                    {
                        AddCtrObject(cost, (CtrObj)couple.value);
                    }
                }
            }

            private void AddCtrObject(Costruttore cost, CtrObj ctrObj)
            {
                //Per adesso gestisco solo gli oggetti che compaiono nel dizionario
                switch (ctrObj)
                {
                    case CtrObj.P_h:
                    case CtrObj.T_h:
                        if ((cost == Costruttore.FIORENTINI_EXPLORER) || (cost == Costruttore.TECNOSYSTEM_ECOCUBO))
                        {
                            AddCtrObjToTraceHList(ctrObj);
                        }
                        else
                        {
                            AddCtrObjToTraceCHList(ctrObj);
                        }
                        break;

                    case CtrObj.Qb_h:
                    case CtrObj.Qm_1h:
                        AddCtrObjToTraceCHList(ctrObj);
                        break;

                    case CtrObj.Vb_g:
                    case CtrObj.DiagRidStoricaDay:
                    case CtrObj.Tot_Vb_g:
                    case CtrObj.Tot_Vbe_g:
                    case CtrObj.Tot_Vme_g:
                        AddCtrObjToTraceCDList(ctrObj);
                        break;

                    case CtrObj.Tot_Vb_pf:
                    case CtrObj.Tot_Vme_pf:
                        AddCtrObjToRegisterListTmCheck(ctrObj);
                        break;

                    default:
                        LoggerManager.Warn($"Oggetto {ctrObj.ToString()} non gestito.");
                        break;
                }
            }
        }
        #endregion

        #region GetValue

        protected virtual void ExecuteGetValue(byte byChannel, byte[] passw, IStrategyResult sr, string pdr, StrategyCommand command)
        {
            MdmCommand CommandCode;
            try
            {
                CommandCode = (MdmCommand)Enum.Parse(typeof(MdmCommand), command.Key, true);
            }
            catch (ArgumentException) //Sollevata da 'Enum.Parse' in caso di stringa non riconosciuta come comando
            {
                LoggerManager.Warn($"Command unknown: {command.Command}:{command.Key}({command.Value})");
                return;
            }
            switch (CommandCode)
            {
                case MdmCommand.RILT:
                    bool bResultFilled = GetCompleteReading(byChannel, passw, ref sr, pdr, command);
                    CheckResult(sr, command, bResultFilled);
                    break;
            }
        }

        protected virtual bool GetCompleteReading(byte byChannel, byte[] passw, ref IStrategyResult sr, string pdr, StrategyCommand command)
        {
            LoggerManager.Debug($"ID {pdr}: Get Value.");
            bool bResultFilled = false;
            AskForPeriodicDataPeriod0(byChannel, passw, sr, ref bResultFilled);
            AskForPeriodicDataPeriod1(byChannel, passw, sr, ref bResultFilled);
            AskForRiltObjects(passw, ref sr, ref bResultFilled);
            return bResultFilled;
        }

        private void CheckResult(IStrategyResult sr, StrategyCommand command, bool bResultFilled)
        {
            MeterCommandResult mcr = new MeterCommandResult();
            mcr.DataExe = (BaseDataMan as CtrDataManager).BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
            mcr.Ticket = command.Ticket;
            if (bResultFilled)
            {
                mcr.Esito = StatoComando.Ok;
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Get Value - Esito OK");
            }
            else
            {
                mcr.Esito = StatoComando.Ko;
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Get Value - Esito KO");
            }
            sr.CommandResults.Add(mcr);
        }

        protected virtual void AskForRiltObjects(byte[] passw, ref IStrategyResult sr, ref bool bResultFilled)
        {
            //Commento la richiesta del PIN. Se la dovessi scommentare devo anche scommentare la parte di mappatura del parametro in ConfigurazioniDB.UpdatePDRMeterConfigurationCore
            AskForRegister(new CtrObj[] { CtrObj.Pdr, CtrObj.An_CORR, CtrObj.GRPS_DCE1/*, CTRObj.Pin_DCE1*/ }, 0, passw, sr, ref bResultFilled, false);
            //Attenzione!!! 
            //Se io chiedo un numero di oggetti tale che la risposta mi supera i 128 bytes il misuratore non restituisce i valori eccedenti e si perdono informazioni.
            //Per questo motivo spezzetto le richieste in questo modo. Nel caso dell'array precedente ad esempio i valori di GPRS_DCE e di PIN_DCE mi entrano tutti e 
            //due in una sola risposta, ma GPRS_DCE e RifTelServer1 no.
            AskForRegister(new CtrObj[] { CtrObj.RifTelServer1 }, 0, passw, sr, ref bResultFilled, false);
            //TraceC
            AskForTrace(true, new CtrObj[] { CtrObj.Tot_Vb_g, CtrObj.Tot_Vme_g }, 0, passw, (byte)TraceCPeriod.period1g, sr, ref bResultFilled);
        }

        #endregion

        public override void OffLineExecute(IStrategyResult sr)
        {
            base.OffLineExecute(sr);

            //Sostituisco gli invalidPacket con timeout expired nel caso in cui si arrivato qualche dato.
            RemoveEmptyInvalidPacketsResults(sr);

            Codeves codeves = new Codeves(anagrafica.Parameters.parameters);
            codeves.UpdateAnagrafica(sr.Events, sr.DinStatusInfos);
        }

        protected virtual void RemoveEmptyInvalidPacketsResults(IStrategyResult sr)
        {
            //Esamino la StrategyResult. Se il risultato è InvalidPacket ma è arrivato qualche dato Cambio il risultato in timeoutExpired.
            //Faccio il cambio solo se ci sono delle trace, delle letture o degli eventi.
            if ((sr.CommunicationResult == MeterCommunicationResult.NOK_MalformedPacket) &&
                ((sr.Trace.Count > 0) || (sr.Readings.Count > 0) || (sr.Events.Count > 0)))
            {
                LoggerManager.Info($"Modificato esito comunicazione per PDR {sr.IDTLT}");
                sr.CommunicationResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
        }

        protected virtual void UpdateEventMapper(IStrategyResult sr)
        {
            //Do nothing by default, to be overridden in derived classes
        }

        #region Metodi per il mobile

        //Nel CTRV8 non c'è modo di inviare il reset diagnostica, quindi questo metodo non fa niente.
        //C'è un override nella strategia CTRV2.
        public virtual (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendResetDiag(byte[] passw)
        {
            return (MeterCommunicationResult.OK_OK, StatoPacchetto.Pacchetto_atteso);
        }

        public virtual (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendResetEvents(byte[] passw)
        {
            return (MeterCommunicationResult.OK_OK, StatoPacchetto.Pacchetto_atteso);
        }

        public virtual (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFcall(byte[] passw, byte dceNumber, CtrFcallMode modo)
        {
            return (MeterCommunicationResult.OK_OK, StatoPacchetto.Pacchetto_atteso);
        }

        public virtual (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFsosbat(byte[] passw, InfoSosBat[] infoSosBats)
        {
            return (MeterCommunicationResult.OK_OK, StatoPacchetto.Pacchetto_atteso);
        }

        public virtual (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFdsig(byte[] passw, Sigilli idSigillo)
        {
            return (MeterCommunicationResult.OK_OK, StatoPacchetto.Pacchetto_atteso);
        }

        public virtual (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFasig(byte[] passw, Sigilli idSigillo)
        {
            return (MeterCommunicationResult.OK_OK, StatoPacchetto.Pacchetto_atteso);
        }

        #endregion Metodi per il mobile
    }

    public class InfoSosBat
    {
        private byte batteryTypeAndNumber;
        public byte BatteryTypeAndNumber
        {
            get => batteryTypeAndNumber;
        }

        private byte batteryType;
        public byte BatteryType
        {
            get => batteryType;
        }

        private byte batteryNumber;
        public byte BatteryNumber
        {
            get => batteryNumber;
        }



        /// <summary>
        /// Crea la classe sulla base del byte che arriva dal pacchetto
        /// </summary>
        /// <param name="batterytypeAndNumber">Il byte estratto dal pacchetto. 
        /// Contiene le informazioni su tipo e numero di batterie</param>
        public InfoSosBat(byte batterytypeAndNumber)
        {
            this.batteryTypeAndNumber = batterytypeAndNumber;
            batteryType = (byte)((batterytypeAndNumber & 0xF0) >> 4);
            batteryNumber = (byte)(batterytypeAndNumber & 0x0F);
        }


        /// <summary>
        /// Crea la classe sulla base di tipo e numero di batterie
        /// </summary>
        /// <param name="batteryNumber">Il numero di batterie</param>
        /// <param name="batteryType">Il tipo di batterie</param>
        public InfoSosBat(byte batteryType, byte batteryNumber)
        {
            if (batteryType > 0x0F)
                throw new ArgumentException($"Invalid value {batteryType} for battery type. Value must be between 0 and 15.");

            if (batteryNumber > 0x0F)
                throw new ArgumentException($"Invalid value {batteryNumber} for battery number. Value must be between 0 and 15.");

            this.batteryType = batteryType;
            this.batteryNumber = batteryNumber;

            batteryTypeAndNumber = (byte)((batteryType << 4) | (batteryNumber & 0x0F));
        }

        public override string ToString()
        {
            return $"{batteryNumber} batterie di tipo {batteryType}";
        }
    }

}
