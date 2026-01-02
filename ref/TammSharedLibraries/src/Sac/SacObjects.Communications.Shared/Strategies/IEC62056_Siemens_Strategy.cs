using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class IEC62056_Siemens_Strategy : IEC62056Strategy
    {
        public IEC62056_Siemens_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new IEC62056_Siemens_DataManager(anagrafica.Parameters, anagrafica.COST, anagrafica.DTI);
            MAX_MONTHS_STORED = 1;
            // Temporary to allow a smooth transaction to meter readings
            bUseMeterReadings = true;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.BaseDevice);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            try
            {
                if (sr.CommunicationResult != MeterCommunicationResult.OK_OK)
                    return sr;

                bool someDataCollected = false;

                #region Adjust Clock and TMZ

                // Occorre la login per leggere il clock               
                sr.Bookmark = BookMarks.Login;
                string passwd = StringByteHelper.ConvertHexToAscii(anagrafica.PSW0);
                bool LoginSuccess = _Protocol.LoginWithStartAndRestart(passwd);

                if (LoginSuccess)
                {
                    sr.Bookmark = BookMarks.Clock;
                    GestoreClock.AdjustClock(sr, Policy, false);
                }

                #endregion

                if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                {
                    //Non ci sono periodiche ma va lasciata comunque perchè in questo modo popola la DTUPP e DTUPD e cambia il comportamento 
                    //del set del clock 
                    AskForPeriodicData(sr, ref someDataCollected);

                    //Gestione semplificata degli eventi
                    someDataCollected |= AskEventLogs(sr);

                    someDataCollected |= AskDbase15(sr);

                    SendCommands(sr);

                    someDataCollected |= AskDbaseBilling(sr);
                }
                else
                {
                    SetCommunicationResultForCallWithParameters(sr);
                }
                sr.Bookmark = BookMarks.Logout;
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Debug("ID {0} - Terminating strategy: {1}", anagrafica.IDTLT, ex.Message);
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("ID {0} - Exception {1}", anagrafica.IDTLT, ex.Message, ex);
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            // sr.CommunicationResult has priority over CommunicationResult
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                sr.CommunicationResult = executeResult;
            }

            return sr;
        }

        protected override bool AddDailyLoadProfile(ref IStrategyResult sr, DateTime dt, ref int currentNumberOfDays)
        {
            LoggerManager.Debug("ID {0} - Asking DBase15 for day {1:d}", sr.IDTLT, dt);

            DateTime dtStart, dtEnd;
            GetTimeLimitsForDailyRequest(dt, out dtStart, out dtEnd);

            string sFormatString = _DataManager.COMMAND_DBASE15.DateFormat;
            string sData = string.Format("{0:" + sFormatString + "};{1:" + sFormatString + "};12", dtStart, dtEnd);
            string sAnswer = _Protocol.ExecuteRead(_DataManager.COMMAND_DBASE15, sData);
            if (sAnswer == null)
            {
                LoggerManager.Warn("ID {0} - Error receiving DBase data", sr.IDTLT);
                return false;
            }

            // il Siemens non gestisce correttamente i NAK, se si riceve un blocco dati corrotto e si invia NAK
            // non ripete l'invio del blocco dati corrotto ma manda il successivo, quello corrotto va perso e
            // quindi non e' corretto l'insieme completo dei dati
            if (_Protocol.nackSent == true)
            {
                _Protocol.NackSentReset();
                LoggerManager.Warn("ID {0} - Error receiving DBase data, Siemens NAK not managed", sr.IDTLT);
                return false;
            }

            if (!sAnswer.EndsWith("(ERROR)"))   //L'intenzione è di beccare le risposte vuote per non contarle tra le letture avvenute
                currentNumberOfDays++;

            _DataManager.ElementsForPostProcess.Add(new IEC62056PostProcessDbUnit(_DataManager.COMMAND_DBASE15.Address, sData, sAnswer));     //Le risposte vuote faranno generare trace con validatori null
            return true;
        }

        /// <summary>
        /// Cerca tutti i periodi di fatturazione e ritorna i relativi indici
        /// </summary>
        /// <param name="Readout"></param>
        /// <returns></returns>
        public override int[] FindAllBilling(IEC62056_DataManager.tReadOut Readout)
        {
            // Il siemens ha solo un periodo di fatturazione. il relativo indice si trova chiedendo il BILLINGCOUNTER
            string s = Readout.GetPar(_DataManager.READOUT_BILLINGCOUNTER);
            int[] result = new int[] { int.Parse(s) };
            return result;
        }

        /// <summary>
        /// Seconda  possibilità di estrare il timestamp giusto per i SIEMENS
        /// </summary>
        /// <param name="ReadOut"></param>
        /// <returns></returns>
        protected override DateTime ExtractTimeStampSecondChance(IEC62056_DataManager.tReadOut ReadOut, int LastBilling)
        {
            // Il Siemens ha la data del periodo di fatturazione in questo formato: 20382(05312400)
            // Va interpretata così:
            // 05 = mese
            // 31 = giorno
            // 2400 = ora
            // Quindi la data è 2018-06-01 00:00 (se letta nel 2018, notare che il timestamp non ha l'anno quindi si deve ricavare dalla data odierna)

            string s = ReadOut.GetBillingPar(_DataManager.READOUT_BILLINGDATE.Address, 0, LastBilling);

            if ((s == null) || (s == ""))
                return DateTime.MinValue;

            if ((s.Length == 8) && (s.Substring(4, 2) == "24"))
            {

                int month = int.Parse(s.Substring(0, 2));
                int day = int.Parse(s.Substring(2, 2));
                int year = DateTime.Now.Year;

                if (Abstractions.SharedHelpers.CalendarHelper.IsAValidDate(year, month, day, 0, 0, 0))
                {
                    //Se è la misura del 12312400  (inizio anno) bisogna decrementare l'anno di 1 perchè altrimenti quando alla fine si somma 1 giorno 
                    // per portarla nel formato standard la data indicherebbe un anno in più
                    if (month == 12)
                        year--;
                    DateTime dt = new DateTime(year, month, day);
                    return dt.AddDays(1);
                }
                else
                {
                    return DateTime.MinValue;
                }
            }
            return DateTime.MinValue;
        }

        protected override DateTime GetDeviceClock()
        {
            string retValData;
            retValData = AskValue(anagrafica.IDTLT, _DataManager.COMMAND_DATETIME, string.Empty);
            if (retValData == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Date object invalid or not received, unable to adjust clock");
                return DateTime.MinValue;
            }
            string retValOra;
            //Risposta  (YYMMDDhhmmsswnz)  (181204100846000) oppure (231130155547__4)

            if (retValData.Length == 15)
            {
                retValOra = retValData.Substring(6, 6);
                retValData = retValData.Substring(0, 6);
            }
            else
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Date object invalid or not received, unable to adjust clock");
                return DateTime.MinValue;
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
        /// <param name="dt">Nuovo orario da impostare</param>
        /// <returns></returns>
        protected override bool SetDeviceClock(ClockValue cv)
        {
            string sDateTime;
            //Il comando è questo, non è necessario fornire la password perchè è stata fatta la login:
            //<SOH>W2<STX>C001(181204100846000)<ETX>
            sDateTime = cv.When.ToString("yyMMdd") + cv.When.ToString("HHmmss") + "000";

            if (LoginIsAllowed(anagrafica.Registry.NCLK, anagrafica.PSW0))
            {

                string ErrMsg;

                bool b = SetValueWithAck(anagrafica.IDTLT, _DataManager.COMMAND_DATETIME, sDateTime, out ErrMsg);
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
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Error setting DateTime for login failed, password empty");
                return false;
            }
        }


        /// <summary>
        /// Imposta nel meter l'orario e la data se necessario (non funziona se non si implementa prima la login con password)
        /// </summary>
        /// <param name="dt">Nuovo orario da impostare</param>
        /// <param name="prevDate">Data corrente del meter</param>
        /// <returns></returns>
        //protected override bool SetDeviceClock(ClockValue cv)
        //{

        //    string errMsg = null;
        //    string sValue;

        //    sValue = cv.When.ToString("HHmmss");
        //    bool b = SetValueWithAck(anagrafica.IDTLT, _DataManager.COMMAND_TIME, sValue, out errMsg);
        //    if (b == false)
        //    {
        //        LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error setting time, answer: {errMsg}");
        //        return false;
        //    }
        //    LoggerManager.Debug($"ID {anagrafica.IDTLT} - New time set: {sValue}");

        //    // Impostiamo sempre anche la data per evitare errori se il set avviene intorno alla mezzanotte 
        //    sValue = cv.When.ToString("yyMMdd");
        //    b = SetValueWithAck(anagrafica.IDTLT, _DataManager.COMMAND_DATE, sValue, out errMsg);

        //    if (b == false)
        //    {
        //        LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error setting date, answer: {errMsg}");
        //        return false;
        //    }
        //    LoggerManager.Debug($"ID {anagrafica.IDTLT} - New date set: {sValue}");

        //    return true;
        //}

        ///// <summary>
        ///// Recupero della lista delle coppie Billing.Datarif/Billing.Index disponibili nel ReadOut: nel caso Siemens è una lista di un solo elemento
        ///// </summary>
        ///// <param name="ReadOut">Oggetto per la gestione del Readout</param>
        ///// <param name="sLog">testo per i log</param>
        ///// <returns>Lista billing disponibili sul dispositivo a partire dal più vecchio (uno solo in questo caso)</returns>
        ///// <remarks>Codice identico nel PAFAL</remarks>
        //protected override List<BillingIndex> GetAvailableBillings(IEC62056_DataManager.tReadOut ReadOut, string sLog)
        //{
        //    string sBillingIndex = ReadOut.GetPar(_DataManager.COMMAND_BILLINGCOUNTER.Address, 0);
        //    if (sBillingIndex == null)
        //    {
        //        LoggerManager.Warn("ID {0} - Billing counter is unknown", sLog);
        //        return null;
        //    }

        //    int iBillingIndex;
        //    if (!int.TryParse(sBillingIndex, out iBillingIndex))
        //    {
        //        LoggerManager.Warn("ID {0} - Billing index is unknown", sLog);
        //        return null;
        //    }

        //    List<BillingIndex> lResult = new List<BillingIndex>();

        //    if (string.IsNullOrEmpty(_DataManager.COMMAND_BILLINGDATE.Address))
        //    {
        //        throw new Exception("Manca l'indirizzo per recuperare la data di riferiemnto del Billing Period");
        //    }
        //    DateTime dtTmp;
        //    string sTmp;

        //    sTmp = ReadOut.GetBillingPar(_DataManager.COMMAND_BILLINGDATE.Address, 0, iBillingIndex);
        //    if (sTmp == null)
        //    {
        //        LoggerManager.Warn("ID {0} - Missing Billing Ref. Date for index {1}", sLog, iBillingIndex);
        //        return null; ;
        //    }
        //    dtTmp = _DataManager.ExtractBillingTimeStamp(sTmp);
        //    BillingIndex bi = new BillingIndex() { dtRif = dtTmp, iIndex = iBillingIndex };
        //    lResult.Add(bi);
        //    return lResult;
        //}
    }
}
