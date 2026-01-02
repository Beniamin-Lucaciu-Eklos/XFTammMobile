using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    abstract public class IEC62056Strategy : BaseStrategy
    {
        // Temporary boolean to allow a smooth transaction to the meter readings
        protected bool bUseMeterReadings = false;

        public IEC62056Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_MONTHS_STORED = 1;
            codeves = new Codeves(anagrafica.Parameters.parameters);

            TimeLimitToSkipSetClock.Lower = TimeSpan.FromMinutes(1);
            TimeLimitToSkipSetClock.Upper = TimeSpan.MaxValue;
            if (ExecuteNormalStrategy)
                GestoreClock = new ClockHandlerDateTimeIECLimited(this, TimeSpan.FromMinutes(10));
            else
                GestoreClock = new ClockHandlerDateTimeIEC(this);
            Policy = FindPolicy(true);
        }

        public ClockHandlerIEC GestoreClock;
        public ClockHandler.AdjustPolicy Policy;

        protected IEC62056Protocol _Protocol { get { return (IEC62056Protocol)baseProtocol; } }
        protected IEC62056_DataManager _DataManager { get { return (IEC62056_DataManager)BaseDataMan; } }

        protected const int MaxNumberOfDaysOfTraceRequest = 30;
        //protected const int MaxNumberOfMonthsOfBillingRequest = 6;
        protected const int MaxNumberOfDaysPerInbound = 60;

        public bool ExecuteNormalStrategy { get { return !string.IsNullOrEmpty(anagrafica.KPDR); } }

        /// <summary>
        /// Se true esegue la login
        /// </summary>
        /// <param name="NCLK"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        protected bool LoginIsAllowed(string NCLK, string Password)
        {
            //Se NCLK="X" o la password è vuota la login non la facciamo.
            if (NCLK == "X" || string.IsNullOrEmpty(Password))
                return false;
            return true;
        }

        /// <summary>
        /// Imposta nel meter l'orario e la data se permesso
        /// </summary>
        /// <param name="dt">Nuovo orario da impostare</param>
        /// <returns></returns>
        protected bool SetDeviceClock(string sDateTime)
        {
            if (LoginIsAllowed(anagrafica.Registry.NCLK, anagrafica.PSW0))
            {
                string passwd = StringByteHelper.ConvertHexToAscii(anagrafica.PSW0);
                bool LoginSuccess = _Protocol.LoginWithStartAndRestart(passwd);

                if (LoginSuccess)
                {
                    bool b = SetValueWithAck(anagrafica.IDTLT, _DataManager.COMMAND_DATETIME, sDateTime, out string ErrMsg);
                    if (b == false)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error setting DateTime, answer: {ErrMsg}");
                        return false;
                    }
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - New time set: {sDateTime}");
                    return true;
                }
                else
                {
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Error setting DateTime for login failed");
                    return false;
                }
            }
            else
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Error setting DateTime for login failed, password empty");
                return false;
            }
        }


        public override void Terminate()
        {
            _Protocol.EndSession(false);
        }

        public override void End()
        {
            _Protocol.EndSession(false);
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Break Message successfully sent");
            _Protocol.CloseCommunication();
            LoggerManager.Info($"ID {anagrafica.IDTLT} - Socket succesfully closed");
        }

        public override void OffLineExecute(IStrategyResult sr) //Inserita per non dover chiamare le funzioni di Post Process del Datamanger
        {
            sr.Tkt = StrategyHelper.ExtraInfoForMDM(StrategyHelper.GetCommunicationTkt(anagrafica), string.Empty);
            base.OffLineExecute(sr);
            codeves.UpdateAnagrafica(sr.Events);
        }

        protected Codeves codeves;

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            //Per evitare di scrivere nel log tutte le volte che la funzione non c'è
        }

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            //Per evitare di scrivere nel log tutte le volte che la funzione non c'è
        }

        /// <summary>
        /// Aspetta 2 secondi e poi svuota il buffer
        /// </summary>
        protected void DiscardInBuffer()
        {
            _Protocol.DiscardInBuffer(2000);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Discarded InBuffer");
        }

        #region EventLog requests ===============================================================================================

        //Questo metodo è MOLTO simile a quello usato nel DLMS: sono unificabili (ad esempio trmite interfaccia)?
        public bool AskEventLogs(IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Events;
            //string sAddress = _DataManager.COMMAND_EVENTLOG;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"Method not executed for previous error {executeResult}");
                return false;
            }

            List<MeterEvent> lEventi = new List<MeterEvent>();
            for (int i = 0; i < _DataManager.COMMAND_EVENTLOG.Length; i++)
            {
                List<MeterEvent> SingleSourceEvents = AskSingleEventLog(anagrafica.IDTLT, i);
                if (SingleSourceEvents != null)
                {
                    lEventi.AddRange(SingleSourceEvents);
                }
            }
            //DateTime? dtLastEvent = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE1);  //variabile di appoggio e log
            //DateTime lastEventLogDateInStrategyRegistry = dtLastEvent ?? DateTime.MinValue;

            //List<MeterEvent> lEventi = AskEventLog(anagrafica.IDTLT, lastEventLogDateInStrategyRegistry, _DataManager.COMMAND_EVENTLOG);
            if (lEventi.Count == 0)
                return false;
            sr.Events.AddRange(lEventi);

            return true;
        }

        protected LogSource Comando2LogSource(int nComando)
        {
            switch (nComando)
            {
                case 0:
                    return LogSource.standard;
                case 1:
                    return LogSource.metrological;
                case 2:
                    return LogSource.metrological_alarm;
                case 3:
                    return LogSource.communication;
                case 4:
                    return LogSource.commparameter;
                default:
                    return LogSource.extra;
            }
        }

        protected virtual List<MeterEvent> AskSingleEventLog(string sLogHeader, int nComando)
        {
            // ricava la data dell'ultimo evento per chiedere i successivi
            //DateTime dtSelectiveAccessStart = GetLastEventDate(sLogHeader, nComando);

            DateTime dtSelectiveAccessStart = GetLastEventDate(sLogHeader, nComando);
            return AskSingleEventLogData(sLogHeader, nComando, dtSelectiveAccessStart.AddSeconds(1)); //Aggiunto un secondo altrimenti otteniamo anche l'ultimo evento già letto
        }

        protected virtual List<MeterEvent> AskSingleEventLogData(string sLogHeader, int nComando, DateTime dtSelectiveAccessStart)
        {
            IEC62056Command comando = _DataManager.COMMAND_EVENTLOG[nComando];
            string sFormat = comando.DateFormat;
            string sData = GetData(dtSelectiveAccessStart, sFormat);
            string sAnswer = _Protocol.ExecuteRead(comando, sData);
            if (sAnswer == null)
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error receiving User Log Book");
                return new List<MeterEvent>();
            }
            //DateTime maxEventTimestamp;

            List<MeterEvent> lEventi = _DataManager.ExtractEventLogs(sAnswer, nComando, dtSelectiveAccessStart);
            LoggerManager.Debug($"ID {sLogHeader} - {lEventi.Count} events read");
            //LoggerManager.Debug("ID {0} - Most recent event load: {1}", sLogHeader, maxEventTimestamp);

            //if (lEventi!=null)
            //codeves.SetLastKnown(logSource, MillenniumTime.FromDateTime(maxEventTimestamp));

            return lEventi;
        }

        protected virtual string GetData(DateTime dtSelectiveAccessStart, string sFormat)
        {
            return string.Format("{0:" + sFormat + "};{1:" + sFormat + "};6", dtSelectiveAccessStart, DateTime.Now);
        }

        protected DateTime GetLastEventDate(string sLogHeader, int nComando)
        {
            DateTime lastEventLogDateInStrategyRegistry = EpochLibrary.Millenniumm.ToDateTime(codeves.GetLastKnown(Comando2LogSource(nComando)));
            DateTime dtSelectiveAccessStart;
            dtSelectiveAccessStart = (anagrafica.DTI.Date > lastEventLogDateInStrategyRegistry) ? anagrafica.DTI.Date.AddSeconds(-1) : lastEventLogDateInStrategyRegistry;

            string message = ($"ID {sLogHeader} - Date of last known event: {lastEventLogDateInStrategyRegistry:G}; installation date: {anagrafica.DTI.Date:d}; starting date: {dtSelectiveAccessStart:G}");
            LoggerManager.Debug(message);
            return dtSelectiveAccessStart;
        }


        //Serve per il CEWE e ELSTER (poi riunificare)
        //protected DateTime GetLastEventDate(string sLogHeader, int nComando)
        //{
        //    DateTime? dtLastEvent;
        //    switch (nComando)
        //    {
        //        case 0:
        //            if (anagrafica.CODEVE1.Length >= 14)
        //                dtLastEvent = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE1);  //variabile di appoggio e log
        //            else
        //                dtLastEvent = new DateTime(2001, 1, 1, 0, 0, 0).AddSeconds(int.Parse(anagrafica.CODEVE1));
        //            break;
        //        case 1:
        //            if (anagrafica.CODEVE2.Length >= 14)
        //                dtLastEvent = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE2);  //variabile di appoggio e log
        //            else
        //                dtLastEvent = new DateTime(2001, 1, 1, 0, 0, 0).AddSeconds(int.Parse(anagrafica.CODEVE2));
        //            break;
        //        case 2:
        //            if (anagrafica.CODEVE3.Length >= 14)
        //                dtLastEvent = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE3);  //variabile di appoggio e log
        //            else
        //                dtLastEvent = new DateTime(2001, 1, 1, 0, 0, 0).AddSeconds(int.Parse(anagrafica.CODEVE3));
        //            break;
        //        case 3:
        //            if (anagrafica.CODEVE4.Length >= 14)
        //                dtLastEvent = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE4);  //variabile di appoggio e log
        //            else
        //                dtLastEvent = new DateTime(2001, 1, 1, 0, 0, 0).AddSeconds(int.Parse(anagrafica.CODEVE4));
        //            break;
        //        case 4:
        //            if (anagrafica.CODEVE5.Length >= 14)
        //                dtLastEvent = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE5);  //variabile di appoggio e log
        //            else
        //                dtLastEvent = new DateTime(2001, 1, 1, 0, 0, 0).AddSeconds(int.Parse(anagrafica.CODEVE5));
        //            break;
        //        default:
        //            throw new Exception(string.Format("La coda di eventi [{0}] NON viene gestita", nComando));
        //    }
        //    DateTime lastEventLogDateInStrategyRegistry = dtLastEvent ?? DateTime.MinValue;

        //    DateTime dtSelectiveAccessStart;
        //    // dtSelectiveAccessStart viene usato per prendere solo gli eventi successivi, va bene se impostato con lastEventLogDateInStrategyRegistry
        //    // ma si perde quelli coincidenti con DTI, allora in questo caso diminuisco di 1 secondo
        //    dtSelectiveAccessStart = (anagrafica.DTI.Date > lastEventLogDateInStrategyRegistry) ? anagrafica.DTI.Date.AddSeconds(-1) : lastEventLogDateInStrategyRegistry;

        //    //Trascuro la possibilità di recuperare una comunicazione iniziata
        //    //L'idea è di leggere tutti gli eventi con una sola richiesta di accesso selettivo per migliorare l'efficienza della comunicazione
        //    //Questo impedisce la lettura parziale ed il recupero successivo di una lettura iniziata

        //    string message = string.Format("ID {0} - Date of last known event: {1:G}; installation date: {2:d}; starting date: {3:G}",
        //        sLogHeader,
        //        lastEventLogDateInStrategyRegistry,
        //        anagrafica.DTI.Date,
        //        dtSelectiveAccessStart);
        //    LoggerManager.Debug(message);

        //    return dtSelectiveAccessStart;
        //}

        #endregion

        #region DBase requests ==================================================================================================

        private IEnumerable DB15Iterator(DateTime dtEndTime)
        {
            DateTime when;
            when = dtEndTime.AddDays(-MAX_DAYS_STORED).Date;
            //Se questa data è precedente alla data di installazione limito le richieste
            if (when < anagrafica.DTI.Date)
            {
                when = anagrafica.DTI.Date;
                if (anagrafica.DTI.TimeOfDay < _DataManager.OFG)    //Il primo giorno da chiedere è la prima OFG *precedente* al DTI
                    when = when.AddDays(-1);
            }

            //while (when < dtEndTime)       //Le grandezze sub-day vanno chieste fino al giorno finale *escluso*
            //Il flag LOAD_TODAY_UNCOMPLETE_TRACES indica se va letto anche il giorno attuale (richiesta da comando)
            while (when < dtEndTime || (when == dtEndTime && LOAD_TODAY_UNCOMPLETE_TRACES))
            {
                yield return when;
                when = when.AddDays(1);
            }
        }

        public bool AskDbase15(IStrategyResult sr)
        {
            //string sAddress = _DataManager.COMMAND_DBASE15;
            sr.Bookmark = BookMarks.Traces;
            LoggerManager.Debug($"ID {sr.IDTLT} - Object ID {_DataManager.COMMAND_DBASE15.Address}");
            //bool acquired = false;

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"Method not executed due to previous error {executeResult}");
                return false;
            }

            //Simone: rinviando l'elaborazione del dato ricevuto in fase di postprocessing ha poco senso tenere le due variabili
            int currentNumberOfDays = 0,
                overallNumberOfRequests = 0;

            //IEnumerable ienumRequests = DB15Iterator(DateTime.Today);

            foreach (DateTime dt in DB15Iterator(DateTime.Today))
            {
                //Verifico la presenza in TraceMeasures di una grandezza rappresentativa di tutti ... scelgo la Potenza attiva (EP_15)
                if (anagrafica.Parameters.IsMeasurePresent(OutType.EP_15, dt)) // up to date, no request
                {
                    //Se non è la DTI vado avanti come sempre (non viene letto perchè già presente)
                    if (dt.Date != anagrafica.DTI)
                        continue;
                    else
                    {
                        //Se la data corrisponde alla DTI dobbiamo decidere se richiederla o no
                        //Se manca il giorno successivo alla DTI allora chiedo anche la DTI.
                        DateTime dty = anagrafica.Parameters.GetYoungestTimestamp(OutType.EP_15);
                        //Attenzione!
                        // Caso 1: se l'ultimo giorno già letto presente nella TraceMeasure è la DTI allora dty=anagrafica.DTI e quindi DTI viene chiesto
                        // Caso 2: se l'ultimo giorno già letto non è la DTI allora dty>anagrafica.DTI e quindi DTI non viene chiesto
                        // Ipotesi di lavoro: non ci sono "buchi" sul db, vero sempre per gli IEC perchè leggono sempre dal più vecchio quindi se c'è una misura ci sono anche quelle dei giorni precedenti
                        if (dty > anagrafica.DTI)
                            continue;
                    }
                }
                overallNumberOfRequests++; // used in case meter always answers "0000"

                bool res = AddDailyLoadProfile(ref sr, dt, ref currentNumberOfDays);
                if (!res)
                    break;

                //Dato che è stata scelta una grandezza rappresentativa di tutti (Potenza attiva [EP_15]) ... ne segnalo l'avvenuta lettura
                anagrafica.Parameters.MeasureAcquired(OutType.EP_15, dt);

                if (currentNumberOfDays >= MaxNumberOfDaysOfTraceRequest || overallNumberOfRequests >= MaxNumberOfDaysPerInbound)
                    break;
            }
            if (overallNumberOfRequests > 0)
                LoggerManager.Debug($"ID {sr.IDTLT} - New DBase15 values retrieved: {currentNumberOfDays} new data out of {overallNumberOfRequests} request(s)");
            else
                LoggerManager.Debug($"ID {sr.IDTLT} - No new DBase15 values to request");
            return (currentNumberOfDays > 0);
        }


        protected virtual string GetLimits(DateTime dt)
        {
            DateTime dtStart, dtEnd;
            GetTimeLimitsForDailyRequest(dt, out dtStart, out dtEnd);
            string sFormatString = _DataManager.COMMAND_DBASE15.DateFormat;
            return string.Format("{0:" + sFormatString + "};{1:" + sFormatString + "};12", dtStart, dtEnd);
        }


        protected virtual bool AddDailyLoadProfile(ref IStrategyResult sr, DateTime dt, ref int currentNumberOfDays)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Asking DBase15 for day {dt:d}");

            //Il Pafal inizia a trasmettere da un po' prima quindi occorre aumentare le richieste per coprire fino all'ultimo campione (aggiungo 25 ore all'orario di inizio)
            //Non ho capito perché ma il Pafal restituisce curve sfasate di 45 minuti rispetto alle richieste: se il primo elemento della richiesta è per le 00.15 lui risponde con quello delle 23.30 del giorno prima
            //Occorre quindi che ogni strategia setti i suoi limiti

            string sData = GetLimits(dt);
            string sAnswer = _Protocol.ExecuteRead(_DataManager.COMMAND_DBASE15, sData);
            if (sAnswer == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving DBase data");
                return false;
            }

            if (!sAnswer.EndsWith("(ERROR)"))   //L'intenzione è di beccare le risposte vuote per non contarle tra le letture avvenute
                currentNumberOfDays++;

            if (!sAnswer.StartsWith("P.01"))
            {
                //Potrebbe essere un falso problema innescato da un NAK, lo richiedo per essere sicuro
                LoggerManager.Debug($"ID {sr.IDTLT} - Error reading trace for current day, retry for check");
                DiscardInBuffer();
                sAnswer = _Protocol.ExecuteRead(_DataManager.COMMAND_DBASE15, sData);
                if (sAnswer == null)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving DBase data");
                    return false;
                }
                if (!sAnswer.StartsWith("P.01"))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Confirmed empty trace for current day");
                }
            }

            _DataManager.ElementsForPostProcess.Add(new IEC62056PostProcessDbUnit(_DataManager.COMMAND_DBASE15.Address, sData, sAnswer));     //Le risposte vuote faranno generare trace con validatori null
            return true;
        }

        //---------------------------------------------------------------------------------------------------------------------

        //Versione specifica per che contiene solo il periodo di fatturazione precedente
        public virtual bool AskDbaseBilling(IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Readings;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"Method not executed due to previous error {executeResult}");
                return false;
            }

            //Calcolo data di inizio scansione per i Billing Period
            DateTime dtStart = DateTime.Now;
            dtStart = new DateTime(dtStart.Year, dtStart.Month, 1);
            dtStart = dtStart.AddMonths(-MAX_MONTHS_STORED);
            if (dtStart < anagrafica.DTI)
                dtStart = anagrafica.DTI;

            /* Se dobbiamo sempre recuperare le misure correnti tutti questi controlli vanno tolti */
