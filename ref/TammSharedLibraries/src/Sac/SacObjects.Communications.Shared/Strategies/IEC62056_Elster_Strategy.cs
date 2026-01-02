using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class IEC62056_Elster_Strategy : IEC62056Strategy
    {
        protected int loadProfPacKNum;
        protected IEC62056_Elster_Strategy ElsterSchemeStrategy = null;
        private string passwd;

        public IEC62056_Elster_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_MONTHS_STORED = 2;
            BaseDataMan = new IEC62056_Elster_DataManager(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
            passwd = StringByteHelper.ConvertHexToAscii(anagrafica.Profile.PSW0);
        }

        protected new IEC62056_Elster_DataManager _DataManager { get { return (IEC62056_Elster_DataManager)BaseDataMan; } }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.BaseDevice);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            try
            {
                if (sr.CommunicationResult != MeterCommunicationResult.OK_OK)
                    return sr;

                if (!ExecuteNormalStrategy && string.IsNullOrEmpty(passwd))
                {
                    //E' un test di chiamata, non è stata indicata la password, esco comunque con OK_OK
                    LoggerManager.Debug($"ID {IDTLT} - Strategy terminate, communication test without password");
                    return sr;
                }

                sr.Bookmark = BookMarks.Login;
                if (!_Protocol.Login(passwd, true))
                {
                    LoggerManager.Debug($"ID {IDTLT} - Login failed");
                    return sr;
                }

                bool someDataCollected = false;

                AskForPeriodicData(sr, ref someDataCollected);

                sr.Bookmark = BookMarks.Clock;
                GestoreClock.AdjustClock(sr, Policy, false);

                if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                {
                    AskSchemeIdentification();  // non sembra funzionare bene con A1700i

                    // valori istantanei
                    someDataCollected |= AskCurrentValues(sr);

                    //Gestione semplificata degli eventi
                    if (ElsterSchemeStrategy != null)
                    {
                        someDataCollected |= AskEventLogs(sr);
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {IDTLT} - Scheme identification unknown, skip EventLogs");
                    }

                    someDataCollected |= AskDbase15(sr);

                    if (ElsterSchemeStrategy != null)
                    {
                        someDataCollected |= AskDbaseBilling(sr);
                    }
                    else
                    {
                        LoggerManager.Warn("ID {0} - Scheme identification unknown, skip AskDbaseBilling", anagrafica.IDTLT);
                    }

                    SendCommands(sr);
                }
                else
                {
                    SetCommunicationResultForCallWithParameters(sr);
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"ID {IDTLT} - Exception {ex.Message}", ex);
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }

            // sr.CommunicationResult has priority over CommunicationResult
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        protected override DateTime GetDeviceClock()
        {
            string retValData;
            retValData = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_DATE, "07");
            if (retValData == null || retValData.Length != 14)
            {
                LoggerManager.Warn($"ID {IDTLT} - Date object invalid or not received, unable to adjust clock");
                return DateTime.MinValue;
            }
            string retValOra = retValData.Substring(4, 2) + retValData.Substring(2, 2) + retValData.Substring(0, 2);
            int m;
            if (int.TryParse(retValData.Substring(8, 1), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out m) == false)
            {
                LoggerManager.Warn($"ID {IDTLT} - Date object invalid or not received, unable to adjust clock");
                return DateTime.MinValue;
            }
            m &= 0x1;
            int n;
            if (int.TryParse(retValData.Substring(6, 1), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out n) == false)
            {
                LoggerManager.Warn($"ID {IDTLT} - Date object invalid or not received, unable to adjust clock");
                return DateTime.MinValue;
            }
            n &= 0x3;
            retValData = retValData.Substring(12, 2) + m.ToString() + retValData.Substring(9, 1) + n.ToString() + retValData.Substring(7, 1);

            DateTime dtGiorno = _DataManager.ExtractDate(retValData);
            if (dtGiorno == DateTime.MinValue)
                return DateTime.MinValue;

            TimeSpan tsOrario = _DataManager.ExtractTime(retValOra);
            if (tsOrario == TimeSpan.MinValue)
                return DateTime.MinValue;

            LoggerManager.Debug($"ID {IDTLT} - Detected device date time: {tsOrario:T} {dtGiorno:d}");
            return dtGiorno + tsOrario;
        }

        /// <summary>
        /// Imposta nel meter l'orario e la data se necessario
        /// </summary>
        /// <param name="dt">Nuovo orario da impostare</param>
        /// <returns></returns>
        protected override bool SetDeviceClock(ClockValue cv)
        {
            if (_DataManager.COMMAND_DATE == null)
            {
                LoggerManager.Warn($"ID {IDTLT} - Error setting DATE, COMMAND_DATE is null for this device ");
                return false;
            }
            string errMsg = null;

            string sValue = cv.When.ToString("ssmmHHddMM00yy");

            bool b = SetValueWithAck(anagrafica.IDTLT, _DataManager.COMMAND_DATE, sValue, out errMsg);

            if (b == false)
            {
                LoggerManager.Warn($"ID {IDTLT} - Error setting date and time, answer: {errMsg}");
                return false;
            }
            LoggerManager.Debug($"ID {IDTLT} - New time and date set: {cv.When.ToString("yy/MM/dd HH:mm:ss")}");

            return true;
        }


        // richiamata da IEC62056_Strategy.AskValue()
        protected override string ExtractValue(string sAnswer, IEC62056Command cAddress)
        {
            if (sAnswer.StartsWith("ER")) //TODO(FC) da verificare valore errore
                return null;
            string[] sTemp = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            if (sTemp.Length == 0)
                return null;
            return sTemp[0];
        }

        protected void AskSchemeIdentification()
        {
            string retValData;

            LoggerManager.Debug($"ID {IDTLT} - Asking scheme identification");

            retValData = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_SCHIDENTIFICATION, "08");
            if (retValData == null || retValData.Length != 16)
            {
                LoggerManager.Warn($"ID {IDTLT} - Scheme Identification object invalid or not received, unable to retrieve more data");
                return;
            }
            IEC62056_Elster_DataManager.schemeIdentification schId = _DataManager.DecodeSchIdent(retValData);

            string msg;
            switch (schId)
            {
                case IEC62056_Elster_DataManager.schemeIdentification.none:
                    msg = "none";
                    break;

                case IEC62056_Elster_DataManager.schemeIdentification.MUNLmod2:
                    ElsterSchemeStrategy = new IEC62056_Elster_Strategy_MUNL(_Protocol, anagrafica, availableCommands);
                    msg = "MUNL";
                    break;

                case IEC62056_Elster_DataManager.schemeIdentification.FNL34WB:
                    ElsterSchemeStrategy = new IEC62056_Elster_Strategy_FNL(_Protocol, anagrafica, availableCommands);
                    msg = "FNL";
                    break;

                default:
                    msg = "none";
                    break;
            }
            LoggerManager.Warn($"ID {IDTLT} - Scheme Identification {msg}");
        }

        /// <summary>
        /// Ricava la lista degli eventi letti dal meter
        /// </summary>
        /// <param name="sLogHeader">Identificativo del PDR</param>
        /// <param name="nComando">indice del comando per lettura dell'event log del meter, in pratica un solo comando (vale sempre 0)</param>
        /// <returns></returns>
        protected override List<MeterEvent> AskSingleEventLog(string sLogHeader, int nComando)
        {
            // ricava la data dell'ultimo evento per chiedere i successivi
            DateTime dtSelectiveAccessStart = GetLastEventDate(sLogHeader, nComando);
            LoggerManager.Debug($"ID {sLogHeader} - Asking EventLog for cmd: {nComando} from day {dtSelectiveAccessStart.ToString("yyyy/MM/dd HH:mm:ss")}");
            return ElsterSchemeStrategy.AskSingleEventLogData(sLogHeader, nComando, dtSelectiveAccessStart);
        }

        // richiesta effettiva dei dati di log, implementata in modo distinto a seconda dello schema del meter
        // vedere IEC62056_Elster_Strategy_MUNL e IEC62056_Elster_Strategy_FNL
        //protected virtual List<MeterEvent> AskSingleEventLogData(string sLogHeader, int nComando, DateTime dtSelectiveAccessStart)
        //{
        //    return new List<MeterEvent>();
        //}


        protected override bool AddDailyLoadProfile(ref IStrategyResult sr, DateTime dt, ref int currentNumberOfDays)
        {
            // messo livello a Warning per tracciare la richiesta
            // la richiesta per l'Elster e' fatta indicando il numero di giorni precedenti rispetto alla data corrente e senza questa indicazione
            // nel log non si ritrova il punto di richiesta di un giorno
            LoggerManager.Debug($"ID {sr.IDTLT} - Asking DBase15 for day {dt:d}");

            // determina il numero di giorni trascorsi dal giorno da leggere
            TimeSpan ts = _DataManager.BaseTime.ConvertLocalToDeviceTime(DateTime.Now) + TimeSpan.FromSeconds(sr.MeterInfo.ClockDisplacement ?? 0) - dt;   //se nel corso della comunicazione è cambiato il giorno occorre adeguare la lettura
            int nDays = ts.Days + 1;

            // imposta il numero di giorni da impostare per poi leggere il giorno di interesse
            string sData = nDays.ToString("X2") + "00";
            string sAnswer, sError;

            //IEC62056ElsterProtocol protocol = (IEC62056ElsterProtocol)_Protocol;

            // dopo un tot di tempo se non si rimanda la login smette di trasmettere dati mandando codici di errore
            if (!_Protocol.Login(passwd, true))
            {
                LoggerManager.Warn("ID {0} - Error login in AddDailyLoadProfile", sr.IDTLT);
                return false;
            }

            // esegue una write che riceve solo una ACK come risposta
            if (!SetValueWithAck(sr.IDTLT, _DataManager.COMMAND_DBASE15REQ, sData, out sError))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error setting DBase number days to retrieve, Error: {sError}");
                return false;
            }

            // esegue la lettura del primo pacchetto
            IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_DBASE15GET.TypeValue, _DataManager.COMMAND_DBASE15GET.Address + "001");
            sData = "40";
            sAnswer = _Protocol.ExecuteReadReceiveValue(cmd, sData);
            if (sAnswer == null || sAnswer.StartsWith("ERR"))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving DBase first data packet, answer {sAnswer ?? "null"}");
                return false;
            }

            if (_DataManager.SetLoadProfileHeaderPack(sAnswer, out sError) == false)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error processing DBase first packet: {sError}");
                return false;
            }

            loadProfPacKNum = _DataManager.GetLoadProfileNumOfPack();

            // esegue la lettura dei pacchetti siccessivi al primo necessari per ricavare tutti i dati del load profile di un giorno
            for (int i = 0; i < loadProfPacKNum; i++)
            {
                string six = (i + 2).ToString("X3");
                cmd = new IEC62056Command((char)_DataManager.COMMAND_DBASE15GET.TypeValue, _DataManager.COMMAND_DBASE15GET.Address + six);
                sData = "40";
                sAnswer = _Protocol.ExecuteReadReceiveValue(cmd, sData);
                if (sAnswer == null || sAnswer.StartsWith("ERR"))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving DBase pack {i + 2} data, answer {sAnswer ?? "null"}");
                    return false;
                }

                _DataManager.AppendLoadProfilePack(sAnswer);
            }
            _DataManager.GetLoadProfileData(out sAnswer, GetProfileMoreData);

            if (!sAnswer.EndsWith("(ERROR)"))   //L'intenzione è di beccare le risposte vuote per non contarle tra le letture avvenute
                currentNumberOfDays++;

            sData = dt.ToString("yyMMddHHmm");
            _DataManager.ElementsForPostProcess.Add(new IEC62056PostProcessDbUnit(_DataManager.COMMAND_DBASE15GET.Address, sData, sAnswer));     //Le risposte vuote faranno generare trace con validatori null
            return true;
        }

        protected string GetProfileMoreData()
        {
            string sAnswer;
            IEC62056ElsterProtocol protocol = (IEC62056ElsterProtocol)_Protocol;

            string six = (loadProfPacKNum + 2).ToString("X3");
            IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_DBASE15GET.TypeValue, _DataManager.COMMAND_DBASE15GET.Address + six);
            string sData = "40";
            sAnswer = protocol.ExecuteReadReceiveValue(cmd, sData);
            if (sAnswer == null || sAnswer.StartsWith("ERR"))
            {
                LoggerManager.Warn($" Error receiving DBase pack {loadProfPacKNum + 2} data, answer {sAnswer ?? "null"}");
                return "";
            }
            loadProfPacKNum++;
            return sAnswer;
        }



        public override bool AskDbaseBilling(IStrategyResult sr)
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

            List<DaysInterval> lMissing = anagrafica.Parameters.GetMissings(OutType.DFA, dtStart, DateTime.Now).Split(ushort.MaxValue);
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
            //Procedo con il recupero dei dati
            List<DateTime> dtDateDaSegnalare = new List<DateTime>();             //Devo usare una lista temporanea perchè capita di avere due tabelle nello stesso giorno
            for (int i = 0; i < MAX_MONTHS_STORED; i++)
            {
                // TODO(FC) criteri aggiuntivi per estrazione del mese precedente
                // Normalmente il contatore memorizza il billing del mese (HISTORICAL VALUES) in un SET
                // qundi com MAX_MONTHS_STORED = 2 facendo il ciclo i=0 e i=1 si richiedono gli ultmi due SET 
                // che corrispondono al fine mese piu' recente e a quello immediatamente precedente.
                // Ma il contatore puo' interrompere un billing anche durante il mese e creare un SET che finisce non a fine mese
                // in questa situazione:
                // - il SET che ha data di fine il primo del mese successivo alle 00:00:00 e' quello significativo per i totalizzatori di fine mese
                // - nella richiesta fatta ad inizio mese, non e' detto che l'ultimo SET (i=0) sia quello di fine mese precedente
                //   ce ne potrebbe essere un altro successivo a quello; non e' detto che il SET precedente (quello che si legge con i = 1)
                //   sia relativo al fine mese precedente
                // Si dovrebbe verificare la data di fine di ogni SET per verificare quali sono quelli utili per il billing 
                // e procedere con le richieste dei SET necessari fino ad avere i dati per i MAX_MONTHS_STORED richiesti 

                if (ElsterSchemeStrategy.AskSingleBllingData(sr.IDTLT, i, out MeterReading[] mr) && !TraceMeasures.Instance.IsMeasurePresent(anagrafica.KPDR, OutType.DFA, mr.First().Timestamp))
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - Billing info for {mr.First().Timestamp} succesfully loaded");
                    //sr.StTable.Add(mt);

                    //Se ho una electicalBillingTable allora la converto in meter readings altrimenti salvo la table in strategyresult

                    //Solo ElecticalBillingTable possono arrivare qua.
                    sr.Readings.AddRange(mr);

                    dtDateDaSegnalare.Add(mr.First().Timestamp);

                }
            }


            //Finito l'inseriemnto procedo con la segnalazione su TraceMeasures
            //Devo inserire tutto il mese perchè il formato che veniva letto 
            //con query riempiva tutto il mese
            foreach (DateTime item in dtDateDaSegnalare)
            {
                DaysInterval di = GetMensile(item);
                anagrafica.Parameters.MeasureAcquired(OutType.DFA, di);
            }

            //FillBillingGapsWithNulls(sr);
            return true;
        }

        // richiesta effettiva dei dati di billing, implementata in modo distinto a seconda dello schema del meter
        // vedere IEC62056_Elster_Strategy_MUNL e IEC62056_Elster_Strategy_FNL
        protected virtual bool AskSingleBllingData(string sLogHeader, int set, out MeterReading[] mr)
        {
            mr = null;

            return false;
        }

        private bool AskCurrentValues(IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Asking current values");

            IEC62056ElsterProtocol protocol = (IEC62056ElsterProtocol)_Protocol;

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"Method not executed due to previous error {executeResult}");
                return false;
            }


            // esegue la richiesta dei pacchetti dati per avere i cumulative register, 2 pacchetti uno di 64 byte + uno di 16 byte
            string cumulativeData = "";

            for (int i = 0; i < 2; i++)
            {
                string six = (i + 1).ToString("X3");
                IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_CUMULATIVE.TypeValue, _DataManager.COMMAND_CUMULATIVE.Address + six);
                string sData = i == 1 ? "10" : "40";
                string sAnswer = protocol.ExecuteReadReceiveValue(cmd, sData);
                if (sAnswer == null || sAnswer.StartsWith("ERR"))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving cumulative pack {i + 1} data, answer {sAnswer ?? "null"}");
                    cumulativeData = "";
                    break;
                }

                cumulativeData += sAnswer;
            }

            if (string.IsNullOrEmpty(cumulativeData))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving cumulative data");
                return false;
            }

            // esegue la richiesta dei pacchetti dati per avere il maximum demand, 4 pacchetti 64 byte + uno 32 byte
            string maxDemandData = "";

            for (int i = 0; i < 5; i++)
            {
                string six = (i + 1).ToString("X3");
                IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_MAXDEMAND.TypeValue, _DataManager.COMMAND_MAXDEMAND.Address + six);
                string sData = i == 4 ? "20" : "40";
                string sAnswer = protocol.ExecuteReadReceiveValue(cmd, sData);
                if (sAnswer == null || sAnswer.StartsWith("ERR"))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving maximum demand pack {i + 1} data, answer {sAnswer ?? "null"}");
                    maxDemandData = "";
                    break;
                }

                maxDemandData += sAnswer;
            }

            if (string.IsNullOrEmpty(maxDemandData))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving maximum demand");
                return false;
            }

            string sError;
            List<MeterReading> mr;
            if (_DataManager.ExtractIstantData(cumulativeData, maxDemandData, out mr, out sError) == false)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error extracting cumulative and maximum demand data");
                return false;
            }
            DateTime dt = DateTime.Now;
            LoggerManager.Debug($"ID {sr.IDTLT} - Current counters value info at {dt} succesfully loaded");

            sr.Readings.AddRange(mr);
            return true;
        }
    }

    class IEC62056_Elster_Strategy_MUNL : IEC62056_Elster_Strategy
    {

        public IEC62056_Elster_Strategy_MUNL(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
        }

        protected override List<MeterEvent> AskSingleEventLogData(string sLogHeader, int nComando, DateTime dtSelectiveAccessStart)
        {
            IEC62056ElsterProtocol protocol = (IEC62056ElsterProtocol)_Protocol;
            IEC62056Command cmd;
            string NumeroByte = "";
            cmd = new IEC62056Command((char)_DataManager.COMMAND_EVENTLOG[nComando].TypeValue, _DataManager.COMMAND_EVENTLOG[nComando].Address + "001");
            switch (nComando)
            {
                case 0:  // Power Down 695
                    NumeroByte = "0E"; //14;
                    cmd = new IEC62056Command((char)_DataManager.COMMAND_EVENTLOG[nComando].TypeValue, "695" + "001");
                    break;
                case 1:
                    NumeroByte = "11"; //17;
                    break;
                case 2:
                    NumeroByte = "0E"; //14;
                    break;
            }

            string sAnswer = protocol.ExecuteReadReceiveValue(cmd, NumeroByte);
            if (string.IsNullOrEmpty(sAnswer) || sAnswer.StartsWith("ERR"))
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error receiving EventLog pack 1 data, answer '{sAnswer ?? "<null>"}'");
                return new List<MeterEvent>();
            }

            IEC62056_Elster_DataManager_MUNL dataManagerMUNL = new IEC62056_Elster_DataManager_MUNL(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);

            List<MeterEvent> lEventi = dataManagerMUNL.ExtractElsterEventLogs(sAnswer, nComando, dtSelectiveAccessStart);
            LoggerManager.Debug($"ID {sLogHeader} - Received {lEventi.Count} new event(s)");
            return lEventi;



            //IEC62056ElsterProtocol protocol = (IEC62056ElsterProtocol)_Protocol;

            //// esegue la richiesta dei pacchetti dati per avere l'historical event, 2 pacchetti 64 + 2 byte
            //string histData = "";

            //for (int i = 0; i < 2; i++)
            //{
            //    string six = (i + 1).ToString("X3");
            //    IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_EVENTLOG[nComando].TypeValue, _DataManager.COMMAND_EVENTLOG[nComando].Address + six);
            //    string sData = i == 1 ? "02" : "40";
            //    string sAnswer = protocol.ExecuteReadReceiveValue(cmd, sData);
            //    if (sAnswer == null || sAnswer.StartsWith("ERR"))
            //    {
            //        LoggerManager.Warn("ID {0} - Error receiving EventLog pack {1} data, answer {2}", sLogHeader, i + 1, sAnswer == null ? "null" : sAnswer);
            //        histData = "";
            //        break;
            //    }

            //    histData += sAnswer;
            //}

            //if (string.IsNullOrEmpty(histData))
            //{
            //    LoggerManager.Warn("ID {0} - Error receiving User Log Book", sLogHeader);
            //    return new List<MeterEvent>();
            //}

            //IEC62056_Elster_DataManager_MUNL dataManagerMUNL = new IEC62056_Elster_DataManager_MUNL(_DataManager.DeviceType);

            //List<MeterEvent> lEventi = dataManagerMUNL.ExtractElsterEventLogs(histData, nComando, dtSelectiveAccessStart);
            //LoggerManager.Debug("ID {0} - Received {1} new event(s)", sLogHeader, lEventi.Count);
            //return lEventi;
        }

        protected override bool AskSingleBllingData(string sLogHeader, int set, out MeterReading[] mr)
        {
            IEC62056ElsterProtocol protocol = (IEC62056ElsterProtocol)_Protocol;

            mr = null;

            // esegue la richiesta dei pacchetti dati per avere il billing relativo al set di misure, 12 pacchetti 11 di 64 byte + uno di 39 byte
            string billingData = "";

            for (int i = 0; i < 12; i++)
            {
                string six = (set * 12 + i + 1).ToString("X3");
                IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_BILLINGDATA.TypeValue, _DataManager.COMMAND_BILLINGDATA.Address + six);
                string sData = i == 11 ? "27" : "40";
                string sAnswer = protocol.ExecuteReadReceiveValue(cmd, sData);
                if (sAnswer == null || sAnswer.StartsWith("ERR"))
                {
                    LoggerManager.Warn($"ID {sLogHeader} - Error receiving Billing data pack {i + 1} data, answer {sAnswer ?? "null"}");
                    billingData = "";
                    break;
                }

                billingData += sAnswer;
            }

            if (string.IsNullOrEmpty(billingData))
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error receiving Billing data, billing set {set}");
                return false;
            }

            IEC62056_Elster_DataManager_MUNL dataManagerMUNL = new IEC62056_Elster_DataManager_MUNL(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
            string sError;


            if (!dataManagerMUNL.ExtractBillingReadings(billingData, out mr, out sError))
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error extracting Billing data, billing set {set}");
                return false;
            }

            return true;
        }

    }

    class IEC62056_Elster_Strategy_FNL : IEC62056_Elster_Strategy
    {

        public IEC62056_Elster_Strategy_FNL(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
        }

        protected override List<MeterEvent> AskSingleEventLogData(string sLogHeader, int nComando, DateTime dtSelectiveAccessStart)
        {
            IEC62056ElsterProtocol protocol = (IEC62056ElsterProtocol)_Protocol;

            IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_EVENTLOG[nComando].TypeValue, _DataManager.COMMAND_EVENTLOG[nComando].Address + "001");
            string NumeroByte = "";
            switch (nComando)
            {
                case 0:
                    NumeroByte = "2E"; //46;
                    break;
                case 1:
                    NumeroByte = "3F"; //63;
                    break;
                case 2:
                    NumeroByte = "2E"; //46;
                    break;
            }



            string sAnswer = protocol.ExecuteReadReceiveValue(cmd, NumeroByte);
            if (string.IsNullOrEmpty(sAnswer) || sAnswer.StartsWith("ERR"))
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error receiving EventLog pack 1 data, answer '{sAnswer ?? "<null>"}'");
                return new List<MeterEvent>();
            }

            IEC62056_Elster_DataManager_FNL dataManagerFNL = new IEC62056_Elster_DataManager_FNL(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);

            List<MeterEvent> lEventi = dataManagerFNL.ExtractElsterEventLogs(sAnswer, nComando, dtSelectiveAccessStart);
            LoggerManager.Debug($"ID {sLogHeader} - Received {lEventi.Count} new event(s)");
            return lEventi;
        }


        //protected override List<MeterEvent> AskSingleEventLogData(string sLogHeader, int nComando, DateTime dtSelectiveAccessStart)
        //{
        //    IEC62056ElsterProtocol protocol = (IEC62056ElsterProtocol)_Protocol;

        //    // esegue la richiesta dei pacchetti dati per avere l'historical event, 3 pacchetti 64 + 64 + 7 byte
        //    string histData = "";

        //    for (int i = 0; i < 3; i++)
        //    {
        //        string six = (i + 1).ToString("X3");
        //        IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_EVENTLOG[nComando].TypeValue, _DataManager.COMMAND_EVENTLOG[nComando].Address + six);
        //        string sData = i == 2 ? "07" : "40";
        //        string sAnswer = protocol.ExecuteReadReceiveValue(cmd, sData);
        //        if (sAnswer == null || sAnswer.StartsWith("ERR"))
        //        {
        //            LoggerManager.Warn("ID {0} - Error receiving EventLog pack {1} data, answer {2}", sLogHeader, i + 1, sAnswer == null ? "null" : sAnswer);
        //            histData = "";
        //            break;
        //        }

        //        histData += sAnswer;
        //    }

        //    if (string.IsNullOrEmpty(histData))
        //    {
        //        LoggerManager.Warn("ID {0} - Error receiving User Log Book", sLogHeader);
        //        return new List<MeterEvent>();
        //    }

        //    IEC62056_Elster_DataManager_FNL dataManagerFNL = new IEC62056_Elster_DataManager_FNL(_DataManager.DeviceType);

        //    List<MeterEvent> lEventi = dataManagerFNL.ExtractElsterEventLogs(histData, nComando, dtSelectiveAccessStart);
        //    LoggerManager.Debug("ID {0} - Received {1} new event(s)", sLogHeader, lEventi.Count);
        //    return lEventi;
        //}

        protected override bool AskSingleBllingData(string sLogHeader, int set, out MeterReading[] mr)
        {
            IEC62056ElsterProtocol protocol = (IEC62056ElsterProtocol)_Protocol;

            mr = null;

            // esegue la richiesta dei pacchetti dati per avere il billing relativo al set di misure, 14 pacchetti 13 di 64 byte + uno di 31 byte
            string billingData = "";

            for (int i = 0; i < 14; i++)
            {
                string six = (set * 14 + i + 1).ToString("X3");
                IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_BILLINGDATA.TypeValue, _DataManager.COMMAND_BILLINGDATA.Address + six);
                string sData = i == 13 ? "1F" : "40";
                string sAnswer = protocol.ExecuteReadReceiveValue(cmd, sData);
                if (sAnswer == null || sAnswer.StartsWith("ERR"))
                {
                    LoggerManager.Warn($"ID {sLogHeader} - Error receiving Billing data pack {i + 1} data, answer {sAnswer ?? "null"}");
                    billingData = "";
                    break;
                }

                billingData += sAnswer;
            }

            if (string.IsNullOrEmpty(billingData))
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error receiving Billing data, billing set {set}");
                return false;
            }

            IEC62056_Elster_DataManager_FNL dataManagerFNL = new IEC62056_Elster_DataManager_FNL(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
            string sError;



            if (!dataManagerFNL.ExtractBillingReadings(billingData, out mr, out sError))
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error extracting Billing data, billing set {set}");
                return false;
            }

            return true;
        }

    }

}
