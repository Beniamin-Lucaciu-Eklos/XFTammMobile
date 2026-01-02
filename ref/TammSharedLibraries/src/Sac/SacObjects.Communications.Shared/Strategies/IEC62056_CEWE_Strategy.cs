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
    public class IEC62056_CEWE_Strategy : IEC62056Strategy
    {
        public IEC62056_CEWE_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_MONTHS_STORED = 2;
            BaseDataMan = new IEC62056_CEWE_DataManager(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
        }

        protected new IEC62056_CEWE_DataManager _DataManager { get { return (IEC62056_CEWE_DataManager)BaseDataMan; } }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.BaseDevice);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            try
            {
                sr.MeterInfo.VF = anagrafica.VF;

                if (sr.CommunicationResult != MeterCommunicationResult.OK_OK)
                    return sr;

                bool someDataCollected = false;

                AskForPeriodicData(sr, ref someDataCollected);

                #region Adjust Clock and TMZ

                sr.Bookmark = BookMarks.Clock;
                GestoreClock.AdjustClock(sr, Policy, false);

                #endregion

                if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                {
                    // Se a questo punto la VF non è ancora nota provo a chiederla esplicitamente
                    if (string.IsNullOrEmpty(sr.MeterInfo.VF))
                    {
                        bool Res = false;
                        AskForMeterInformation(sr, ref Res);
                    }
                    //Gestione semplificata degli eventi
                    someDataCollected |= AskEventLogs(sr);
                    if (AskLogChConfig(sr) == true)
                    {
                        someDataCollected |= AskDbase15(sr);
                    }
                    if (AskBillingChConfig() == true)
                    {
                        someDataCollected |= AskCurrentValues(sr);
                        someDataCollected |= AskDbaseBilling(sr);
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
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - {ex.Message}");
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }

            // sr.CommunicationResult has priority over CommunicationResult
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            try
            {
                //sr.MeterInfo.VF = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_FIRMWARE_VERSION, "1");
                string VF = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_FIRMWARE_VERSION, "1");
                if (VF == null)  // Se è un vecchio CEWE risponde con la stringa (ER:001) quindi AskValue torna null (non eccezione)
                    VF = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_FIRMWARE_VERSION_OLD, "1");
                sr.MeterInfo.VF = VF;
            }
            catch (Exception ex)
            {
                // Fallback
                // sr.MeterInfo.VF = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_FIRMWARE_VERSION_OLD, "1");
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Exception {ex.Message}");
            }
        }

        protected override DateTime GetDeviceClock()
        {
            string retValData;
            retValData = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_DATETIME, "1");
            // esempio di risposta 20160211,180130
            if (retValData == null || retValData.Length != 15)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Date object invalid or not received, unable to adjust clock");
                return DateTime.MinValue;
            }
            string retValOra = retValData.Substring(9, 6);
            retValData = retValData.Substring(2, 6);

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
        /// <param name="dt">Nuovo orario da impostare</param>
        /// <returns></returns>
        protected override bool SetDeviceClock(ClockValue cv)
        {
            string sValue = $"{cv.When:yyyyMMdd},{cv.When:HHmmss}";
            if (!SetValueWithAck(anagrafica.IDTLT, _DataManager.COMMAND_DATETIME, sValue, out string errMsg))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error setting clock, answer: {errMsg}");
                return false;
            }
            return true;
        }

        // richiamata da IEC62056_Strategy.AskValue()
        protected override string ExtractValue(string sAnswer, IEC62056Command cAddress)
        {
            if (sAnswer.StartsWith("(ER:"))
                return null;
            string[] sTemp = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            if (sTemp.Length == 0)
                return null;
            return sTemp[0];
        }

        protected bool AskFullValue(string sLog, IEC62056Command cAddress, string sValue, out string sAnswer)
        {
            IEC62056CEWEProtocol protocol = (IEC62056CEWEProtocol)_Protocol;
            string retValData;
            LoggerManager.Debug($"ID {sLog} - Asking for 'R{Convert.ToChar(cAddress.TypeValue)} {cAddress.Address}({sValue})'");
            retValData = _Protocol.ExecuteRead(cAddress, sValue);
            sAnswer = retValData == null ? "null" : retValData;
            LoggerManager.Debug($"ID {sLog} - Received answer: {sAnswer}");
            if (retValData == null || retValData.StartsWith("ER:"))
            {
                return false;
            }
            return true;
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
            LoggerManager.Debug($"ID {sLogHeader} - Asking EventLog for cmd: {nComando} from day {dtSelectiveAccessStart.ToString("yyyy/MM/dd HH:mm:ss"):d}");
            List<MeterEvent> lEventi = null;
            IEC62056CEWEProtocol protocol = (IEC62056CEWEProtocol)_Protocol;
            string errMsg = null;
            // imposta la data dalla quale prelevare gli eventi di log
            string sValue = dtSelectiveAccessStart.ToString("yyyyMMdd") + "," + dtSelectiveAccessStart.ToString("HHmmss");
            IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_EVENTLOG[nComando].TypeValue, _DataManager.COMMAND_EVENTLOG[nComando].Address + "100");
            bool b = SetValueWithAck(sLogHeader, cmd, sValue, out errMsg);
            if (b == false)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error setting date for event log reading, answer: {errMsg}");
                return lEventi;
            }

            // legge il numero di eventi registrati
            // N.B. puo' essere superiore agli eventi memorizzati perche' il buffer è circolare e viene sovrascritto
            cmd = new IEC62056Command((char)_DataManager.COMMAND_EVENTLOG[nComando].TypeValue, _DataManager.COMMAND_EVENTLOG[nComando].Address + "300");
            string sAnswer = protocol.ExecuteReadReceiveValue(cmd, "1");
            if (sAnswer == null || sAnswer.StartsWith("ER:"))
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error receiving EventLog number of events to retrieve, answer {((sAnswer == null) ? "null" : sAnswer)}");
                return lEventi;
            }
            string sNumEv = ExtractValue(sAnswer, _DataManager.COMMAND_EVENTLOG[nComando]);
            int nEvents;
            if (int.TryParse(sNumEv, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out nEvents) == false)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error receiving EventLog number of events, number not valid {sNumEv}");
                return lEventi;
            }

            // esegue la richiesta dei dati degli eventi, richieste di 16 eventi per volta, l'ultima per gli evnti rimanenti
            List<string> lEventsData = new List<string>();
            int nReads = (nEvents + 15) / 16;
            int i = 0;
            while (nEvents > 0)
            {
                int nEventsRead = nEvents >= 16 ? 16 : nEvents;
                nEvents -= nEventsRead;
                cmd = new IEC62056Command((char)_DataManager.COMMAND_EVENTLOG[nComando].TypeValue, _DataManager.COMMAND_EVENTLOG[nComando].Address + "200");
                if (AskFullValue(sLogHeader, cmd, nEventsRead.ToString(), out sAnswer) == false)
                {
                    LoggerManager.Warn($"ID {sLogHeader} - Error receiving EventLog pack {i + 1} data, answer {sAnswer}");
                    // ogni lettura di 16 eventi e' indipendente dall'altra, prosegue comunque
                    //break;
                }
                else
                {
                    // risposta tipo alla richiesta <STX>(131226233709,5,000000000000)(131227165701,14,010000000000)(131227170603,14,040000000000)(131227170759,5,000000000000)(131227170907,5,000000000000)(131227171432,14,030000000000)(131227171704,14,030000000000)(131227171812,5,000000000000)(131227172000,5,000000000000)(131229140423,14,020000000000)(131229140437,5,000000000000)(131229141611,14,020000000000)(131229141621,5,000000000000)(131229142159,5,000000000000)(131229182222,14,010000000000)(131229182432,14,030000000000)<ETX><checksum>
                    string[] sTemp = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                    lEventsData.AddRange(sTemp.ToList());

                    // il buffer degli eventi puo' non essere completo, meno di 16 eventi
                    // risposta tipo <STX>(151101000001,7,000000000000)(151201000000,7,000000000000)(160101000000,7,000000000000)(160201000000,7,000000000000)(EOF)(EOF)(EOF)(EOF)(EOF)(EOF)(EOF)(EOF)(EOF)(EOF)(EOF)(EOF)<ETX><checksum> 
                    int nEvRisp = sTemp.Count();
                    if (sTemp[nEvRisp - 1] == "EOF")
                    {
                        nEvents = 0;
                    }
                }
                i++;
            }

            IEC62056_CEWE_DataManager dataManager = new IEC62056_CEWE_DataManager(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);

            lEventi = dataManager.ExtractCEWEEventLogs(sLogHeader, lEventsData, nComando, dtSelectiveAccessStart);
            LoggerManager.Debug($"ID {sLogHeader} - Received {lEventi.Count} new event(s)");
            return lEventi;
        }


        protected bool AskLogChConfig(IStrategyResult sr)
        {
            string retValData;
            string error;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking Log channel config");
            // numero di canali configurati
            retValData = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_LOGNUMCH, "1");
            if (_DataManager.SetLoadProfileNumCh(retValData, out error) == false)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Log channel number object invalid or not received, unable to retrieve more data");
                return false;
            }
            // i dati di configurazione dei canali devono essere letti in modo diverso in base alla versione del FW del meter
            int major, minor, rev;
            if (_DataManager.DecodeFW(sr.MeterInfo.VF, out major, out minor, out rev) == false)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Firmware version decode errore, FV:{sr.MeterInfo.VF}, unable to retrieve more data");
                return false;
            }
            if (major >= 2 && minor >= 1)
            {
                int nCh = _DataManager.GetLoadProfileNumCh();
                for (int i = 0; i < nCh; i++)
                {
                    string address = (0x114000 + 0x100 * i).ToString("X6");
                    IEC62056Command cmd = new IEC62056Command('1', address);
                    if (AskFullValue(anagrafica.IDTLT, cmd, "1", out retValData) == false)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} - Log channel {i} invalid data, answer {retValData}");
                        return false;
                    }
                    _DataManager.AppendLoadProfileChConfigFV2(retValData);
                }
                if (_DataManager.ProcessLoadProfileChConfigFV2(out error) == false)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Log channel config invalid or not received, {error}, unable to retrieve more data");
                    return false;
                }
            }
            else
            {
                retValData = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_LOGCHCONFIG, "1");
                if (_DataManager.SetLoadProfileChConfig(retValData, out error) == false)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Log channel config invalid or not received, {error}, unable to retrieve more data");
                    return false;
                }
            }
            return true;
        }

        protected override bool AddDailyLoadProfile(ref IStrategyResult sr, DateTime dt, ref int currentNumberOfDays)
        {
            string sAnswer, sData, sError;

            ///////////////////////////////////////
            //// messo livello a Warning per tracciare la richiesta
            //// la richiesta per il CEWE e' fatta indicando la data da leggere e poi leggendo vari pacchetti di dati e senza questa indicazione
            //// nel log non si ritrova il punto di richiesta di un giorno
            //LoggerManager.Debug("ID {0} - Asking DBase15 for day {1:d}", sr.IDTLT, dt);

            //// imposta la data da leggere
            //// <SOH>W1<STX>101100(20160212,000000)<ETX>
            //sData = string.Format("{0:yyyyMMdd},000000", dt);

            //// esegue una write che riceve solo una ACK come risposta
            //if (!SetValueWithAck(sr.IDTLT, _DataManager.COMMAND_DBASE15REQ, sData, out sError))
            //{
            //    LoggerManager.Warn("ID {0} - Error setting DBase start date to retrieve, Error: {1}", sr.IDTLT, sError);
            //    return false;
            //}

            //_DataManager.ResetLoadProfileData();

            //// esegue la lettura dei pacchetti necessari per ricavare il load profile di un giorno
            //// ad ogni pacchetto riceve 16 campioni quindi basterebbero 6 richieste per acquisire 96 campioni di un giorno
            //// ma serve un pacchetto in piu' perche':
            //// per ricavare il consumo dell'ultimo quarto d'ora del giorno serve la lettura delle 00:00 del giorno successivo
            //// nel caso del giorno di rientro dall'ora estiva ci sono 100 quarti d'ora
            //for (int i = 0; i < 7; i++)
            //{
            //    IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_DBASE15GET.TypeValue, _DataManager.COMMAND_DBASE15GET.Address);
            //    sData = "16";
            //    if (AskFullValue(sr.IDTLT, cmd, sData, out sAnswer) == false)
            //    {
            //        LoggerManager.Warn("ID {0} - Error receiving DBase pack {1} data, answer {2}", sr.IDTLT, i + 1, sAnswer);
            //        return false;
            //    }

            //    _DataManager.AppendLoadProfilePack(sAnswer);
            //}

            ///////////////////////////////////////////////

            _DataManager.ResetLoadProfileData();

            if (ReadSamples(dt, out sAnswer, sr))
            {
                // Potrebbe non esserci neanche una misura per il giorno richiesto, ma ci sono quelle dei giorni successivi
                _DataManager.AppendLoadProfilePack(sAnswer);
            }
            else
                return false;
            CheckFirstSample(dt, sr);
            _DataManager.GetLoadProfileData2(out sAnswer, dt, out sError);
            if (sError != "")
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error managing DBase data, {sError}");
            }

            if (!sAnswer.EndsWith("(ERROR)"))   //L'intenzione è di beccare le risposte vuote per non contarle tra le letture avvenute
                currentNumberOfDays++;

            sData = string.Format("{0:yyMMdd}0000", dt);
            _DataManager.ElementsForPostProcess.Add(new IEC62056PostProcessDbUnit(_DataManager.COMMAND_DBASE15GET.Address, sData, sAnswer));     //Le risposte vuote faranno generare trace con validatori null
            return true;
        }


        protected bool ReadSamples(DateTime dt, out string result, IStrategyResult sr)
        {
            string sAnswer, sData, sError;
            result = string.Empty;

            // messo livello a Warning per tracciare la richiesta
            // la richiesta per il CEWE e' fatta indicando la data da leggere e poi leggendo vari pacchetti di dati e senza questa indicazione
            // nel log non si ritrova il punto di richiesta di un giorno
            LoggerManager.Debug($"ID {sr.IDTLT} - Asking DBase15 for day {dt:d}");

            // imposta la data da leggere
            // <SOH>W1<STX>101100(20160212,000000)<ETX>
            sData = string.Format("{0:yyyyMMdd},000000", dt);

            // esegue una write che riceve solo una ACK come risposta
            if (!SetValueWithAck(sr.IDTLT, _DataManager.COMMAND_DBASE15REQ, sData, out sError))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error setting DBase start date to retrieve, Error: {sError}");
                return false;
            }

            // esegue la lettura dei pacchetti necessari per ricavare il load profile di un giorno
            // ad ogni pacchetto riceve 16 campioni quindi basterebbero 6 richieste per acquisire 96 campioni di un giorno
            // ma serve un pacchetto in piu' perche':
            // per ricavare il consumo dell'ultimo quarto d'ora del giorno serve la lettura delle 00:00 del giorno successivo
            // nel caso del giorno di rientro dall'ora estiva ci sono 100 quarti d'ora
            for (int i = 0; i < 7; i++)
            {
                IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_DBASE15GET.TypeValue, _DataManager.COMMAND_DBASE15GET.Address);
                sData = "16";
                if (AskFullValue(sr.IDTLT, cmd, sData, out sAnswer) == false)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving DBase pack {i + 1} data, answer {sAnswer}");
                    return false;
                }
                result += sAnswer;
            }
            return true;
        }

        /// <summary>
        /// Controlla che il campione delle 00:00 sia presente, in caso contrario chiede i giorni precedenti per recuperare l'ultimo valore
        /// </summary>
        /// <param name="dt"></param>
        protected bool CheckFirstSample(DateTime dt, IStrategyResult sr)
        {
            int MaxDay = 5;
            if (_DataManager.IsFirstSampleNotPresent(dt))
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - First sample of the day is not present, perform reading of the previous day");
                string PreviousDaySamples = string.Empty;
                for (int i = 1; i < MaxDay; i++)
                {
                    if (ReadSamples(dt.AddDays(-i), out PreviousDaySamples, sr))
                    {
                        string result = _DataManager.FindLastSampleOfDay(PreviousDaySamples, dt.AddDays(-i));
                        if (result != string.Empty)
                        {
                            _DataManager.HeadInsertLoadProfilePack(result, dt);
                            LoggerManager.Debug($"ID {sr.IDTLT} - Find last sample in day {dt.AddDays(-i).Date}");
                            return true;
                        }
                    }
                    else
                        return false;
                }
                LoggerManager.Debug($"ID {sr.IDTLT} - Last sample of previous day is not found");
                return false;
            }
            return true;
        }

        protected bool AskBillingChConfig()
        {
            string retValData;
            string error;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking Billing channel config");
            // per leggere i totalizzatori per fascia del billing e il maximum demand
            // si deve richiedere l'associazione tra canali e grandezze misurate
            retValData = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_BILLINGCHCONFIG, "1");

            if (_DataManager.SetBillingChConfig(retValData, out error) == false)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Billing channel config object invalid or not received, unable to retrieve more data");
                return false;
            }

            return true;
        }

        private bool AskCurrentValues(IStrategyResult sr)
        {
            _DataManager.ResetBillingData();

            if (!AskCurrent(sr))
                return false;
            if (!AskMaximum(sr))
                return false;
            else
                return ExtractValues(sr);
        }

        private bool AskCurrent(IStrategyResult sr)
        {
            string sAnswer;
            LoggerManager.Debug($"ID {sr.IDTLT} - Asking current values");

            if (AskFullValue(sr.IDTLT, _DataManager.COMMAND_ENERGYCOUNTERS, "1", out sAnswer) == false)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving current counters data, answer {sAnswer}");
                return false;
            }
            _DataManager.AppendBillingData(sAnswer);
            return true;
        }

        private enum Mis
        {
            EImp = 0,
            EExp = 1
        }
        private bool AskMaximum(IStrategyResult sr)
        {
            // maximum demand
            // teoricamente si dovrebbero leggere tutti gli 8 canali nei dati di risposta e' indicato per ogni canale a quale grandezza fa riferimento
            // Si è visto che non sia rispettata la stessa associazione dei canali fatta per le fasce, quindi si prova a leggere i primi 2 canali e si spera 
            // che ci siano sempre active energy imp (0) e active energy exp (1). Se non funziona occorre leggere tutti i canali finchè non si trovano 0 e 1
            string sAnswer;
            List<int> lchIx = _DataManager.GetBillingChannelMaxDem();
            Dictionary<Mis, int> MisCh = new Dictionary<Mis, int>();
            foreach (int chIx in lchIx)
            {
                string sData = chIx.ToString("D1");
                IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_ENERGYMAXDEMAND.TypeValue, _DataManager.COMMAND_ENERGYMAXDEMAND.Address + sData);
                if (AskFullValue(sr.IDTLT, cmd, "1", out sAnswer) == false)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Error receiving current maximum demand data, channel index {chIx}, answer {sAnswer}");
                    return false;
                }
                string[] datas = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                int quantity;

                if (Int32.TryParse(datas[0].Substring(0, 1), out quantity))
                {
                    if (quantity == (int)Mis.EImp && !MisCh.ContainsKey(Mis.EImp))
                    {
                        _DataManager.AppendBillingData(sAnswer);
                        MisCh.Add(Mis.EImp, 0);
                    }
                    if (quantity == (int)Mis.EExp && !MisCh.ContainsKey(Mis.EExp))
                    {
                        _DataManager.AppendBillingData(sAnswer);
                        MisCh.Add(Mis.EExp, 1);
                    }

                    //Se ho trovato entrambe le misure esco
                    if (MisCh.ContainsKey(Mis.EExp) && MisCh.ContainsKey(Mis.EImp))
                        return true;
                }
                else
                    // E' una stringa non attesa che in testa non ha un numero, esco.
                    return false;
            }
            // Se non sono uscito prima vuol dire che mi manca una delle 2 misure, ne terrò conto dopo, per ora countinuo
            return true;
        }

        private bool ExtractValues(IStrategyResult sr)
        {
            DateTime dt = DateTime.Now;
            List<MeterReading> mr = new List<MeterReading>(); ;
            mr.AddRange(_DataManager.ExtractMeterReadings(true, ref dt));
            LoggerManager.Debug($"ID {sr.IDTLT} - Current counters value info at {dt} succesfully loaded");
            sr.Readings.AddRange(mr);
            return true;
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
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking AskDbaseBilling");

            List<DateTime> dtDateDaSegnalare = new List<DateTime>();             //Devo usare una lista temporanea perchè capita di avere due tabelle nello stesso giorno
            List<MeterReading> mr = new List<MeterReading>();
            for (int i = 0; i < MAX_MONTHS_STORED; i++)
            {
                // TODO(FC) criteri aggiuntivi per estrazione del mese precedente
                // Normalmente il contatore memorizza il billing del mese in un Historical energy registers
                // qundi com MAX_MONTHS_STORED = 2 facendo il ciclo i=0 e i=1 si richiedono gli ultmi due Historical energy registers 
                // che corrispondono al fine mese piu' recente e a quello immediatamente precedente.
                // Ma il contatore puo' interrompere un billing anche durante il mese e creare un Historical energy registers che finisce non a fine mese
                // in questa situazione:
                // - l'Historical energy registers che ha data di fine il primo del mese successivo alle 00:00:00 e' quello significativo per i totalizzatori di fine mese
                // - nella richiesta fatta ad inizio mese, non e' detto che l'ultimo SET (i=0) sia quello di fine mese precedente
                //   ce ne potrebbe essere un altro successivo a quello; non e' detto che il SET precedente (quello che si legge con i = 1)
                //   sia relativo al fine mese precedente
                // Si dovrebbe verificare la data di fine di ogni Historical energy registers per verificare quali sono quelli utili per il billing 
                // e procedere con le richieste dei Historical energy registers utili per i dati di fine mese

                DateTime dt = DateTime.MinValue;
                if (AskSingleBillingData(sr.IDTLT, i, mr, ref dt) && dt != DateTime.MinValue)
                {
                    if (!anagrafica.Parameters.IsMeasurePresent(OutType.DFA, dt))
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} - Billing info for {dt} succesfully loaded");
                        dtDateDaSegnalare.Add(dt);
                    }
                }
            }

            sr.Readings.AddRange(mr);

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

        protected bool AskSingleBillingData(string sLogHeader, int set, List<MeterReading> mr, ref DateTime dt)
        {
            // esegue la richiesta dei pacchetti per avere i dati di billing
            _DataManager.ResetBillingData();
            string pix = set.ToString("X1");
            if (!AskDataTime(sLogHeader, pix))
                return false;
            if (!AskTotalizzatori(sLogHeader, pix))
                return false;
            if (!AskMaximum(sLogHeader, pix))
                return false;
            if (!AskTotalizzatoriPerFasce(sLogHeader, pix))
                return false;
            mr.AddRange(_DataManager.ExtractMeterReadings(false, ref dt));
            return true;
        }

        protected bool AskDataTime(string sLogHeader, string pix)
        {
            string sAnswer;
            // end period date
            IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_BILLINGDATE.TypeValue, _DataManager.COMMAND_BILLINGDATE.Address + pix);
            if (AskFullValue(sLogHeader, cmd, "1", out sAnswer) == false)
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error receiving DBilling end period date, answer {sAnswer}");
                return false;
            }
            _DataManager.AppendBillingData(sAnswer);
            return true;
        }

        protected bool AskTotalizzatori(string sLogHeader, string pix)
        {
            string sAnswer;
            IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_BILLINGCOUNTERS.TypeValue, _DataManager.COMMAND_BILLINGCOUNTERS.Address + pix);
            if (AskFullValue(sLogHeader, cmd, "1", out sAnswer) == false)
            {
                LoggerManager.Warn($"ID {sLogHeader} - Error receiving DBilling counters data, answer {sAnswer}");
                return false;
            }
            _DataManager.AppendBillingData(sAnswer);
            return true;
        }

        protected bool AskMaximum(string sLogHeader, string pix)
        {
            string sAnswer;
            List<int> lchIx = _DataManager.GetBillingChannelMaxDem();
            Dictionary<Mis, int> MisCh = new Dictionary<Mis, int>();
            foreach (int chIx in lchIx)
            {
                string sData = chIx.ToString("D1") + "0" + pix;
                IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_BILLINGMAXDEM.TypeValue, _DataManager.COMMAND_BILLINGMAXDEM.Address + sData);
                if (AskFullValue(sLogHeader, cmd, "1", out sAnswer) == false)
                {
                    LoggerManager.Warn($"ID {sLogHeader} - Error receiving current maximum demand data, channel index {chIx}, answer {sAnswer}");
                    return false;
                }
                string[] datas = sAnswer.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                int quantity;
                if (Int32.TryParse(datas[0].Substring(0, 1), out quantity))
                {
                    if (quantity == (int)Mis.EImp && !MisCh.ContainsKey(Mis.EImp))
                    {
                        _DataManager.AppendBillingData(sAnswer);
                        MisCh.Add(Mis.EImp, 0);
                    }

                    if (quantity == (int)Mis.EExp && !MisCh.ContainsKey(Mis.EExp))
                    {
                        _DataManager.AppendBillingData(sAnswer);
                        MisCh.Add(Mis.EExp, 1);
                    }

                    //Se ho trovato entrambe le misure esco
                    if (MisCh.ContainsKey(Mis.EExp) && MisCh.ContainsKey(Mis.EImp))
                        return true;
                }
                else
                    // E' una stringa non attesa che in testa non ha un numero, esco.
                    return false;
            }
            /// Se non sono uscito prima vuol dire che mi manca una delle 2 misure, ne terrò conto dopo, per ora continuo
            return true;
        }

        protected bool AskTotalizzatoriPerFasce(string sLogHeader, string pix)
        {
            string sAnswer;
            List<int> lchIx = _DataManager.GetBillingChannelConfig();
            foreach (int chIx in lchIx)
            {
                string sData = chIx.ToString("D1") + "0" + pix;
                IEC62056Command cmd = new IEC62056Command((char)_DataManager.COMMAND_BILLINGCOUNTERSRATE.TypeValue, _DataManager.COMMAND_BILLINGCOUNTERSRATE.Address + sData);
                if (AskFullValue(sLogHeader, cmd, "1", out sAnswer) == false)
                {
                    LoggerManager.Warn($"ID {sLogHeader} - Error receiving DBilling counters data, channel index {chIx}, answer {sAnswer}");
                    return false;
                }
                _DataManager.AppendBillingData(sAnswer);
            }
            return true;
        }
    }
}