#if false
            List<SACObjects.Communications.DaysInterval> lMissing = TraceMeasures.Instance.GetMissings(sr.IDTLT, OutType.DFA, dtStart, DateTime.Now).Split(ushort.MaxValue);
            if (lMissing == null)
                return false;
            if (lMissing.Count == 0)
                return false;

            //Se la TraceMeasuresRange fosse costruita ad hoc (ed aggiornata ad hoc) il seguente test sarebbe superfluo
            //In realtà (poche righe più sotto) può capitare che venga segnato solo il giorno della lettura anziché tutto il mese
            //quindi questo controllo si rende necessario
            if (lMissing[0].Start.Day > 1 && lMissing[0].Start.Month == DateTime.Now.Month)
                return false;

            //A questo punto è appurato che manca qualcosa che dovrebbe essere nel dispositivo
            //Procedo con il recupero che avviene tramite Readout
#endif

            //Procedo con la lettura del Readout virtualizzato in modo che, dove non serve, ritorni cmq un oggetto non null          
            IEC62056_DataManager.tReadOut ReadOut = null;
            int ReadoutRetry = 10;
            int i = 0;
            while (i < ReadoutRetry)
            {
                i++;
                LoggerManager.Debug($"ID {sr.IDTLT} - Try #{i} for readout");
                ReadOut = GetReadOut(sr.IDTLT);
                if (ReadOut != null)
                {
                    i = ReadoutRetry;
                }
            }
            if (ReadOut == null)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Readout with errors");
                executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                return false;
            }


            List<BillingIndex> lBillings_All = GetAvailableBillings(ReadOut, sr.IDTLT);

            List<BillingIndex> lBillings = lBillings_All.Where(t => t.dtRif >= dtStart).Select(t => t).ToList();

            //Inserimento nella Strategy Result dei Billings assenti dalla TraceMeasures
            List<DateTime> dtDateDaSegnalare = new List<DateTime>();             //Devo usare una lista temporanea perchè capita di avere due tabelle nello stesso giorno
            foreach (BillingIndex item in lBillings)
            {
                if (!anagrafica.Parameters.IsMeasurePresent(OutType.DFA, item.dtRif))
                {
                    if (bUseMeterReadings)
                    {
                        List<MeterReading> mr = _DataManager.ExtractMeterReadings(item.iBillingID, item.dtRif, ReadOut);
                        if (mr.Count > 0)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} - Billing info for {item.dtRif} succesfully loaded (using meter readings)");
                            sr.Readings.AddRange(mr);
                            dtDateDaSegnalare.Add(item.dtRif);
                        }
                    }
                    else
                    {
                        MeterReading[] meterReadings = ReadBillingReadings(item, ReadOut);
                        if (meterReadings != null)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} - Billing info for {item.dtRif} succesfully loaded");
                            sr.Readings.AddRange(meterReadings);
                            dtDateDaSegnalare.Add(item.dtRif);
                        }
                    }
                }
            }

            // Current values
            if (bUseMeterReadings)
                sr.Readings.AddRange(_DataManager.ExtractMeterReadings(-1, DateTime.Now, ReadOut));

            //Finito l'inseriemnto procedo con la segnalazione su TraceMeasures
            //Devo inserire tutto il mese perchè il formato che veniva letto 
            //con query riempiva tutto il mese
            foreach (DateTime item in dtDateDaSegnalare)
            {
                DaysInterval di = GetMensile(item);
                anagrafica.Parameters.MeasureAcquired(OutType.DFA, di);
            }

            //Per i dispositivi che leggono il billing tramite il readout (tutti quelli che usano questa AskDbaseBilling)
            // si è deciso di non introdurre misure null per i periodi mancanti. Continua ad essere usata per Elster e CEWE
            // perchè fanno richieste esplicite e quindi occorre limitare il periodo di richiesta

            //FillBillingGapsWithNulls(sr);
            return true;

            //Questo metodo funzionava anche per il Pafal
            //string sReadout = string.Empty;
            //DateTime dtOggi = DateTime.Today;
            //int iResultSuccess = 0;
            //int iRequestedBilling = 0;
            //foreach (DateTime dt in DBBillingIterator(dtOggi))
            //{
            //    if (!TraceMeasures.Instance.IsMeasuredPresent(sr.IDTLT, "DFA", dt))
            //    {
            //        ++iRequestedBilling;
            //        if (sReadout == string.Empty)
            //        {
            //            LoggerManager.Debug("ID {0} - Readout required, proceeding to change mode", sr.IDTLT);
            //            _Protocol.SwitchToReadoutMode(sr.IDTLT, out sReadout);
            //            if (string.IsNullOrEmpty(sReadout))
            //                return false;
            //        }
            //        TraceMeasures.Instance.MeasureAcquired(sr.IDTLT, "DFA", dt);
            //        if (_DataManager.EstraiBillingValues(sReadout, dt, sr))
            //            ++iResultSuccess;
            //    }
            //}
            //if (iRequestedBilling > 0)
            //    LoggerManager.Debug("ID {0} - New billing values retrieved: {1}/{2} of success", sr.IDTLT, iResultSuccess, iRequestedBilling);
            //else
            //    LoggerManager.Debug("ID {0} - No new billing value required", sr.IDTLT);
            //return (iResultSuccess > 0);
        }

        ///// <summary>
        ///// Lettura delle billing info, virtualizzato per permettere ad altre strategie di recuperare i dati in maniera diversa dal parsing del Readout
        ///// </summary>
        ///// <param name="iIndex">Indice del Billing</param>
        ///// <param name="iID">Identificatore del Billing</param>
        ///// <param name="dtRif">Data di riferimento del billing</param>
        ///// <param name="ReadOut">Readout da parsare per il recupero delle info</param>
        ///// <returns>Billing Table Readings </returns>
        public MeterReading[] ReadBillingReadings(BillingIndex bi, IEC62056_DataManager.tReadOut ReadOut)
        {
            return _DataManager.ExtractBillingReadings(bi.iIndexPostfix, bi.iBillingID, bi.dtRif, ReadOut);
        }

        ///// <summary>
        ///// Lettura delle billing info, virtualizzato per permettere ad altre strategie di recuperare i dati in maniera diversa dal parsing del Readout
        ///// </summary>
        ///// <param name="iIndex">Indice del Billing</param>
        ///// <param name="iID">Identificatore del Billing</param>
        ///// <param name="dtRif">Data di riferimento del billing</param>
        ///// <param name="ReadOut">Readout da parsare per il recupero delle info</param>
        ///// <returns>Billing Table</returns>
        //public MeterTable ReadBillingTable(BillingIndex bi, IEC62056_DataManager.tReadOut ReadOut)
        //{
        //return _DataManager.ExtractBillingTable(bi.iIndexPostfix, bi.iBillingID, bi.dtRif, ReadOut);
        //}

        //protected void FillBillingGapsWithNulls(StrategyResult sr)
        //{
        //    //Segnalazione invalidità di tutte le tabelle del primo del mese eventualemente non ancora disponibili
        //    DateTime dtFirstBillingDate = anagrafica.Parameters.GetOldestTimestamp(OutType.DFA);
        //    if (dtFirstBillingDate == DateTime.MinValue)
        //        dtFirstBillingDate = new DateTime(anagrafica.DTI.Year, anagrafica.DTI.Month, 1);
        //    if (anagrafica.DTI.Day > 1)
        //        dtFirstBillingDate = dtFirstBillingDate.AddMonths(1);
        //    //
        //    //for (DateTime dt = dtFirstBillingDate; dt < DateTime.Now; dt = dt.AddMonths(1))
        //    //{
        //    //    if (!anagrafica.Parameters.IsMeasurePresent(OutType.DFA, dt))
        //    //    {
        //    //        ElectricalBillingTable mt = new ElectricalBillingTable();
        //    //        mt.Check = ValidityCheck.Null;
        //    //        mt.DataS = dt;
        //    //        mt.Tipo = TipoTable.TableDatiFattElettrico;
        //    //        sr.StTable.Add(mt);
        //    //        LoggerManager.Debug($"ID {sr.IDTLT} - NULL billing info generated for {dt}");
        //    //
        //    //        DaysInterval di = GetMensile(dt);
        //    //        anagrafica.Parameters.MeasureAcquired(OutType.DFA, di);
        //    //        
        //    //    }
        //    //}
        //}

        public class BillingIndex
        {
            public DateTime dtRif;
            public int iIndexPostfix;
            public int iBillingID;
        }

        /// <summary>
        /// Metodo virtuale perché non tutti i dispositivi potrebbero avere necessità di ricorrere al Readout
        /// </summary>
        /// <param name="sLogHeader"></param>
        /// <returns></returns>
        protected virtual IEC62056_DataManager.tReadOut GetReadOut(string sLogHeader)
        {
            LoggerManager.Debug($"ID {sLogHeader} - Readout required, proceeding to change mode");
            string sReadout;
            if (_Protocol.SwitchToReadoutMode(sLogHeader, out sReadout) != MeterCommunicationResult.OK_OK)
                return null;
            return ReadOutValidate(_DataManager.GetReadout(sReadout));
        }


        /// <summary>
        /// Controlla che nel readout non siano presenti errori nonostante il CRC sia corretto
        /// </summary>
        /// <param name="rd"></param>
        /// <returns></returns>
        public virtual IEC62056_DataManager.tReadOut ReadOutValidate(IEC62056_DataManager.tReadOut rd)
        {
            return rd;
        }

        /// <summary>
        /// Cerca tutti i periodi di fatturazione e ritorna i relativi indici
        /// </summary>
        /// <param name="Readout"></param>
        /// <returns></returns>
        public virtual int[] FindAllBilling(IEC62056_DataManager.tReadOut Readout)
        {
            return Readout.FindAllBilling();
        }

        /// <summary>
        /// Recupero della lista delle coppie Billing.Datarif/Billing.Index disponibili nel ReadOut
        /// </summary>
        /// <param name="ReadOut">Oggetto per la gestione del Readout</param>
        /// <param name="sLog">testo per i log</param>
        /// <returns>Lista billing disponibili sul dispositivo a partire dal più vecchio</returns>
        /// <remarks>Metodo basato sul comportamento dell'ISKRA_IEC62056 </remarks>
        public List<BillingIndex> GetAvailableBillings(IEC62056_DataManager.tReadOut ReadOut, string sLog)
        {

            //Rilevazione dell'ultimo BillingPeriod, presente su TUTTI i meter
            //string sTmp = ReadOut.GetPar(_DataManager.READOUT_BILLINGCOUNTER);
            // Il codice sopra era sbagliato perchè BILLINGCOUNTER poteva non esserci, poteva indicare quanti billing c'erano (alcuni ISKRA) oppure l'ultimo (PAFAL)
            int[] sTmp = FindAllBilling(ReadOut);
            if (sTmp == null)
            {
                // se non è presente, lo imposto a 1
                sTmp = new int[] { 1 };
            }

            List<BillingIndex> lResult = new List<BillingIndex>();
            foreach (int index in sTmp)
            {
                BillingIndex bi = new BillingIndex();
                bi.iBillingID = index;
                bi.iIndexPostfix = GetBillingIndex(index, 0); // Lasciata perchè potrebbe servire nell'estrazione delle metertable del Pafal
                bi.dtRif = _DataManager.ExtractBillingTimeStamp(GetBillingDate(ReadOut, bi.iIndexPostfix));
                if (bi.dtRif == DateTime.MinValue)
                {
                    bi.dtRif = ExtractTimeStampSecondChance(ReadOut, bi.iIndexPostfix);
                }
                if (bi.dtRif == DateTime.MinValue)
                {
                    bi.dtRif = CreateMissedTimestamp();
                    //bi.dtRif = bi.dtRif.AddMonths(-i);
                }

                lResult.Add(bi);
            }
            lResult.Reverse();
            return lResult;
        }

        protected virtual string GetBillingDate(IEC62056_DataManager.tReadOut ReadOut, int iIndexPostfix)
        {
            return ReadOut.GetBillingPar(_DataManager.READOUT_BILLINGDATE, iIndexPostfix);
        }

        protected virtual DateTime CreateMissedTimestamp()
        {
            return DateTime.MinValue;
        }



        /// <summary>
        /// Seconda  possibilità di estrare il timestamp giusto
        /// </summary>
        /// <param name="ReadOut"></param>
        /// <returns></returns>
        protected virtual DateTime ExtractTimeStampSecondChance(IEC62056_DataManager.tReadOut ReadOut, int LastBilling)
        {
            return DateTime.MinValue;
        }

        //valori negativi di offset significano periodi precedenti
        protected virtual int GetBillingIndex(int iIdBilling, int offset)
        {
            return iIdBilling + offset;
        }

        protected virtual void GetTimeLimitsForDailyRequest(DateTime dt, out DateTime dtStart, out DateTime dtEnd)
        {
            dtStart = dt.Date.AddMinutes(15);
            dtEnd = dt.Date.AddDays(1);
        }

        #endregion

        protected string AskValue(string sLog, IEC62056Command cAddress, string sValue)
        {
            string sAnswer;
            LoggerManager.Debug($"ID {sLog} - Asking for 'R{Convert.ToChar(cAddress.TypeValue)} {cAddress.Address}({sValue})'");
            sAnswer = _Protocol.ExecuteRead(cAddress, sValue);
            if (sAnswer == null)
            {
                return null;
            }
            LoggerManager.Debug($"ID {sLog} - Received answer: {sAnswer}");
            //string[] sParts = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            //if (sParts[0] != cAddress.Address)
            //    return null;
            //if (sParts[1] == "ERROR")
            //    return null;
            //return sParts[1];
            return ExtractValue(sAnswer, cAddress);
        }

        protected virtual string ExtractValue(string sAnswer, IEC62056Command cAddress)
        {
            string[] sParts = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            if (sParts[0] != cAddress.Address)
                return null;
            if (sParts[1] == "ERROR")
                return null;
            return sParts[1];
        }

        protected bool SetValueWithAck(string sLog, IEC62056Command cAddress, string sValue, out string sErr)
        {
            LoggerManager.Debug($"ID {sLog} - Set value for 'W{Convert.ToChar(cAddress.TypeValue)} {cAddress.Address}({sValue})'");
            string sAnswer;
            sErr = null;

            sAnswer = _Protocol.ExecuteWrite(cAddress, sValue);

            if (sAnswer == null)
            {
                sErr = "null";
            }
            else
            {
                if (sAnswer[0] == IEC62056Protocol.ACK)
                {
                    return true;
                }

                if (sAnswer[0] == IEC62056Protocol.NAK)
                {
                    sErr = "NAK";
                    return false;
                }
                if (sAnswer[0] == IEC62056Protocol.STX)
                {
                    //Potrebbe arrivare anche un <STX>(ER:001)<ETX><BCC>

                    byte[] risposta;
                    byte[] bcc;
                    (_Protocol as IEC62056Protocol).ReceiveBytes(out risposta, 0x28, IEC62056Protocol.ETX, 12000);

                    if (!(_Protocol as IEC62056Protocol).ReceiveBytes(out bcc, 1, 10000))
                        return false;

                    //Verifica BCC
                    byte lrc = (byte)(LrcHelper.CalcolaXOR(risposta, 0));
                    if (lrc != bcc[0])
                    {
                        sErr = "BCC error";
                        return false;
                    }
                    sErr = Encoding.ASCII.GetString(risposta, 0, risposta.Length - 1);
                    return false;
                }
                else
                {
                    sErr = sAnswer;
                }
            }
            return false;
        }

        #region clock

        protected virtual DateTime GetDeviceClock()
        {
            string retValData;
            retValData = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_DATE, string.Empty);
            if (retValData == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Date object invalid or not received, unable to adjust clock");
                return DateTime.MinValue;
            }
            string retValOra;
            if (retValData.Length == 12)
            {
                retValOra = retValData.Substring(6);
                retValData = retValData.Substring(0, 6);
            }
            else
            {
                retValOra = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_TIME, string.Empty);
                if (retValOra == null)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Time object invalid or not received, unable to adjust clock");
                    return DateTime.MinValue;
                }
            }
            DateTime dtGiorno = _DataManager.ExtractDate(retValData);
            if (dtGiorno == DateTime.MinValue)
                return DateTime.MinValue;

            TimeSpan tsOrario = _DataManager.ExtractTime(retValOra);
            if (tsOrario == TimeSpan.MinValue)
                return DateTime.MinValue;

            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Detected device date time: {tsOrario:T} {dtGiorno:d}");
            return dtGiorno + tsOrario;
        }

        /// <summary>
        /// Imposta nel meter l'orario e la data se necessario
        /// </summary>
        /// <param name="cv"></param>
        /// <returns></returns>
        protected virtual bool SetDeviceClock(ClockValue cv)
        {
            LoggerManager.Warn($"ID {anagrafica.IDTLT} - Set clock not available for {anagrafica.Registry.COST} meters");
            return false; //Così segnala in diagnostica il disallineamento       
        }
        #endregion

        #region Comandi

        public bool SendCommands(IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Commands;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Command phase skipped for {executeResult}");
                return false;
            }
            bool retVal;
            retVal = GroupAndSendCommands(sr, availableCommands.News, CommandQueue.Inbox);
            retVal |= GroupAndSendCommands(sr, availableCommands.Runnings, CommandQueue.Running);
            availableCommands.SetResult(sr.CommandResults);
            return retVal;
        }

        protected bool GroupAndSendCommands(IStrategyResult sr, List<StrategyCommand> commands, CommandQueue queue)
        {
            int cnt = commands.Count;
            LoggerManager.Debug($"ID {sr.IDTLT} - The {queue} queue contains {cnt} commands");
            cmdQueue = queue;
            if (cnt == 0)
                return false;
            try
            {
                List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands);
                //se ci sono comandi da eseguire il valore ritornato sarà sempre true per comunicarne l'esito, a prescindere da quale esso sia
                //se invece non ci cono comandi da eseguire il valore ritornato sarà sempre false
                if (!commandsGroups.Any())
                    return false;
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Detected {commandsGroups.Count} commands group(s) to execute");

                foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
                {
                    string ErrorMsg;
                    MeterCommandResult commandResult = new MeterCommandResult();
                    commandResult.DataExe = _DataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);
                    commandResult.Ticket = commandsGroup.Ticket;
                    commandResult.Esito = SendSingleTicketCommands(sr, commandsGroup, out ErrorMsg);
                    commandResult.FailureRson = ErrorMsg;
                    if (commandResult.Esito != StatoComando.Pending)
                        sr.CommandResults.Add(commandResult);
                    else
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - Command {commandResult.Ticket} delayed");
                }
                return true;
            }
            finally
            {
                cmdQueue = null;
            }
        }


        protected virtual StatoComando SendSingleTicketCommands(IStrategyResult sr, TicketStrategyCommandsCouple commandsGroup, out string ErrorMsg)
        {
            if (commandsGroup.Commands.Count == 0)
            {
                ErrorMsg = "No commands to execute";
                return StatoComando.Ko;
            }
            ErrorMsg = string.Empty;
            StatoComando tmpEsito = StatoComando.Ko;
            foreach (StrategyCommand sc in commandsGroup.Commands)
            {
                PerformingCommand = commandsGroup.Ticket;

                switch (sc.Key)
                {

                    case "SET_CLOCK":
                        {

                            if (!IsSetClockEnabled())
                            {
                                ErrorMsg = "SET CLOCK not allowed for this meter";
                                LoggerManager.Info($"ID {anagrafica.IDTLT} - {ErrorMsg}");
                                return StatoComando.Ko;
                            }
                            else
                            {
                                DateTime Oggi = DateTime.Now;
                                if ((Oggi.Date == CalendarHelper.GetEndOfDaylightSaving(Oggi.Year).Date) || (Oggi.Date == CalendarHelper.GetStartOfDaylightSaving(Oggi.Year).Date))
                                {
                                    ErrorMsg = "SET CLOCK not allowed today for change DST";
                                    LoggerManager.Info($"ID {anagrafica.IDTLT} - {ErrorMsg}");
                                    return StatoComando.Ko;
                                }
                            }
                            return Command_Set_Clock();
                        }
                    case "TODAY_LOAD_PROFILE":
                        {
                            // Leggo di nuovo tutto ma siccome i giorni precedenti li ho già letti (ed ho già aggiornato la TraceMeasureRange)
                            // Sono sicuro di leggere solo il giorno corrente
                            // Nota: se arriva questo comando il giorno successivo non lo legge più perchè ho aggiornato il TraceMeasureRange (bisogna risolvere)
                            if (executeResult == MeterCommunicationResult.OK_OK)
                            {
                                //Chiedo il giorno attuale
                                LOAD_TODAY_UNCOMPLETE_TRACES = true;

                                //Prendo per buono che se ho letto qualcosa è sicuramente il giorno attuale e quindi il comando è OK
                                if (AskDbase15(sr))
                                    return StatoComando.Ok;
                                else
                                {
                                    ErrorMsg = "No data read for present day";
                                    return StatoComando.Ko;
                                }
                            }
                            //Se la comunicazione non è OK allora il comando lo metto in KO. Del resto la direttiva è stata eseguita e se devo richiamare ne devo creare un'altra con relativo comando
                            ErrorMsg = "Communication error";
                            return StatoComando.Ko;
                        }
                    default:
                        {
                            ErrorMsg = "Command not implemented";
                            LoggerManager.Info($"ID {anagrafica.IDTLT} - {ErrorMsg}");
                            return tmpEsito;
                        }

                }
            }
            PerformingCommand = null;
            return tmpEsito;
        }


        public StatoComando Command_Set_Clock()
        {
            ClockHandlerDateTimeIEC GestoreClock = new ClockHandlerDateTimeIEC(this);
            return GestoreClock.SetClock() ? StatoComando.Ok : StatoComando.Ko;
        }

        #endregion


        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                              C L O C K    H A N D L E R S                                          ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public abstract class ClockHandlerIEC : ClockHandler
        {
            public ClockHandlerIEC(IEC62056Strategy ActiveStrategy) : base(ActiveStrategy) { }
            protected IEC62056Strategy IECActiveStrategy { get { return ActiveStrategy as IEC62056Strategy; } }
        }

        //--------------------------------------------------------------------------------------------
        /// <summary>
        /// Gestore orologio con set diretto dell'ora attuale
        /// </summary>
        public class ClockHandlerDateTimeIEC : ClockHandlerIEC
        {
            public ClockHandlerDateTimeIEC(IEC62056Strategy ActiveStrategy) : base(ActiveStrategy) { }

            public override bool ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out ClockValue cvDeviceTime)
            {
                NetLag = TimeSpan.Zero;

                DateTime timestamp = IECActiveStrategy.GetDeviceClock();
                if (timestamp == DateTime.MinValue)
                {
                    TimeDifference = NetLag = TimeSpan.Zero;
                    cvDeviceTime = null;
                    return false;
                }

                cvDeviceTime = new ClockValue();
                cvDeviceTime.When = timestamp;
                //Per i meter IEC non esiste il concetto di TMZ e quindi viene utilizzata quella impostata in anagrafica
                cvDeviceTime.Gmt = IECActiveStrategy._DataManager.BaseTime.TMZ;
                cvDeviceTime.IsLegal = IECActiveStrategy._DataManager.BaseTime.IsDeviceDst(cvDeviceTime.When);
                DateTime UtcTimeOfReceive = DateTime.UtcNow;
                DateTime UtcReportedTimestamp = cvDeviceTime.When - TimeSpan.FromHours(cvDeviceTime.Gmt + ((cvDeviceTime.IsLegal) ? 1 : 0));
                TimeDifference = UtcReportedTimestamp - UtcTimeOfReceive;
                return true;
            }

            protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
            {
                ClockValue cv = PresetClockValue(NetLag, TimeSpan.Zero);
                return IECActiveStrategy.SetDeviceClock(cv);
            }

            /// <summary>
            /// Prepara l'ora da settare sul dispositivo tenendo conto del ritardo introdotto dalla rete e dell'eventuale offset che si desidera mantenere
            /// </summary>
            /// <param name="NetLag">Latenza stimata</param>
            /// <param name="Offset">Delta da mantenere</param>
            /// <returns>Orario da settare nella TimeZone del dispositivo</returns>
            protected ClockValue PresetClockValue(TimeSpan NetLag, TimeSpan Offset)
            {
                ClockValue cv = new ClockValue();
                cv.When = IECActiveStrategy._DataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow + NetLag + Offset);
                cv.Gmt = IECActiveStrategy._DataManager.BaseTime.TMZ;
                cv.IsLegal = IECActiveStrategy._DataManager.BaseTime.Remote.IsDaylightSavingTime(cv.When);
                return cv;
            }
        }

        //--------------------------------------------------------------------------------------------
        /// <summary>
        /// Gestore orologio con shift
        /// </summary>
        public class ClockHandlerDateTimeIECLimited : ClockHandlerDateTimeIEC
        {
            TimeSpan max_shift;
            public ClockHandlerDateTimeIECLimited(IEC62056Strategy ActiveStrategy, TimeSpan MaxShift) : base(ActiveStrategy)
            {
                max_shift = MaxShift;
            }

            protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
            {
                TimeSpan offset_to_keep;
                //Se la differenza è minore del valore massimo posso effettuare il set normale altrimenti occorre limitare il set
                if (tsDifference.Duration() < max_shift)
                    offset_to_keep = TimeSpan.Zero;
                else if (tsDifference > TimeSpan.Zero)
                    offset_to_keep = tsDifference - max_shift;
                else
                    offset_to_keep = tsDifference + max_shift;
                ClockValue cv = PresetClockValue(NetLag, offset_to_keep);

                return IECActiveStrategy.SetDeviceClock(cv);
            }
        }
    }
}
